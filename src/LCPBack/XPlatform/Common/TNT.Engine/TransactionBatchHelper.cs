using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using TNT.Engine.Action.SqlStrComm;
using TNT.Engine.BulkTrans;
using TNT.Engine.Description;
using TNT.Engine.Entity;
using TNT.Engine.Utilities;

namespace TNT.Engine
{
    /// <summary>
    /// 批量作业事务管理（兼容非批量），多数据库事务
    /// </summary>
    public class TransactionBatchHelper
    {
        private ConcurrentDictionary<string, Tuple<DbConnection, DbTransaction>> connectDict = new ConcurrentDictionary<string, Tuple<DbConnection, DbTransaction>>();
        private ConcurrentDictionary<string, IBulkTrans> batchTransDic = new ConcurrentDictionary<string, IBulkTrans>();
        private ConcurrentDictionary<IBulkTrans, List<string>> releaseDict = new ConcurrentDictionary<IBulkTrans, List<string>>();//批量作业时：待事务提交或回滚时需释放的非事务内资源
        private int total = 0;//事务处理影响数据库的行总数

        //析构
        ~TransactionBatchHelper()
        {
            CloseConnect();
        }

        private Tuple<DbConnection, DbTransaction> GetConnect(TransEntity transEntity)
        {
            Tuple<DbConnection, DbTransaction> connection = null;
            string connStr = transEntity.dbHelper.ConnectionStr;
            if (!connectDict.TryGetValue(connStr, out connection))
                //获得新的数据库连接和事务 //connectDict.TryAdd(connStr, connection);
                connection = connectDict.GetOrAdd(connStr, transEntity.dbHelper.GetTransactionConnection());
            return connection;
        }

        private IBulkTrans GetBulkTrans(string ConnectionStr, TntDbType? dbType, ISqlComm SqlStr)
        {
            IBulkTrans trans = null;
            if (!batchTransDic.TryGetValue(ConnectionStr, out trans))
            {
                switch (dbType)
                {
                    case TntDbType.ORACLE:
                        trans = new OracleTrans(ConnectionStr, SqlStr);
                        break;
                    case TntDbType.SQLITE:
                        trans = new SqliteTrans(ConnectionStr, SqlStr);
                        break;
                    case TntDbType.SQLSERVER:
                        trans = new SqlServerTrans(ConnectionStr, SqlStr);
                        break;
                    case TntDbType.POSTGRE:
                        trans = new PostgresTrans(ConnectionStr, SqlStr);
                        break;
                    case TntDbType.GREENPLUM:
                        trans = new GreenPlumTrans(ConnectionStr, SqlStr);
                        break;
                    //取消MYSQL，因引用的类库是有传染性的GPLv2协议，不方便商用
                    //case TntDbType.MYSQL: 
                    //    trans = new MySqlTrans(ConnectionStr, SqlStr);
                    //    break;
                    default:
                        throw new Exception($"未实现类型{dbType.ToString()}的数据操作类");
                }
                trans = batchTransDic.GetOrAdd(ConnectionStr, trans);
            }
            return trans;
        }

        #region  事务执行单个实体对象(非批量)

        /// <summary>
        /// 在事务中执行添加单个实体,返回成功数
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <returns></returns>
        public int RunInsertTrans<T>(T entity) where T : class, new() => RunEntity(entity, TransType.Insert);
        /// <summary>
        ///  在事务中执行更新单个实体,返回成功数
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <returns></returns>
        public int RunUpdateTrans<T>(T entity) where T : class, new() => RunEntity(entity, TransType.Update);
        /// <summary>
        ///  在事务中执行删除单个实体,返回成功数
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <returns></returns>
        public int RunDeleteTrans<T>(T entity) where T : class, new() => RunEntity(entity, TransType.Delete);

        private int RunEntity<T>(T entity, TransType transType) where T : class, new()
        {
            var transEntity = new TransEntity() { transType = transType };
            transEntity.SetTransEntity(entity, transType);
            return RunOneTransEntity(transEntity);
        }
        #endregion


        #region  事务执行单个SQL语句(非批量)
        /// <summary>
        /// 在事务中直接执行Sql语句,返回成功数
        /// 数据库类型和连接字符串从数据库中读出
        /// </summary>
        /// <param name="dbKey">配置中数据库的名称</param>
        /// <param name="sql">sql语句</param>
        /// <param name="vtWhere">参数</param>
        public int RunSqlTrans(string dbKey, string sql, params ValueTuple<string, object>[] vtWhere)
        {
            return RunSqlTransByOperator(dbKey, sql, TntUtility.getEqualPar(vtWhere));
        }
        /// <summary>
        /// 在事务中直接执行Sql语句,返回成功数（参数中带条件符号）
        /// </summary>
        /// <param name="dbKey">配置中数据库的名称</param>
        /// <param name="sql">sql语句</param>
        /// <param name="vtWhere">带条件符号参数</param>
        /// <returns></returns>
        public int RunSqlTransByOperator(string dbKey, string sql, params ValueTuple<string, OperatorType, object>[] vtWhere)
        {
            var transEntity = new TransEntity();
            var bean = tnt.GetBean(dbKey);
            transEntity.dbHelper = bean.DbHelper;
            var par = bean.GetDbPar(vtWhere);
            transEntity.transSqlStr = (sql, new List<DbParameter>(par));
            return RunOneTransEntity(transEntity);
        }
        #endregion

        //非批量业务执行事务
        private int RunOneTransEntity(TransEntity transEntity)
        {
            if (string.IsNullOrWhiteSpace(transEntity.dbHelper.ConnectionStr))
                return 0;
            int count = 0;
            try
            {
                //相同数据库的共用同一个数据库连接，共享同一个子事务
                dynamic connection = GetConnect(transEntity);
                //执行事务
                count = transEntity.dbHelper.Execute(transEntity.transSqlStr.Item1, connection.Item1, connection.Item2, transEntity.transSqlStr.Item2.ToArray());
                total += count;
            }
            catch (Exception ex)
            {
                RollBackTransaction();
                throw new Exception("事务执行失败,回滚事务", ex);
            }
            return count;
        }


        #region 批量事务
        /// <summary>
        /// 在事务中执行批量直接插入,返回成功数
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="table">待更新数据(包含比较栏位数据)</param>
        /// <param name="tableName">更新表名</param>
        /// <param name="columnMatch">更新栏位<table栏位,tableName栏位></param>
        /// <returns></returns>
        public int RunInsertBulkTrans(string dbKey, DataTable table, string tableName, Dictionary<string, string> columnMatch = null)
        {
            int count = 0;
            try
            {
                var transEntity = new TransEntity();
                var bean = tnt.GetBean(dbKey);
                transEntity.dbHelper = bean.DbHelper;
                Tuple<DbConnection, DbTransaction> connection = GetConnect(transEntity);//相同数据库的共用同一个数据库连接，共享同一个子事务
                if (string.IsNullOrWhiteSpace(transEntity.dbHelper.ConnectionStr))
                    return 0;
                IBulkTrans trans = GetBulkTrans(transEntity.dbHelper.ConnectionStr, bean.DbType, bean.SqlStr);
                count = trans.InsertBulkTrans(table, tableName, columnMatch, connection);
                total += count;
            }
            catch (Exception ex)
            {
                RollBackTransaction();
                throw new Exception("事务执行(批量直接插入)失败,回滚事务", ex);
            }
            return count;
        }
        /// <summary>
        /// 在事务中执行批量比较插入,返回成功数
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="table">待更新数据(包含比较栏位数据)</param>
        /// <param name="tableName">更新表名</param>
        /// <param name="columnMatch">更新栏位<table栏位,tableName栏位></param>
        /// <param name="where">比较条件(tableName栏位、比较符、table栏位)</param>
        /// <returns></returns>
        public int RunInsertBatchTrans(string dbKey, DataTable table, string tableName, Dictionary<string, string> columnMatch, params (string, OperatorType, string)[] where)
        {
            int count = 0;
            List<string> releaseResouceList = new List<string>();
            IBulkTrans trans = null;
            try
            {
                var transEntity = new TransEntity();
                var bean = tnt.GetBean(dbKey);
                transEntity.dbHelper = bean.DbHelper;
                Tuple<DbConnection, DbTransaction> connection = GetConnect(transEntity);//相同数据库的共用同一个数据库连接，共享同一个子事务
                if (string.IsNullOrWhiteSpace(transEntity.dbHelper.ConnectionStr))
                    return 0;
                trans = GetBulkTrans(transEntity.dbHelper.ConnectionStr, bean.DbType, bean.SqlStr);
                count = trans.InsertBatchTrans(table, tableName, columnMatch, where, connection, ref releaseResouceList);
                AddReleaseDic(trans, releaseResouceList);//没有异常，但releaseResouceList可能有值
                total += count;
            }
            catch (Exception ex)
            {
                AddReleaseDic(trans, releaseResouceList);//有异常时，releaseResouceList也可能有值
                RollBackTransaction();
                throw new Exception("事务执行(批量比较插入)失败,回滚事务", ex);
            }
            return count;
        }

        private void AddReleaseDic(IBulkTrans trans, List<string> list)
        {
            if (trans == null || list == null || list.Count == 0)
                return;
            if (releaseDict.TryGetValue(trans, out List<string> releaseSourceList))
                releaseSourceList.AddRange(list);
            else
                releaseDict.TryAdd(trans, list);
        }
        /// <summary>
        ///  在事务中执行批量更新,返回成功数
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="table">待更新数据(包含比较栏位数据)</param>
        /// <param name="tableName">更新表名</param>
        /// <param name="columnMatch">更新栏位<table栏位,tableName栏位></param>
        /// <param name="where">比较条件(tableName栏位、比较符、table栏位)</param>
        /// <returns></returns>
        public int RunUpdateBatchTrans(string dbKey, DataTable table, string tableName, Dictionary<string, string> columnMatch, params (string, OperatorType, string)[] where)
        {
            int count = 0;
            List<string> releaseResouceList = new List<string>();
            IBulkTrans trans = null;
            try
            {
                var transEntity = new TransEntity();
                var bean = tnt.GetBean(dbKey);
                transEntity.dbHelper = bean.DbHelper;
                Tuple<DbConnection, DbTransaction> connection = GetConnect(transEntity);//相同数据库的共用同一个数据库连接，共享同一个子事务
                if (string.IsNullOrWhiteSpace(transEntity.dbHelper.ConnectionStr))
                    return 0;
                trans = GetBulkTrans(transEntity.dbHelper.ConnectionStr, bean.DbType, bean.SqlStr);
                count = trans.UpdateBatchTrans(table, tableName, columnMatch, where, connection, ref releaseResouceList);
                AddReleaseDic(trans, releaseResouceList);//没有异常，但releaseResouceList可能有值
                total += count;
            }
            catch (Exception ex)
            {
                AddReleaseDic(trans, releaseResouceList);//有异常时，releaseResouceList也可能有值
                RollBackTransaction();
                throw new Exception("事务执行(批量更新)失败,回滚事务", ex);
            }
            return count;
        }
        /// <summary>
        /// 批量比较插入或更新,反回插入数和更新数
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="table">待插入或更新数据(包含比较栏位数据)</param>
        /// <param name="tableName">插入或更新表名</param>
        /// <param name="insColumnMatch">插入栏位<table栏位,tableName栏位></param>
        /// <param name="updColumnMatch">更新栏位<table栏位,tableName栏位></param>
        /// <param name="where">比较条件(tableName栏位、比较符、table栏位)</param>
        /// <returns>(插入数，更新成数)</returns>
        public (int insCount, int updCount) RunInsertAndUpdateBatchTrans(string dbKey, DataTable table, string tableName, Dictionary<string, string> insColumnMatch, Dictionary<string, string> updColumnMatch, params (string, OperatorType, string)[] where)
        {
            int insCount = 0;
            int updCount = 0;
            List<string> releaseResouceList = new List<string>();
            IBulkTrans trans = null;
            try
            {
                var transEntity = new TransEntity();
                var bean = tnt.GetBean(dbKey);
                transEntity.dbHelper = bean.DbHelper;
                Tuple<DbConnection, DbTransaction> connection = GetConnect(transEntity);//相同数据库的共用同一个数据库连接，共享同一个子事务
                if (string.IsNullOrWhiteSpace(transEntity.dbHelper.ConnectionStr))
                    return (0, 0);
                trans = GetBulkTrans(transEntity.dbHelper.ConnectionStr, bean.DbType, bean.SqlStr);
                (insCount, updCount) = trans.InsAndUpdBatchTrans(table, tableName, insColumnMatch, updColumnMatch, where, connection, ref releaseResouceList);
                AddReleaseDic(trans, releaseResouceList);//没有异常，但releaseResouceList可能有值
                total += insCount;
                total += updCount;
            }
            catch (Exception ex)
            {
                AddReleaseDic(trans, releaseResouceList);//有异常时，releaseResouceList也可能有值
                RollBackTransaction();
                throw new Exception("事务执行(批量插入或更新)失败,回滚事务", ex);
            }
            return (insCount, updCount);
        }
        #endregion


        #region 事务提交或回滚

        /// <summary>
        /// 提交事务，返回事务处理总影响行数(增删改总数)
        /// </summary>
        /// <returns></returns>
        public int CommitTransaction()
        {
            try
            {
                //提交事务 
                foreach (var valTup in connectDict.Values)
                    valTup.Item2.Commit();
            }
            catch (Exception ex)
            {
                RollBack(); //回滚事务
                throw new Exception("事务执行提交失败,回滚事务", ex);
            }
            finally
            {
                ReleaseResouce();//释放非事务资源
                CloseConnect();//关闭连接 释放资源
            }
            return total;
        }

        /// <summary>
        /// 回滚事务
        /// </summary>
        public void RollBackTransaction()
        {
            RollBack(); //回滚事务
            ReleaseResouce();//释放非事务资源
            CloseConnect();//关闭连接
        }

        //回滚事务,(通常不需人为调用回滚，执行异常会自动回滚，并将异常抛回调用者，但有些业务场景可能需跟据执行情况来判定是否需回滚，注意人为回滚后还需调用ReleaseResouce、CloseConnect释放资源)
        private void RollBack()
        {
            if (connectDict == null || connectDict.Count == 0)
                return;
            foreach (var valTup in connectDict.Values)
                valTup.Item2.Rollback();
            total = 0;
        }

        //释放非事务资源(如删除辅助事务批量处理的临时表)，注意人为调用时：此方法在RollBack()调用之后,在CloseConnect()方法之前
        private void ReleaseResouce()
        {
            try
            {
                foreach (KeyValuePair<IBulkTrans, List<string>> keyValue in releaseDict)
                    keyValue.Key.ReleaseResouce(keyValue.Value);
            }
            catch (Exception ex) { }
        }

        //关闭连接 释放资源
        private void CloseConnect()
        {
            string str = "";
            try
            {
                foreach (var valTup in connectDict.Values)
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
                connectDict.Clear();
                batchTransDic.Clear();
                releaseDict.Clear();
            }
            catch (Exception exx) { str += exx.ToString(); }
            if (!string.IsNullOrWhiteSpace(str)) throw new Exception(str);
        }

        #endregion

    }

}