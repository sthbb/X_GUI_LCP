namespace TNT.Engine.Entity
{
    /// <summary>
    /// 数据库类型
    /// </summary>
    public enum TntDbType
    {
        Null,
        ORACLE,
        SQLSERVER,
        SQLITE,
        //MYSQL,
        POSTGRE,
        GREENPLUM
    }
    /// <summary>
    /// 参数等式分隔符
    /// </summary>
    public enum PrefixType
    {
        /// <summary>
        /// 无
        /// </summary>
        Null,
        /// <summary>
        /// 逗号
        /// </summary>
        Comma,
        /// <summary>
        /// and
        /// </summary>
        And,
        /// <summary>
        ///  空格
        /// </summary>
        Space
    }
    public enum OperatorType
    {
        And,
        /// <summary>
        /// 大于
        /// </summary>
        Greater,
        /// <summary>
        /// 小于
        /// </summary>
        Less,
        /// <summary>
        /// 等于
        /// </summary>
        Equal,
        /// <summary>
        /// 大于等于
        /// </summary>
        GreaterEqual,
        /// <summary>
        /// 小于等于
        /// </summary>
        LessEqual,
        /// <summary>
        /// 不等于
        /// </summary>
        NotEqual,
        Like,
        LikeLeft,
        LikeRight,
        NoLike,
        /// <summary>
        /// Between ，传参时用(beginTimeStr,endTimeStr) 
        /// </summary>
        Between,
        /// <summary>
        /// IN ,传参时用LIST集合（List<string> or List<object>)
        /// </summary>
        In,
        /// <summary>
        /// NOT IN ,传参时用LIST集合
        /// </summary>
        NotIn
    }

    /// <summary>
    /// 字段类型
    /// </summary>
    public enum DefaultValue
    {
        Default,
        /// <summary>
        /// 自增长类型，一张表只应该有1个
        /// </summary>
        Autoincrement,
        /// <summary>
        /// 自动生成GUID
        /// </summary>
        AutoGuid,
        /// <summary>
        /// 自动设置默认时间
        /// </summary>
        DateTimeDefaultNow,
    }
    /// <summary>
    /// 存储过程类型
    /// </summary>
    public enum TransType
    {
        Null,
        Insert,
        Update,
        Delete
    }


    /// <summary>
    /// Update时使用
    /// 理论上主键不应该被修改，以防特例，这里提供修改主键，谨慎使用
    /// </summary>
    public enum GenParType
    {
        /// <summary>
        /// 主键 不能为空
        /// </summary>
        PK,
        /// <summary>
        /// 所有字段
        /// </summary>
        ALL,
        /// <summary>
        /// 除主键外的所有值，包括空值
        /// </summary>
        Other,
        /// <summary>
        ///  非空值
        /// </summary>
        AllWithOutNullAndDefault,
        /// <summary>
        /// 除主键外的非空值
        /// </summary>
        OtherWithOutNullAndDefault,

    }

    /// <summary>
    /// 表连接类型
    /// </summary>
    public enum JoinType
    {
        /// <summary>
        /// 内连接
        /// </summary>
        InnerJoin,
        /// <summary>
        /// 左外连接
        /// </summary>
        LeftJoin,
        /// <summary>
        /// 右外连接
        /// </summary>
        RightJoin,
        /// <summary>
        /// 全外连接
        /// </summary>
        FullJoin
    }
}
