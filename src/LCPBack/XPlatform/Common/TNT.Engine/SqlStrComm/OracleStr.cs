using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using TNT.Engine.Description;
using TNT.Engine.Entity;
using TNT.Engine.Utilities;

namespace TNT.Engine.SqlStrComm
{
    public class OracleStr<Parameter> : CSqlComm<Parameter> where Parameter : DbParameter, new()
    {
        /// <summary>
        /// Oracle 执行多条语句
        /// 吐槽，Oracle真恶心（´Д`）
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public string MultipleSql(params string[] sql)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("BEGIN ");
            foreach (string str in sql)
            {
                if (!string.IsNullOrWhiteSpace(str))
                {
                    strSql.Append($"execute immediate '{str}' ;");
                }
            }
            strSql.Append(" END;");
            return strSql.ToString();
        }

        public override string ExitsTable(string tableName)
        {
            return $"SELECT COUNT(1) FROM User_Tables WHERE TABLE_NAME = '{tableName}'";
        }

        public override string GetAutoincrementID(string TableName)
        {   //建立序列的时候不可以设置缓存，不然last_number会跳跃
            //  return $"SELECT {TableName}_SEQ.currval from dual  ";//这种方式当没有执行过NEXTVAL时，会报错。
            return $" SELECT last_number-1 FROM user_sequences WHERE SEQUENCE_NAME='{TableName}_SEQ'";
        }
        public override string nc(string name)
        {
            if (string.IsNullOrEmpty(name) || name.Trim() == "*") return name;
            return $" \"{name}\" ";
        }
        /// <summary>
        /// 参数前缀
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public override string pc(string name)
        {
            return $":{name}";
        }
        /// <summary>
        /// 重写自动生成数值字段的处理方式
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="model"></param>
        /// <returns></returns>
        public override ValueTuple<string, string> GetAutoincrementInsertStr<T>(EntityBean<T> model)
        {
            var list = model.All.FindAll(p => p.DataFieldType == DefaultValue.Autoincrement);
            StringBuilder sbName = new StringBuilder();
            StringBuilder sbValue = new StringBuilder();
            list.ForEach(f =>
            {
                sbName.Append($" {nc(f.Name)} ,");
                sbValue.Append($" {model.TableName}_SEQ.NEXTVAL ,");
            });
            return (sbName.ToString(), sbValue.ToString());
        }


        public override ValueTuple<string, List<DbParameter>> TopData(string TableName, int count, List<EntityProperty> Name, List<EntityProperty> Where, string other)
        {
            (var sql, var par) = GetEquationStr(Where, PrefixType.And);
            string otherWhere = string.IsNullOrWhiteSpace(other) ? " " : other;
            return ($"select * from (SELECT {GetNameStr(Name)} FROM {nc(TableName)} WHERE 1=1 {sql} {otherWhere}) where rownum<{count + 1} ", par);//去掉原sql中rowno 2021-12-24
        }

        public override string TopData(int count, string selectSql)
        {
            return $"select * from ({selectSql}) where rownum<{count + 1}";//去掉原sql中rowno 2021-12-24
        }

        public override DbParameter GetPar(EntityProperty entityProperty, string parPrefix = "")
        {
            var parameter = new Parameter();
            switch (entityProperty.Operator)
            {
                case OperatorType.GreaterEqual:
                    parameter.ParameterName = pc(parPrefix + entityProperty.Name + "X");
                    break;
                default:
                    parameter.ParameterName = pc(parPrefix + entityProperty.Name);
                    break;
            }
            switch (entityProperty.Value)
            {
                case DateTime dateN when dateN <= default(DateTime):
                case string val when string.IsNullOrWhiteSpace(val):
                case Guid id when id == default:
                case null:
                    parameter.Value = DBNull.Value;
                    break;
                case Guid guid:
                    parameter.Value = guid.ToString();
                    break;
                case DateTime date:
                    //parameter.DbType = System.Data.DbType.DateTime;
                    if (DatetimeSaveType.IsDateToString())
                    {
                        parameter.DbType = System.Data.DbType.String;
                        parameter.Value = date.ToString("yyyy-MM-dd HH:mm:ss.fff");
                    }
                    else
                    {
                        parameter.Value = date;
                    }
                    break;
                case bool isBool://Oracle特殊, 没bool类型.  垃圾Oracle 
                    parameter.Value = (isBool ? 1 : 0);
                    break;
                default:
                    parameter.Value = entityProperty.Value;
                    break;
            }
            return parameter;
        }
       

        public override string SelectByPage(string selectSql, int page, int count)
        {
            //去掉原sql中rowno
            return $"SELECT  B.* " +
                $" FROM (SELECT RN,RI FROM (SELECT ROWNUM AS RN, r.ROWID AS RI, r.* FROM ({selectSql}) r) WHERE RN > ({page}-1)*{count} AND RN <= {page}*{count}) A" +
                $" INNER JOIN ({selectSql}) B  ON A.RI = B.ROWID " +
                $" ORDER BY A.RN ";
        }

        public override string GetColumnRemarks(string TableName)
        {
            return $"select column_name,comments as remarks from user_col_comments where table_name = '{TableName}'";
        }
        public override string GetAllTableName()
        {
            return "SELECT TABLE_NAME FROM USER_TABLES ORDER BY TABLE_NAME";
            //return "SELECT table_name FROM all_tables ";
        }

        /// <summary>
        /// 获得所有视图
        /// </summary>
        /// <returns></returns>
        public override string GetAllViewName()
        {
            return " SELECT VIEW_NAME FROM user_views ";//all_views
        }

        /// <summary>
        /// 根据表名获视图获取列名
        /// </summary>
        /// <param name="tableName">表名获视图名</param>
        /// <returns></returns>
        public override string GetColumnNameByTableName(string tableName)
        {
            return $"SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE AS COLUMN_TYPE,CHAR_LENGTH AS LENGTH FROM user_tab_columns WHERE table_name = '{tableName}' order by column_id";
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
                sbBehind.Append($":{item.Item1},");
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

        /// <summary>
        /// 拼接sql语句(Delete)
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="PARMS_WHERE">条件参数(Key、Value)</param>
        /// <returns></returns>
        public override string GetSpliceDeleteSql(string tableName, params (string, OperatorType, object)[] PARMS_WHERE)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"DELETE FROM {tableName} WHERE 1 = 1 ");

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
            sb.Append($"UPDATE {tableName} SET ");

            if (PARMS_CONTENT != null)
                foreach (var item in PARMS_CONTENT)
                {
                     sbFront.Append($" {nc(item.Key)} = :{item.Key},");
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

        /// <summary>
        /// 获取当前用户表信息(TabelName、ColumnName)
        /// </summary>
        /// <returns></returns>
        public override string GetAllTabelInfo()
        {
            string sql = @"
                      SELECT X.TABLE_NAME,
                             LISTAGG ('""' || X.COLUMN_NAME || '""', ',')
                                WITHIN GROUP (ORDER BY X.COLUMN_ID)
                                AS COLUMN_NAME
                        FROM USER_TAB_COLUMNS X, USER_TABLES Y
                       WHERE X.TABLE_NAME = Y.TABLE_NAME
                    GROUP BY X.TABLE_NAME";
            return sql;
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
            sb.Append($"SELECT * FROM ( ");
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
                foreach (var item in PARMS_WHERE)
                {
                    sb.Append($" AND {item.Item1} = :{item.Item1}");
                }

            sb.Append($" ) X WHERE ROWNUM<={topRows}");

            return sb.ToString();
        }
        /// <summary>
        /// 获取数据库当前时间
        /// </summary>
        /// <returns></returns>
        public override string GetDbCurDateTime()
        {
            return "select sysdate AS CUR_TIME from dual";
        }

        public override DbParameter CreateOutParamter(string paramName)
        {
            return new OracleParameter(paramName, OracleDbType.Int32, ParameterDirection.Output);
        }

    }
}
