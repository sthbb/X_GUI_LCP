using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using TNT.Engine.Action.SqlStrComm;
using TNT.Engine.Bulk;
using TNT.Engine.Entity;
using TNT.Engine.Utilities;

namespace TNT.Engine.BulkTrans
{

    public class OracleTrans : OracleBulk, IBulkTrans
    {
        public OracleTrans() : base() { }

        public OracleTrans(string connStr, ISqlComm SqlStr) : base(connStr, SqlStr) { }



        public int InsertBulkTrans(DataTable table, string tableName, Dictionary<string, string> columnMatch, Tuple<DbConnection, DbTransaction> con)
        {
            int insCount = 0;
            OracleConnection conn = (OracleConnection)con.Item1;
            if (conn.State == ConnectionState.Closed) conn.Open();
            OracleCommand command = conn.CreateCommand();
            command.Transaction = (OracleTransaction)con.Item2;
            insCount = InsertBulk(conn, command, table, tableName, columnMatch);
            return insCount;
        }

        public int InsertBatchTrans(DataTable table, string tableName, Dictionary<string, string> columnMatch, (string, OperatorType, string)[] where, Tuple<DbConnection, DbTransaction> con, ref List<string> releaseResouceList)
        {
            string TempTableName = String.Format(@"Temp{0}{1}", TntUtility.GetRandomString(4), DateTime.Now.ToString("yyyyMMddhhmmss"));
            string sqlStr = GetInsAndUpdSql("INS", tableName, TempTableName, columnMatch, null, where);
            return BatchSave(con, table, TempTableName, sqlStr).Item1;
        }

        public int UpdateBatchTrans(DataTable table, string tableName, Dictionary<string, string> columnMatch, (string, OperatorType, string)[] where, Tuple<DbConnection, DbTransaction> con, ref List<string> releaseResouceList)
        {
            string TempTableName = String.Format(@"Temp{0}{1}", TntUtility.GetRandomString(4), DateTime.Now.ToString("yyyyMMddhhmmss"));
            string sqlStr = GetInsAndUpdSql("UPD", tableName, TempTableName, null, columnMatch, where);
            return BatchSave(con, table, TempTableName, sqlStr).Item1;
        }

        public (int insCount, int updCount) InsAndUpdBatchTrans(DataTable table, string tableName, Dictionary<string, string> insColumnMatch, Dictionary<string, string> updColumnMatch, (string, OperatorType, string)[] where, Tuple<DbConnection, DbTransaction> con, ref List<string> releaseResouceList)
        {
            string TempTableName = String.Format(@"Temp{0}{1}", TntUtility.GetRandomString(4), DateTime.Now.ToString("yyyyMMddhhmmss"));
            string sqlStr = GetInsAndUpdSql("INS_UPD", tableName, TempTableName, insColumnMatch, updColumnMatch, where);
            return BatchSave(con, table, TempTableName, sqlStr, tableName);
        }

        //批量保存或更新
        private (int, int) BatchSave(Tuple<DbConnection, DbTransaction> con, DataTable table, string TempTableName, string sqlStr, string tableName = null)
        {
            int rows = 0;
            int insCount = 0;
            int updCount = 0;
            OracleConnection conn = (OracleConnection)con.Item1;
            if (conn.State == ConnectionState.Closed) conn.Open();
            using (var command = new OracleCommand("", conn))
            {
                command.Transaction = (OracleTransaction)con.Item2;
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
            using (OracleConnection conn = new OracleConnection(ConnectionStr))
            {
                conn.Open();
                using (var command = new OracleCommand("", conn))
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
