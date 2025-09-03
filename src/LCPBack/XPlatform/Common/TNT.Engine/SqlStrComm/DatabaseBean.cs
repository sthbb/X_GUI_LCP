using Npgsql;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.Linq;
using System.Text.RegularExpressions;
using TNT.Engine.Action.SqlStrComm;
using TNT.Engine.Bulk;
using TNT.Engine.DataBaseComm;
using TNT.Engine.Description;
using TNT.Engine.Entity;
using TNT.Engine.SqlStrComm;
using TNT.Engine.Utilities;

namespace TNT.Engine.Action
{
    /// <summary>
    /// 注意：ValueTuple类型的参数如("ID", m.ID)，其中“ID”(字段名)不可来自用户输入，存在注入风险，应定义为静态变量
    /// </summary>
    public class DatabaseBean
    {
        /// <summary>
        /// 数据库操作帮助类
        /// </summary>
        public IDbHelper DbHelper;

        public IBulkHelper BulkHelper;

        /// <summary>
        /// Sql语句
        /// </summary>
        public ISqlComm SqlStr;
        public readonly TntDbType? DbType;
        public readonly string ConnStr;

        public DatabaseBean(TntDbType? dbType, string ConnectionStr)
        {
            DbType = dbType;
            ConnStr = ConnectionStr;
            switch (dbType)
            {
                case TntDbType.ORACLE:
                    DbHelper = new DbHelper<OracleConnection, OracleCommand, OracleDataAdapter, OracleDataReader, OracleParameter>(ConnectionStr, dbType);
                    SqlStr = new OracleStr<OracleParameter>();
                    BulkHelper = new OracleBulk(ConnectionStr, SqlStr);
                    break;
                case TntDbType.SQLITE:
                    DbHelper = new DbHelper<SQLiteConnection, SQLiteCommand, SQLiteDataAdapter, SQLiteDataReader, SQLiteParameter>(ConnectionStr, dbType);
                    SqlStr = new SqliteStr<SQLiteParameter>();
                    BulkHelper = new SqliteBulk(ConnectionStr, SqlStr);
                    break;
                case TntDbType.SQLSERVER:
                    DbHelper = new DbHelper<SqlConnection, SqlCommand, SqlDataAdapter, SqlDataReader, SqlParameter>(ConnectionStr, dbType);
                    SqlStr = new SqlServerStr<SqlParameter>();
                    BulkHelper = new SqlServerBulk(ConnectionStr, SqlStr);
                    break;
                case TntDbType.POSTGRE:
                    DbHelper = new DbHelper<NpgsqlConnection, NpgsqlCommand, NpgsqlDataAdapter, NpgsqlDataReader, NpgsqlParameter>(ConnectionStr, dbType);
                    SqlStr = new PostgreStr<NpgsqlParameter>();
                    BulkHelper = new PostgresBulk(ConnectionStr, SqlStr);
                    break;
                case TntDbType.GREENPLUM:
                    DbHelper = new DbHelper<NpgsqlConnection, NpgsqlCommand, NpgsqlDataAdapter, NpgsqlDataReader, NpgsqlParameter>(ConnectionStr, dbType);
                    SqlStr = new PostgreStr<NpgsqlParameter>();
                    BulkHelper = new GreenPlumBulk(ConnectionStr, SqlStr);
                    break;
                //case TntDbType.MYSQL:
                //    DbHelper = new DbHelper<MySqlConnection, MySqlCommand, MySqlDataAdapter, MySqlDataReader, MySqlParameter>(ConnectionStr, dbType);
                //    SqlStr = new MySqlStr<MySqlParameter>(ConnStr);
                //    BulkHelper = new MySqlBulk(ConnectionStr, SqlStr);
                //    break;
                default:
                    throw new Exception($"未实现类型{dbType.ToString()}的数据操作类");
            }
        }


        /// <summary>
        /// 将Sql语句独立出来主要是为了事务服务。
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <returns></returns>
        public (string sql, List<DbParameter> par) InsertCmd<T>(T entity) where T : class, new()
        {
            var bean = new EntityBean<T>(entity);
            //预处理Entity，将有默认值的在这里就赋值好。
            bean.All.FindAll(p =>
                p.DataFieldType == DefaultValue.DateTimeDefaultNow ||
                p.DataFieldType == DefaultValue.AutoGuid)
                .ForEach(f =>
                {
                    switch (f.Value)
                    {
                        case Guid guid when guid == default:
                            //自动生成的Guid在程序中生成
                            EngineExtend.SetValue(entity, f.Name, Guid.NewGuid());
                            break;
                        case DateTime date when date <= default(DateTime):
                            //默认日期类型
                            EngineExtend.SetValue(entity, f.Name, DateTime.Now);
                            break;
                        default:
                            break;
                    }
                });
            return SqlStr.Insert(bean);
        }
        /// <summary>
        /// 插入Model
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <returns></returns>
        public bool Insert<T>(T entity) where T : class, new()
        {
            (string sql, List<DbParameter> par) = InsertCmd(entity);
            //Trace.WriteLine(sql);
            var bean = new EntityBean<T>(entity);
            return InsExcute(entity, sql, par, bean);
        }


        /// <summary>
        /// 插入
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="tableInfo">目标表信息</param>
        /// <param name="insData"></param>
        /// <param name="colMatch"></param>
        /// <returns></returns>
        public bool Insert(string dbKey, TableInfo tableInfo, object insData, Dictionary<string, string> colMatch)
        {
            (string sql, List<DbParameter> par) = InsertCmd(dbKey, tableInfo, insData, colMatch);
            var bean = new EntityBeanExt<object>(dbKey, tableInfo, insData, colMatch, true);
            return InsExcute(null, sql, par, bean);
        }

        public (string sql, List<DbParameter> par) InsertCmd(string dbKey, TableInfo tableInfo, object insData, Dictionary<string, string> colMatch)
        {
            var bean = new EntityBeanExt<object>(dbKey, tableInfo, insData, colMatch, true);
            return SqlStr.Insert(bean);
        }

        private bool InsExcute<T>(T entity, string sql, List<DbParameter> par, EntityBean<T> bean) where T : new()
        {
            bool res = false;
            var auto = bean.All.FirstOrDefault(p => p.DataFieldType == DefaultValue.Autoincrement);
            if (auto != null)
            {
                //自增长字段结果处理
                Int64 id = 0;
                if (DbType == TntDbType.POSTGRE || DbType == TntDbType.GREENPLUM)
                {
                    //Postgre可以返回插入的自增长字段， 特别处理
                    id = DbHelper.ExecuteScalar<Int64>(sql, par.ToArray());
                    res = id > 0;
                }
                else
                {
                    res = DbHelper.Execute(sql, par.ToArray()) != 0;
                    if (res)
                    {
                        var sqlStr = SqlStr.GetAutoincrementID(bean.TableName);
                        //Trace.WriteLine(sqlStr);
                        id = DbHelper.ExecuteScalar<Int64>(sqlStr);
                    }
                }
                if (null != entity)
                {
                    //自增长字段由于是在数据库中生成，需要在插入后查询此字段并赋值给entity
                    EngineExtend.SetValue(entity, auto.Name, id);
                    auto.Value = id;
                }
            }
            else res = DbHelper.Execute(sql, par.ToArray()) != 0;
            return res;
        }


        public (string sql, List<DbParameter> par) DelCmd<T>(T entity, GenParType whereType = GenParType.PK) where T : class, new()
        {
            var bean = new EntityBean<T>(entity);
            return SqlStr.Del(bean.TableName, bean.GetEntityProperties(whereType));
        }
        /// <summary>
        /// 通过whereType指定删除条件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <param name="whereType"></param>
        /// <returns></returns>
        public bool Del<T>(T entity, GenParType whereType = GenParType.PK) where T : class, new()
        {
            (var sql, var par) = DelCmd(entity, whereType);
            return DbHelper.Execute(sql, par.ToArray()) != 0;
        }
        /// <summary>
        /// 手动指定删除条件，慎用
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <param name="vtWhere"></param>
        /// <returns></returns>
        public bool Del<T>(params ValueTuple<string, object>[] vtWhere) where T : class, new()
        {
            var bean = new EntityBean<T>(new T());
            List<EntityProperty> Where = TntUtility.getParList(vtWhere);
            (var sql, var par) = SqlStr.Del(bean.TableName, Where);
            return DbHelper.Execute(sql, par.ToArray()) != 0;
        }
        public (string sql, List<DbParameter> par) UpdateCmd<T>(T entity) where T : class, new()
        {
            var bean = new EntityBean<T>(entity);
            return SqlStr.Update(bean.TableName, bean.GetEntityProperties(GenParType.Other), bean.GetEntityProperties(GenParType.PK));
        }
        /// <summary>
        /// 更新表 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <param name="updatePropertyType"></param>
        /// <param name="vtWhere">手动指定条件</param>
        /// <returns></returns>
        public bool Update<T>(T entity, GenParType updatePropertyType = GenParType.Other, params ValueTuple<string, object>[] vtWhere) where T : class, new()
        {
            if (null == entity) throw new Exception("请设置需要更新的内容");
            var bean = new EntityBean<T>(entity);
            List<EntityProperty> Where;
            if (null == vtWhere || vtWhere.Length < 1)
            {
                Where = bean.GetEntityProperties(GenParType.PK);
            }
            else Where = TntUtility.getParList(vtWhere);

            (var sql, var par) = SqlStr.Update(bean.TableName, bean.GetEntityProperties(updatePropertyType), Where);
            return DbHelper.Execute(sql, par.ToArray()) != 0;
        }

        public bool Update(string dbKey, TableInfo tableInfo, object updData, Dictionary<string, string> colMatch = default, string other = default, params ValueTuple<string, object>[] vtWhere)
        {
            if (null == updData) throw new Exception("请设置需要更新的内容");
            if ((null == vtWhere || vtWhere.Length == 0) && string.IsNullOrEmpty(other)) throw new Exception("请设置更新的条件");
            List<EntityProperty> Where = TntUtility.getParList(vtWhere);

            var bean = new EntityBeanExt<object>(dbKey, tableInfo, updData, colMatch, true);

            (var sql, var par) = SqlStr.Update(tableInfo.TableName, bean.GetEntityProperties(), Where, other);
            return DbHelper.Execute(sql, par.ToArray()) != 0;
        }
        /// <summary>
        /// 根据主键或条件查询是否存在
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <param name="whereType"></param>
        /// <returns></returns>
        public bool IsExits<T>(T entity, GenParType whereType = GenParType.PK) where T : class, new()
        {
            var bean = new EntityBean<T>(entity);
            (var sql, var par) = SqlStr.Exits(bean.TableName, bean.GetEntityProperties(whereType));
            return DbHelper.ExecuteScalar<int>(sql, par.ToArray()) != 0;
        }
        /// <summary>
        /// 根据条件查询
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="vtWhere"></param>
        /// <returns></returns>
        public bool IsExits<T>(params ValueTuple<string, object>[] vtWhere) where T : class, new()
        {
            var bean = new EntityBean<T>(new T());
            List<EntityProperty> Where = TntUtility.getParList(vtWhere);
            (var sql, var par) = SqlStr.Exits(bean.TableName, Where);
            return DbHelper.ExecuteScalar<int>(sql, par.ToArray()) != 0;
        }

        /// <summary>
        /// 根据条件查询
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="vtWhere"></param>
        /// <returns></returns>
        public bool IsExits<T>(params ValueTuple<string, OperatorType, object>[] vtWhere) where T : class, new()
        {
            var bean = new EntityBean<T>(new T());
            List<EntityProperty> Where = TntUtility.getParList(vtWhere);
            (var sql, var par) = SqlStr.Exits(bean.TableName, Where);
            return DbHelper.ExecuteScalar<int>(sql, par.ToArray()) != 0;
        }

        /// <summary>
        /// 根据条件查询 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param> 
        /// <param name="whereType"></param>
        /// <returns></returns>
        public DataTable Select<T>(T entity, string other = "", GenParType whereType = GenParType.PK) where T : class, new()
        {
            var bean = new EntityBean<T>(entity);
            List<EntityProperty> nameList = TntUtility.getNameList(bean, null);
            (var sql, var par) = SqlStr.Select(bean.TableName, nameList, bean.GetEntityProperties(whereType), other);
            return DbHelper.GetDataTable(sql, par.ToArray());
        }

        /// <summary>
        /// 手动指定查询条件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="count">行数，默认0，查询所有符合条件的数据</param>
        /// <param name="vtWhere">查询条件</param>
        /// <returns></returns>
        public DataTable Select<T>(string other, params ValueTuple<string, OperatorType, object>[] vtWhere) where T : class, new()
        {
            var bean = new EntityBean<T>(new T());
            List<EntityProperty> nameList = TntUtility.getNameList(bean, null);
            List<EntityProperty> Where = TntUtility.getParList(vtWhere);
            (var sql, var par) = SqlStr.Select(bean.TableName, nameList, Where, other);
            return DbHelper.GetDataTable(sql, par?.ToArray());
        }



        public DataTable SelectTop<T>(T entity, int count = 0, string other = "", GenParType whereType = GenParType.PK) where T : class, new()
        {
            var bean = new EntityBean<T>(entity);
            List<EntityProperty> nameList = TntUtility.getNameList(bean, null);
            (var sql, var par) = SqlStr.TopData(bean.TableName, count, nameList, bean.GetEntityProperties(whereType), other);
            return DbHelper.GetDataTable(sql, par.ToArray());
        }

        public DataTable SelectTop<T>(int count, string other, params ValueTuple<string, OperatorType, object>[] vtWhere) where T : class, new()
        {
            var bean = new EntityBean<T>(new T());
            List<EntityProperty> nameList = TntUtility.getNameList(bean, null);
            List<EntityProperty> Where = TntUtility.getParList(vtWhere);
            (var sql, var par) = SqlStr.TopData(bean.TableName, count, nameList, Where, other);
            return DbHelper.GetDataTable(sql, par?.ToArray());
        }

        public DataTable SelectTop(string sql, params ValueTuple<string, object>[] vtWhere)
        {
            List<EntityProperty> Where = TntUtility.getParList(vtWhere);
            var par = SqlStr.ConvertToParList(Where);
            return DbHelper.GetDataTable(sql, par.ToArray());
        }

        public DataTable SelectTop(int count, string sql, params ValueTuple<string, object>[] vtPar)
        {
            string topSql = SqlStr.TopData(count, sql);
            return DbHelper.GetDataTable(topSql, GetDbPar(vtPar));
        }
        public string AppendOrderBy(string sql, params ValueTuple<string, string>[] orderBy)
        {
            return SqlStr.AppendOrderBy(sql, orderBy);
        }
        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="selectSql"></param>
        /// <param name="page"></param>
        /// <param name="count"></param>
        /// <param name="vtWhere"></param>
        /// <returns></returns>
        public DataTable SelectByPage(string selectSql, int page, int count, params ValueTuple<string, object>[] vtWhere)
        {
            List<EntityProperty> Where = TntUtility.getParList(vtWhere);
            var sql = SqlStr.SelectByPage(selectSql, page, count);
            var par = SqlStr.ConvertToParList(Where);
            return DbHelper.GetDataTable(sql, par.ToArray());
        }
        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="selectSql"></param>
        /// <param name="page"></param>
        /// <param name="count"></param>
        /// <param name="vtWhere"></param>
        /// <returns></returns>
        public DataTable SelectByPageByOperator(string selectSql, int page, int count, params ValueTuple<string, OperatorType, object>[] vtWhere)
        {
            List<EntityProperty> Where = TntUtility.getParList(vtWhere);
            var sql = SqlStr.SelectByPage(selectSql, page, count);
            var par = SqlStr.ConvertToParList(Where);
            return DbHelper.GetDataTable(sql, par.ToArray());
        }
        /// <summary>
        /// 拼接sql语句(Insert)
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="PARMS">参数(Key、Value)</param>
        /// <returns></returns>
        public string GetSpliceInsertSql(string tableName, params ValueTuple<string, object>[] PARMS_WHERE)
        {
            return SqlStr.GetSpliceInsertSql(tableName, PARMS_WHERE);
        }

        /// <summary>
        /// 拼接sql语句(Delete)
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="PARMS_WHERE">条件参数(Key、Value)</param>
        /// <returns></returns>
        public string GetSpliceDeleteSql(string tableName, params (string, OperatorType, object)[] PARMS_WHERE)
        {
            return SqlStr.GetSpliceDeleteSql(tableName, PARMS_WHERE);
        }

        /// <summary>
        /// 拼接sql语句(Update)
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="PARMS_CONTENT">条件参数(Key、Value)</param>
        /// <param name="PARMS_WHERE">更新字段参数(Key、Value)</param>
        /// <returns></returns>
        public string GetSpliceUpdateSql(string tableName, Dictionary<string, object> PARMS_CONTENT, params (string, OperatorType, object)[] PARMS_WHERE)
        {
            return SqlStr.GetSpliceUpdateSql(tableName, PARMS_CONTENT, PARMS_WHERE);
        }

        /// <summary>
        /// 拼接sql语句(Select
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="cacheColumnName">redis字段</param>
        /// <param name="columnName">字段</param>
        /// <param name="PARMS_WHERE">条件</param>
        /// <returns></returns>
        public string GetSpliceSelectSql(string tableName, string cacheColumnName, string columnName, params (string, OperatorType, object)[] PARMS_WHERE)
        {
            return SqlStr.GetSpliceSelectSql(tableName, cacheColumnName, columnName, PARMS_WHERE);
        }

        /// <summary>
        /// 拼接sql语句(Top)
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="topRows">行数</param>
        /// <param name="cacheColumnName">redis字段</param>
        /// <param name="columnName">传参字段</param>
        /// <param name="sortDic">排序</param>
        /// <param name="PARMS_WHERE">条件</param>
        /// <returns></returns>
        public string GetSpliceSelectTopSql(string tableName, int topRows, string cacheColumnName, string columnName, params (string, object)[] PARMS_WHERE)
        {
            return SqlStr.GetSpliceSelectTopSql(tableName, topRows, cacheColumnName, columnName, PARMS_WHERE);
        }

        public int Count(string selectSql, params ValueTuple<string, object>[] vtWhere)
        {
            List<EntityProperty> Where = TntUtility.getParList(vtWhere);
            return Count(selectSql, Where);
        }

        public int CountByOperator(string selectSql, params ValueTuple<string, OperatorType, object>[] vtWhere)
        {
            List<EntityProperty> Where = TntUtility.getParList(vtWhere);
            return Count(selectSql, Where);
        }

        private int Count(string selectSql, List<EntityProperty> Where)
        {
            var sql = SqlStr.SelectCount(selectSql);
            var par = SqlStr.ConvertToParList(Where);
            return DbHelper.ExecuteScalar<int>(sql, par?.ToArray());
        }

        public int CountSingleTable<T>(string other, params ValueTuple<string, object>[] vtWhere) where T : class, new()
        {
            List<EntityProperty> Where = TntUtility.getParList(vtWhere);
            return CountSingleTable<T>(other, Where);
        }

        public int CountSingleTableByOperator<T>(string other, params ValueTuple<string, OperatorType, object>[] vtWhere) where T : class, new()
        {
            List<EntityProperty> Where = TntUtility.getParList(vtWhere);
            return CountSingleTable<T>(other, Where);
        }

        private int CountSingleTable<T>(string other, List<EntityProperty> Where) where T : class, new()
        {
            var bean = new EntityBean<T>(new T());
            (var sql, var par) = SqlStr.SelectCount(bean.TableName, Where, other);
            return DbHelper.ExecuteScalar<int>(sql, par?.ToArray());
        }


        /// <summary>
        /// 获取Model
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param> 
        /// <returns></returns>
        public bool GetModel<T>(T entity, string other = "", GenParType whereType = GenParType.PK) where T : class, new()
        {
            var dt = Select(entity, other, whereType);
            if (null != dt && dt.Rows.Count == 1)
            {
                EngineExtend.ToPropertyModel(dt.Rows[0], dt?.Columns, entity);
                return true;
            }
            return false;
        }
        /// <summary>
        /// 手动查询获得Model
        /// 注意：只返回第一条符合条件的数据，如需多条请使用Select
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="vtWhere">查询条件</param>
        /// <returns></returns>
        public ValueTuple<bool, T> GetModel<T>(string other, params ValueTuple<string, OperatorType, object>[] vtWhere) where T : class, new()
        {
            T entity = new T();
            var dt = SelectTop<T>(1, other, vtWhere);
            if (null != dt && dt.Rows.Count == 1)
            {
                EngineExtend.ToPropertyModel(dt.Rows[0], dt?.Columns, entity);
                return (true, entity);
            }
            return (false, default);
        }
        /// <summary>
        /// 判断表是否存在
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public bool ExitsTable(string tableName)
        {
            var cmd = SqlStr.ExitsTable(tableName);
            return DbHelper.ExecuteScalar<int>(cmd) != 0;
        }

        /// <summary>
        /// 获得表信息
        /// </summary>
        /// <returns></returns>
        public DataTable GetTableDes(string tableName)
        {
            var sqlStr = SqlStr.GetTableDes(tableName);
            return DbHelper.GetTableDes(sqlStr);
        }


        /// <summary>
        /// 获得表注释
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public DataTable GetColumnRemarks(string tableName)
        {
            var sqlStr = SqlStr.GetColumnRemarks(tableName);
            return DbHelper.GetDataTable(sqlStr);
        }
        public DataTable GetAllTableName()
        {
            var sqlStr = SqlStr.GetAllTableName();
            return DbHelper.GetDataTable(sqlStr);
        }

        /// <summary>
        /// 获得所有视图名
        /// </summary>
        /// <returns></returns>
        public DataTable GetAllViewName()
        {
            var sqlStr = SqlStr.GetAllViewName();
            return DbHelper.GetDataTable(sqlStr);
        }
        /// <summary>
        /// 获取当前用户表及对应栏位信息(TabelName、ColumnName)
        /// </summary>
        /// <returns></returns>
        public DataTable GetAllTableInfo()
        {
            var sqlStr = SqlStr.GetAllTabelInfo();
            DataTable dt = DbHelper.GetDataTable(sqlStr);
            if (DbType == TntDbType.SQLITE)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow row = dt.Rows[i];
                    string value = row["COLUMN_NAME"].ToString();//"CREATDT" text6, "UPDATDT" text6,"base_ed" text6, PRIMARY KEY ("DB_ID")
                    value = new Regex("[\\s]+").Replace(value, " ").Replace(System.Environment.NewLine, "");
                    List<string> list = value.Split(",").ToList();
                    List<string> listNew = new List<string>();
                    list.ForEach(x =>
                    {
                        if (x.Trim().StartsWith('"'))
                            listNew.Add(x.Trim().Split(" ")[0].Replace("\"", ""));
                    });
                    row["COLUMN_NAME"] = string.Join(',', listNew);
                }
            }
            return dt;
        }
        /// <summary>
        /// 根据表名获视图获取列名
        /// </summary>
        /// <param name="tableName">表名获视图名</param>
        /// <returns></returns>
        public DataTable GetColumnNameByTableName(string tableName)
        {
            var sqlStr = SqlStr.GetColumnNameByTableName(tableName);
            DataTable dt = DbHelper.GetDataTable(sqlStr);
            //2021-8-12 添加如下判断 zlm
            if (DbType == TntDbType.SQLITE && dt != null && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                string value = row["COLUMN_NAME"].ToString();//"LOG_ID" STRING,"HISTORY_ID" TEXT(36),"LOG_TIME" TEXT,"LOG_CONTENT" TEXT,"LOG_TYPE" text,PRIMARY KEY("LOG_ID")
                value = new Regex("[\\s]+").Replace(value, " ").Replace(System.Environment.NewLine, "");
                List<string> list = value.Split(",").ToList();
                List<(string, string, string)> listNew = new List<(string, string, string)>();
                list.ForEach(x =>
                {
                    if (x.Trim().StartsWith('"'))
                    {
                        string[] arr = x.Trim().Replace("\"", "").Split(" ");
                        int index = arr[1].IndexOf("(");
                        string columnType = index == -1 ? arr[1] : arr[1].Substring(0, index);
                        string lenght = index == -1 ? "" : arr[1].Substring(index + 1).TrimEnd(')');
                        listNew.Add((arr[0], columnType, lenght));
                    }
                });
                row["COLUMN_NAME"] = string.Join(',', listNew);
                dt.Rows.Remove(row);
                listNew.ForEach(x =>
                {
                    DataRow newRow = dt.NewRow();
                    newRow["TABLE_NAME"] = tableName;
                    newRow["COLUMN_NAME"] = x.Item1;
                    newRow["COLUMN_TYPE"] = x.Item2;
                    newRow["LENGTH"] = x.Item3;
                    dt.Rows.Add(newRow);
                });
            }
            return dt;
        }

        public DbParameter[] GetDbPar(params ValueTuple<string, object>[] vtPar)
        {
            return GetDbPar(TntUtility.getEqualPar(vtPar));
        }

        public DbParameter[] GetDbPar(params ValueTuple<string, OperatorType, object>[] vtPar)
        {
            List<DbParameter> parameters = new List<DbParameter>();
            if (vtPar != null)
            {
                var list = TntUtility.getParList(vtPar);
                parameters = SqlStr.ConvertToParList(list);
            }
            return parameters.ToArray();
        }

        /// <summary>
        /// 测试数据库是否可以连接
        /// </summary>
        /// <returns></returns>
        public bool IsConnected()
        {
            return DbHelper.IsConnected();
        }
        /// <summary>
        /// 获取数据库当前时间
        /// </summary>
        /// <returns></returns>
        public DateTime GetDbCurDateTime()
        {
            var sqlStr = SqlStr.GetDbCurDateTime();
            return DbHelper.ExecuteScalar<DateTime>(sqlStr);
        }

        public int ProcedureRetNum(string ProcedureName, params IDataParameter[] par)
        {
            DbParameter param = SqlStr.CreateOutParamter("ResultNum");
            List<IDataParameter> list = par?.ToList() ?? new List<IDataParameter>();
            list.Add(param);
            return DbHelper.ProcedureRetNum(ProcedureName, "ResultNum", list.ToArray());
        }

    }
}
