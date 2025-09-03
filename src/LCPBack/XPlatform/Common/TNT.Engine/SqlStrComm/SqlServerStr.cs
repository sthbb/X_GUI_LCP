using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Text;
using TNT.Engine.Description;
using TNT.Engine.Entity;
using TNT.Engine.Utilities;

namespace TNT.Engine.SqlStrComm
{
    public class SqlServerStr<Parameter> : CSqlComm<Parameter> where Parameter : DbParameter, new()
    {

        public override string ExitsTable(string tableName)
        {
            return $"SELECT count(1) FROM dbo.SysObjects WHERE ID = object_id(N'[{tableName}]') AND OBJECTPROPERTY(ID, 'IsTable') = 1";
        }
        /// <summary>
        /// 2、@@identity系统函数：该用处在执行阶段，用于捕获最近一次插入数据所产生的自增号。在应用程序中非常有用，比如新增一个新数据，然后获取该id，接着用于查询显示。
        /// 3、IDENT_CURRENT('数据表名')：可以找出指定表的目前最大自增号，可以取代SELECT MAX语句，加快查询。特别是在大并发的时候，如果用SELECT MAX可能会出现获取不正确的序号，而且当表非常大的时候SELECT MAX也是需要很长时间的。
        /// 4、SCOPE_IDENTITY()函数：在存储过程、触发器执行过程中的自增加号数。但和@@identity有些不同，@@identity返回的是整个事务中的目前值，而本函数仅返回该存储过程、触发器程序中的新增数据表的号码。@@identity在一个事务有延伸或调用另外一个表的INDENTITY属性是，会产生差异，而本函数主要用于处理这种问题。
        /// </summary>
        /// <param name="TableName"></param>
        /// <returns></returns>
        public override string GetAutoincrementID(string TableName)
        {
            return $" select IDENT_CURRENT ('{TableName}') ";
        }

        /// <summary>
        /// 注意！Sqlserver OFFSET分页必须是SqlServer2012及以上版本
        /// 必须要有orderby
        /// </summary>
        /// <param name="selectSql"></param>
        /// <param name="page"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public override string SelectByPage(string selectSql, int page, int count)
        {
            if (!selectSql.ToUpper().Contains("ORDER")) throw new Exception("OFFSET 分页必须包含Order By");
            return $"{selectSql} OFFSET ( {count} * ( {page} - 1 )) ROWS FETCH NEXT {count} ROWS ONLY";
        }

        public override ValueTuple<string, List<DbParameter>> TopData(string TableName, int count, List<EntityProperty> Name, List<EntityProperty> Where, string other)
        {
            (var sql, var par) = GetEquationStr(Where, PrefixType.And);
            return ($" SELECT Top {count} {GetNameStr(Name)} FROM {nc(TableName)} WHERE 1=1 {sql} ", par);
        }

        public override string TopData(int count, string selectSql)
        {
            return $"SELECT Top {count} TZ.* FROM ({selectSql}) TZ ";
        }

        public override string GetColumnRemarks(string TableName)
        {
            return $"SELECT objname as column_name,value as remarks FROM ::fn_listextendedproperty (NULL, 'user', 'dbo', 'table', '{TableName}', 'column', DEFAULT)";
        }
        public override string GetAllTableName()
        {
            return "SELECT name as table_name FROM sys.tables WHERE type='U' ORDER BY create_date DESC";
        }

        /// <summary>
        /// 获得表及视图信息(表名、字段、注释)
        /// </summary>
        /// <returns></returns>
        public override string GetAllViewName()
        {//CASE XTYPE WHEN 'U' THEN 'TABLE' WHEN 'V' THEN 'VIEW' END AS TYPE_NAME  
            string sql = @" SELECT UPPER(NAME) AS VIEW_NAME  
                            FROM SYSOBJECTS 
                            WHERE XTYPE = 'V'  AND NAME <> 'SYSDIAGRAMS'
                            ORDER BY XTYPE , NAME ";//( 'U' ,
            return sql;
        }

        /// <summary>
        /// 根据表名获视图获取列名
        /// </summary>
        /// <param name="tableName">表名获视图名</param>
        /// <returns></returns>
        public override string GetColumnNameByTableName(string tableName)
        {
            string sql = $@"
                            SELECT D.NAME AS TABLE_NAME,A.NAME COLUMN_NAME,B.NAME COLUMN_TYPE,A.LENGTH
                                    FROM  SYSCOLUMNS A 
                                    LEFT JOIN SYSTYPES B ON A.XTYPE=B.XUSERTYPE  
                                    INNER JOIN SYSOBJECTS D ON A.ID=D.ID AND D.XTYPE IN ( 'U' , 'V' ) AND D.NAME<>'dtproperties' 
                                        WHERE D.NAME = '{tableName}' 
                                        ORDER BY A.COLORDER
                            ";
            return sql;
        }

        /// <summary>
        /// 拼接sql语句(Insert)
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="PARMS">参数(Key、Value)</param>
        /// <returns></returns>
        public override string GetSpliceInsertSql(string tableName, params (string, object)[] PARMS_WHERE)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder sbFront = new StringBuilder();
            StringBuilder sbBehind = new StringBuilder();

            foreach (var item in PARMS_WHERE)
            {
                sbFront.Append($"{nc(item.Item1)},");
                sbBehind.Append($"@{item.Item1},");
            }
            string front = sbFront.ToString().Substring(0, sbFront.ToString().LastIndexOf(","));
            string behind = sbBehind.ToString().Substring(0, sbBehind.ToString().LastIndexOf(","));
            sb.Append($"INSERT INTO {nc(tableName)} ");
            sb.Append(" ( ");
            sb.Append(front);
            sb.Append(" ) VALUES ( ");
            sb.Append(behind);
            sb.Append(" ) ");
            return sb.ToString();
        }

        /// <summary>
        /// 拼接sql语句(Delete)
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="PARMS_WHERE">条件参数(Key、Value)</param>
        /// <returns></returns>
        public override string GetSpliceDeleteSql(string tableName, params (string, OperatorType, object)[] PARMS_WHERE)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"DELETE FROM {nc(tableName)} WHERE 1 = 1 ");

            if (PARMS_WHERE != null)
                sb.Append(GetParamsWheres(PARMS_WHERE));

            return sb.ToString();
        }

        /// <summary>
        /// 拼接sql语句(Update)
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="PARMS_CONTENT">条件参数(Key、Value)</param>
        /// <param name="PARMS_WHERE">更新字段参数(Key、Value)</param>
        /// <returns></returns>
        public override string GetSpliceUpdateSql(string tableName, Dictionary<string, object> PARMS_CONTENT, params (string, OperatorType, object)[] PARMS_WHERE)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder sbFront = new StringBuilder();
            sb.Append($"UPDATE {nc(tableName)} SET ");

            if (PARMS_CONTENT != null)
                foreach (var item in PARMS_CONTENT)
                {
                    sbFront.Append($" {nc(item.Key)} = @{item.Key},");
                }

            sb.Append(sbFront.ToString().Substring(0, sbFront.ToString().LastIndexOf(",")));
            sb.Append(" WHERE  1 =  1 ");

            if (PARMS_WHERE != null)
                sb.Append(GetParamsWheres(PARMS_WHERE));

            return sb.ToString();
        }
        /// <summary>
        /// 拼接sql语句(Select
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="cacheColumnName">redis字段</param>
        /// <param name="columnName">字段</param>
        /// <param name="PARMS_WHERE">条件</param>
        /// <returns></returns>
        public override string GetSpliceSelectSql(string tableName, string cacheColumnName, string columnName, params (string, OperatorType, object)[] PARMS_WHERE)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT ");
            if (!string.IsNullOrEmpty(columnName))
            {
                sb.Append($" {columnName}");
            }
            else
            {
                sb.Append($" {cacheColumnName}");
            }
            sb.Append($" FROM {nc(tableName)} ");
            sb.Append(" WHERE 1 = 1 ");

            if (PARMS_WHERE != null)
                sb.Append(GetParamsWheres(PARMS_WHERE));

            return sb.ToString();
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
            sb.Append($"SELECT Top {topRows} ");
            if (!string.IsNullOrEmpty(columnName))
                sb.Append($" {columnName} ");
            else
                sb.Append($" {cacheColumnName}");
            sb.Append($" FROM {nc(tableName)} ");
            sb.Append(" WHERE 1 = 1 ");
            if (PARMS_WHERE != null)
                sb.Append(GetParamsWheres(TntUtility.getEqualPar(PARMS_WHERE)));
            return sb.ToString();
        }


        /// <summary>
        /// 获取当前用户表信息(TabelName、ColumnName)
        /// </summary>
        /// <returns></returns>
        public override string GetAllTabelInfo()
        {
            string sql = @"
                        SELECT M.TB_NAME TABLE_NAME,
                               STUFF (
                                  (SELECT ',' + TB_COL_NAME
                                     FROM (SELECT Y.NAME AS TB_NAME, X.NAME AS TB_COL_NAME
                                             FROM SYSCOLUMNS X, SYSOBJECTS Y
                                            WHERE     Y.XTYPE = 'U'
                                                  AND X.ID = Y.ID
                                                  AND X.ID = OBJECT_ID (Y.NAME)
                                                  AND Y.NAME = M.TB_NAME) Z
                                   FOR XML PATH('')),1,1,'') AS COLUMN_NAME
                        FROM
                        (SELECT NAME AS TB_NAME  FROM SYSOBJECTS WHERE XTYPE='U') M";
            return sql;
        }
        /// <summary>
        /// 获取数据库当前时间
        /// </summary>
        /// <returns></returns>
        public override string GetDbCurDateTime()
        {
            return "select GETDATE() AS CUR_TIME ";
        }
      

        public override DbParameter CreateOutParamter(string paramName)
        {
            SqlParameter param = new SqlParameter(paramName, SqlDbType.Int);
            param.Direction = ParameterDirection.Output;
            return param;
        }
    }
}
