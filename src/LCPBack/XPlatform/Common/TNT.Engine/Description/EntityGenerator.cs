using System.Collections.Generic;
using System.Text;
using TNT.Engine.Entity;

namespace TNT.Engine.Description
{
    public static class EntityGenerator
    {
        public static (string, string) GetEntityString(TableInfo tableInfo)
        {
            tableInfo.ClassName = ConvertString(tableInfo.TableName);
            string code = $@"using System;
using TNT.Engine.Entity;

namespace {tableInfo.Namespace}
{{
    [DataBase(""{tableInfo.ConnStrKey}"")]
    [TableName(""{tableInfo.TableName}"")]
    public class {tableInfo.ClassName}
    {{
{GetCol(tableInfo)} 
    }}
}}
";
            return (tableInfo.ClassName, code);

        }
        private static string GetCol(TableInfo tableInfo)
        {
            StringBuilder sb = new StringBuilder();
            foreach (Column col in tableInfo.Columns)
            {
                if (!string.IsNullOrWhiteSpace(col.Remarks))
                {
                    sb.AppendLine("        /// <summary>");
                    sb.AppendLine($"        /// {col.Remarks}");
                    sb.AppendLine("        /// <summary>");
                }
                if (col.IsPK) sb.AppendLine($"        [Key]");
                switch (col.DefValue)
                {
                    case DefaultValue.Autoincrement:
                        sb.AppendLine($"        [DefaultValue(DefaultValue.Autoincrement)]");
                        break;
                    default:
                        break;
                }
                if (col.AllowDBNull && col.ColType.IsValueType)
                {
                    sb.AppendLine($"        public {col.TypeName}? {col.ColumnName} {{ get; set; }}");
                }
                else sb.AppendLine($"        public {col.TypeName} {col.ColumnName} {{ get; set; }}");
            }
            return sb.ToString();
        }



        static char charSplit = '_';
        /// <summary>
        /// 小写转换为驼峰
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public static string ConvertString(string tb1)
        {
            StringBuilder sb = new StringBuilder();
            List<string> strArray = new List<string>(tb1.Split('_', '-'));
            foreach (string p in strArray)
            {
                if (p.Length >= 1)
                {
                    sb.Append(p.Substring(0, 1).ToUpper());
                    if (p.Length >= 2) sb.Append(p.Substring(1).ToLower());
                }

            }
            return sb.ToString();
        }
    }
}














