using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using TNT.Engine.Action.SqlStrComm;
using TNT.Engine.Dev.SqlStrComm;
using TNT.Engine.Entity;
using TNT.Engine.Utilities;

namespace TNT.Engine.Bulk
{
    public class SqlServerBulk : IBulkHelper
    {
        public string ConnectionStr { get; set; }
        public DevCmdBase CmdBase { get; set; }
        public ISqlComm SqlStr { get; set; }
        public SqlServerBulk() { }

        public SqlServerBulk(string connStr, ISqlComm SqlStr)
        {
            this.ConnectionStr = connStr;
            this.SqlStr = SqlStr;
            this.CmdBase = new DevSqlServerStr();
        }

        public int InsertBulk(DataTable table, string tableName, Dictionary<string, string> columnMatch = default)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionStr))
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    //SqlBulkCopyOptions.UseInternalTransaction 异常时只回退当前BatchSize批次，加入外部事务transaction，只要发生异常，则全部回退，
                    //注意与ORACLE的写法区别，ORACLE中不分批BatchSize=0，使用UseInternalTransaction，效果待比较
                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(conn, SqlBulkCopyOptions.CheckConstraints | SqlBulkCopyOptions.Default | SqlBulkCopyOptions.KeepIdentity, transaction))//SqlBulkCopyOptions.CheckConstraints | SqlBulkCopyOptions.Default | SqlBulkCopyOptions.UseInternalTransaction
                    {
                        try
                        {
                            InsertBulk(bulkCopy, table, tableName, columnMatch);
                            transaction.Commit();
                        }
                        catch (Exception)
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            return table.Rows.Count;
        }

        protected void InsertBulk(SqlBulkCopy bulkCopy, DataTable table, string tableName, Dictionary<string, string> columnMatch = default)
        {
            bulkCopy.DestinationTableName = tableName;
            bulkCopy.BatchSize = 50000;
            bulkCopy.BulkCopyTimeout = 7200;//每批次最大timeout数（秒）
            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (columnMatch != null && columnMatch.TryGetValue(table.Columns[i].ColumnName, out string columnName))
                    bulkCopy.ColumnMappings.Add(table.Columns[i].ColumnName, columnName);
                else if (columnMatch == null || columnMatch.Count == 0)
                    bulkCopy.ColumnMappings.Add(table.Columns[i].ColumnName, table.Columns[i].ColumnName);
            }
            bulkCopy.WriteToServer(table);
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
            string TempTableName = String.Format(@"#Temp{0}{1}", TntUtility.GetRandomString(5), DateTime.Now.ToString("yyyyMMddhhmmss"));
            string sqlStr = GetInsAndUpdSql("INS", tableName, TempTableName, columnMatch, null, where);
            return BatchSave(table, TempTableName, sqlStr).Item1;
        }

        /// <summary>
        /// 批量比较更新
        /// </summary>
        /// <param name="table">更新来源数据，包含比较数据列</param>
        /// <param name="tableName">更新表名</param>
        /// <param name="columnMatch">更新表与来源数据栏位匹配<源栏位，更新栏位></param>
        /// <param name="where">比较条件(更新栏位、比较符、源栏位)</param>
        /// <returns></returns>
        public int UpdateBatch(DataTable table, string tableName, Dictionary<string, string> columnMatch, params (string, OperatorType, string)[] where)
        {
            string TempTableName = String.Format(@"#Temp{0}{1}", TntUtility.GetRandomString(5), DateTime.Now.ToString("yyyyMMddhhmmss"));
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
        public (int, int) InsAndUpdBatch(DataTable table, string tableName, Dictionary<string, string> insColumnMatch, Dictionary<string, string> updColumnMatch, params (string, OperatorType, string)[] where)
        {
            string TempTableName = String.Format(@"#Temp{0}{1}", TntUtility.GetRandomString(5), DateTime.Now.ToString("yyyyMMddhhmmss"));
            string sqlStr = GetInsAndUpdSql("INS_UPD", tableName, TempTableName, insColumnMatch, updColumnMatch, where);
            return BatchSave(table, TempTableName, sqlStr, tableName);
        }


        //获取批量插入或更新SQL,注意merge无法多次更新同一行，也无法更新和删除同一行
        //注意：比较条件栏位在SQLSERVER中也可以更新，但在ORACLE中则不允许更新
        protected string GetInsAndUpdSql(string insOrUpd, string tableName, string TempTableName, Dictionary<string, string> insColumnMatch, Dictionary<string, string> updColumnMatch, params (string, OperatorType, string)[] where)
        {
            StringBuilder strBuild = new StringBuilder();
            strBuild.Append($" Merge into {Nc(tableName)} AS T ");
            strBuild.Append($" Using {Nc(TempTableName)} AS S ");
            for (int i = 0; i < where.Length; i++)
            {
                string operate = SqlStr.GetOperatorStr(where[i].Item2);
                if (i == 0)
                    strBuild.Append($" ON ( T.{ Nc(where[i].Item1)} {operate} S.{Nc(where[i].Item3)} ");
                else if (i != where.Length - 1)
                    strBuild.Append($" AND T.{ Nc(where[i].Item1)} {operate} S.{Nc(where[i].Item3)} ");
            }
            strBuild.Append(" )");
            //更新SQL
            if (insOrUpd == "UPD" || insOrUpd == "INS_UPD")
            {
                StringBuilder updBuild = new StringBuilder();
                updColumnMatch.Keys.ToList<string>().ForEach(key => updBuild.Append($" T.{Nc(updColumnMatch[key])} = S.{Nc(key)},"));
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
                    keyBuild.Append($" {Nc(insColumnMatch[key])},");
                    valueBuild.Append($" S.{Nc(key)},");
                });
                strBuild.Append(" WHEN NOT MATCHED THEN  ");
                strBuild.Append($" INSERT ({keyBuild.ToString().TrimEnd(',')}) VALUES({ valueBuild.ToString().TrimEnd(',') })");
            }
            return strBuild.ToString() + ";";
        }

        //批量保存或更新
        private (int, int) BatchSave(DataTable table, string TempTableName, string sqlStr, string tableName = null)
        {
            int rows = 0;
            int insCount = 0;
            int updCount = 0;
            using (SqlConnection connection = new SqlConnection(ConnectionStr))
            {
                connection.Open();
                using (var command = new SqlCommand("", connection))
                {
                    (rows, insCount, updCount) = BatchSave(connection, command, table, TempTableName, sqlStr, tableName);
                }
            }
            if (!string.IsNullOrEmpty(tableName))
                return (insCount, updCount);
            return (rows, 0);
        }

        protected (int, int, int) BatchSave(SqlConnection connection, SqlCommand command, DataTable table, string TempTableName, string sqlStr, string tableName = null)
        {
            //创建一个临时表来保存数据表的数据
            command.CommandText = $"  CREATE TABLE {TempTableName} ({GetCreateTableSql(table)})";
            command.ExecuteNonQuery();
            command.CommandTimeout = 7200;//设置为2小时，默认值为 30 秒

            //使用SqlBulkCopy 加载数据到临时表中
            using (var bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, command.Transaction))
            {
                foreach (DataColumn col in table.Columns)
                {
                    bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);
                }

                bulkCopy.BulkCopyTimeout = 3000;//单位是秒
                bulkCopy.BatchSize = 50000;
                bulkCopy.DestinationTableName = TempTableName;
                bulkCopy.WriteToServer(table);
                bulkCopy.Close();
            }
            //command.CommandTimeout =0设在GetCount之前，是为了防止出现SqlException (0x80131904),
            //因表大批量频繁地插入数据，QL Server 统计信息一般不会实时更新，如数据太大则查询很慢，会出现执行超时情况，也可以在数据库执行update STATISTICS 表名 或 exec sp_updatestats;
            int preCount = GetCount(tableName, command);
            command.CommandText = sqlStr;//merge into 有异常自动回滚，因批量作业全在一个merge into语句中，不需要加显式事务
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

        //如果插入及更新是同一个SQL语句时，要知道最终插入多少，更新多少，需获取执行前总数,及执行后总数，相减就知道当前插入数
        private int GetCount(string tableName, SqlCommand command)
        {
            Int32 count = 0;
            if (!string.IsNullOrEmpty(tableName))
            {
                command.CommandText = $"SELECT COUNT(1) FROM {Nc(tableName)} ";
                count = (Int32)command.ExecuteScalar();
            }
            return count;
        }

        //获取建立临时表SQL
        private string GetCreateTableSql(DataTable table)
        {
            var colList = new List<string>();

            //遍历列，获取字段属性
            foreach (DataColumn col in table.Columns)
            {
                string ty = CmdBase.GetTypeOnSql(col.DataType);
                if (ty.StartsWith("NVARCHAR"))
                    ty = "NVARCHAR(max)";
                var isautoIn = col.AutoIncrement ? $"IDENTITY({col.AutoIncrementSeed},{col.AutoIncrementStep})" : "";
                var isnull = col.AllowDBNull ? "NULL" : "NOT NULL";
                var colStr = $"{Nc(col.ColumnName)} {ty} {isautoIn} {isnull} ";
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
