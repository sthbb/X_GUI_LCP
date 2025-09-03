using System;
using System.Collections.Generic;
using System.Reflection;
using TNT.Engine.Description;
using TNT.Engine.Entity;

namespace TNT.Engine.Utilities
{
    public static class TntUtility
    {
        //基本思想是：一个对象所占据的内存空间，取决于它的实例字段（包括继承树上的私有实例字段）
        public static T DeepClone<T>(T obj) where T : class
        {
            //System.String类型似乎比较特殊，复制它的所有字段，并不能复制它本身
            //不过由于System.String的不可变性，即使指向同一对象，也无所谓
            //而且.NET里本来就用字符串池来维持
            if (obj == null || obj.GetType() == typeof(string))
                return obj;
            object newObj = null;
            try
            {
                //尝试调用默认构造函数
                newObj = Activator.CreateInstance(obj.GetType());
            }
            catch
            {
                //失败的话，只好枚举构造函数了
                foreach (ConstructorInfo ci in obj.GetType().GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                {
                    try
                    {
                        ParameterInfo[] pis = ci.GetParameters();
                        object[] objs = new object[pis.Length];
                        for (int i = 0; i < pis.Length; i++)
                        {
                            if (pis[i].ParameterType.IsValueType)
                                objs[i] = Activator.CreateInstance(pis[i].ParameterType);
                            else
                                //参数类型可能是抽象类或接口，难以实例化
                                //我能想到的就是枚举应用程序域里的程序集，找到实现了该抽象类或接口的类
                                //但显然过于复杂了
                                objs[i] = null;
                        }
                        newObj = ci.Invoke(objs);
                        //无论调用哪个构造函数，只要成功就行了
                        break;
                    }
                    catch
                    {
                    }
                }
            }
            foreach (FieldInfo fi in obj.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
            {
                if (fi.FieldType.IsValueType || fi.FieldType == typeof(string))
                    fi.SetValue(newObj, fi.GetValue(obj));
                else
                    fi.SetValue(newObj, DeepClone(fi.GetValue(obj)));
            }
            //基类的私有实例字段在子类里检索不到，但它仍占据子类对象的内存空间
            Deep(newObj, obj);
            return (T)newObj;
        }

        //克隆继承树上的私有实例字段
        static void Deep(object newObj, object obj)
        {
            for (Type father = newObj.GetType().BaseType; father != typeof(object); father = father.BaseType)
            {
                foreach (FieldInfo fi in father.GetFields(BindingFlags.NonPublic | BindingFlags.Instance))
                {
                    //只需要处理私有字段，因为非私有成员已经在子类处理过了
                    if (fi.IsPrivate)
                    {
                        if (fi.FieldType.IsValueType || fi.FieldType == typeof(string))
                        {
                            fi.SetValue(newObj, fi.GetValue(obj));
                        }
                        else
                        {
                            fi.SetValue(newObj, DeepClone(fi.GetValue(obj)));
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 组织Select中查询的字段列表
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="bean"></param>
        /// <param name="Name"></param>
        /// <returns></returns>
        public static List<EntityProperty> getNameList<T>(EntityBean<T> bean, List<string> Name) where T : new()
        {
            List<EntityProperty> nameList;
            if (null == Name || Name.Count < 1) nameList = bean.All;
            else
            {
                nameList = new List<EntityProperty>();
                foreach (var kv in Name)
                {
                    if (kv.Contains(',') || kv.Contains(';') || kv.Contains('\'') || kv.Contains('*')) throw new Exception("字段名中包含非法字符，请检查！");
                    nameList.Add(new EntityProperty() { Name = kv });
                }
            }
            return nameList;
        }

        /// <summary>
        /// 获得默认等号的参数列表
        /// </summary>
        /// <param name="vtWhere"></param>
        /// <returns></returns>
        public static ValueTuple<string, OperatorType, object>[] getEqualPar(params ValueTuple<string, object>[] vtWhere)
        {
            List<ValueTuple<string, OperatorType, object>> tWhere = new List<(string, OperatorType, object)>();
            if (vtWhere != null)
            {
                foreach (var p in vtWhere)
                {
                    tWhere.Add((p.Item1, OperatorType.Equal, p.Item2));
                }
            }
            return tWhere.ToArray();
        }


        /// <summary>
        /// 组织条件，默认条件为PK
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="bean"></param>
        /// <param name="vtWhere"></param>
        /// <returns></returns>
        public static List<EntityProperty> getParList(params ValueTuple<string, object>[] vtWhere)
        {
            return getParList(getEqualPar(vtWhere));
        }
        public static List<EntityProperty> getParList(params ValueTuple<string, OperatorType, object>[] vtWhere)
        {
            List<EntityProperty> Where = new List<EntityProperty>();
            if (vtWhere != null)
            {
                foreach (var kv in vtWhere)
                {
                    if (kv.Item1.Contains(',') || kv.Item1.Contains(';') || kv.Item1.Contains('\'') || kv.Item1.Contains('*')) throw new Exception("字段名中包含非法字符，请检查！");
                    {
                        if (OperatorType.Between.Equals(kv.Item2))
                        {
                            (object begin,object end) = TransObjToVulueTuple(kv.Item3);
                            if((begin is string) && DatetimeSaveType.IsDateToDate() && DateTime.TryParse(begin.ToString(), out DateTime startTime) && DateTime.TryParse(end.ToString(), out DateTime endTime))
                            {
                                Where.Add(new EntityProperty() { Name = kv.Item1, Operator = OperatorType.GreaterEqual, Value = startTime });
                                Where.Add(new EntityProperty() { Name = kv.Item1, Operator = OperatorType.LessEqual, Value = endTime });
                            }
                            else
                            {
                                Where.Add(new EntityProperty() { Name = kv.Item1, Operator = OperatorType.GreaterEqual, Value = begin });
                                Where.Add(new EntityProperty() { Name = kv.Item1, Operator = OperatorType.LessEqual, Value = end });
                            }     
                        }
                        else if (OperatorType.In.Equals(kv.Item2) || OperatorType.NotIn.Equals(kv.Item2))
                        {
                            List<object> listObj = null;
                            List<string> listStr = null;//保留旧的传参方式
                            int count = 0;
                            try
                            {
                                listObj = (List<object>)kv.Item3;
                                count = listObj.Count;
                            }
                            catch(Exception ex)
                            {
                                listStr = (List<string>)kv.Item3;
                                count = listStr.Count;
                            }
                            for (int i = 0; i < count; i++) // in 条件不能拼接，in里面的每一项都需要用一个参数表示
                            {
                                Where.Add(new EntityProperty() { Name = $"{kv.Item1}_IN{(i + 1)}", Operator = kv.Item2, Value = (listObj==null?listStr[i]:listObj[i]) });
                            }
                        }
                        else
                        {
                            Where.Add(new EntityProperty() { Name = kv.Item1, Operator = kv.Item2, Value = kv.Item3 });
                        }
                    }
                }
            }
            return Where;
        }

        private static (object,object) TransObjToVulueTuple(object data)
        {
            switch (data)
            {
                case ValueTuple<DateTime, DateTime> item:
                    return (item.Item1, item.Item2);
                    break;
                case ValueTuple<string, string> item:
                    return (item.Item1, item.Item2);
                    break;
                case ValueTuple<int, int> item:
                    return (item.Item1, item.Item2);
                    break;
                case ValueTuple<float, float> item:
                    return (item.Item1, item.Item2);
                    break;
                case ValueTuple<double, double> item:
                    return (item.Item1, item.Item2);
                    break;
                default:
                    break;
            }
            return (ValueTuple<object, object>)data;//不是这些传参类型会报异常
        }

        public static object GetVal<T>(T entity, string name)
        {
            var eType = entity.GetType();
            var Pro = eType.GetProperty(name);
            return Pro.GetValue(entity, null);
        }
        /// <summary>
        /// 将Model 转换成 ValueTuple 数组 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="model"></param>
        /// <param name="ignoreDefaultVal">忽略默认值， 注意bool int 类型的处理</param>
        /// <param name="withProperties">包含属性  带有get set</param>
        /// <param name="withFields">包含字段 不带get set</param>
        /// <returns></returns>
        public static ValueTuple<string, object>[] ModelToValueTuple<T>(T model, bool ignoreDefaultVal = false, bool withProperties = true, bool withFields = false)
        {
            List<ValueTuple<string, object>> tmp = new List<(string, object)>();
            var eType = model.GetType();
            if (withProperties)
            {
                var PropertiesAll = eType.GetProperties();
                foreach (PropertyInfo pi in PropertiesAll)
                {
                    var val = pi.GetValue(model);
                    if (ignoreDefaultVal && val == default) continue;
                    tmp.Add((pi.Name, val));
                }
            }
            if (withFields)
            {
                var FieldsAll = eType.GetFields();
                foreach (FieldInfo fi in FieldsAll)
                {
                    var val = fi.GetValue(model);
                    if (ignoreDefaultVal && val == default) continue;
                    tmp.Add((fi.Name, val));
                }
            }
            return tmp.ToArray();
        }

        /// <summary>
        /// 将ValueTuple 数组 转换成 Dictionary对象
        /// </summary> 
        /// <param name="vtArr"></param> 
        /// <returns></returns>
        public static Dictionary<string, object> ValueTupleToDictionary(params ValueTuple<string, object>[] vtArr)
        {
            Dictionary<string, object> dict = new Dictionary<string, object>();
            foreach (ValueTuple<string, object> arr in vtArr)
            {
                dict.Add(arr.Item1, arr.Item2);
            }
            return dict;
        }

        /// <summary>
        /// 将Dictionary对象 转换成 ValueTuple 数组
        /// </summary> 
        /// <param name="vtDict"></param> 
        /// <returns></returns>
        public static ValueTuple<string, object>[] DictionaryToValueTuple(Dictionary<string, object> vtDict)
        {
            List<ValueTuple<string, object>> tmp = new List<(string, object)>();
            foreach (String key in vtDict.Keys)
            {
                tmp.Add((key, vtDict[key]));
            }
            return tmp.ToArray();
        }

        /// <summary>
        /// 将普通数组arr 转换成 ValueTuple 数组 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="model"></param>
        /// <param name="ignoreDefaultVal">忽略默认值， 注意bool int 类型的处理</param>
        /// <param name="withProperties">包含属性  带有get set</param>
        /// <param name="withFields">包含字段 不带get set</param>
        /// <returns></returns>
        public static ValueTuple<string, object>[] ArrayToValueTuple<T>(T model, bool ignoreDefaultVal = false, bool withProperties = true, bool withFields = false)
        {
            List<ValueTuple<string, object>> tmp = new List<(string, object)>();
            var eType = model.GetType();
            if (withProperties)
            {
                var PropertiesAll = eType.GetProperties();
                foreach (PropertyInfo pi in PropertiesAll)
                {
                    var val = pi.GetValue(model);
                    if (ignoreDefaultVal && val == default) continue;
                    tmp.Add((pi.Name, val));
                }
            }
            if (withFields)
            {
                var FieldsAll = eType.GetFields();
                foreach (FieldInfo fi in FieldsAll)
                {
                    var val = fi.GetValue(model);
                    if (ignoreDefaultVal && val == default) continue;
                    tmp.Add((fi.Name, val));
                }
            }
            return tmp.ToArray();
        }

        /// <summary>
        /// 生成随机字符串 
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public static string GetRandomString(int length)
        {
            byte[] b = new byte[4];
            new System.Security.Cryptography.RNGCryptoServiceProvider().GetBytes(b);
            Random r = new Random(BitConverter.ToInt32(b, 0));
            string s = "";
            string str = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
            for (int i = 0; i < length; i++)
            {
                s += str.Substring(r.Next(0, str.Length - 1), 1);
            }
            return s;
        }

    }
}
