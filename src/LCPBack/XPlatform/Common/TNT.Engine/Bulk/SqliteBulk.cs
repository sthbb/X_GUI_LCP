using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using TNT.Engine.Action.SqlStrComm;
using TNT.Engine.Entity;

namespace TNT.Engine.Bulk
{
    public class SqliteBulk : IBulkHelper
    {
        public string ConnectionStr { get; set; }
        public ISqlComm SqlStr { get; set; }
        public SqliteBulk() { }

        public SqliteBulk(string connStr, ISqlComm SqlStr)
        {
            this.ConnectionStr = connStr;
            this.SqlStr = SqlStr;
        }

        //批量直接插入
        public int InsertBulk(DataTable table, string tableName, Dictionary<string, string> columnMatch = null)
            => InsertOrUpdateBatch(table, tableName, columnMatch);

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
            //string TempTableName = String.Format(@"Temp{0}{1}", TntUtility.GetRandomString(4), DateTime.Now.ToString("yyyyMMddhhmmss"));
            //string sqlStr = GetInserSql( TempTableName,  tableName,  columnMatch,  where);
            //return InsertBatch(table, TempTableName, sqlStr);
            //(tableName中数据越多越慢,原因为SQLITE多表串联查询太慢，有索引也没用， 现在弃用，用CompareInsertBatch代替）
            return CompareInsertBatch(table, tableName, columnMatch, where);
        }

        /// <summary>
        /// 批量更新
        /// </summary>
        /// <param name="table">更新来源数据，包含比较数据列</param>
        /// <param name="tableName">更新表名</param>
        /// <param name="columnMatch">更新表栏位与来源数据栏位匹配<源栏位，更新栏位></param>
        /// <param name="where">比较条件栏位匹配(更新栏位、比较符、源栏位)</param>
        /// <returns></returns>
        public int UpdateBatch(DataTable table, string tableName, Dictionary<string, string> columnMatch, params (string, OperatorType, string)[] where)
            => InsertOrUpdateBatch(table, tableName, columnMatch, true, where);

        /// <summary>
        /// 批量比较插入或更新（存在则更新，不存在则插入）
        /// </summary>
        /// <param name="table">待插入或更新数据(包含比较栏位数据)</param>
        /// <param name="tableName">插入或更新表名</param>
        /// <param name="insColumnMatch">插入栏位（数据栏位，插入栏位）</param>
        /// <param name="updColumnMatch">更新栏位（数据栏位，更新栏位）</param>
        /// <param name="where">比较条件(目标表栏位、比较符、数据栏位)</param>
        public (int, int) InsAndUpdBatch(DataTable table, string tableName, Dictionary<string, string> insColumnMatch, Dictionary<string, string> updColumnMatch, params (string, OperatorType, string)[] where)
             => InsertAndUpdateBatch(table, tableName, insColumnMatch, updColumnMatch, where);


        //批量比较插入
        private int CompareInsertBatch(DataTable table, string tableName, Dictionary<string, string> columnMatch, params (string, OperatorType, string)[] where)
        {
            if (table == null || table.Rows.Count == 0 || string.IsNullOrEmpty(tableName))
                return 0;
            int insCount = 0;
            using (SQLiteConnection connection = new SQLiteConnection(ConnectionStr))
            {
                connection.Open();
                SQLiteTransaction transcation = connection.BeginTransaction();
                using (var command = new SQLiteCommand("", connection, transcation))
                {
                    try
                    {
                        insCount = CompareInsertBatch(command, table, tableName, columnMatch, where);
                        transcation.Commit();
                    }
                    catch (Exception exp)
                    {
                        if (transcation != null)
                            transcation.Rollback();
                        throw new Exception("", exp);
                    }
                }
            }
            return insCount;
        }

        protected int CompareInsertBatch(SQLiteCommand command, DataTable table, string tableName, Dictionary<string, string> columnMatch, params (string, OperatorType, string)[] where)
        {
            int insCount = 0;
            //查询是否存在配置
            List<SQLiteParameter> listParam = new List<SQLiteParameter>();//参数list
            Dictionary<string, string> colDic = new Dictionary<string, string>();//栏位匹配<目标栏位，源数据栏位>
            string selectSql = GetSelectSql(tableName, ref listParam, ref colDic, where);
            //插入配置
            List<SQLiteParameter> insListParam = new List<SQLiteParameter>();//参数list
            Dictionary<string, string> insColDic = new Dictionary<string, string>();//栏位匹配<目标栏位，源数据栏位>
            string insStr = GetInserSql(table, tableName, columnMatch, ref insListParam, ref insColDic);

            command.Parameters.AddRange(listParam.ToArray());
            command.CommandText = selectSql;
            List<DataRow> listIns = new List<DataRow>();
            foreach (DataRow row in table?.Rows)
            {
                ProcessCommandParameters(listParam, command, row, colDic);
                Int64 count = (Int64)command.ExecuteScalar();
                if (count <= 0)//不存在
                    listIns.Add(row);
            }
            command.Parameters.Clear();
            command.Parameters.AddRange(insListParam.ToArray());
            command.CommandText = insStr;
            listIns.ForEach(row =>
            {//不存在，则插入
                ProcessCommandParameters(insListParam, command, row, insColDic);
                insCount += command.ExecuteNonQuery();
            });
            return insCount;
        }



        //批量更新或批量插入，有批量更新时不会有插入，有批量插入时不会有批量更新
        private int InsertOrUpdateBatch(DataTable table, string tableName, Dictionary<string, string> columnMatch = null, bool isUpdate = false, params (string, OperatorType, string)[] where)
        {
            if (table == null || table.Rows.Count == 0 || string.IsNullOrEmpty(tableName))
                return 0;
            int rows = 0;
            using (SQLiteConnection connection = new SQLiteConnection(ConnectionStr))
            {
                SQLiteTransaction transcation = null;
                try
                {
                    connection.Open();
                    transcation = connection.BeginTransaction();
                    using (var command = new SQLiteCommand("", connection, transcation))
                    {
                        rows = InsertOrUpdateBatch(command, table, tableName, columnMatch, isUpdate, where);
                    }
                    transcation.Commit();
                }
                catch (Exception exp)
                {
                    if (transcation != null)
                        transcation.Rollback();
                    throw new Exception("InsertOrUpdateBatch err: ", exp);
                }
            }
            return rows;
        }

        protected int InsertOrUpdateBatch(SQLiteCommand command, DataTable table, string tableName, Dictionary<string, string> columnMatch = null, bool isUpdate = false, params (string, OperatorType, string)[] where)
        {
            if (command == null)
                throw new Exception("command is null");
            int rows = 0;
            List<SQLiteParameter> listParam = new List<SQLiteParameter>();//参数list
            Dictionary<string, string> colDic = new Dictionary<string, string>();//栏位匹配<目标栏位，源数据栏位>
            command.CommandTimeout = 7200;
            if (isUpdate)//批量更新
                command.CommandText = GetUpdateSql(table, tableName, columnMatch, ref listParam, ref colDic, where);
            else//批量插入
                command.CommandText = GetInserSql(table, tableName, columnMatch, ref listParam, ref colDic);
            command.Parameters.AddRange(listParam.ToArray());

            if (command.CommandText == string.Empty)
                return 0;
            foreach (DataRow row in table?.Rows)
            {
                ProcessCommandParameters(listParam, command, row, colDic);
                rows += command.ExecuteNonQuery();
            }
            return rows;
        }

        //批量更新及批量插入，有批量更新同时可能有批量插入
        private (int, int) InsertAndUpdateBatch(DataTable table, string tableName, Dictionary<string, string> insColumnMatch = null, Dictionary<string, string> updColumnMatch = null, params (string, OperatorType, string)[] where)
        {
            if (table == null || table.Rows.Count == 0 || string.IsNullOrEmpty(tableName))
                return (0, 0);
            int insCount = 0;
            int updCount = 0;
            using (SQLiteConnection connection = new SQLiteConnection(ConnectionStr))
            {
                SQLiteTransaction transcation = null;
                try
                {
                    connection.Open();
                    transcation = connection.BeginTransaction();
                    using (var command = new SQLiteCommand("", connection, transcation))
                    {
                        (insCount, updCount) = InsertAndUpdateBatch(command, table, tableName, insColumnMatch, updColumnMatch, where);
                    }
                    transcation.Commit();
                }
                catch (Exception exp)
                {
                    if (transcation != null)
                        transcation.Rollback();
                    throw exp;
                }
                finally
                {
                    connection.Close();
                }
            }
            return (insCount, updCount);
        }

        protected (int, int) InsertAndUpdateBatch(SQLiteCommand command, DataTable table, string tableName, Dictionary<string, string> insColumnMatch = null, Dictionary<string, string> updColumnMatch = null, params (string, OperatorType, string)[] where)
        {
            int insCount = 0;
            int updCount = 0;

            if (command == null)
                throw new Exception("command is null");
            List<SQLiteParameter> listParam = new List<SQLiteParameter>();//参数list
            Dictionary<string, string> colDic = new Dictionary<string, string>();//栏位匹配<目标栏位，源数据栏位>
            string updStr = GetUpdateSql(table, tableName, updColumnMatch, ref listParam, ref colDic, where);

            List<SQLiteParameter> insListParam = new List<SQLiteParameter>();//参数list
            Dictionary<string, string> insColDic = new Dictionary<string, string>();//栏位匹配<目标栏位，源数据栏位>
            string insStr = GetInserSql(table, tableName, insColumnMatch, ref insListParam, ref insColDic);

            command.Parameters.AddRange(listParam.ToArray());
            command.CommandText = updStr;
            List<DataRow> listIns = new List<DataRow>();
            foreach (DataRow row in table?.Rows)
            {
                ProcessCommandParameters(listParam, command, row, colDic);
                int rows = command.ExecuteNonQuery();
                if (rows <= 0)//未更新成功，则插入
                    listIns.Add(row);
                else
                    updCount += rows;
            }
            command.Parameters.Clear();
            command.Parameters.AddRange(insListParam.ToArray());
            command.CommandText = insStr;
            listIns.ForEach(row =>
            {
                ProcessCommandParameters(insListParam, command, row, insColDic);
                insCount += command.ExecuteNonQuery();
            });

            return (insCount, updCount);
        }

        private void ProcessCommandParameters(List<SQLiteParameter> listParam, DbCommand command, DataRow row, Dictionary<string, string> colDic)
        {
            for (var c = 0; c < listParam.Count; c++)
            {
                DbParameter parameter = command.Parameters[c];
                parameter.Value = row[colDic[parameter.ParameterName]];
            }
        }

        // 生成插入数据的sql语句及获取参数。
        private string GetInserSql(DataTable table, string tableName, Dictionary<string, string> columnMatch, ref List<SQLiteParameter> listParam, ref Dictionary<string, string> colDic)
        {
            StringBuilder sbFront = new StringBuilder();
            StringBuilder sbBehind = new StringBuilder();
            for (int col = 0; col < table.Columns.Count; col++)
            {
                string ColumnName = table.Columns[col].ColumnName;
                string toColumn = "";
                if (columnMatch != null && columnMatch.TryGetValue(ColumnName, out string matchColName))
                    toColumn = matchColName;
                else if (columnMatch == null || columnMatch.Count == 0)
                    toColumn = ColumnName;
                if (!string.IsNullOrEmpty(toColumn))
                {
                    sbFront.Append($"{toColumn},");
                    sbBehind.Append($"@{toColumn},");

                    SQLiteParameter param = new SQLiteParameter(toColumn);
                    param.Direction = ParameterDirection.Input;
                    param.SourceColumn = toColumn;
                    listParam.Add(param);
                    colDic.Add(toColumn, ColumnName);
                }
            }
            string front = sbFront.ToString().TrimEnd(',');
            string behind = sbBehind.ToString().TrimEnd(',');
            return $"INSERT INTO {tableName} ( {front} ) VALUES ( {behind} ) ";
        }


        // 生成更新数据的sql语句及获取参数。
        private string GetUpdateSql(DataTable table, string tableName, Dictionary<string, string> columnMatch, ref List<SQLiteParameter> listParam, ref Dictionary<string, string> colDic, params (string, OperatorType, string)[] where)
        {
            StringBuilder setBuild = new StringBuilder();

            for (int col = 0; col < table.Columns.Count; col++)
            {
                string ColumnName = table.Columns[col].ColumnName;
                string toColumn = "";
                if (columnMatch != null && columnMatch.TryGetValue(ColumnName, out string matchColName))
                    toColumn = matchColName;
                else if (columnMatch == null || columnMatch.Count == 0)
                    toColumn = ColumnName;
                if (!string.IsNullOrEmpty(toColumn) && !where.ToList().Any(x => x.Item1 == toColumn))//过滤掉WHERE 条件中存在的更新字段
                {
                    setBuild.Append($"{toColumn}=@{toColumn},");
                    SQLiteParameter param = new SQLiteParameter(toColumn);
                    param.Direction = ParameterDirection.Input;
                    param.SourceColumn = toColumn;
                    listParam.Add(param);
                    colDic.Add(toColumn, ColumnName);
                }
            }
            string setSql = setBuild.ToString().TrimEnd(',');
            string whereSql = GetWhereSql(ref listParam, ref colDic, where);
            return $" UPDATE {tableName} SET {setSql} {whereSql}  ";
        }

        //查询sql
        private string GetSelectSql(string tableName, ref List<SQLiteParameter> listParam, ref Dictionary<string, string> colDic, params (string, OperatorType, string)[] where)
        {
            string whereSql = GetWhereSql(ref listParam, ref colDic, where);
            return $" SELECT COUNT(1) FROM {tableName} {whereSql}  ";
        }

        //where SQL
        private string GetWhereSql(ref List<SQLiteParameter> listParam, ref Dictionary<string, string> colDic, params (string, OperatorType, string)[] where)
        {
            StringBuilder whereBuild = new StringBuilder();
            //where[i].Item3 栏位 一定要在table 中存在
            for (int i = 0; i < where.Length; i++)
            {
                string operate = SqlStr.GetOperatorStr(where[i].Item2);
                if (i == 0)
                    whereBuild.Append($" WHERE { where[i].Item1} {operate} @{where[i].Item3}");
                else if (i != where.Length - 1)
                    whereBuild.Append($" AND { where[i].Item1} {operate} @{where[i].Item3} ");
                SQLiteParameter param = new SQLiteParameter(where[i].Item1);
                param.Direction = ParameterDirection.Input;
                param.SourceColumn = where[i].Item1;
                listParam.Add(param);
                colDic.Add(where[i].Item1, where[i].Item3);
            }
            return whereBuild.ToString();
        }
    }
}
