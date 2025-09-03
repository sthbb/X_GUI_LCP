using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using TNT.Engine.Action.SqlStrComm;
using TNT.Engine.Dev.SqlStrComm;
using TNT.Engine.Entity;
using TNT.Engine.Utilities;

namespace TNT.Engine.Bulk
{
    public class OracleBulk : IBulkHelper
    {
        public string ConnectionStr { get; set; }
        public DevCmdBase CmdBase { get; set; }
        public ISqlComm SqlStr { get; set; }
        public OracleBulk() { }

        public OracleBulk(string connStr, ISqlComm SqlStr)
        {
            this.ConnectionStr = connStr;
            this.CmdBase = new DevOracleStr();
            this.SqlStr = SqlStr;
        }

        /// <summary>
        /// 批量插入
        /// </summary>
        /// <param name="table"></param>
        /// <param name="tableName"></param>
        /// <param name="columnMatch">(源表字段,目标表字段)</param>
        /// <returns></returns>
        public int InsertBulk(DataTable table, string tableName, Dictionary<string, string> columnMatch = default)
        {
            //OracleBulkCopy 没有唯一性判断，插入数据库的时候，会自动将表设置为主键失效，会破坏主键和约束，不生成redo,要保证DataTable中去重，保证插入的数据是干净的，所以要慎用使用
            //也不支持外部事务，所以最好还是先插入临时表，再将临时表拷贝至正式表
            int insCount = 0;
            using (OracleConnection conn = new OracleConnection(ConnectionStr))
            {
                conn.Open();
                OracleTransaction trans = conn.BeginTransaction();
                using (var command = new OracleCommand("", conn))
                {
                    try
                    {
                        command.Transaction = trans;
                        insCount = InsertBulk(conn, command, table, tableName, columnMatch);
                        trans.Commit();
                    }
                    catch (Exception e)
                    {
                        trans.Rollback();
                        throw new Exception("InsertBatch err: ", e);
                    }
                }
            }
            return insCount;
        }

        protected int InsertBulk(OracleConnection conn, OracleCommand command, DataTable table, string tableName, Dictionary<string, string> columnMatch = default)
        {
            //创建一个临时表来保存数据表的数据
            string TempTableName = CreateTempTable(tableName, null, null);
            try
            {
                BulkCopy(table, columnMatch, TempTableName);
                command.CommandTimeout = 7200;
                command.CommandText = $"  insert into {tableName}  select * from {TempTableName} ";
                int insCount = command.ExecuteNonQuery();
                return insCount;
            }
            catch (Exception e)
            {
                throw new Exception("InsertBulk err: ", e);
            }
            finally
            {
                //删除临时性表
                DropTempTable(TempTableName);
            }

        }

        //另开连接，避免错误：ORA-26085: 直接路径操作必须启动它自己的事务处理
        private void BulkCopy(DataTable table, Dictionary<string, string> columnMatch, string TempTableName)
        {
            //不能使用这个：var scope = new TransactionScope(TransactionScopeOption.Suppress)
            using (OracleConnection connection = new OracleConnection(ConnectionStr))
            {
                connection.Open();
                using (var bulkCopy = new OracleBulkCopy(connection, OracleBulkCopyOptions.Default))//OracleBulkCopyOptions.UseInternalTransaction 异常时只回退当前BatchSize批次 
                {
                    bulkCopy.DestinationTableName = TempTableName;
                    bulkCopy.BatchSize = 100000;
                    bulkCopy.BulkCopyTimeout = 7200;//每批次最大timeout数（秒）
                    foreach (DataColumn col in table.Columns)
                    {
                        if (columnMatch != null && columnMatch.TryGetValue(col.ColumnName, out string columnName))
                            bulkCopy.ColumnMappings.Add(col.ColumnName, columnName);
                        else if (columnMatch == null || columnMatch.Count == 0)
                            bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);
                    }
                    bulkCopy.WriteToServer(table);
                    bulkCopy.Close();
                }
            }
        }

        /// <summary>
        /// 批量比较插入
        /// </summary>
        /// <param name="table">插入来源数据，包含比较数据列</param>
        /// <param name="tableName">插入表名</param>
        /// <param name="columnMatch">插入表与来源数据栏位匹配<源栏位，插入栏位></param>
        /// <param name="where">比较条件(插入栏位、比较符、源栏位)</param>
        /// <returns></returns>
        public int InsertBatch(DataTable table, string tableName, Dictionary<string, string> columnMatch, params (string, OperatorType, string)[] where)
        {
            string TempTableName = String.Format(@"Temp{0}{1}", TntUtility.GetRandomString(4), DateTime.Now.ToString("yyyyMMddhhmmss"));
            string sqlStr = GetInsAndUpdSql("INS", tableName, TempTableName, columnMatch, null, where);
            return BatchSave(table, TempTableName, sqlStr).Item1;
        }

        /// <summary>
        /// 批量更新
        /// </summary>
        /// <param name="table">更新来源数据，包含比较数据列</param>
        /// <param name="tableName">更新表名</param>
        /// <param name="columnMatch">更新表与来源数据栏位匹配<源栏位，更新栏位></param>
        /// <param name="where">比较条件(更新栏位、比较符、源栏位)</param>
        /// <returns></returns>
        public int UpdateBatch(DataTable table, string tableName, Dictionary<string, string> columnMatch, params (string, OperatorType, string)[] where)
        {
            string TempTableName = String.Format(@"Temp{0}{1}", TntUtility.GetRandomString(4), DateTime.Now.ToString("yyyyMMddhhmmss"));
            string sqlStr = GetInsAndUpdSql("UPD", tableName, TempTableName, null, columnMatch, where);
            return BatchSave(table, TempTableName, sqlStr).Item1;
        }

        /// <summary>
        /// 批量比较插入或更新
        /// </summary>
        /// <param name="table">待插入或更新数据(包含比较栏位数据)</param>
        /// <param name="tableName">插入或更新表名</param>
        /// <param name="insColumnMatch">插入栏位</param>
        /// <param name="updColumnMatch">更新栏位</param>
        /// <param name="where">比较条件(更新栏位、比较符、源栏位)</param>
        public (int insCount, int updCount) InsAndUpdBatch(DataTable table, string tableName, Dictionary<string, string> insColumnMatch, Dictionary<string, string> updColumnMatch, params (string, OperatorType, string)[] where)
        {
            string TempTableName = String.Format(@"Temp{0}{1}", TntUtility.GetRandomString(4), DateTime.Now.ToString("yyyyMMddhhmmss"));
            string sqlStr = GetInsAndUpdSql("INS_UPD", tableName, TempTableName, insColumnMatch, updColumnMatch, where);
            return BatchSave(table, TempTableName, sqlStr, tableName);
        }

        //获取批量插入或更新SQL,注意merge无法多次更新同一行，也无法更新和删除同一行
        protected string GetInsAndUpdSql(string insOrUpd, string tableName, string TempTableName, Dictionary<string, string> insColumnMatch, Dictionary<string, string> updColumnMatch, params (string, OperatorType, string)[] where)
        {
            StringBuilder strBuild = new StringBuilder();
            strBuild.Append($" Merge into {tableName} T ");
            strBuild.Append($" Using {TempTableName} S ");
            for (int i = 0; i < where.Length; i++)
            {
                string operate = SqlStr.GetOperatorStr(where[i].Item2);
                if (i == 0)
                    strBuild.Append($" ON ( T.{Nc(where[i].Item1)} {operate} S.{Nc(where[i].Item3)} ");
                else if (i != where.Length - 1)
                    strBuild.Append($" AND T.{Nc(where[i].Item1)} {operate} S.{Nc(where[i].Item3)} ");
            }
            strBuild.Append(" )");
            //更新SQL
            if (insOrUpd == "UPD" || insOrUpd == "INS_UPD")
            {
                StringBuilder updBuild = new StringBuilder();
                updColumnMatch.Keys.ToList<string>().ForEach(key =>
                {
                    if (!where.ToList().Any(x => x.Item1 == updColumnMatch[key]))//过滤掉WHERE 条件中存在的更新字段
                        updBuild.Append($" T.{Nc(updColumnMatch[key])} = S.{Nc(key)},");
                });
                strBuild.Append(" WHEN MATCHED THEN  ");
                strBuild.Append(" UPDATE SET " + updBuild.ToString().TrimEnd(','));
            }

            //插入SQL
            if (insOrUpd == "INS" || insOrUpd == "INS_UPD")
            {
                StringBuilder keyBuild = new StringBuilder();
                StringBuilder valueBuild = new StringBuilder();
                insColumnMatch.Keys.ToList<string>().ForEach(key =>
                {
                    keyBuild.Append($" T.{Nc(insColumnMatch[key])},");
                    valueBuild.Append($" S.{Nc(key)},");
                });
                strBuild.Append(" WHEN NOT MATCHED THEN  ");
                strBuild.Append($" INSERT ({keyBuild.ToString().TrimEnd(',')}) VALUES({ valueBuild.ToString().TrimEnd(',') })");
            }
            return strBuild.ToString();
        }

        //批量保存或更新
        private (int, int) BatchSave(DataTable table, string TempTableName, string sqlStr, string tableName = null)
        {
            int rows = 0;
            int insCount = 0;
            int updCount = 0;
            using (OracleConnection connection = new OracleConnection(ConnectionStr))
            {
                connection.Open();
                OracleTransaction trans = connection.BeginTransaction();
                using (var command = new OracleCommand("", connection))
                {
                    try
                    {
                        command.Transaction = trans;
                        (rows, insCount, updCount) = BatchSave(connection, command, table, TempTableName, sqlStr, tableName);
                        trans.Commit();
                    }
                    catch (Exception e)
                    {
                        trans.Rollback();
                        throw new Exception("", e);
                    }
                }
            }
            if (!string.IsNullOrEmpty(tableName))
                return (insCount, updCount);
            return (rows, 0);
        }



        protected (int, int, int) BatchSave(OracleConnection connection, OracleCommand command, DataTable table, string TempTableName, string sqlStr, string tableName = null)
        {
            //创建一个临时表来保存数据表的数据
            CreateTempTable(null, table, TempTableName);
            try
            {
                BulkCopy(table, null, TempTableName);
                command.CommandTimeout = 7200;
                int preCount = GetCount(tableName, command);
                command.CommandText = sqlStr;
                int rows = command.ExecuteNonQuery();
                int insCount = 0;
                int updCount = 0;
                int afterCount = GetCount(tableName, command);
                if (!string.IsNullOrEmpty(tableName))
                {
                    insCount = afterCount - preCount;
                    updCount = rows - insCount;
                }
                return (rows, insCount, updCount);
            }
            catch (Exception ex)
            {
                throw new Exception("BatchSave err: ", ex);
            }
            finally
            {
                //建临时表时放在try块外面，只要进入try块，说明临时表建成功，如果发生异常，则可以删除临时表（因临时表不是在同一个事务中，所以要在本方法内处理），其它异常继续往上抛,
                //ORACLE可以在此另开连接删除临时表，而POSTGRESQL MYSQL则不行
                DropTempTable(TempTableName);
            }
        }

        //创建一个临时表来保存数据表的数据(另开一个连接，ORACLE的ddl\dcl操作会自动隐式提交，影响原事务)
        //tableName: 从已有表名复制一个新表结构 或者table：依据DataTable结构建表
        private string CreateTempTable(string fromTableName, DataTable table, string tmpTableName)
        {
            string TempTableName = tmpTableName;
            if (!string.IsNullOrEmpty(fromTableName))
                TempTableName = String.Format(@"Temp{0}{1}", TntUtility.GetRandomString(4), DateTime.Now.ToString("yyyyMMddhhmmss"));
            using (OracleConnection conn = new OracleConnection(ConnectionStr))
            {
                conn.Open();
                using (var command = new OracleCommand("", conn))
                {
                    if (!string.IsNullOrEmpty(fromTableName))//从已有表名复制一个新表结构
                        command.CommandText = $"  create  table {TempTableName} as select * from {fromTableName} where 1=2  ";//global temporary  on commit delete rows
                    else //依据DataTable结构建表
                        command.CommandText = $"  create  table {TempTableName} ({GetCreateTableSql(table)})  ";
                    command.ExecuteNonQuery();
                }
            }
            return TempTableName;
        }

        //删除临时表(另开一个连接，ORACLE的ddl\dcl操作会自动隐式提交，影响原事务性)
        private void DropTempTable(string TempTableName)
        {
            if (string.IsNullOrEmpty(TempTableName))
                return;
            using (OracleConnection conn = new OracleConnection(ConnectionStr))
            {
                conn.Open();
                using (var command = new OracleCommand("", conn))
                {
                    command.CommandText = $"drop table {TempTableName}";
                    command.ExecuteNonQuery();
                }
            }
        }

        //如果插入及更新是同一个SQL语句时，要知道最终插入多少，更新多少，需先获取执行前总数,及执行后总数，相减就知道当前插入数
        private int GetCount(string tableName, OracleCommand command)
        {
            Decimal count = 0;
            if (!string.IsNullOrEmpty(tableName))
            {
                command.CommandText = $"SELECT COUNT(1) FROM {tableName} ";
                count = (Decimal)command.ExecuteScalar();
            }
            return Decimal.ToInt32(count);
        }

        private string GetCreateTableSql(DataTable table)
        {
            var colList = new List<string>();
            //TntDev.GetStrComm()
            //遍历列，获取字段属性
            foreach (DataColumn col in table.Columns)
            {
                string ty = CmdBase.GetTypeOnSql(col.DataType);
                if (ty.StartsWith("VARCHAR2"))
                    ty = "VARCHAR2(4000)";
                var isnull = col.AllowDBNull ? "NULL" : "NOT NULL";
                var colStr = $"{Nc(col.ColumnName)} {ty} {isnull} ";
                colList.Add(colStr);
            }
            return string.Join(",", colList);
        }

        private string Nc(string name)
        {
            return SqlStr.nc(name);
        }

    }
}
