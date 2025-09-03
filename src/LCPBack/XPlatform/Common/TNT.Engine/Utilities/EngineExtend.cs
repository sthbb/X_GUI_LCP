using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Reflection;
namespace TNT.Engine.Utilities
{
    public static class EngineExtend
    {
        public static T GetCustomAttr<T>(this MemberInfo type, Type attributeType) where T : Attribute
        {
            var attributes = type.GetCustomAttributes(attributeType, true);
            return attributes.FirstOrDefault() as T;
        }
        /// <summary>
        /// 泛型类型转换
        /// </summary>
        /// <typeparam name="T">要转换的基础类型</typeparam>
        /// <param name="val">要转换的值</param>
        /// <param name="def">转换失败返回的默认值</param>
        /// <returns></returns>
        public static T ConvertType<T>(this object val, T def = default(T))
        {
            if (val == null) return def;//返回类型的默认值
            Type tp = typeof(T);
            //泛型Nullable判断，取其中的类型
            if (tp.IsGenericType)
            {
                tp = tp.GetGenericArguments()[0];
            }
            //string直接返回转换
            if (tp.Name.ToLower() == "string")
            {
                return (T)val;
            }

            //反射获取TryParse方法
            var TryParse = tp.GetMethod("TryParse", BindingFlags.Public | BindingFlags.Static, Type.DefaultBinder,
                                            new Type[] { typeof(string), tp.MakeByRefType() },
                                            new ParameterModifier[] { new ParameterModifier(2) });
            var parameters = new object[] { val.ToString(), Activator.CreateInstance(tp) };
            bool success = (bool)TryParse.Invoke(null, parameters);
            //成功返回转换后的值，否则返回类型的默认值
            if (success)
            {
                return (T)parameters[1];
            }
            return def;
        }




        /// <summary>
        /// 获得DataTable中第一条数据的Model
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static T GetTopModel<T>(this DataTable dt) where T : new()
        {
            if (dt?.Rows.Count > 0)
            {
                return dt.Rows[0].ToPropertyModel<T>(dt.Columns, new T());
            }
            else return default(T);
        }
        /// <summary>
        /// 将一行DataRow变为一个Model
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dr"></param>
        /// <param name="Columns"></param>
        /// <returns></returns>
        public static T ToPropertyModel<T>(this DataRow dr, DataColumnCollection Columns, T temp)
        {
            foreach (DataColumn dc in Columns)
            {
                if (dr[dc.ColumnName] != DBNull.Value)
                {
                    var value = dr[dc.ColumnName];
                    SetValue(temp, dc.ColumnName, value);
                }
            }
            return temp;
        }
        /// <summary>
        /// 通过反射设置字段的值
        /// </summary>
        /// <param name="model"></param>
        /// <param name="fieldName"></param>
        /// <param name="val"></param>
        public static void SetValue(object model, string fieldName, object val)
        {
            var property = model.GetType().GetProperty(fieldName);
            object value = null;
            if (val?.ToString().Trim() != "")
            {
                switch (property.PropertyType.Name)
                {
                    case "Guid":
                        value = new Guid(val.ToString());
                        break;
                    case "TimeSpan":
                        value = TimeSpan.Parse(val.ToString());
                        break;
                    default:
                        if (!property.PropertyType.IsGenericType)
                        {
                            //如果是枚举型
                            if (property.PropertyType.BaseType == typeof(Enum))
                            {
                                value = Enum.Parse(property.PropertyType, val.ToString());
                            }
                            else value = Convert.ChangeType(val, property.PropertyType);
                        }
                        else
                        {
                            Type genericTypeDefinition = property.PropertyType.GetGenericTypeDefinition();
                            if (genericTypeDefinition == typeof(Nullable<>))
                            {
                                value = Convert.ChangeType(val, Nullable.GetUnderlyingType(property.PropertyType));
                            }
                        }
                        break;
                }
            }
            property.SetValue(model, value, null);
        }
        /// <summary>
        /// 通过名称获得Enum
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="Name"></param>
        /// <returns></returns>
        public static T GetEnum<T>(this string Name) where T : struct
        {
            if (Enum.TryParse<T>(Name, out T enu))
            {
                return enu;
            }
            else throw new Exception($"{Name} 不存在于枚举类型中");
        }

        public static List<dynamic> ToList(this DataTable dataTable, bool isDispose = true)
        {
            if (dataTable == null)
            {
                throw new ArgumentNullException(nameof(DataTable));
            }
            var result = new List<dynamic>();
            foreach (DataRow dr in dataTable.Rows)
            {
                var model = new ExpandoObject();
                foreach (DataColumn dc in dataTable.Columns)
                {
                    if (dr[dc] == DBNull.Value)
                    {
                        model.TryAdd(dc.ColumnName, null);
                    }
                    else
                    {
                        model.TryAdd(dc.ColumnName, dr[dc]);
                    }
                }
                result.Add(model);
            }
            if (isDispose)
            {
                dataTable.Dispose();
            }
            return result;
        }

        /// <summary>
        /// 将DataTable转化为List
        /// </summary>
        /// <typeparam name="T">要转化的类型</typeparam>
        /// <param name="dataTable">元参数</param>
        /// <param name="isDispose">是否在转化完后释放DataTable，默认为True</param>
        /// <exception cref="System.ArgumentNullException"></exception>
        /// <returns></returns>
        public static List<T> ToList<T>(this DataTable dataTable, bool isDispose = true) where T : new()
        {
            if (dataTable == null)
            {
                throw new ArgumentNullException(nameof(dataTable));
            }
            var result = new List<T>();
            var properties = typeof(T).GetProperties();
            foreach (DataRow dr in dataTable.Rows)
            {
                var t = new T();
                foreach (PropertyInfo propertyInfo in properties)
                {
                    if (dataTable.Columns[propertyInfo.Name] != null)
                    {
                        SetPropertyValue(propertyInfo, t, dr[propertyInfo.Name]);
                    }
                }
                result.Add(t);
            }
            if (isDispose)
            {
                dataTable.Dispose();
            }
            return result;
        }

        public static T To<T>(this DataTable dataTable, int rowIndex = 0, bool isDispose = true) where T : new()
        {
            if (dataTable == null)
            {
                throw new ArgumentNullException(nameof(dataTable));
            }
            if (dataTable.Rows.Count < rowIndex + 1)
            {
                return default;
            }
            var properties = typeof(T).GetProperties();
            var t = new T();
            var dr = dataTable.Rows[rowIndex];
            foreach (PropertyInfo propertyInfo in properties)
            {
                if (dataTable.Columns[propertyInfo.Name] != null)
                {
                    SetPropertyValue(propertyInfo, t, dr[propertyInfo.Name]);
                }
            }
            if (isDispose)
            {
                dataTable.Dispose();
            }
            return t;
        }


        private static void SetPropertyValue(PropertyInfo propertyInfo, object source, object value, params object[] index)
        {
            if (value == null || value == DBNull.Value)
            {
                return;
            }
            if (propertyInfo.PropertyType.IsGenericType && propertyInfo.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                propertyInfo.SetValue(source, Convert.ChangeType(value, propertyInfo.PropertyType.GetGenericArguments()[0]), index);
                return;
            }
            if (propertyInfo.PropertyType.IsEnum)
            {
                propertyInfo.SetValue(source, Enum.Parse(propertyInfo.PropertyType, value.ToString()), index);
                return;
            }
            propertyInfo.SetValue(source, Convert.ChangeType(value, propertyInfo.PropertyType), index);
        }
    }
}
