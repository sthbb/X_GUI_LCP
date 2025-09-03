using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TNT.Engine.WebQuery.Model
{
    public enum RequestType
    {
        /// <summary>
        /// 集合
        /// </summary>
        DataTable,
        /// <summary>
        /// 分页集合
        /// </summary>
        DataTableByPage,
        /// <summary>
        /// 单值类型
        /// </summary>
        ExecuteScalar,
        /// <summary>
        /// 返回影响行数
        /// </summary>
        Execute,
        /// <summary>
        /// 存储过程返回参数
        /// </summary>
        ProcedureReturnPar,
        /// <summary>
        /// 存储过程返回影响行
        /// </summary>
        ProcedureReturnNum,
        /// <summary>
        /// 存储过程查询
        /// </summary>
        ProcedureDataTable,
        /// <summary>
        /// 存储过程查询
        /// </summary>
        ProcedureNonQuery,
    }

    public enum StatusCode
    {
        OK = 200,
        NoData = 201,
        CacheData = 300,
        BadRequest = 400,
        RequestTypeError = 401,
        ParparameterError = 402,
        NotFoundQuery = 404,
        ServerError = 500,
        TimeOut = 504
    }
}
