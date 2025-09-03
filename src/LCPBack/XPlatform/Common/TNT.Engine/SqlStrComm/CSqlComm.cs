using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using TNT.Engine.Action.SqlStrComm;
using TNT.Engine.Description;
using TNT.Engine.Entity;
using TNT.Engine.Utilities;

namespace TNT.Engine.SqlStrComm
{
    public abstract class CSqlComm<Parameter> : ISqlComm where Parameter : DbParameter, new()
    {
        /// <summary>
        /// 插入
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="model"></param>
        /// <returns></returns>
        public virtual ValueTuple<string, List<DbParameter>> Insert<T>(EntityBean<T> model) where T : new()
        {
            List<DbParameter> parameters = new List<DbParameter>();
            //将非自动生成字段筛选出来
            var list = model.All.FindAll(p => p.DataFieldType != DefaultValue.Autoincrement);
            StringBuilder sbName = new StringBuilder();
            StringBuilder sbValue = new StringBuilder();
            //自增长字段的处理
            var auto = GetAutoincrementInsertStr(model);
            sbName.Append(auto.Item1);
            sbValue.Append(auto.Item2);
            list.ForEach(f =>
            {
                //(string val,bool isParamter) = ValueMapping(f, ref parameters, "V_");
                if (f.Value != null)
                {
                    parameters.Add(GetPar(f, "V_"));
                    string paraName = pc("V_" + f.Name);
                    sbName.Append($" {nc(f.Name)},");
                    sbValue.Append($" {paraName},");
                }
            });
            var strSql = $" INSERT INTO {nc(model.TableName)} ({sbName.ToString().TrimEnd(',')}) VALUES ({sbValue.ToString().TrimEnd(',')})";
            return (strSql, parameters);
        }


        /// <summary>
        /// 按条件删除数据
        /// </summary>
        /// <param name="TableName"></param>
        /// <param name="Where"></param>
        /// <returns></returns>
        public virtual ValueTuple<string, List<DbParameter>> Del(string TableName, List<EntityProperty> Where)
        {
            (var whereStr, var wherePar) = GetEquationStr(Where, PrefixType.And);
            if (string.IsNullOrWhiteSpace(whereStr)) throw new Exception("禁止危险操作！如不传入条件将删除所有数据。");
            return ($" DELETE FROM {nc(TableName)} WHERE 1=1 {whereStr} ", wherePar);
        }
        /// <summary>
        /// 更新
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="model"></param>
        /// <returns></returns>
        public virtual ValueTuple<string, List<DbParameter>> Update(string TableName, List<EntityProperty> KeyValue, List<EntityProperty> Where, string other = default)
        {
            (var whereStr, var wherePar) = GetEquationStr(Where, PrefixType.And);
            if (!string.IsNullOrWhiteSpace(whereStr)) whereStr = "Where 1=1 " + whereStr;
            if (!string.IsNullOrWhiteSpace(other))
                whereStr = string.IsNullOrWhiteSpace(whereStr) ? $" Where 1=1 {other}" : $"{whereStr} {other}";
            (var kvStr, var kvPar) = GetEquationStr(KeyValue, PrefixType.Comma, "V_");
            return ($"UPDATE {nc(TableName)} SET {kvStr} {whereStr}", kvPar.Union(wherePar).ToList());
        }
        /// <summary>
        /// 按条件判断是否存在
        /// </summary>
        /// <param name="TableName"></param>
        /// <param name="Where"></param>
        /// <returns></returns>
        public virtual ValueTuple<string, List<DbParameter>> Exits(string TableName, List<EntityProperty> Where)
        {
            (var sql, var par) = GetEquationStr(Where, PrefixType.And);
            return ($"SELECT COUNT(1) FROM {nc(TableName)} WHERE  1=1 {sql} ", par);
        }
        /// <summary>
        /// 查找数据
        /// </summary>
        /// <param name="TableName"></param>
        /// <param name="where"></param>
        /// <param name="fields"></param>
        /// <returns></returns>
        public virtual ValueTuple<string, List<DbParameter>> Select(string TableName, List<EntityProperty> Name, List<EntityProperty> Where, string other = "")
        {
            (var sql, var par) = GetEquationStr(Where, PrefixType.And);
            return ($" SELECT {GetNameStr(Name)} FROM {nc(TableName)}  WHERE 1=1 {sql} {other}", par);
        }
        public virtual ValueTuple<string, List<DbParameter>> SelectCount(string TableName, List<EntityProperty> Where, string other)
        {
            (var sql, var par) = GetEquationStr(Where, PrefixType.And);
            return ($" SELECT COUNT(1) FROM {nc(TableName)}  WHERE 1=1 {sql} {other}", par);
        }
        public virtual string SelectCount(string sql)
        {
            return $" SELECT COUNT(1) FROM ({sql})t";
        }
        //附加order by 
        public virtual string AppendOrderBy(string sql, params ValueTuple<string, string>[] orderBy)
        {
            StringBuilder strBuild = new StringBuilder(sql);
            strBuild.Append(" ORDER BY ");
            orderBy.ToList().ForEach(col => strBuild.Append($"{nc(col.Item1)} {col.Item2},"));
            return strBuild.ToString().TrimEnd(',');
        }
        /// <summary>
        /// 返回表信息
        /// </summary>
        /// <param name="TableName"></param>
        /// <returns></returns>
        public string GetTableDes(string TableName)
        {
            return $"select * from  {nc(TableName)} where 1=2";
        }

        /// <summary>
        /// 获得表注释
        /// </summary>
        /// <param name="TableName"></param>
        /// <returns></returns>
        public abstract string GetColumnRemarks(string TableName);
        /// <summary>
        /// 获得所有表信息
        /// </summary>
        /// <returns></returns>
        public abstract string GetAllTableName();

        /// <summary>
        /// 根据表名获视图获取列名
        /// </summary>
        /// <param name="tableName">表名获视图名</param>
        /// <returns></returns>
        public abstract string GetColumnNameByTableName(string tableName);
        /// <summary>
        /// 获得视图信息(表名、字段、注释)
        /// </summary>
        /// <returns></returns>
        public abstract string GetAllViewName();
        #region 辅助拼装字符串
        /// <summary>
        /// NameConstructor 
        /// 有时字段名或表明无意中使用了关键字，执行SQL语句时会报错，在SQL Server Sqlite中用[]包裹即可，但在Oracle中需要用""包裹。
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public virtual string nc(string name)
        {
            if (string.IsNullOrEmpty(name) || name.Trim() == "*") return name;
            return $" [{name}] ";
        }
        /// <summary>
        /// 参数前缀
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public virtual string pc(string name)
        {
            return $"@{name}";
        }
        public virtual string Null { get { return "NULL"; } }
        /// <summary>
        /// 自动生成字段，默认不处理
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="model"></param>
        /// <returns></returns>
        public virtual ValueTuple<string, string> GetAutoincrementInsertStr<T>(EntityBean<T> model) where T : new()
        {
            return ("", "");
        }

        /// <summary>
        /// 按照参数拼装字段名
        /// </summary>
        /// <param name="lf"></param>
        /// <returns></returns>
        public virtual string GetNameStr(List<EntityProperty> lf)
        {
            StringBuilder sbName = new StringBuilder();
            lf.ForEach(f =>
            {
                sbName.Append(nc(f.Name) + ",");
            });
            return sbName.ToString().TrimEnd(',');
        }
        public virtual string GetOperatorStr(OperatorType operatorType)
        {
            switch (operatorType)
            {
                case OperatorType.Greater:
                    return ">";
                case OperatorType.GreaterEqual:
                    return ">=";
                case OperatorType.Less:
                    return "<";
                case OperatorType.LessEqual:
                    return "<=";
                case OperatorType.NotEqual:
                    return "!=";
                case OperatorType.Like:
                case OperatorType.LikeLeft:
                case OperatorType.LikeRight:
                    return "LIKE ";
                case OperatorType.NoLike:
                    return "NOT LIKE ";
                case OperatorType.Between:
                    return "BETWEEN ";
                case OperatorType.In:
                    return "IN ";
                case OperatorType.NotIn:
                    return "NOT IN ";
                case OperatorType.Equal:
                default:
                    return "=";
            }
        }

       

        /// <summary>
        /// 获得Where和赋值语句中的等式
        /// </summary>
        /// <param name="lf"></param>
        /// <returns></returns>
        public ValueTuple<string, List<DbParameter>> GetEquationStr(List<EntityProperty> lf, PrefixType prefixType = PrefixType.Null, string parPrefix = "")
        {
            if (null == lf || lf.Count < 1) return ("", null);
            string prefix = string.Empty;
            switch (prefixType)
            {
                case PrefixType.And:
                    prefix = " AND ";
                    break;
                case PrefixType.Comma:
                    prefix = ",";
                    break;
                default:
                    prefix = string.Empty;
                    break;
            }
            Dictionary<string, string> paramsDic = new Dictionary<string, string>();
            List<DbParameter> parameters = new List<DbParameter>();
            StringBuilder sbKey = new StringBuilder();
            lf.ForEach(f =>
            {
                //(string val,bool isParamter) = ValueMapping(f, ref parameters, parPrefix);
                parameters.Add(GetPar(f, parPrefix));
                string paraName = pc(parPrefix + f.Name);

                var vOperator = GetOperatorStr(f.Operator) ;
                if (f.Operator.Equals(OperatorType.GreaterEqual))
                {
                    sbKey.Append($"{prefix}{nc(f.Name)}{vOperator}{paraName + "X"}");
                }
                else if (f.Operator.Equals(OperatorType.In) || f.Operator.Equals(OperatorType.NotIn))
                {
                    string paramName = f.Name.Substring(0, f.Name.LastIndexOf("_IN"));
                    if (f.Name.EndsWith("_IN1"))
                    {
                        sbKey.Append($"{prefix}{nc(paramName)}{vOperator}{"(" + paraName + ")"}");
                        paramsDic.Add(paramName, paraName);
                    }
                    else
                    {
                        paramsDic[paramName] = paramsDic[paramName] + "," + paraName;
                    }
                }
                else
                {
                    sbKey.Append($"{prefix}{nc(f.Name)}{vOperator}{paraName}");
                }
                
            });
            string strSql = sbKey.ToString().Trim();
            foreach (var item in paramsDic)
            {
                //例 ：STATUS IN(@STATUS_IN1) => STATUS IN(@STATUS_IN1,@STATUS_IN2,@STATUS_IN3,@STATUS_IN4)
                strSql = strSql.Replace(pc(item.Key) + "_IN1", item.Value);
            }
            switch (prefixType)//移除前缀
            {
                case PrefixType.Comma:
                    strSql = strSql.TrimStart(',');
                    break;
                default:
                    break;
            }
            return (strSql.ToString(), parameters);
        }

        public virtual List<DbParameter> ConvertToParList(List<EntityProperty> lf)
        {
            return lf.Select(e => GetPar(e)).ToList();
        }

        /// <summary>
        /// 组织Parameter
        /// </summary>
        /// <typeparam name="Parameter"></typeparam>
        /// <param name="entityProperty"></param>
        /// <returns></returns>
        public virtual DbParameter GetPar(EntityProperty entityProperty, string parPrefix = "")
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

        /// <summary>
        /// 拼接sql WHERE 条件
        /// </summary>
        /// <param name="PARMS_WHERE"></param>
        /// <returns></returns>
        public string GetParamsWheres(params (string, OperatorType, object)[] PARMS_WHERE)
        {
            List<EntityProperty> Where = TntUtility.getParList(PARMS_WHERE);
            return GetEquationStr(Where, PrefixType.And).Item1;
        }

        #endregion



        #region 抽象方法 
        /// <summary>
        /// 获得自增长字段的ID
        /// </summary>
        /// <param name="TableName"></param>
        /// <returns></returns>
        public abstract string GetAutoincrementID(string TableName);
        /// <summary>
        /// 判断表是否存在, 不同数据库不同的语句, 需分别重载此方法编写Sql语句
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public abstract string ExitsTable(string tableName);
        /// <summary>
        /// 获取最新的N条记录
        /// </summary>
        /// <param name="TableName"></param>
        /// <param name="count"></param>
        /// <param name="Name"></param>
        /// <param name="Where"></param>
        /// <returns></returns>
        public abstract ValueTuple<string, List<DbParameter>> TopData(string TableName, int count, List<EntityProperty> Name, List<EntityProperty> Where, string other);
        /// <summary>
        /// 获取最新的N条记录
        /// </summary>
        /// <param name="count"></param>
        /// <param name="selectSql"></param>
        /// <returns></returns>
        public abstract string TopData(int count, string selectSql);
        /// <summary>
        /// 分页查询语句
        /// </summary>
        /// <param name="TableName"></param>
        /// <param name="page"></param>
        /// <param name="count"></param>
        /// <param name="Name"></param>
        /// <param name="Where"></param>
        /// <returns></returns>
        public abstract string SelectByPage(string selectSql, int page, int count);

        /// <summary>
        /// 拼接sql语句(Insert)
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="PARMS">参数(Key、Value)</param>
        /// <returns></returns>
        public abstract string GetSpliceInsertSql(string tableName, params (string, object)[] PARMS_WHERE);
        /// <summary>
        /// 拼接sql语句(Delete)
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="PARMS_WHERE">条件参数(Key、Value)</param>
        /// <returns></returns>
        public abstract string GetSpliceDeleteSql(string tableName, params (string, OperatorType, object)[] PARMS_WHERE);
        /// <summary>
        /// 拼接sql语句(Update)
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="PARMS_CONTENT">条件参数(Key、Value)</param>
        /// <param name="PARMS_WHERE">更新字段参数(Key、Value)</param>
        /// <returns></returns>
        public abstract string GetSpliceUpdateSql(string tableName, Dictionary<string, object> PARMS_CONTENT, params (string, OperatorType, object)[] PARMS_WHERE);

        /// <summary>
        /// 拼接sql语句(Select
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="cacheColumnName">redis字段</param>
        /// <param name="columnName">字段</param>
        /// <param name="PARMS_WHERE">条件</param>
        /// <returns></returns>
        public abstract string GetSpliceSelectSql(string tableName, string cacheColumnName, string columnName, params (string, OperatorType, object)[] PARMS_WHERE);

        /// <summary>
        /// 获取当前用户表信息(TabelName、ColumnName)
        /// </summary>
        /// <returns></returns>
        public abstract string GetAllTabelInfo();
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
        public abstract string GetSpliceSelectTopSql(string tableName, int topRows, string cacheColumnName, string columnName, params (string, object)[] PARMS_WHERE);
        /// <summary>
        /// 获取数据库当前时间
        /// </summary>
        /// <returns></returns>
        public abstract string GetDbCurDateTime();
        /// <summary>
        /// 建立存储过程 out 参数
        /// </summary>
        /// <param name="paramName"></param>
        /// <returns></returns>
        public abstract DbParameter CreateOutParamter(string paramName);

        #endregion
    }
}