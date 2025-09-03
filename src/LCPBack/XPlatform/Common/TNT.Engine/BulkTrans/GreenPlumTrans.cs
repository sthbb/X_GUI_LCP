using Npgsql;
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
    public class GreenPlumTrans : GreenPlumBulk, IBulkTrans
    {

        public GreenPlumTrans() : base() { }

        public GreenPlumTrans(string connStr, ISqlComm SqlStr) : base(connStr, SqlStr) { }

        public int InsertBulkTrans(DataTable table, string tableName, Dictionary<string, string> columnMatch, Tuple<DbConnection, DbTransaction> con)
        {
            NpgsqlConnection conn = (NpgsqlConnection)con.Item1;
            if (conn.State == ConnectionState.Closed) conn.Open();
            return InsertBulk(conn, table, tableName, columnMatch);
        }

        public int InsertBatchTrans(DataTable table, string tableName, Dictionary<string, string> columnMatch, (string, OperatorType, string)[] where, Tuple<DbConnection, DbTransaction> con, ref List<string> releaseResouceList)
        {
            int rows = 0;
            NpgsqlConnection conn = (NpgsqlConnection)con.Item1;
            if (conn.State == ConnectionState.Closed) conn.Open();
            using (var command = new NpgsqlCommand("", conn, (NpgsqlTransaction)con.Item2))
            {
                string TempTableName = String.Format(@"Temp{0}{1}", TntUtility.GetRandomString(4), DateTime.Now.ToString("yyyyMMddhhmmss"));
                string sqlStr = GetInsSql(TempTableName, tableName, columnMatch, where);
                rows = BatchSave(command, table, TempTableName, sqlStr, null, releaseResouceList).Item1;
            }
            return rows;
        }

        public int UpdateBatchTrans(DataTable table, string tableName, Dictionary<string, string> columnMatch, (string, OperatorType, string)[] where, Tuple<DbConnection, DbTransaction> con, ref List<string> releaseResouceList)
        {
            int rows = 0;
            NpgsqlConnection conn = (NpgsqlConnection)con.Item1;
            if (conn.State == ConnectionState.Closed) conn.Open();
            using (var command = new NpgsqlCommand("", conn, (NpgsqlTransaction)con.Item2))
            {
                string TempTableName = String.Format(@"Temp{0}{1}", TntUtility.GetRandomString(4), DateTime.Now.ToString("yyyyMMddhhmmss"));
                string updateSql = GetUpdSql(TempTableName, tableName, columnMatch, where);
                rows = BatchSave(command, table, TempTableName, updateSql, null, releaseResouceList).Item1;
            }
            return rows;
        }

        public (int insCount, int updCount) InsAndUpdBatchTrans(DataTable table, string tableName, Dictionary<string, string> insColumnMatch, Dictionary<string, string> updColumnMatch, (string, OperatorType, string)[] where, Tuple<DbConnection, DbTransaction> con, ref List<string> releaseResouceList)
        {
            int intCount = 0;
            int updCount = 0;
            NpgsqlConnection conn = (NpgsqlConnection)con.Item1;
            if (conn.State == ConnectionState.Closed) conn.Open();
            using (var command = new NpgsqlCommand("", conn, (NpgsqlTransaction)con.Item2))
            {
                string TempTableName = String.Format(@"Temp{0}{1}", TntUtility.GetRandomString(4), DateTime.Now.ToString("yyyyMMddhhmmss"));
                string updateSql = GetUpdSql(TempTableName, tableName, updColumnMatch, where);
                string insSql = GetInsSql(TempTableName, tableName, insColumnMatch, where);
                (intCount, updCount) = BatchSaveNew(command, table, TempTableName, updateSql, insSql, releaseResouceList);
            }
            return (intCount, updCount);
        }

    }
}
