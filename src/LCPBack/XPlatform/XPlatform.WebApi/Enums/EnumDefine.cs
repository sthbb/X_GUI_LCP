namespace XPlatform.WebApi.Enums
{
    /// <summary>
    /// 业务状态码
    /// </summary>
    public enum BusinessCode
    {
        /// <summary>
        /// 正常
        /// </summary>
        Normal,

        /// <summary>
        /// 异常
        /// </summary>
        Expection,

        /// <summary>
        /// 业务异常
        /// </summary>
        BusinessException,
    }

    /// <summary>
    /// 操作事件
    /// </summary>
    public enum OperateEvent
    { 
        /// <summary>
        /// 创建
        /// </summary>
        Create,

        /// <summary>
        /// 修改
        /// </summary>
        Update,

        /// <summary>
        /// 删除
        /// </summary>
        Delete,
    }

    /// <summary>
    /// api新增方式
    /// </summary>
    public enum ApiAddMode { 
        /// <summary>
        /// OpenAPI3.0链接地址
        /// </summary>
        OpenApiLink,

        /// <summary>
        /// OpenAPI3.0文件
        /// </summary>
        OpenApiFile,

        /// <summary>
        /// 手动新增
        /// </summary>
        ManualAdd
    }

    /// <summary>
    /// 测试状态
    /// </summary>
    public enum TestStatus { 

        /// <summary>
        /// 未测试状态
        /// </summary>
        None,

        /// <summary>
        /// 成功
        /// </summary>
        Sucess,

        /// <summary>
        /// 警告
        /// </summary>
        Warning,

        /// <summary>
        /// 错误
        /// </summary>
        Error,
    }

    /// <summary>
    /// 选择类型
    /// </summary>
    public enum ChooseType { 
        /// <summary>
        /// 分组
        /// </summary>
        Group,

        /// <summary>
        /// 标签
        /// </summary>
        Tags,

        /// <summary>
        /// 接口
        /// </summary>
        Api
    }
}
