using System;
using System.Data;
using System.Data.Common;
using TNT.Engine.Entity;

namespace TNT.Engine.DataBaseComm
{
    public interface IDbHelper
    {
        /// <summary>
        /// 连接字符串
        /// </summary>
        string ConnectionStr { get; set; }
        /// <summary>
        /// 数据库类型
        /// </summary>
        TntDbType? DbType { get; set; }
        /// <summary>
        /// 返回数据库连接和事务
        /// </summary>
        /// <returns></returns>
        Tuple<DbConnection, DbTransaction> GetTransactionConnection();
        /// <summary>
        /// 执行SQL语句 返回受影响行数 [SELECT 不会返回影响行]
        /// </summary>
        /// <param name="cmd">SQL语句</param>
        /// <returns>返回受影响行数 [SELECT 不会返回影响行]</returns>
        int Execute(string cmd, params IDataParameter[] par);
        /// <summary>
        /// 执行事务相关Sql语句
        /// </summary>
        /// <param name="StrSql"></param>
        /// <param name="conn"></param>
        /// <param name="trans"></param>
        /// <returns></returns>
        int Execute(string StrSql, DbConnection conn, DbTransaction trans, params IDataParameter[] par);
        /// <summary>
        /// 执行SQL语句 返回第一行第一列值
        /// </summary>
        /// <param name="cmd">SQL语句</param>
        /// <returns>返回第一行第一列值</returns>
        object ExecuteScalar(string cmd, params IDataParameter[] par);
        T ExecuteScalar<T>(string cmd, params IDataParameter[] par);
        /// <summary>
        /// 执行匿名块
        /// </summary>
        /// <param name="cmd"></param>
        /// <param name="par"></param>
        /// <returns></returns>
        string ExecuteAnonymous(string cmd, string parOutName, string parStatusName, params IDataParameter[] par);
        /// <summary>
        /// 执行SQL语句 返回结果集
        /// </summary>
        /// <param name="cmd">SQL语句</param>
        /// <returns>返回DataSet数据集</returns> 
        DataTable GetDataTable(string cmd, params IDataParameter[] par);
        DataSet GetDataSet(string cmd, params IDataParameter[] par);
        DataTable GetTableDes(string cmd);
        bool IsConnected();
        /// <summary>
        /// 执行存储过程
        /// </summary>
        /// <param name="ProcedureName"></param>
        /// <param name="par"></param>
        /// <returns></returns>
        DbParameterCollection Procedure(string ProcedureName, params IDataParameter[] par);
        /// <summary>
        /// 执行存储过程,返回所有参数
        /// </summary>
        /// <param name="ProcedureName"></param>
        /// <param name="par"></param>
        /// <returns></returns>
        DataTable ProcedureRetParameter(string ProcedureName, params IDataParameter[] par);
        /// <summary>
        /// 执行存储过程,返回影响行数（ExecuteNonQuery 执行存储过程总是会返回-1，所以需增加返回执行影响行参数判断是否成功)
        /// </summary>
        /// <param name="ProcedureName"></param>
        /// <param name="par"></param>
        /// <returns></returns>
        int ProcedureRetNum(string ProcedureName, string retParamName,params IDataParameter[] par);
        
        /// <summary>
        /// 调用存储过程返回DataTable
        /// </summary>
        /// <param name="ProcedureName"></param>
        /// <param name="par"></param>
        /// <returns></returns>
        DataTable ProcedureRetDataTable(string ProcedureName, params IDataParameter[] par);
        /// <summary>
        /// 调用存储过程返回受影响的行数(ExecuteNonQuery 执行存储过程总是会返回-1，确认不会有问题可调用此方法)
        /// </summary>
        /// <param name="ProcedureName"></param>
        /// <param name="par"></param>
        /// <returns></returns>
        int ProcedureNonQuery(string ProcedureName, params IDataParameter[] par);
    }
}