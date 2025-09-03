using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using TNT.Engine.Action.SqlStrComm;
using TNT.Engine.Bulk;
using TNT.Engine.Entity;

namespace TNT.Engine.BulkTrans
{
    public class SqliteTrans : SqliteBulk, IBulkTrans
    {
        public SqliteTrans() : base() { }

        public SqliteTrans(string connStr, ISqlComm SqlStr) : base(connStr, SqlStr) { }



        public int InsertBulkTrans(DataTable table, string tableName, Dictionary<string, string> columnMatch, Tuple<DbConnection, DbTransaction> con)
        {
            if (table == null || table.Rows.Count == 0 || string.IsNullOrEmpty(tableName))
                return 0;
            var command = new SQLiteCommand("", (SQLiteConnection)con.Item1, (SQLiteTransaction)con.Item2);
            return InsertOrUpdateBatch(command, table, tableName, columnMatch);
        }

        public int InsertBatchTrans(DataTable table, string tableName, Dictionary<string, string> columnMatch, (string, OperatorType, string)[] where, Tuple<DbConnection, DbTransaction> con, ref List<string> releaseResouceList)
        {
            if (table == null || table.Rows.Count == 0 || string.IsNullOrEmpty(tableName))
                return 0;
            var command = new SQLiteCommand("", (SQLiteConnection)con.Item1, (SQLiteTransaction)con.Item2);
            return CompareInsertBatch(command, table, tableName, columnMatch, where);
        }

        public int UpdateBatchTrans(DataTable table, string tableName, Dictionary<string, string> columnMatch, (string, OperatorType, string)[] where, Tuple<DbConnection, DbTransaction> con, ref List<string> releaseResouceList)
        {
            if (table == null || table.Rows.Count == 0 || string.IsNullOrEmpty(tableName))
                return 0;
            var command = new SQLiteCommand("", (SQLiteConnection)con.Item1, (SQLiteTransaction)con.Item2);
            return InsertOrUpdateBatch(command, table, tableName, columnMatch, true, where);
        }

        public (int insCount, int updCount) InsAndUpdBatchTrans(DataTable table, string tableName, Dictionary<string, string> insColumnMatch, Dictionary<string, string> updColumnMatch, (string, OperatorType, string)[] where, Tuple<DbConnection, DbTransaction> con, ref List<string> releaseResouceList)
        {
            if (table == null || table.Rows.Count == 0 || string.IsNullOrEmpty(tableName))
                return (0, 0);
            var command = new SQLiteCommand("", (SQLiteConnection)con.Item1, (SQLiteTransaction)con.Item2);
            return InsertAndUpdateBatch(command, table, tableName, insColumnMatch, updColumnMatch, where);
        }

        public void ReleaseResouce(List<string> releaseResouceList) { }
    }
}
