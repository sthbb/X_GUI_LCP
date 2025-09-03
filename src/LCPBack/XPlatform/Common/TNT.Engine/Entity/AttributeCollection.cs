using System;

namespace TNT.Engine.Entity
{
    /// <summary>
    /// 主键标识
    /// [Key]
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class KeyAttribute : Attribute { }

    /// <summary>
    /// 表名标识
    /// [TableName("Config")]
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public class TableNameAttribute : Attribute
    {
        public string TableName;
        public TableNameAttribute(string name)
        {
            TableName = name;
        }
    }

    /// <summary>
    /// 非数据库字段标识
    /// [NoField]
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class NoFieldAttribute : Attribute { }

    /// <summary>
    /// 设置字段类型
    /// Autoincrement字段需要2个条件
    /// 1.类型为Int64
    /// 2.只有一个主键
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class DefaultValueAttribute : Attribute
    {
        public DefaultValue Default;
        public DefaultValueAttribute(DefaultValue defaultValue)
        {
            Default = defaultValue;
        }
    }

    /// <summary>
    /// 数据库连接标签-与DataBaseConfig中的Name字段对应
    /// [DataBase("SQL_TD")]
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public class DataBaseAttribute : Attribute
    {
        public string ConfigName;
        public DataBaseAttribute(string configName)
        {
            ConfigName = configName;
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class IsIndexAttribute : Attribute { }




}
