using System;
using System.Text;
using TNT.Engine.Description;
using TNT.Engine.Entity;

namespace TNT.Engine.Dev.SqlStrComm
{
    public class DevOracleStr : DevCmdBase
    {
        public override string CreateTable<T>(EntityBean<T> model)
        {
            StringBuilder sbSql = new StringBuilder();
            StringBuilder sbOtherSql = new StringBuilder();
            StringBuilder keySql = new StringBuilder();
            sbSql.Append($"CREATE TABLE {nc(model.TableName)} (");
            model.All.ForEach(f =>
            {
                var valueType = GetTypeOnSql(f.PropertyType);
                //默认值设置
                string defaultValue = "";
                switch (f.DataFieldType)
                {
                    //自增长
                    /*Oracle11以下的数据库中使用sequence做自增长字段， 多用触发器来做自动插入，
                     * 12C以上自带自增字段，向下不兼容，视具体情况而定。
                     * */
                    case DefaultValue.Autoincrement:
                        sbOtherSql.Append($"CREATE sequence  {model.TableName}_SEQ  nocycle  nocache  noorder");
                        break;
                    //当期时间
                    case DefaultValue.DateTimeDefaultNow:
                        defaultValue = " DEFAULT SYSDATE ";
                        break;
                    //数据库自带的newid有很大的局限性。统一使用C#生成的GUID
                    //case DefaultValue.AutoGuid:
                    //    defaultValue = "  DEFAULT (newid()) ";
                    //    valueType = "uniqueidentifier";
                    //    break;
                    case DefaultValue.Default:
                    default:
                        break;
                }
                //字段名, 类型
                sbSql.Append($" {nc(f.Name)} {valueType} ");
                //主键
                if (f.IsKey)
                {
                    //sbSql.Append($" PRIMARY KEY {defaultValue} NOT NULL ");//此用法不能添加多主键
                    sbSql.Append($" {defaultValue} NOT NULL ");
                    keySql.Append($" {nc(f.Name)},");
                }
                else
                {
                    sbSql.Append(defaultValue + " NULL ");
                }
                sbSql.Append(",");
            });
            if (keySql.Length > 0)
            {
                sbSql.Append($"CONSTRAINT {model.TableName}_PK PRIMARY KEY({keySql.ToString().TrimEnd(',')}),");
            }
            return MultipleSql(sbSql.ToString().TrimEnd(',') + ")", sbOtherSql.ToString().Trim());
        }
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

        public override string nc(string name)
        {
            return $" \"{name}\" ";
        }

        public override string GetTypeOnSql(Type t)
        {
            var sqlType = "";
            var csType = t.ToString().ToUpper().
                Replace("SYSTEM.", "").
                Replace("NULLABLE`1", "").
                Replace("[", "").
                Replace("]", "");
            switch (csType)
            {
                case "BOOLEAN":
                    sqlType = "NUMBER(1)";
                    break;
                case "BYTE":
                case "SBYTE":
                    sqlType = "NUMBER(3,0)";
                    break;

                case "UINT32":
                case "UINT16":
                case "INT16":
                case "INT32":
                    sqlType = "NUMBER(5,0)";
                    break;
                case "INT64":
                case "LONG":
                    sqlType = "NUMBER(19,0)";
                    break;
                case "SINGLE":
                case "FLOAT":
                case "UINT64":
                    sqlType = "REAL";
                    break;
                case "DOUBLE":
                    sqlType = "FLOAT";
                    break;
                case "DECIMAL":
                    sqlType = "NUMBER(18,2)";
                    break;
                case "DATETIME":
                    sqlType = "DATE";
                    break;
                case "BYTE[]":
                    sqlType = "BLOB";
                    break;
                case "CHAR":
                    sqlType = "CHAR";
                    break;
                case "GUID":
                    sqlType = "CHAR(38)";
                    break;
                case "STRING":
                default:
                    sqlType = "VARCHAR2(50)";
                    break;
            }
            return sqlType;
        }


    }
}
