using System;
using TNT.Engine.Description;
using TNT.Engine.Dev.SqlStrComm;
using TNT.Engine.Entity;

namespace TNT.Engine.Dev
{
    public static class TntDev
    {
        /// <summary>
        /// 根据Model创建表。
        /// </summary>
        /// <typeparam name="T"></typeparam>
        public static void CreateTable<T>() where T : class, new()
        {
            if (!tnt.ExitsTable<T>())
            {
                var bean = tnt.GetBean<T>();
                var cmd = GetStrComm(bean.DbType);
                bean.DbHelper.Execute(cmd.CreateTable(new EntityBean<T>()));
            }
        }
        /// <summary>
        /// 在指定数据库创建表
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="cfgkey"></param>
        public static void CreateTable<T>(string cfgkey) where T : class, new()
        {
            var tabName = tnt.GetTableName<T>();
            if (!tnt.ExitsTable(cfgkey, tabName))
            {
                var bean = tnt.GetBean(cfgkey);
                var cmd = GetStrComm(bean.DbType);
                bean.DbHelper.Execute(cmd.CreateTable(new EntityBean<T>()));
            }
        }
        /// <summary>
        /// 根据表创建实体对象
        /// </summary>
        /// <param name="TableName"></param>
        /// <param name="key"></param>
        /// <param name="Namespace"></param>
        /// <returns>Item1类名，Item2实体内容</returns>
        public static (string, string) ExportEntity(string cfgname, string TableName, string Namespace = "Entity")
        {
            TableInfo tableInfo = tnt.GetTableInfo(cfgname, TableName);
            tableInfo.Namespace = Namespace;
            tableInfo.TableName = TableName;
            return EntityGenerator.GetEntityString(tableInfo);
        }

        static DevCmdBase GetStrComm(TntDbType? tntDbType)
        {
            switch (tntDbType)
            {
                case TntDbType.ORACLE:
                    return new DevOracleStr();
                case TntDbType.SQLSERVER:
                    return new DevSqlServerStr();
                case TntDbType.POSTGRE:
                case TntDbType.GREENPLUM:
                    return new DevPostgreStr();
                case TntDbType.SQLITE:
                    return new DevSqliteStr();
                //case TntDbType.MYSQL:
                //    return new DevMySqlStr();
                default:
                    throw new Exception("Db类型错误");
            }

        }
    }
}
