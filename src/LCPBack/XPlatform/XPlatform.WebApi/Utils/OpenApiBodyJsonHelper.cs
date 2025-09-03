using Microsoft.OpenApi.Models;
using System.Text;

namespace XPlatform.WebApi.Utils
{
    public class OpenApiBodyJsonHelper
    {
        /// <summary>
        /// 生成请求体字符串
        /// </summary>
        /// <param name="properties"></param>
        /// <returns></returns>
        public static string GenerateJsonStr(IDictionary<string, OpenApiSchema> properties)
        {
            var jsonBuilder = new StringBuilder();
            jsonBuilder.Append('{');
            var i = 0;
            var lastPropertyIndex = properties.Count - 1;
            var beginStr = '\"';
            var endStr = '\"';
            var beginArrayStr = '[';
            var endArrayStr = ']';
            foreach (var property in properties)
            {
                var commaStr = ",";
                if (i == lastPropertyIndex)
                {
                    commaStr = string.Empty;
                }
                var value = property.Value;
                var valueType = value.Type;
                var valueFormat = value.Format;
                jsonBuilder.Append(beginStr);
                jsonBuilder.Append(property.Key);
                jsonBuilder.Append(endStr);
                jsonBuilder.Append(':');
                if (valueType == "array")
                {
                    jsonBuilder.Append(beginArrayStr);
                    var arrayValueType = value.Items.Type;
                    var arrayValueFormat = value.Items.Format;
                    AddJsonValue(jsonBuilder, beginStr, endStr, commaStr, arrayValueType, arrayValueFormat, value.Items, false);
                    jsonBuilder.Append(endArrayStr);
                    jsonBuilder.Append(commaStr);
                }
                else
                {

                    AddJsonValue(jsonBuilder, beginStr, endStr, commaStr, valueType, valueFormat, value, true);
                }
                i++;
            }
            jsonBuilder.Append('}');

            return jsonBuilder.ToString();
        }

        /// <summary>
        /// 新增json值
        /// </summary>
        /// <param name="jsonBuilder"></param>
        /// <param name="beginStr"></param>
        /// <param name="endStr"></param>
        /// <param name="commaStr"></param>
        /// <param name="value"></param>
        private static void AddStringValue(StringBuilder jsonBuilder, char beginStr, char endStr, string commaStr, object value, bool isAddCommaStr = true)

        {
            jsonBuilder.Append(beginStr);
            jsonBuilder.Append(value);
            jsonBuilder.Append(endStr);
            if (isAddCommaStr)
            {
                jsonBuilder.Append(commaStr);
            }

        }

        /// <summary>
        /// 添加bool和int值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="jsonBuilder"></param>
        /// <param name="commaStr"></param>
        /// <param name="value"></param>
        /// <param name="isAddCommaStr"></param>
        private static void AddBoolAndIntValue<T>(StringBuilder jsonBuilder, string commaStr, T value, bool isAddCommaStr = true)
            where T : struct
        {
            if (value is Boolean)
            {
                jsonBuilder.Append(value.ToString().ToLower());
            }
            else
            {
                jsonBuilder.Append(value);
            }
            
            if (isAddCommaStr)
            {
                jsonBuilder.Append(commaStr);
            }
        }

        /// <summary>
        /// 新增json值
        /// </summary>
        /// <param name="jsonBuilder"></param>
        /// <param name="beginStr"></param>
        /// <param name="endStr"></param>
        /// <param name="commaStr"></param>
        /// <param name="valueType"></param>
        /// <param name="valueFormat"></param>
        /// <param name="value"></param>
        /// <param name="isAddCommaStr"></param>
        private static void AddJsonValue(StringBuilder jsonBuilder, char beginStr, char endStr, string commaStr, string valueType, string valueFormat, OpenApiSchema value, bool isAddCommaStr = true)
        {
            if (valueType == "string")
            {
                if (valueFormat == null || valueFormat == "byte" || valueFormat == "password")
                {
                    AddStringValue(jsonBuilder, beginStr, endStr, commaStr, string.Empty, isAddCommaStr);
                }
                else if (valueFormat == CommonConstants.BINARY)
                {
                    AddStringValue(jsonBuilder, beginStr, endStr, commaStr, CommonConstants.BINARY, isAddCommaStr);
                }
                else if (valueFormat == "date")
                {
                    AddStringValue(jsonBuilder, beginStr, endStr, commaStr, DateTime.Now.ToString("yyyy-MM-dd"), isAddCommaStr);
                }
                else if (valueFormat == "date-time")
                {
                    AddStringValue(jsonBuilder, beginStr, endStr, commaStr, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), isAddCommaStr);
                }
            }
            else if (valueType == "integer" || valueType == "number")
            {
                AddBoolAndIntValue<int>(jsonBuilder, commaStr, 0, isAddCommaStr);

            }
            else if (valueType == "boolean")
            {
                AddBoolAndIntValue<bool>(jsonBuilder, commaStr, false, isAddCommaStr);
            }
            else if (valueType == "object")
            {
                jsonBuilder.Append(GenerateJsonStr(value.Properties));
                if (isAddCommaStr)
                {
                    jsonBuilder.Append(commaStr);
                }
            }
            else
            {
                throw new Exception("类型错误");
            }
        }
    }
}
