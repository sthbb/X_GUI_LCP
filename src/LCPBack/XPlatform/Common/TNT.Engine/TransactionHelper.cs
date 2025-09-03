using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using TNT.Engine.Description;
using TNT.Engine.Entity;
using TNT.Engine.Utilities;

namespace TNT.Engine
{
    public class TransactionHelper
    {
        /// <summary>
        /// 事务队列
        /// </summary>
        private ConcurrentQueue<TransEntity> queue = new ConcurrentQueue<TransEntity>();
        /// <summary>
        /// 直接添加事务实体到队列中
        /// </summary>
        /// <param name="dataBaseInfo"></param>
        public void AddTransEntity(TransEntity transEntity)
        {
            queue.Enqueue(transEntity);
        }

        #region  直接添加实体对象到事务队列
        /// <summary>
        /// 添加一个实体
        /// </summary>
        /// <param name="entity"></param>
        private void AddEntity<T>(T entity, TransType transType) where T : class, new()
        {
            var transEntity = new TransEntity() { transType = transType };
            transEntity.SetTransEntity(entity, transType);
            AddTransEntity(transEntity);
        }
        public void AddInsertTrans<T>(T entity) where T : class, new()
        {
            AddEntity(entity, TransType.Insert);
        }
        public void AddUpdateTrans<T>(T entity) where T : class, new()
        {
            AddEntity(entity, TransType.Update);
        }
        public void AddDeleteTrans<T>(T entity) where T : class, new()
        {
            AddEntity(entity, TransType.Delete);
        }
        #endregion 

        /// <summary>
        /// 直接添加Sql语句到事务
        /// 数据库类型和连接字符串从数据库中读出
        /// </summary>
        /// <param name="dbKey">配置中数据库的名称</param>
        /// <param name="Sql">sql语句</param>
        public void AddSqlTrans(string dbKey, string sql, params ValueTuple<string, object>[] vtWhere)
        {
            AddSqlTransByOperator(dbKey, sql, TntUtility.getEqualPar(vtWhere));
        }

        public void AddSqlTransByOperator(string dbKey, string sql, params ValueTuple<string, OperatorType, object>[] vtWhere)
        {
            var transEntity = new TransEntity();
            var bean = tnt.GetBean(dbKey);
            transEntity.dbHelper = bean.DbHelper;
            var par = bean.GetDbPar(vtWhere);
            transEntity.transSqlStr = (sql, new List<DbParameter>(par));
            AddTransEntity(transEntity);
        }

        /// <summary>
        /// 运行事务
        /// </summary>
        /// <returns></returns>
        public int RunTransaction()
        {
            int count = 0;
            var connectionList = new Dictionary<string, dynamic>();
            dynamic connection = null;
            string errSql = "";
            try
            {
                while (queue != null && !queue.IsEmpty && queue.TryDequeue(out TransEntity transEntity))
                {
                    if (!string.IsNullOrWhiteSpace(transEntity.dbHelper.ConnectionStr))
                    {
                        #region 缓存已存在的数据库连接, 防止多开连接浪费资源
                        if (connectionList.ContainsKey(transEntity.dbHelper.ConnectionStr))
                        {
                            connection = connectionList[transEntity.dbHelper.ConnectionStr];
                        }
                        else
                        {
                            //获得新的数据库连接和事务
                            connection = transEntity.dbHelper.GetTransactionConnection();
                            connectionList.Add(transEntity.dbHelper.ConnectionStr, connection);
                        }
                        #endregion
                        //执行事务
                        errSql = transEntity.transSqlStr.Item1;
                        count += transEntity.dbHelper.Execute(transEntity.transSqlStr.Item1, connection.Item1, connection.Item2, transEntity.transSqlStr.Item2.ToArray());
                    }
                }
                //提交事务 
                foreach (var valTup in connectionList.Values)
                {
                    valTup.Item2.Commit();
                }
            }
            catch (Exception ex)
            {
                //回滚事务
                foreach (var valTup in connectionList.Values)
                {
                    valTup.Item2.Rollback();
                }
                throw new Exception($"事务执行失败,回滚事务, {errSql}", ex);
            }
            finally
            {
                string str = "";
                try
                {
                    //关闭连接 释放资源
                    foreach (var valTup in connectionList.Values)
                    {
                        try
                        {
                            if (valTup.Item1.State == ConnectionState.Open) valTup.Item1.Close();
                            valTup.Item1.Dispose();
                            if (null != valTup.Item2)
                            {
                                valTup.Item2.Dispose();
                            }
                        }
                        catch (Exception ex) { str += ex.ToString(); }
                    }
                    connectionList = null;
                }
                catch (Exception exx) { str += exx.ToString(); }
                if (!string.IsNullOrWhiteSpace(str)) throw new Exception(str);
            }
            return count;
        }
    }
}
