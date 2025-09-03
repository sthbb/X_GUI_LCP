using System;
using System.Text;
using TNT.Engine.Description;
using TNT.Engine.Entity;

namespace TNT.Engine.Dev.SqlStrComm
{
    public class DevSqlServerStr : DevCmdBase
    {
        public override string CreateTable<T>(EntityBean<T> model)
        {
            StringBuilder sbSql = new StringBuilder();
            StringBuilder keySql = new StringBuilder();
            sbSql.Append($"CREATE TABLE {nc(model.TableName)}(");
            model.All.ForEach(f =>
            {

                var valueType = GetTypeOnSql(f.PropertyType);
                //默认值设置
                string defaultValue = "";
                switch (f.DataFieldType)
                {
                    //自增长
                    case DefaultValue.Autoincrement:
                        defaultValue = " IDENTITY ";
                        valueType = "int";
                        break;
                    //当期时间
                    case DefaultValue.DateTimeDefaultNow:
                        defaultValue = " DEFAULT (getdate()) ";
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
                    //sbSql.Append($" PRIMARY KEY {defaultValue} NOT NULL ");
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
                sbSql.Append($" PRIMARY KEY({keySql.ToString().TrimEnd(',')}),");
            }
            return sbSql.ToString().TrimEnd(',') + ");";
        }



        public override string GetTypeOnSql(Type t)
        {
            var sqlType = "";
            var csType = t.ToString().ToUpper().
                Replace("SYSTEM.", "").
                Replace("NULLABLE`1", "").
                Replace("[","").
                Replace("]","");
            switch (csType)
            {
                case "BOOLEAN":
                    sqlType = "BIT";
                    break;
                case "BYTE":
                case "SBYTE":
                    sqlType = "TINYINT";
                    break;

                case "UINT32":
                case "UINT16":
                case "INT16":
                case "INT32":
                    sqlType = "INT";
                    break;
                case "INT64":
                case "LONG":
                    sqlType = "BIGINT";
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
                    sqlType = "DECIMAL(18,2)";
                    break;
                case "DATETIME":
                    sqlType = "DATETIME";
                    break;
                case "BYTE[]":
                    sqlType = "VARBINARY(500)";
                    break;
                case "CHAR":
                    sqlType = "CHAR";
                    break;
                case "GUID":
                    sqlType = "UNIQUEIDENTIFIER";
                    break;
                case "STRING":
                default:
                    sqlType = "NVARCHAR(50)";
                    break;
            }
            return sqlType;
        }

    }
}
