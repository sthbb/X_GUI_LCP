using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using System.Text;
using TNT.Engine.Description;
using TNT.Engine.Entity;
using TNT.Engine.Utilities;

namespace TNT.Engine.SqlStrComm
{
    public class SqliteStr<Parameter> : CSqlComm<Parameter> where Parameter : DbParameter, new()
    {

        /// <summary>
        /// 判断表示否存在
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public override string ExitsTable(string tableName)
        {
            return $" select count(1) from sqlite_master where type = 'table' and name = '{tableName}' ";
        }


        /// <summary>
        /// 获取N条数据
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="count"></param>
        /// <param name="where"></param>
        /// <returns></returns>
        public override ValueTuple<string, List<DbParameter>> TopData(string TableName, int count, List<EntityProperty> Name, List<EntityProperty> Where, string other)
        {
            (var sql, var par) = GetEquationStr(Where, PrefixType.And);
            return ($" SELECT {GetNameStr(Name)} FROM {nc(TableName)} WHERE 1=1 {sql} limit {count}", par);
        }
        /// <summary>
        /// 获取N条数据
        /// </summary>
        /// <param name="count"></param>
        /// <param name="selectSql"></param>
        /// <returns></returns>
        public override string TopData(int count, string selectSql) => $"{selectSql} LIMIT {count}";

        /// <summary>
        /// 获取自增长字段生成的ID
        /// </summary>
        /// <param name="TableName"></param>
        /// <returns></returns>
        public override string GetAutoincrementID(string TableName)
        {
            //select last_insert_rowid() from person
            return $"SELECT seq from SQLITE_SEQUENCE where name='{TableName}'";
        }

        public override string SelectByPage(string selectSql, int page, int count)
        {
            //if (!selectSql.ToUpper().Contains("ORDER")) throw new Exception("OFFSET 分页必须包含Order By");
            return $"{selectSql} limit {count} offset {count}*{page - 1}";
        }
        /// <summary>
        /// SQLite没有注释属性
        /// </summary>
        /// <param name="TableName"></param>
        /// <returns></returns>
        public override string GetColumnRemarks(string TableName)
        {
            return string.Empty;
        }
        public override string GetAllTableName()
        {
            return "SELECT name as table_name FROM sqlite_master WHERE type='table' ORDER BY name ";
        }

        public override string GetSpliceInsertSql(string tableName, params (string, object)[] PARMS_WHERE)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder sbFront = new StringBuilder();
            StringBuilder sbBehind = new StringBuilder();

            foreach (var item in PARMS_WHERE)
            {
                sbFront.Append($"{item.Item1},");
                sbBehind.Append($"@{item.Item1},");
            }
            string front = sbFront.ToString().Substring(0, sbFront.ToString().LastIndexOf(","));
            string behind = sbBehind.ToString().Substring(0, sbBehind.ToString().LastIndexOf(","));
            sb.Append($"INSERT INTO {tableName} ");
            sb.Append(" ( ");
            sb.Append(front);
            sb.Append(" ) VALUES ( ");
            sb.Append(behind);
            sb.Append(" ) ");
            return sb.ToString();
        }

        public override string GetSpliceDeleteSql(string tableName, params (string, OperatorType, object)[] PARMS_WHERE)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"DELETE FROM {tableName} WHERE 1 = 1 ");

            if (PARMS_WHERE != null)
                sb.Append(GetParamsWheres(PARMS_WHERE));
            return sb.ToString();
        }

        public override string GetSpliceUpdateSql(string tableName, Dictionary<string, object> PARMS_CONTENT, params (string, OperatorType, object)[] PARMS_WHERE)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder sbFront = new StringBuilder();
            sb.Append($"UPDATE {tableName} SET ");

            if (PARMS_CONTENT != null)
                foreach (var item in PARMS_CONTENT)
                {
                    sbFront.Append($" {item.Key} = @{item.Key},");

                }

            sb.Append(sbFront.ToString().Substring(0, sbFront.ToString().LastIndexOf(",")));
            sb.Append(" WHERE  1 =  1 ");
            if (PARMS_WHERE != null)
                sb.Append(GetParamsWheres(PARMS_WHERE));
            return sb.ToString();
        }
        public override string GetSpliceSelectSql(string tableName, string cacheColumnName, string columnName, params (string, OperatorType, object)[] PARMS_WHERE)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT ");
            if (!string.IsNullOrEmpty(columnName))
            {
                sb.Append($" {columnName} ");
            }
            else
            {
                sb.Append($" {cacheColumnName}");
            }
            sb.Append($" FROM {tableName} ");
            sb.Append(" WHERE 1 = 1 ");
            if (PARMS_WHERE != null)
                sb.Append(GetParamsWheres(PARMS_WHERE));
            return sb.ToString();
        }

        public override string GetAllTabelInfo()
        {
            // 返回的COLUMN_NAME格式："BASE_ACL_OID" text36,"ROLE_LEVEL_OID" text36,"TREE_OID" text36, "AMQ" text10,"CREATDT" text6, "UPDATDT" text6,"base_ed" text6 ，需后面作处理
            return "SELECT name TABLE_NAME,REPLACE(REPLACE(SUBSTR(sql,INSTR(sql,'(')),'(',''),')','') COLUMN_NAME FROM sqlite_master WHERE type='table' ORDER BY name";
        }

        /// <summary>
        /// 获得所有视图
        /// </summary>
        /// <returns></returns>
        public override string GetAllViewName()
        {
            return "SELECT name as view_name FROM sqlite_master WHERE type ='view' ORDER BY name";
        }

        /// <summary>
        /// 根据表名获视图获取列名
        /// </summary>
        /// <param name="tableName">表名获视图名</param>
        /// <returns></returns>
        public override string GetColumnNameByTableName(string tableName)
        {
            //"LOG_ID" STRING,"HISTORY_ID" TEXT(36),"LOG_TIME" TEXT,"LOG_CONTENT" TEXT,"LOG_TYPE" text,PRIMARY KEY("LOG_ID")
            return $"SELECT name TABLE_NAME,RTRIM(SUBSTR(sql,INSTR(sql,'(')+1),')') COLUMN_NAME,'' COLUMN_TYPE,'' LENGTH FROM sqlite_master WHERE type='table' and name ='{tableName}'";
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
        public override string GetSpliceSelectTopSql(string tableName, int topRows, string cacheColumnName, string columnName, params (string, object)[] PARMS_WHERE)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"SELECT ");
            if (!string.IsNullOrEmpty(columnName))
                sb.Append($" {columnName} ");
            else
                sb.Append($" {cacheColumnName}");
            sb.Append($" FROM {tableName} ");
            sb.Append(" WHERE 1 = 1 ");

            if (PARMS_WHERE != null)
                sb.Append(GetParamsWheres(TntUtility.getEqualPar(PARMS_WHERE)));
            sb.Append($" LIMIT {topRows} ");
            return sb.ToString();
        }
        /// <summary>
        /// 获取数据库当前时间
        /// </summary>
        /// <returns></returns>
        public override string GetDbCurDateTime()
        {
            return "select (datetime('now')) AS CUR_TIME ";
        }

        public override DbParameter CreateOutParamter(string paramName)
        {
            SQLiteParameter param = new SQLiteParameter(paramName, DbType.Int32);
            param.Direction = ParameterDirection.Output;
            return param;
        }
    }
}
