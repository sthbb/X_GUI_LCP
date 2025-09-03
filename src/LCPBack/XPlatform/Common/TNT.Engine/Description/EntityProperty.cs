using System;
using System.Collections.Generic;
using System.Reflection;
using TNT.Engine.Entity;
using TNT.Engine.Utilities;

namespace TNT.Engine.Description
{
    public class EntityProperty
    {
        /// <summary>
        /// 值
        /// </summary>
        public object Value;
        /// <summary>
        /// 字段名称
        /// </summary>
        public string Name;
        /// <summary>
        /// 字段类型
        /// </summary>
        public Type PropertyType;
        /// <summary>
        /// 是否主键
        /// </summary>
        public bool IsKey;
        /// <summary>
        /// 是否非数据库表字段
        /// </summary>
        public bool IsNoField;
        /// <summary>
        /// 是否是自动生成的字段
        /// </summary>
        public DefaultValue DataFieldType;
        /// <summary>
        /// 字段属性
        /// </summary>
        public PropertyInfo propertyInfo;
        /// <summary>
        /// 用于组织查询语句时的运算符
        /// </summary>
        public OperatorType Operator = OperatorType.Equal;
        /// <summary>
        /// 是否为索引
        /// </summary>
        public bool IsIndex;
 
        public EntityProperty GetInfo(PropertyInfo pi, object entity)
        {
            propertyInfo = pi;
            Name = pi.Name;
            //判断字段是否包含key标记
            IsKey = pi.GetCustomAttributes(typeof(KeyAttribute), true).Length > 0;
            IsNoField = pi.GetCustomAttributes(typeof(NoFieldAttribute), true).Length > 0;
            //获得字段的特殊数据类型(Guid 自增长字段等)
            var dva = pi.GetCustomAttr<DefaultValueAttribute>(typeof(DefaultValueAttribute));
            DataFieldType = dva == null ? DefaultValue.Default : dva.Default;
            //字段类型
            PropertyType = pi.PropertyType;
            //字段值  
            Value = propertyInfo.GetValue(entity);
            //判断是否为索引字段
            IsIndex = pi.GetCustomAttributes(typeof(IsIndexAttribute), true).Length > 0;
            return this;
        }

        public EntityProperty GetInfo(Column col, object anonymousObj, Dictionary<string, string> colMatch = default, bool isInsert = false)
        {
            Name = col.ColumnName;
            IsKey = col.IsPK;
            IsNoField = false;
            DataFieldType = col.DefValue;
            PropertyType = col.ColType;
            if (colMatch != null && colMatch.TryGetValue(Name, out string oriName))
            {
                Value = anonymousObj.GetType().GetProperty(oriName).GetValue(anonymousObj);
            }
            else
            {
                Value = anonymousObj.GetType().GetProperty(Name)?.GetValue(anonymousObj);
            }
            if (isInsert)
            {
                if (DataFieldType == DefaultValue.DateTimeDefaultNow || DataFieldType == DefaultValue.AutoGuid)
                {
                    switch (Value)
                    {
                        case Guid guid when guid == default:
                            //自动生成的Guid在程序中生成
                            Value = Guid.NewGuid();
                            break;
                        case DateTime date when date <= default(DateTime):
                            //默认日期类型
                            Value = DateTime.Now;
                            break;
                        default:
                            break;
                    }
                }
            }
            //col.AllowDBNull && col.ColType.IsValueType 
            return this;

        }

    }
}
