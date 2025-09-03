using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SharpYaml.Tokens;
using System.Text.Json.Nodes;
using XPlatform.WebApi.Enums;

namespace XPlatform.WebApi.Utils
{
    public class JsonHelper
    {
        /// <summary>
        /// 根据json获取json对应的基本结构
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="sourceToken"></param>
        public static void GetJsonStr(JsonWriter writer, JToken sourceToken)
        {
            writer.Formatting = Formatting.Indented;
            //判断来源token的类型
            var sourceTokenType = sourceToken.Type;
            if (sourceToken.Type.Equals(JTokenType.String))
            {
                writer.WriteValue("");
            }
            if (sourceToken.Type.Equals(JTokenType.Integer))
            {
                writer.WriteValue("0");
            }
            if (sourceToken.Type.Equals(JTokenType.Float))
            {
                writer.WriteValue("0.0");
            }
            if (sourceToken.Type.Equals(JTokenType.Date))
            {
                writer.WriteValue(DateTime.Now.ToString());
            }
            if (sourceToken.Type.Equals(JTokenType.Boolean))
            {
                writer.WriteValue(false);
            }
            //数组类型
            if (sourceTokenType.Equals(JTokenType.Array))
            {
                writer.WriteStartArray();
                if (sourceToken.First != null)
                {
                    GetJsonStr(writer, sourceToken.First);
                }
                writer.WriteEndArray();
            }
            //对象类型
            if (sourceToken.Type.Equals(JTokenType.Object))
            {
                writer.WriteStartObject();
                //循环属性
                foreach (var token in sourceToken)
                {
                    if (token.Type.Equals(JTokenType.Property))
                    {
                        var path = token.Path;
                        var name = path.Substring(path.LastIndexOf('.') + 1);
                        writer.WritePropertyName(name);
                        if (token.First != null)
                        {
                            GetJsonStr(writer, token.First);
                        }
                        
                    }
                }
                writer.WriteEndObject();
            }
        }

        /// <summary>
        /// 根据multipart/form-data返回的json获取表单参数对应的定制化数组json格式
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="sourceToken"></param>
        public static void GetMultipartFormDataJsonStr(JsonWriter writer, JToken sourceToken)
        {
            writer.Formatting = Formatting.Indented;
            //判断来源token的类型
            var sourceTokenType = sourceToken.Type;
            if (sourceToken.Type.Equals(JTokenType.String)&& sourceToken.Value<string>() == CommonConstants.BINARY)
            {
                writer.WriteValue(CommonConstants.FORM_DATA_FILE);
            }
            //数组类型
            else if (sourceTokenType.Equals(JTokenType.Array))
            {
                if (sourceToken.First != null)
                {
                    //如果是数组则要判断下面是否是对象，如果是对象则要考虑怎么取第一个
                    //writer.WriteStartArray();
                    GetMultipartFormDataJsonStr(writer, sourceToken.First);
                    //writer.WriteEndArray();
                }
            }
            //对象类型
            else if (sourceToken.Type.Equals(JTokenType.Object))
            {
                //循环属性
                foreach (var token in sourceToken)
                {
                    var tokenFirst=token.First;
                    //如果数组元素是对象则直接处理数组对象
                    if (tokenFirst != null && tokenFirst.Type.Equals(JTokenType.Array))
                    {
                        var arrTokenFirst = tokenFirst.First;
                        if (arrTokenFirst != null && arrTokenFirst.Type.Equals(JTokenType.Object))
                        {
                            GetMultipartFormDataJsonStr(writer, arrTokenFirst);
                        }
                        else
                        {
                            writeProperty(token, writer, tokenFirst);
                        }
                    }
                    else
                    {
                        writeProperty(token, writer, tokenFirst);
                    }
                }

            }
            else
            {
                writer.WriteValue(CommonConstants.FORM_DATA_TEXT);
            }
        }

        /// <summary>
        /// 写属性
        /// </summary>
        /// <param name="token"></param>
        /// <param name="writer"></param>
        /// <param name="tokenFirst"></param>
        private static void writeProperty(JToken token, JsonWriter writer,JToken tokenFirst)
        {
            var name = token.Path.Replace("['", "").Replace("']", "");
            writer.WriteStartObject();
            writer.WritePropertyName(CommonConstants.FORM_DATA_PARA_NAME);
            writer.WriteValue(name);
            writer.WritePropertyName(CommonConstants.FORM_DATA_PARA_TYPE);
            if (tokenFirst != null)
            {
                GetMultipartFormDataJsonStr(writer, tokenFirst);
            }
            writer.WriteEndObject();
        }
    }
}
