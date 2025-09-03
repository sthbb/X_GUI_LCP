using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using TNT.Engine.Action.SqlStrComm;
using TNT.Engine.Entity;
using TNT.Engine.Utilities;

namespace TNT.Engine.Bulk
{
    public class GreenPlumBulk : PostgresBulk
    {
        public GreenPlumBulk() : base() { }

        public GreenPlumBulk(string connStr, ISqlComm SqlStr) : base(connStr, SqlStr) { }


        /// <summary>
        /// 批量比较插入或更新
        /// </summary>
        /// <param name="table">待插入或更新数据(包含比较栏位数据)</param>
        /// <param name="tableName">插入或更新表名</param>
        /// <param name="insColumnMatch">插入栏位</param>
        /// <param name="updColumnMatch">更新栏位</param>
        /// <param name="where">比较条件(更新栏位、比较符、源栏位)</param>
        public override (int, int) InsAndUpdBatch(DataTable table, string tableName, Dictionary<string, string> insColumnMatch, Dictionary<string, string> updColumnMatch, params (string, OperatorType, string)[] where)
        {
            string TempTableName = String.Format(@"Temp{0}{1}", TntUtility.GetRandomString(4), DateTime.Now.ToString("yyyyMMddhhmmss"));
            string updateSql = GetUpdSql(TempTableName, tableName, updColumnMatch, where);
            string insSql = GetInsSql(TempTableName, tableName, insColumnMatch, where);
            return BatchSaveNew(table, TempTableName, updateSql, insSql);
        }

        //批量保存或更新
        private (int, int) BatchSaveNew(DataTable table, string TempTableName, string sqlStr, string tableName = null)
        {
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
                            (insCount, updCount) = BatchSaveNew(command, table, TempTableName, sqlStr, tableName, releaseResouceList);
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
            return (insCount, updCount);
        }

        //GP数据库目前在一个查询SQL中只支持有一个更新或插入子句，而postgresql中此方法带有查询的SQL语句中同时存在更新及插入子句，所以需改写
        //否则会报错：ERROR:  writable CTE queries cannot be themselves writable    SQL state: 0A000   HINT:Rewrite the query to only include one writable clause
        protected (int, int) BatchSaveNew(NpgsqlCommand command, DataTable table, string TempTableName, string updateSql, string insSql, List<string> releaseResouceList = null)
        {
            int insCount = 0;
            int updCount = 0;
            CreateTempTable(table, TempTableName);
            try
            {
                if (InsertBulk(table, TempTableName) > 0)
                {
                    command.CommandTimeout = 36000;
                    command.CommandText = updateSql;
                    updCount = command.ExecuteNonQuery();
                    command.CommandText = insSql;
                    insCount = command.ExecuteNonQuery();
                    updCount = table.Rows.Count - insCount;
                }
                return (insCount, updCount);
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

    }
}
