using System;
using System.Collections.Generic;
using System.Text;
using TNT.Engine.Description;
using TNT.Engine.Entity;

namespace TNT.Engine.Dev.SqlStrComm
{
    public class DevSqliteStr : DevCmdBase
    {
        /// <summary>
        /// Sqlite创建表的Sql语句
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="model"></param>
        /// <returns></returns>
        public override string CreateTable<T>(EntityBean<T> model)
        {
            StringBuilder sbSql = new StringBuilder();
            StringBuilder indexSql = new StringBuilder();
            List<string> sbKey = new List<string>();
            bool iskeyFlag = false;
            sbSql.Append($"CREATE TABLE {model.TableName}(");
            model.All.ForEach(f =>
            {
                var valueType = GetTypeOnSql(f.PropertyType);
                //默认值设置
                string defaultValue = "";
                switch (f.DataFieldType)
                {
                    //自增长
                    case DefaultValue.Autoincrement:
                        if (f.IsKey)
                        {
                            if (model.PK.Count == 1)
                            {
                                defaultValue = " PRIMARY KEY AUTOINCREMENT ";
                                valueType = "INTEGER";
                            }
                            else throw new Exception("自增长字段不可用于组合主键");
                        }
                        break;
                    //当期时间
                    case DefaultValue.DateTimeDefaultNow:
                        defaultValue = " DEFAULT(STRFTIME('%Y-%m-%dT%H:%M:%f', 'NOW', 'LOCALTIME')) ";
                        break;
                    case DefaultValue.Default:
                    default:
                        break;
                }
                //字段名, 类型
                sbSql.Append($" [{f.Name}] {valueType} ");
                //主键
                if (f.IsKey)
                {
                    sbSql.Append($"{defaultValue} NOT NULL ");
                    sbKey.Add(f.Name);

                    if (f.DataFieldType != DefaultValue.Autoincrement)
                        iskeyFlag = true;
                }
                else
                {
                    sbSql.Append(defaultValue);
                }
                sbSql.Append(",");

                //增加索引
                if (f.IsIndex)
                {
                    indexSql.AppendLine($" CREATE INDEX {f.Name}_index ON {model.TableName}({f.Name} DESC);");
                }
            });

            if (iskeyFlag)
                sbSql.Append($"PRIMARY KEY({string.Join(",", sbKey.ToArray())}) ");

            return sbSql.ToString().TrimEnd(',') + ");" + indexSql;
        }

        /// <summary>
        /// 数据类型对照
        /// </summary>
        /// <param name="t"></param>
        /// <returns></returns>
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
                case "DECIMAL":
                case "DOUBLE":
                case "FLOAT":
                    sqlType = "REAL";
                    break;
                case "DATETIME":
                    sqlType = "DATETIME";
                    break;
                case "SHORT":
                case "INT16":
                case "INT32":
                case "UINT":
                case "UINT16":
                case "UINT32":
                case "BOOLEAN":
                    sqlType = "INT";
                    break;
                case "BYTE[]":
                    sqlType = "BLOB";
                    break;
                case "INT64":
                case "UINT64":
                    sqlType = "INTEGER";
                    break;
                case "GUID":
                case "STRING":
                default:
                    sqlType = "STRING";
                    break;
            }
            return sqlType;

        }




    }
}
