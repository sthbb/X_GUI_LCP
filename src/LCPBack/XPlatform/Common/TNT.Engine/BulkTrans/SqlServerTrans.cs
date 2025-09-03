using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using TNT.Engine.Action.SqlStrComm;
using TNT.Engine.Bulk;
using TNT.Engine.Entity;
using TNT.Engine.Utilities;

namespace TNT.Engine.BulkTrans
{
    public class SqlServerTrans : SqlServerBulk, IBulkTrans
    {
        public SqlServerTrans() : base() { }

        public SqlServerTrans(string connStr, ISqlComm SqlStr) : base(connStr, SqlStr) { }

        public int InsertBulkTrans(DataTable table, string tableName, Dictionary<string, string> columnMatch, Tuple<DbConnection, DbTransaction> con)
        {
            SqlConnection conn = (SqlConnection)con.Item1;
            if (conn.State == ConnectionState.Closed) conn.Open();
            using (SqlBulkCopy bulkCopy = new SqlBulkCopy(conn, SqlBulkCopyOptions.CheckConstraints | SqlBulkCopyOptions.Default | SqlBulkCopyOptions.KeepIdentity, (SqlTransaction)con.Item2))
            {
                InsertBulk(bulkCopy, table, tableName, columnMatch);
            }
            return table.Rows.Count;
        }

        public int InsertBatchTrans(DataTable table, string tableName, Dictionary<string, string> columnMatch, (string, OperatorType, string)[] where, Tuple<DbConnection, DbTransaction> con, ref List<string> releaseResouceList)
        {
            string TempTableName = String.Format(@"#Temp{0}{1}", TntUtility.GetRandomString(5), DateTime.Now.ToString("yyyyMMddhhmmss"));
            string sqlStr = GetInsAndUpdSql("INS", tableName, TempTableName, columnMatch, null, where);
            // SqlConnection conn = (SqlConnection)con.Item1;
            return BatchSave(con, table, TempTableName, sqlStr).Item1;
        }

        public int UpdateBatchTrans(DataTable table, string tableName, Dictionary<string, string> columnMatch, (string, OperatorType, string)[] where, Tuple<DbConnection, DbTransaction> con, ref List<string> releaseResouceList)
        {
            string TempTableName = String.Format(@"#Temp{0}{1}", TntUtility.GetRandomString(5), DateTime.Now.ToString("yyyyMMddhhmmss"));
            string sqlStr = GetInsAndUpdSql("UPD", tableName, TempTableName, null, columnMatch, where);
            // SqlConnection conn = (SqlConnection)con.Item1;
            return BatchSave(con, table, TempTableName, sqlStr).Item1;
        }

        public (int insCount, int updCount) InsAndUpdBatchTrans(DataTable table, string tableName, Dictionary<string, string> insColumnMatch, Dictionary<string, string> updColumnMatch, (string, OperatorType, string)[] where, Tuple<DbConnection, DbTransaction> con, ref List<string> releaseResouceList)
        {
            string TempTableName = String.Format(@"#Temp{0}{1}", TntUtility.GetRandomString(5), DateTime.Now.ToString("yyyyMMddhhmmss"));
            string sqlStr = GetInsAndUpdSql("INS_UPD", tableName, TempTableName, insColumnMatch, updColumnMatch, where);

            return BatchSave(con, table, TempTableName, sqlStr, tableName);
        }

        //批量保存或更新
        private (int, int) BatchSave(Tuple<DbConnection, DbTransaction> con, DataTable table, string TempTableName, string sqlStr, string tableName = null)
        {
            int rows = 0;
            int insCount = 0;
            int updCount = 0;
            SqlConnection conn = (SqlConnection)con.Item1;
            if (conn.State == ConnectionState.Closed) conn.Open();
            using (var command = new SqlCommand("", conn))
            {
                command.Transaction = (SqlTransaction)con.Item2;
                (rows, insCount, updCount) = BatchSave(conn, command, table, TempTableName, sqlStr, tableName);
            }
            if (!string.IsNullOrEmpty(tableName))
                return (insCount, updCount);
            return (rows, 0);
        }

        public void ReleaseResouce(List<string> releaseResouceList)
        {
            if (releaseResouceList == null || releaseResouceList.Count == 0)
                return;
            using (SqlConnection conn = new SqlConnection(ConnectionStr))
            {
                conn.Open();
                using (var command = new SqlCommand("", conn))
                {
                    releaseResouceList.ForEach(x =>
                    {
                        command.CommandText = x;
                        command.ExecuteNonQuery();
                    });
                }
            }
        }
    }
}
