using Microsoft.Extensions.Options;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using System.Data;
using TNT.Engine.Utilities;
using TNT.Engine.WebQuery.Model;

namespace TNT.Engine.WebQuery
{
    public class WebQueryCenter:WebQueryBase
    {
        public WebQueryCenter(Basic basic,IOptions<AppSettings> options):base(basic,options)
        {
           
        }

        #region 设置公用连接数据库Key 及 系统名

        /// <summary>
        /// 如果不是默认的连接数据库（options.Value.ConnStr.DataBase.Key），此方法可设置新的连接key
        /// </summary>
        /// <param name="dbkey"></param>
        public void SetConnDbKey(string dbkey)
        {
            _dbKey = dbkey;
            _dbType = tnt.GetBean(_dbKey)?.DbType.ToString() ?? "";
        }
        /// <summary>
        /// 设置访问WebQuery的所属系统名(区分系统)
        /// </summary>
        /// <param name="sysName">所属系统名</param>
        public void SetWebQuerySysName(string sysName)
        {
            _sysName = sysName;
        }

        #endregion


        #region 从redis获取webQuery sql
        /// <summary>
        /// 获取webQuery sql
        /// </summary>
        /// <param name="queryName"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        public string GetWebQuerySql(string queryName, string version)
        {
            return GetWebQuerySql(queryName, version, "", "");
        }
        /// <summary>
        /// 获取webQuery sql
        /// </summary>
        /// <param name="queryId"></param>
        /// <param name="version"></param>
        /// <param name="dbKey">数据库连接Key</param>
        /// <param name="sysName">所属系统名</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public override string GetWebQuerySql(string queryId, string version, string dbKey, string sysName)
        { 
            var suf = string.IsNullOrWhiteSpace(sysName) ? _sysName : sysName;
            if (string.IsNullOrWhiteSpace(suf))
            {
                throw new ArgumentException("sysName is empty!");
            }
            var dbType = (dbKey == _dbKey) ? _dbType : (tnt.GetBean(dbKey)?.DbType.ToString() ?? "");
            if (string.IsNullOrWhiteSpace(dbType))
            {
                throw new ArgumentException($"Database {dbKey} is not in TNT or err!");
            }
            string sqlStr = _basic.GetCacheWEBQueryStr($"{queryId}_{version}_{dbType}_{suf}");
            if (string.IsNullOrWhiteSpace(sqlStr))
            {
                throw new ArgumentException($"This Query :{queryId}_{version}_{dbType}_{suf}, not existed in redis");
            }
            return sqlStr;
        }

        #endregion


        #region 存储过程调用  

        #region ProcedureDataTable 
        /// <summary>
        /// 执行存储过程--查询数据(默认将字符类型为null的参数统一设置为'NULL')
        /// </summary>
        /// <param name="procName"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public DataTable? ProcedureDataTable(string procName,  params ValueTuple<string, object>[] vtPar)
        => ProcedureDataTable( procName, "", vtPar);
        /// <summary>
        /// 执行存储过程--查询数据(默认将字符类型为null的参数统一设置为'NULL')
        /// </summary>
        /// <param name="procName"></param>
        /// <param name="dbKey">数据库连接Key</param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public DataTable? ProcedureDataTable(string procName, string dbKey, params ValueTuple<string, object>[] vtPar)
       => ProcedureDataTable( procName,  dbKey, _setNullPar, vtPar);
        /// <summary>
        /// 执行存储过程--查询数据
        /// </summary>
        /// <param name="procName"></param>
        /// <param name="dbKey">数据库连接Key</param>
        /// <param name="setNullPar">是否将null值的参数统一设置为字符串'NULL'</param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public DataTable? ProcedureDataTable(string procName, string dbKey, bool setNullPar, params ValueTuple<string, object>[] vtPar)
        => ExecuteSqlCommand(dbKey, "", RequestType.ProcedureDataTable, procName, "", 1, 0, setNullPar, vtPar)?.DATA_TABLE;
        #endregion

        #region ProcedureReturnPar  
        /// <summary>
        /// 执行存储过程--返回参数数据(默认将字符类型为null的参数统一设置为'NULL')
        /// </summary>
        /// <param name="procName"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public DataTable? ProcedureReturnPar(string procName, params ValueTuple<string, object>[] vtPar)
        => ProcedureReturnPar(procName, "", vtPar);
        /// <summary>
        /// 执行存储过程--返回参数数据(默认将字符类型为null的参数统一设置为'NULL')
        /// </summary>
        /// <param name="procName"></param>
        /// <param name="dbKey">数据库连接Key</param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public DataTable? ProcedureReturnPar(string procName, string dbKey, params ValueTuple<string, object>[] vtPar)
        => ProcedureReturnPar(procName, dbKey, _setNullPar, vtPar);
        /// <summary>
        /// 执行存储过程--返回参数数据
        /// </summary>
        /// <param name="procName"></param>
        /// <param name="dbKey">数据库连接Key</param>
        /// <param name="setNullPar">是否将null值的参数统一设置为字符串'NULL'</param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public DataTable? ProcedureReturnPar(string procName, string dbKey, bool setNullPar, params ValueTuple<string, object>[] vtPar)
        => ExecuteSqlCommand(dbKey, "", RequestType.ProcedureReturnPar, procName, "", 1, 0, setNullPar, vtPar)?.DATA_TABLE;

        #endregion

        #region ProcedureReturnNum  
        /// <summary>
        /// 执行存储过程--返回影响行数，注意存储过程最后一个参数名固定为ResultNum， 是传出参数out,且此参数在vtPar不存在，系统自动添加
        /// </summary>
        /// <param name="procName"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public int ProcedureReturnNum(string procName, params ValueTuple<string, object>[] vtPar)
        => ProcedureReturnNum(procName, "", vtPar);
        /// <summary>
        /// 执行存储过程--返回影响行数，注意存储过程最后一个参数名固定为ResultNum， 是传出参数out,且此参数在vtPar不存在，系统自动添加
        /// </summary>
        /// <param name="procName"></param>
        /// <param name="dbKey">数据库连接Key</param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public int ProcedureReturnNum(string procName, string dbKey, params ValueTuple<string, object>[] vtPar)
        => ProcedureReturnNum(procName, dbKey, _setNullPar, vtPar);
        /// <summary>
        /// 执行存储过程--返回影响行数，注意存储过程最后一个参数名固定为ResultNum， 是传出参数out,且此参数在vtPar不存在，系统自动添加
        /// </summary>
        /// <param name="procName"></param>
        /// <param name="dbKey">数据库连接Key</param>
        /// <param name="setNullPar">是否将null值的参数统一设置为字符串'NULL'</param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public int ProcedureReturnNum(string procName, string dbKey, bool setNullPar, params ValueTuple<string, object>[] vtPar)
        => ExecuteSqlCommand(dbKey, "", RequestType.ProcedureReturnNum, procName, "", 1, 0, setNullPar, vtPar)?.COUNT ?? 0;

        #endregion

        #region ProcedureNonQuery  
        /// <summary>
        /// 执行存储过程--返回影响行数(ProcedureNonQuery 方式执行存储过程总是返回-1,当前强制设为1，确认不会出错或对结果不在意的可调用此方法)
        /// </summary>
        /// <param name="procName"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public int ProcedureNonQuery(string procName, params ValueTuple<string, object>[] vtPar)
        => ProcedureNonQuery(procName, "", vtPar);
        /// <summary>
        /// 执行存储过程--返回影响行数(ProcedureNonQuery 方式执行存储过程总是返回-1,当前强制设为1，确认不会出错或对结果不在意的可调用此方法)
        /// </summary>
        /// <param name="procName"></param>
        /// <param name="dbKey">数据库连接Key</param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public int ProcedureNonQuery(string procName, string dbKey, params ValueTuple<string, object>[] vtPar)
        => ProcedureNonQuery(procName, dbKey, _setNullPar, vtPar);
        /// <summary>
        /// 执行存储过程--返回影响行数(ProcedureNonQuery 方式执行存储过程总是返回-1,当前强制设为1，确认不会出错或对结果不在意的可调用此方法)
        /// </summary>
        /// <param name="procName"></param>
        /// <param name="dbKey">数据库连接Key</param>
        /// <param name="setNullPar">是否将null值的参数统一设置为字符串'NULL'</param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public int ProcedureNonQuery(string procName, string dbKey, bool setNullPar, params ValueTuple<string, object>[] vtPar)
        => ExecuteSqlCommand(dbKey, "", RequestType.ProcedureNonQuery, procName, "", 1, 0, setNullPar, vtPar)?.COUNT ?? 0;
        #endregion

        #endregion


        #region WebQuery调用  

        #region QueryDataTable 
        /// <summary>
        /// 执行WEB_QUERY里的脚本查询数据(默认将字符类型为null的参数统一设置为'NULL')
        /// </summary>
        /// <param name="queryName"></param>
        /// <param name="Ver"></param>
        /// <param name="vtPar">参数数组</param>
        /// <returns></returns>
        public DataTable? QueryDataTable(string queryName, string Ver, params ValueTuple<string, object>[] vtPar)
        => QueryDataTable(queryName, Ver,  _setNullPar, vtPar);

        /// <summary>
        /// 执行WEB_QUERY里的脚本查询数据
        /// </summary>
        /// <param name="queryName"></param>
        /// <param name="Ver"></param>
        /// <param name="setNullPar">是否将null值的参数统一设置为字符串'NULL'</param>
        /// <param name="vtPar">参数数组</param>
        /// <returns></returns>
        public DataTable? QueryDataTable(string queryName, string Ver, bool setNullPar , params ValueTuple<string, object>[] vtPar)
        => QueryDataTable(queryName, Ver, "", "", setNullPar, vtPar);

        /// <summary>
        /// 执行WEB_QUERY里的脚本查询数据
        /// </summary>
        /// <param name="queryName"></param>
        /// <param name="Ver"></param>
        /// <param name="dbKey">数据库连接Key</param>
        /// <param name="sysName">所属系统名</param>
        /// <param name="setNullPar">是否将null值的参数统一设置为字符串'NULL'</param>
        /// <param name="vtPar">参数数组</param>
        /// <returns></returns>
        public DataTable? QueryDataTable(string queryName, string Ver, string dbKey, string sysName, bool setNullPar,params ValueTuple<string, object>[] vtPar)
        => ExecuteSqlCommand(dbKey, sysName, RequestType.DataTable, queryName, Ver, 1, 0, setNullPar, vtPar)?.DATA_TABLE;

        #endregion

        #region QueryDataTableByPage 
        /// <summary>
        /// 执行WEB_QUERY里的脚本查询数据--分页(默认将字符类型为null的参数统一设置为'NULL')
        /// </summary>
        /// <param name="queryName"></param>
        /// <param name="Ver"></param>
        /// <param name="Page"></param>
        /// <param name="Size"></param>
        /// <param name="vtPar">参数数组</param>
        /// <returns></returns>
        public DataTable? QueryDataTableByPage(string queryName, string Ver, int Page, int Size, params ValueTuple<string, object>[] vtPar)
        => QueryDataTableByPage(queryName, Ver, Page, Size, _setNullPar, vtPar);
        /// <summary>
        /// 执行WEB_QUERY里的脚本查询数据--分页
        /// </summary>
        /// <param name="queryName"></param>
        /// <param name="Ver"></param>
        /// <param name="Page"></param>
        /// <param name="Size"></param>
        /// <param name="setNullPar">是否将null值的参数统一设置为字符串'NULL'</param>
        /// <param name="vtPar">参数数组</param>
        /// <returns></returns>
        public DataTable? QueryDataTableByPage(string queryName, string Ver, int Page, int Size, bool setNullPar, params ValueTuple<string, object>[] vtPar)
        => QueryDataTableByPage(queryName, Ver, Page, Size, "", "", setNullPar,vtPar);
        /// <summary>
        /// 执行WEB_QUERY里的脚本查询数据--分页
        /// </summary>
        /// <param name="queryName"></param>
        /// <param name="Ver"></param>
        /// <param name="Page"></param>
        /// <param name="Size"></param>
        /// <param name="dbKey">数据库连接Key</param>
        /// <param name="sysName">所属系统名</param>
        /// <param name="setNullPar">是否将null值的参数统一设置为字符串'NULL'</param>
        /// <param name="vtPar">参数数组</param>
        /// <returns></returns>
        public DataTable? QueryDataTableByPage(string queryName, string Ver, int Page, int Size,string dbKey, string sysName, bool setNullPar, params ValueTuple<string, object>[] vtPar)
        => ExecuteSqlCommand(dbKey, sysName, RequestType.DataTableByPage, queryName, Ver, Page, Size, setNullPar, vtPar)?.DATA_TABLE;

        #endregion

        #region QueryDataTableByPageAndTotalCount 
        /// <summary>
        /// 执行WEB_QUERY里的脚本查询数据--分页(默认将字符类型为null的参数统一设置为'NULL')
        /// </summary>
        /// <param name="queryName"></param>
        /// <param name="Ver"></param>
        /// <param name="Page"></param>
        /// <param name="Size"></param>
        /// <param name="vtPar">参数数组</param>
        /// <returns></returns>
        public DataReplay QueryDataTableByPageAndTotalCount(string queryName, string Ver, int Page, int Size, params ValueTuple<string, object>[] vtPar)
        => QueryDataTableByPageAndTotalCount(queryName, Ver, Page, Size, _setNullPar, vtPar);

        /// <summary>
        /// 执行WEB_QUERY里的脚本查询数据--分页
        /// </summary>
        /// <param name="queryName"></param>
        /// <param name="Ver"></param>
        /// <param name="Page"></param>
        /// <param name="Size"></param>
        /// <param name="setNullPar">是否将null值的参数统一设置为字符串'NULL'</param>
        /// <param name="vtPar">参数数组</param>
        /// <returns></returns>
        public DataReplay QueryDataTableByPageAndTotalCount(string queryName, string Ver, int Page, int Size, bool setNullPar, params ValueTuple<string, object>[] vtPar)
        => QueryDataTableByPageAndTotalCount(queryName, Ver, Page, Size, "", "", setNullPar, vtPar);
        /// <summary>
        /// 执行WEB_QUERY里的脚本查询数据--分页
        /// </summary>
        /// <param name="queryName"></param>
        /// <param name="Ver"></param>
        /// <param name="Page"></param>
        /// <param name="Size"></param>
        /// <param name="dbKey">数据库连接Key</param>
        /// <param name="sysName">所属系统名</param>
        /// <param name="setNullPar">是否将null值的参数统一设置为字符串'NULL'</param>
        /// <param name="vtPar">参数数组</param>
        /// <returns></returns>
        public DataReplay QueryDataTableByPageAndTotalCount(string queryName, string Ver, int Page, int Size,string dbKey, string sysName, bool setNullPar, params ValueTuple<string, object>[] vtPar)
        => ExecuteSqlCommand(dbKey, sysName, RequestType.DataTableByPage, queryName, Ver, Page, Size, setNullPar, vtPar);

        #endregion

        #region QueryDataTableReturnRows 

        /// <summary>
        /// 执行WEB_QUERY里的脚本--返回影响行数(select)(默认将字符类型为null的参数统一设置为'NULL')
        /// </summary>
        /// <param name="queryName"></param>
        /// <param name="Ver"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public int QueryDataTableReturnRows(string queryName, string Ver, params ValueTuple<string, object>[] vtPar)
        => QueryDataTableReturnRows( queryName,  Ver, _setNullPar, vtPar);
        /// <summary>
        /// 执行WEB_QUERY里的脚本--返回影响行数(select)
        /// </summary>
        /// <param name="queryName"></param>
        /// <param name="Ver"></param>
        /// <param name="setNullPar">是否将null值的参数统一设置为字符串'NULL'</param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public int QueryDataTableReturnRows(string queryName, string Ver, bool setNullPar, params ValueTuple<string, object>[] vtPar)
        => QueryDataTableReturnRows(queryName, Ver, "", "", setNullPar, vtPar);
        /// <summary>
        /// 执行WEB_QUERY里的脚本--返回影响行数(select)
        /// </summary>
        /// <param name="queryName"></param>
        /// <param name="Ver"></param>
        /// <param name="dbKey">数据库连接Key</param>
        /// <param name="sysName">所属系统名</param>
        /// <param name="setNullPar">是否将null值的参数统一设置为字符串'NULL'</param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public int QueryDataTableReturnRows(string queryName, string Ver, string dbKey, string sysName, bool setNullPar, params ValueTuple<string, object>[] vtPar)
        => ExecuteSqlCommand(dbKey, sysName, RequestType.DataTable, queryName, Ver, 1, 0, setNullPar, vtPar)?.COUNT ?? 0;

        #endregion

        #region QueryExecute 
        /// <summary>
        /// 执行WEB_QUERY里的脚本(增删改SQL)(默认将字符类型为null的参数统一设置为'NULL')
        /// </summary>
        /// <param name="queryName"></param>
        /// <param name="Ver"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public int QueryExecute(string queryName, string Ver, params ValueTuple<string, object>[] vtPar)
        => QueryExecute(queryName, Ver, _setNullPar,vtPar);

        /// <summary>
        /// 执行WEB_QUERY里的脚本(增删改SQL)
        /// </summary>
        /// <param name="queryName"></param>
        /// <param name="Ver"></param>
        /// <param name="setNullPar">是否将null值的参数统一设置为字符串'NULL'</param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public int QueryExecute(string queryName, string Ver, bool setNullPar, params ValueTuple<string, object>[] vtPar)
        => QueryExecute(queryName, Ver, "", "", setNullPar, vtPar);
        /// <summary>
        /// 执行WEB_QUERY里的脚本(增删改SQL)
        /// </summary>
        /// <param name="queryName"></param>
        /// <param name="Ver"></param>
        /// <param name="dbKey">数据库连接Key</param>
        /// <param name="sysName">所属系统名</param>
        /// <param name="setNullPar">是否将null值的参数统一设置为字符串'NULL'</param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public int QueryExecute(string queryName, string Ver,  string dbKey, string sysName, bool setNullPar ,  params ValueTuple<string, object>[] vtPar)
        => ExecuteSqlCommand(dbKey, sysName, RequestType.Execute, queryName, Ver, 1, 0, setNullPar, vtPar)?.COUNT ?? 0;

        #endregion

        #region QueryExecuteScalar 

        /// <summary>
        /// 执行WEB_QUERY里的脚本返回第一格数据(默认将字符类型为null的参数统一设置为'NULL')
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="queryName"></param>
        /// <param name="Ver"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public T QueryExecuteScalar<T>(string queryName, string Ver, params ValueTuple<string, object>[] vtPar)
        => QueryExecuteScalar<T>(queryName, Ver,  _setNullPar, vtPar);

        /// <summary>
        /// 执行WEB_QUERY里的脚本返回第一格数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="queryName"></param>
        /// <param name="Ver"></param>
        /// <param name="setNullPar">是否将null值的参数统一设置为字符串'NULL'</param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public T QueryExecuteScalar<T>(string queryName, string Ver, bool setNullPar , params ValueTuple<string, object>[] vtPar)
        => QueryExecuteScalar<T>(queryName, Ver, "", "", setNullPar,vtPar);

        /// <summary>
        /// 执行WEB_QUERY里的脚本返回第一格数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="queryName"></param>
        /// <param name="Ver"></param>
        /// <param name="dbKey">数据库连接Key</param>
        /// <param name="sysName">所属系统名</param>
        /// <param name="setNullPar">是否将null值的参数统一设置为字符串'NULL'</param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public T QueryExecuteScalar<T>(string queryName, string Ver,  string dbKey, string sysName, bool setNullPar, params ValueTuple<string, object>[] vtPar)
        {
            var res = ExecuteSqlCommand(dbKey, sysName, RequestType.ExecuteScalar, queryName, Ver, 1, 0, setNullPar, vtPar);
            return res.VALUE.ConvertType<T>();
        }

        #endregion

        #region QueryExecuteS 
        public bool QueryExecuteS(string QueryName, string Ver, out string Msg,params ValueTuple<string, object>[] vtPar)
        {
            return QueryExecuteS(QueryName, Ver, out Msg, _setNullPar, vtPar);
        }

        public bool QueryExecuteS(string QueryName, string Ver, out string Msg, bool setNullPar,  params ValueTuple<string, object>[] vtPar)
        {
            Msg = string.Empty;
            try
            {
                var res = ExecuteSqlCommand("", "", RequestType.DataTable, QueryName, Ver, 1, 0, setNullPar, vtPar);
                if (res.REPLEY_CODE >= StatusCode.BadRequest)
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                Msg = ex.Message;
                return false;
            }
        }

        #endregion

        #endregion





    }
}