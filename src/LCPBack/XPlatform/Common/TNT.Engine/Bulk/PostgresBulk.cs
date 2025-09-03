using Npgsql;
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
    public class PostgresBulk : IBulkHelper
    {
        public string ConnectionStr { get; set; }
        public DevCmdBase CmdBase { get; set; }
        public ISqlComm SqlStr { get; set; }
        public PostgresBulk() { }

        public PostgresBulk(string connStr, ISqlComm SqlStr)
        {
            this.ConnectionStr = connStr;
            this.SqlStr = SqlStr;
            this.CmdBase = new DevPostgreStr();
        }

        /// <summary>
        /// 批量插入(注意此方法需要超级用户权限superuser) 
        /// </summary>
        /// <param name="table"></param>
        /// <param name="tableName"></param>
        /// <param name="columnMatch">插入表与来源数据栏位匹配<源栏位，插入栏位></param>
        /// <returns></returns>
        public int InsertBulk(DataTable table, string tableName, Dictionary<string, string> columnMatch = default)
        {
            //postgres=# CREATE ROLE liuxiao superuser PASSWORD 'liuxiao' login;  //创建超级用户
            int insCount = 0;
            using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionStr))
            {
                conn.Open();
                using (NpgsqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        insCount = InsertBulk(conn, table, tableName, columnMatch);
                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        throw new Exception("InsertBulk err :", ex);
                    }
                }
            }
            return insCount;
        }

        protected int InsertBulk(NpgsqlConnection conn, DataTable table, string tableName, Dictionary<string, string> columnMatch = default)
        {
            Dictionary<string, string> realMatch = GetColumnDic(table, columnMatch);
            List<string> listDtColumn = realMatch.Keys.ToList();//table的栏位
            List<string> listTabColumn = realMatch.Values.ToList();//目标表柆位
            var commandFormat = $"COPY \"{tableName}\"(\"{string.Join("\",\"", listTabColumn)}\") FROM STDIN BINARY";
            using (var writer = conn.BeginBinaryImport(commandFormat))
            {
                foreach (DataRow item in table.Rows)// writer.WriteRow(item.ItemArray);
                {
                    writer.StartRow();
                    foreach (var column in listDtColumn)
                    {
                        if (item[column] == DBNull.Value)
                        {
                            writer.WriteNull();
                        }
                        else
                        {
                            writer.Write(item[column]);
                        }
                    }
                }
                writer.Complete();
            }
            return table.Rows.Count;
        }

        private Dictionary<string, string> GetColumnDic(DataTable table, Dictionary<string, string> columnMatch)
        {
            Dictionary<string, string> realMatch = new Dictionary<string, string>();
            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (columnMatch != null && columnMatch.TryGetValue(table.Columns[i].ColumnName, out string columnName))
                    realMatch.Add(table.Columns[i].ColumnName, columnName);
                else if (columnMatch == null || columnMatch.Count == 0)
                    realMatch.Add(table.Columns[i].ColumnName, table.Columns[i].ColumnName);
            }
            return realMatch;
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
            string sqlStr = GetInsSql(TempTableName, tableName, columnMatch, where);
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
            string TempTableName = String.Format(@"Temp{0}{1}", TntUtility.GetRandomString(4), DateTime.Now.ToString("yyyyMMddhhmmss"));
            //获取更新sql
            string updateSql = GetUpdSql(TempTableName, tableName, columnMatch, where);
            return BatchSave(table, TempTableName, updateSql).Item1;
        }
        /// <summary>
        /// 批量比较插入或更新
        /// </summary>
        /// <param name="table">待插入或更新数据(包含比较栏位数据)</param>
        /// <param name="tableName">插入或更新表名</param>
        /// <param name="insColumnMatch">插入栏位</param>
        /// <param name="updColumnMatch">更新栏位</param>
        /// <param name="where">比较条件(更新栏位、比较符、源栏位)</param>
        public virtual (int, int) InsAndUpdBatch(DataTable table, string tableName, Dictionary<string, string> insColumnMatch, Dictionary<string, string> updColumnMatch, params (string, OperatorType, string)[] where)
        {
            string TempTableName = String.Format(@"Temp{0}{1}", TntUtility.GetRandomString(4), DateTime.Now.ToString("yyyyMMddhhmmss"));
            string Sql = GetInsAndUpdSql(TempTableName, tableName, insColumnMatch, updColumnMatch, where);
            return BatchSave(table, TempTableName, Sql, tableName);
        }

        //获取插入sql
        protected string GetInsSql(string TempTableName, string tableName, Dictionary<string, string> columnMatch, params (string, OperatorType, string)[] where)
        {
            //INSERT INTO "BASE_ACL_TEST"("BASE_ACL_OID") 
            //SELECT "BASE_ACL_OID" FROM "BASE_ACL" T1
            //WHERE NOT EXISTS(SELECT 1 FROM "BASE_ACL_TEST" T2 WHERE T2."BASE_ACL_OID" = T1."BASE_ACL_OID")
            StringBuilder strBuild = new StringBuilder();

            StringBuilder keyBuild = new StringBuilder();
            StringBuilder valueBuild = new StringBuilder();
            columnMatch.Keys.ToList<string>().ForEach(key =>
            {
                keyBuild.Append($" \"{columnMatch[key]}\",");
                valueBuild.Append($" \"{key}\",");
            });
            strBuild.Append($" INSERT INTO \"{tableName}\" ({keyBuild.ToString().TrimEnd(',')}) ");
            strBuild.Append($" SELECT { valueBuild.ToString().TrimEnd(',') } ");
            strBuild.Append($" FROM \"{TempTableName}\" T1 ");
            strBuild.Append($" WHERE NOT EXISTS(SELECT 1 FROM \"{tableName}\" T2 ");
            for (int i = 0; i < where.Length; i++)
            {
                string operate = SqlStr.GetOperatorStr(where[i].Item2);
                if (i == 0)
                    strBuild.Append($" WHERE T2.\"{ where[i].Item1}\" {operate} T1.\"{where[i].Item3}\" ");
                else if (i != where.Length - 1)
                    strBuild.Append($" AND T2.\"{ where[i].Item1}\" {operate} T1.\"{where[i].Item3}\" ");
            }
            strBuild.Append(" ) ");
            return strBuild.ToString();
        }

        //获取更新sql
        protected string GetUpdSql(string TempTableName, string tableName, Dictionary<string, string> columnMatch, params (string, OperatorType, string)[] where)
        {
            StringBuilder strBuild = new StringBuilder();
            strBuild.Append($" UPDATE \"{tableName}\" SET  ");

            StringBuilder setBuild = new StringBuilder();
            List<string> keylist = columnMatch.Keys.ToList<string>();
            foreach (string key in keylist)
                setBuild.Append($" \"{columnMatch[key]}\" = S.\"{key}\",");
            strBuild.Append(setBuild.ToString().TrimEnd(','));
            strBuild.Append($" FROM \"{TempTableName}\" S ");
            for (int i = 0; i < where.Length; i++)
            {
                string operate = SqlStr.GetOperatorStr(where[i].Item2);
                if (i == 0)
                    strBuild.Append($" WHERE \"{tableName}\".\"{ where[i].Item1}\" {operate} S.\"{where[i].Item3}\" ");
                else if (i != where.Length - 1)
                    strBuild.Append($" AND \"{tableName}\".\"{ where[i].Item1}\" {operate} S.\"{where[i].Item3}\" ");
            }
            return strBuild.ToString();
        }

        // //获取插入及更新sql
        protected string GetInsAndUpdSql(string TempTableName, string tableName, Dictionary<string, string> insColumnMatch, Dictionary<string, string> updColumnMatch, params (string, OperatorType, string)[] where)
        {
            StringBuilder strBuild = new StringBuilder();
            //更新SQL
            strBuild.Append("WITH upsert AS ( ");
            strBuild.Append($" UPDATE \"{tableName}\" SET ");

            StringBuilder setBuild = new StringBuilder();
            updColumnMatch.Keys.ToList<string>().ForEach(key => setBuild.Append($" \"{updColumnMatch[key]}\" = S.\"{key}\","));
            strBuild.Append(setBuild.ToString().TrimEnd(','));
            strBuild.Append($" FROM \"{TempTableName}\" S ");

            for (int i = 0; i < where.Length; i++)
            {
                string operate = SqlStr.GetOperatorStr(where[i].Item2);
                if (i == 0)
                    strBuild.Append($" WHERE \"{tableName}\".\"{ where[i].Item1}\" {operate} S.\"{where[i].Item3}\" ");
                else if (i != where.Length - 1)
                    strBuild.Append($" AND \"{tableName}\".\"{ where[i].Item1}\" {operate} S.\"{where[i].Item3}\" ");
            }
            strBuild.Append($" RETURNING \"{tableName}\".* ) ");

            //插入SQL
            StringBuilder keyBuild = new StringBuilder();
            StringBuilder valueBuild = new StringBuilder();
            insColumnMatch.Keys.ToList<string>().ForEach(key =>
            {
                keyBuild.Append($" \"{insColumnMatch[key]}\",");
                valueBuild.Append($" SS.\"{key}\",");
            });

            strBuild.Append($" INSERT INTO \"{tableName}\" ({keyBuild.ToString().TrimEnd(',')}) SELECT { valueBuild.ToString().TrimEnd(',') } ");
            strBuild.Append($" FROM \"{TempTableName}\" SS  ");
            strBuild.Append(" WHERE NOT EXISTS( SELECT 1 FROM  upsert ");
            for (int i = 0; i < where.Length; i++)
            {
                string operate = SqlStr.GetOperatorStr(where[i].Item2);
                if (i == 0)
                    strBuild.Append($" WHERE upsert.\"{ where[i].Item1}\" {operate} SS.\"{where[i].Item3}\" ");
                else if (i != where.Length - 1)
                    strBuild.Append($" AND upsert.\"{ where[i].Item1}\" {operate} SS.\"{where[i].Item3}\" ");
            }
            strBuild.Append(" ); ");
            return strBuild.ToString();
        }

        //批量保存或更新
        private (int, int) BatchSave(DataTable table, string TempTableName, string sqlStr, string tableName = null)
        {
            int rows = 0;
            int insCount = 0;
            int updCount = 0;
            List<string> releaseResouceList = new List<string>();
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionStr))
            {
                connection.Open();
                using (NpgsqlTransaction trans = connection.BeginTransaction())
                {
                    using (var command = new NpgsqlCommand("", connection, trans))
                    {
                        try
                        {
                            (rows, insCount, updCount) = BatchSave(command, table, TempTableName, sqlStr, tableName, releaseResouceList);
                            trans.Commit();
                        }
                        catch (Exception e)
                        {
                            trans.Rollback();
                            throw new Exception("BatchSave err:", e);
                        }
                        finally
                        {
                            ReleaseResouce(releaseResouceList);
                        }
                    }
                }
            }
            if (!string.IsNullOrEmpty(tableName))//同时有插入及更新
                return (insCount, updCount);
            return (rows, 0);
        }

        //批量保存或更新(PostgreSQL有一个很好的特性：一个事务中可以包含DML, DDL, DCL, 而Oracle执行DDL前自动将前面的未提交的事务提交,所以Oracle不支持在事务中执行DDL语句)
        //但是类似于DDL建表，在同一事务中没有提交，事务中后续就不能访问到，所以还是需另开连接建表，独立于当前事务之外
        protected (int, int, int) BatchSave(NpgsqlCommand command, DataTable table, string TempTableName, string sqlStr, string tableName = null, List<string> releaseResouceList = null)
        {
            int rows = 0;
            int insCount = 0;
            int updCount = 0;
            //创建一个临时表来保存数据表的数据
            CreateTempTable(table, TempTableName);
            try
            {
                //插入数据至表中
                if (InsertBulk(table, TempTableName) > 0)
                {
                    //int preCount = GetCount(tableName, command);
                    // 执行Command命令 使用表的数据去更新目标表中的数据  然后删除表
                    command.CommandTimeout = 7200;
                    command.CommandText = sqlStr;
                    rows = command.ExecuteNonQuery();
                    //int afterCount = GetCount(tableName, command);
                    if (!string.IsNullOrEmpty(tableName))
                    {
                        insCount = rows;// afterCount - preCount;//只返回最后插入的数量，同一SQL中先更新的数量不会体现在rows的总数中
                        updCount = table.Rows.Count - insCount;
                    }
                }
                return (rows, insCount, updCount);
            }
            catch (Exception ex)
            {
                throw new Exception("BatchSave err: ", ex);
            }
            finally
            {
                releaseResouceList.Add($" drop table \"{TempTableName}\"");
            }
        }

        protected void CreateTempTable(DataTable table, string TempTableName)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionStr))
            {
                conn.Open();
                using (var command = new NpgsqlCommand("", conn))
                {
                    //依据DataTable结构建表
                    command.CommandText = $" create unlogged table \"{TempTableName}\" ({GetCreateTableSql(table)}) ";
                    command.ExecuteNonQuery();
                }
            }
        }

        //如果插入及更新是同一个SQL语句时，要知道最终插入多少，更新多少，需先获取执行前总数,及执行后总数，相减就知道当前插入数
        private int GetCount(string tableName, NpgsqlCommand command)
        {
            Int64 count = 0;
            if (!string.IsNullOrEmpty(tableName))
            {
                command.CommandText = $"SELECT COUNT(1) FROM \"{tableName}\" ";
                count = (Int64)command.ExecuteScalar();
            }
            return Convert.ToInt32(count);
        }

        //获取建表sql
        private string GetCreateTableSql(DataTable table)
        {
            var colList = new List<string>();
            //遍历列，获取字段属性
            foreach (DataColumn col in table.Columns)
            {
                string ty = CmdBase.GetTypeOnSql(col.DataType);
                if (ty.StartsWith("VARCHAR"))
                    ty = "VARCHAR(4000)";
                var colStr = $"\"{col.ColumnName}\" {ty} ";
                colList.Add(colStr);
            }
            return string.Join(",", colList);
        }

        public void ReleaseResouce(List<string> releaseResouceList)
        {
            if (releaseResouceList == null || releaseResouceList.Count == 0)
                return;
            using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionStr))
            {
                conn.Open();
                using (var command = new NpgsqlCommand("", conn))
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
