using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using TNT.Engine.Description;
using TNT.Engine.Entity;
using TNT.Engine.Utilities;

namespace TNT.Engine.SqlStrComm
{
    public class PostgreStr<Parameter> : CSqlComm<Parameter> where Parameter : DbParameter, new()
    {

        public override string ExitsTable(string tableName)
        {
            return $"SELECT 1 FROM pg_tables WHERE schemaname = 'public' AND tablename = '{tableName}'";
        }

        public override string GetAutoincrementID(string TableName)
        {
            return "";
        }
        public override ValueTuple<string, List<DbParameter>> Insert<T>(EntityBean<T> model)
        {
            var res = base.Insert(model);
            var auto = model.PK.FirstOrDefault(p => p.DataFieldType == DefaultValue.Autoincrement);
            if (auto != null)
            {
                return ($"{res.Item1} RETURNING {nc(auto.Name)}", res.Item2);
            }
            else return res;
        }
        /// <summary>
        /// 在使用Postgre时需要先排序
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="model"></param>
        /// <param name="count"></param>
        /// <param name="where"></param>
        /// <returns></returns> 
        public override ValueTuple<string, List<DbParameter>> TopData(string TableName, int count, List<EntityProperty> Name, List<EntityProperty> Where, string other)
        {
            (var sql, var par) = GetEquationStr(Where, PrefixType.And);
            return ($" SELECT {GetNameStr(Name)} FROM {nc(TableName)} WHERE 1=1 {sql} LIMIT  {count} ", par);
        }
        /// <summary>
        /// 获取N条数据
        /// </summary>
        /// <param name="count"></param>
        /// <param name="selectSql"></param>
        /// <returns></returns>
        public override string TopData(int count, string selectSql) => $"{selectSql} LIMIT {count}";

        public override string nc(string name)
        {
            if (string.IsNullOrEmpty(name) || name.Trim() == "*") return name;
            return $" \"{name.Trim()}\" ";
        }
        
        /// <summary>
        /// 组织Parameter
        /// </summary>
        /// <typeparam name="Parameter"></typeparam>
        /// <param name="entityProperty"></param>
        /// <returns></returns>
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
                //Guid guid:取消Guid 转string 
                case DateTime dateN when dateN <= default(DateTime):
                case string val when string.IsNullOrWhiteSpace(val):
                case Guid id when id == default:
                case null:
                    parameter.Value = DBNull.Value;
                    break;
                case Enum enu:
                    parameter.DbType = System.Data.DbType.String;
                    parameter.Value = Convert.ToInt32(enu).ToString();
                    break;
                case DateTime date:
                    //parameter.Value = date.ToString("yyyy-MM-dd HH:mm:ss.fff"); 
                    if (DatetimeSaveType.IsDateToString())//2022-4-17
                    {
                        parameter.DbType = System.Data.DbType.String;
                        parameter.Value = date.ToString("yyyy-MM-dd HH:mm:ss.fff");
                    }
                    else
                    {
                        parameter.Value = date;
                    }
                    break;
                default:
                    parameter.Value = entityProperty.Value;
                    break;
            }
            return parameter;
        }

        public override string SelectByPage(string selectSql, int page, int count)
        {
            return $"{selectSql} limit {count} offset {count}*{page - 1}";
        }
        public override string GetColumnRemarks(string TableName)
        {
            return $@"SELECT A.attname AS column_name,col_description (A.attrelid,A.attnum) AS remarks FROM pg_class AS C,pg_attribute AS A WHERE C.relname ='{TableName}' AND A.attrelid =C.oid AND A.attnum >0";
        }
        public override string GetAllTableName()
        {
            return "SELECT tablename as table_name FROM pg_tables WHERE schemaname = 'public'";
        }

        /// <summary>
        /// 获得视图名信息
        /// </summary>
        /// <returns></returns>
        public override string GetAllViewName()
        {
            return $"SELECT viewname as view_name  FROM  pg_views  WHERE schemaname = 'public'";
        }

        /// <summary>
        /// 根据表名获视图获取列名
        /// </summary>
        /// <param name="tableName">表名获视图名</param>
        /// <returns></returns>
        public override string GetColumnNameByTableName(string tableName)
        {
            return "select table_name \"TABLE_NAME\",column_name \"COLUMN_NAME\",udt_name \"COLUMN_TYPE\",character_maximum_length \"LENGTH\" " +
                $" from information_schema.columns where table_schema='public' and table_name='{tableName}' order by ordinal_position";
        }


        public override string GetSpliceInsertSql(string tableName, params (string, object)[] PARMS_WHERE)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder sbFront = new StringBuilder();
            StringBuilder sbBehind = new StringBuilder();

            foreach (var item in PARMS_WHERE)
            {
                sbFront.Append($"{nc(item.Item1)},");
                if (item.Item2.GetType() == typeof(DateTime))
                    sbBehind.Append($"cast(@{item.Item1} as timestamp),");
                else
                    sbBehind.Append($"@{item.Item1},");
            }
            string front = sbFront.ToString().TrimEnd(',');
            string behind = sbBehind.ToString().TrimEnd(',');
            sb.Append($"INSERT INTO {nc(tableName)} ");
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
            sb.Append($"DELETE FROM {nc(tableName)} WHERE 1 = 1 ");
            if (PARMS_WHERE != null)
                sb.Append(GetParamsWheres(PARMS_WHERE));
            return sb.ToString();
        }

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

        //如果columnName比较复杂，请不要用这种方式，如 SELECT COLUMN1+COLUMN2 COLUMN3,T.COLUMN4, COLUMN5||'-'||COLUMN6 等等，只能是简单的栏位拼接，如COLUMN1,COLUMN2,COLUMN3
        public override string GetSpliceSelectSql(string tableName, string cacheColumnName, string columnName, params (string, OperatorType, object)[] PARMS_WHERE)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT ");
            string column = string.IsNullOrWhiteSpace(columnName) ? cacheColumnName : columnName;
            if (column.IndexOf("\"") == -1)
            {
                StringBuilder sbTmp = new StringBuilder();
                column.Split(",").ToList().ForEach(x => sbTmp.Append($" {nc(x)},"));
                sb.Append(sbTmp.ToString().TrimEnd(','));
            }
            else
            {
                sb.Append($" {column} ");
            }
            sb.Append($" FROM {nc(tableName)} ");
            sb.Append(" WHERE 1 = 1 ");
            if (PARMS_WHERE != null)
                sb.Append(GetParamsWheres(PARMS_WHERE));
            return sb.ToString();
        }

        public override string GetAllTabelInfo()
        {
            //select table_name,column_name,udt_name,character_maximum_length from information_schema.columns where table_schema='public' order by table_name,ordinal_position;
            return "SELECT table_name \"TABLE_NAME\",string_agg(column_name,',') AS \"COLUMN_NAME\" " +
                    " FROM information_schema.columns " +
                    "WHERE table_schema = 'public' " +
                    "GROUP BY table_name ";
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
            string column = string.IsNullOrWhiteSpace(columnName) ? cacheColumnName : columnName;
            if (column.IndexOf("\"") == -1)
            {
                StringBuilder sbTmp = new StringBuilder();
                column.Split(",").ToList().ForEach(x => sbTmp.Append($" {nc(x)},"));
                sb.Append(sbTmp.ToString().TrimEnd(','));
            }
            else
            {
                sb.Append($" {column} ");
            }
            sb.Append($" FROM {nc(tableName)} ");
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
            return "select now()::timestamp(0)without time zone AS \"CUR_TIME\" ";
        }

        public override DbParameter CreateOutParamter(string paramName)
        {
            NpgsqlParameter param =  new NpgsqlParameter(paramName, DbType.Int32);
            param.Direction = ParameterDirection.Output;
            return param;
        }
    }
}
