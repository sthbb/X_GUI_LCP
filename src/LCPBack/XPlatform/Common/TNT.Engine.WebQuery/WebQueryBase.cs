using Microsoft.Extensions.Options;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Newtonsoft.Json;
using System.Data;
using TNT.Engine.WebQuery.Model;

namespace TNT.Engine.WebQuery
{
    public abstract class WebQueryBase
    {
        protected Basic _basic;
        protected string _sysName;//后缀名，每个系统都不一样，可以将系统名命名为后缀名，用于区分redis中的webqeury内容是属于那个系统的
        protected string _dbKey;
        protected string _dbType;
        protected bool _setNullPar = true;
        // 暂时写死默认，如果用Appsettings需要用到Nebula.Next.Common.Model或者使用数据库获取待确定
        // 默认版本
        private readonly string _defaultVer;

        protected WebQueryBase(Basic basic, IOptions<AppSettings> options)
        {
            _basic = basic;
            _sysName = options.Value.AppName;// 默认设置为系统的AppName,但最好还是调用SetWebQuerySysName重设一次
            _dbKey = options.Value.ConnStr.DataBase.Key;
            _dbType = tnt.GetBean(_dbKey)?.DbType.ToString() ?? "";
            _defaultVer = "V200_0001";
        }

        protected  DataReplay ExecuteSqlCommand(string dbKey, string sysName, RequestType requestType, string Name, string Ver, int Page, int Size, bool setNullPar,params ValueTuple<string, object>[] vtPar)
        {
            if (vtPar != null && setNullPar)
            {
                //转换null值
                for (int i = 0; i < vtPar.Length; i++)
                {
                    if (vtPar[i].Item2 == null || (vtPar[i].Item2 is string @string && string.IsNullOrEmpty(@string)))
                    {
                        vtPar[i].Item2 = "NULL";
                    }
                }
            }
            var suf = string.IsNullOrEmpty(sysName) ? _sysName : sysName;
            DataRequest request = new()
            {
                REQUEST_TYPE = requestType,
                CONN_SYS_NAME = string.IsNullOrEmpty(dbKey) ? _dbKey:dbKey,//没有方法私有的数据库连接，则默认使用全局数据库连接
                SYS_NAME = suf,
                NAME = Name,
                VERSION = Ver,
                PAGE = Page,
                SIZE = Size,
                PARMS_WHERE = vtPar ?? (Array.Empty<(string, object)>())
            };
            
            var res = Execute(request);
            if (null == res) return new DataReplay() { DATA_TABLE=new System.Data.DataTable()};
            if (res.REPLEY_CODE >= StatusCode.BadRequest)
            {
                string error = $"Error {res.REPLEY_CODE} {res.INFO} Query Name :{request.NAME} DC:{suf}";
                var ex = new Exception(error);
                throw ex;
            }
            return res;
        }

        protected DataReplay Execute(DataRequest request)
        {
            var replay = new DataReplay();
            switch (request.REQUEST_TYPE)
            {
                case RequestType.ProcedureReturnPar:
                case RequestType.ProcedureReturnNum:
                case RequestType.ProcedureDataTable:
                case RequestType.ProcedureNonQuery:
                    replay = ExProcedure(request);
                    break;
                case RequestType.DataTable:
                case RequestType.DataTableByPage:
                case RequestType.Execute:
                case RequestType.ExecuteScalar:
                    replay = ExQuery(request);
                    break;
                default:
                    replay.REPLEY_CODE = StatusCode.RequestTypeError;
                    replay.INFO = "Not Set Request Type";
                    break;
            }
            return replay;
        }


        /// <summary>
        /// 执行存储过程
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        protected static DataReplay ExProcedure(DataRequest request)
        {
            var replay = new DataReplay();
            
            //存储过程名称
            var procName = request.NAME;
            //数据库连接Key
            var dbKey = request.CONN_SYS_NAME;
            if (string.IsNullOrWhiteSpace(procName) || string.IsNullOrWhiteSpace(dbKey))
            {
                replay.REPLEY_CODE = StatusCode.ParparameterError;
                replay.DATA_TABLE = new DataTable();
                replay.INFO = "This Procedure Parparameter Error";
            }

            switch (request.REQUEST_TYPE)
            {
                //查询数据
                case RequestType.ProcedureDataTable:
                    replay.DATA_TABLE = tnt.ProcedureRetDataTable(dbKey, procName, request.PARMS_WHERE);
                    replay.COUNT = replay.DATA_TABLE?.Rows.Count ?? 0;
                    break;
                case RequestType.ProcedureReturnPar:
                    replay.DATA_TABLE = tnt.ProcedureRetParameter(dbKey, procName, request.PARMS_WHERE);
                    replay.COUNT = replay.DATA_TABLE?.Rows.Count ?? 0;
                    break;
                case RequestType.ProcedureReturnNum:
                    replay.COUNT = tnt.ProcedureRetNum(dbKey, procName, request.PARMS_WHERE);
                    break;
                case RequestType.ProcedureNonQuery:
                    _ = tnt.ProcedureNonQuery(dbKey, procName, request.PARMS_WHERE);//总是返回-1
                    replay.COUNT = 1;
                    break;
                default: break;
            }
            //判断数据
            if (replay.COUNT == 0)
            {
                replay.REPLEY_CODE = StatusCode.NoData;
                replay.INFO = $"This Procedure :{procName}, no data";
            }
            else
            {
                replay.REPLEY_CODE = StatusCode.OK;
                replay.INFO = $"This Procedure :{procName}, is success";
            }
            return replay;
        }

        /// <summary>
        /// 执行WEB_QUERY里的脚本
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        protected DataReplay ExQuery(DataRequest request)
        {
            var replay = new DataReplay();
            if (string.IsNullOrEmpty(request.CONN_SYS_NAME) || string.IsNullOrEmpty(request.SYS_NAME))
            {
                replay.REPLEY_CODE = StatusCode.ParparameterError;
                replay.DATA_TABLE = new DataTable();
                replay.INFO = "Db connect key is empty or sysName is empty!";
                return replay;
            }
           
            //查询Query
            string errMsg = "";
            WEB_QUERY entity=new();
            string sqlStr = GetWebQuerySql(request.NAME??"", request.VERSION??"", request.CONN_SYS_NAME, request.SYS_NAME);
            if (string.IsNullOrWhiteSpace(sqlStr))
            {
                errMsg = $"This Query :{request.NAME}_{request.VERSION}_{tnt.GetBean(request.CONN_SYS_NAME).DbType}_{ request.SYS_NAME}, not existed in redis";
            }
            else
            {
                entity = JsonConvert.DeserializeObject<WEB_QUERY>(sqlStr)??new WEB_QUERY();
            }
            //判断->无脚本
            if (entity == null)//!res
            {
                replay.REPLEY_CODE = StatusCode.NotFoundQuery;
                replay.DATA_TABLE = new DataTable();
                replay.INFO = errMsg;
            }
            else//有脚本
            {
                //获取脚本
                var sql = entity.QUERY_STR;

                //获取DB Helper
                var bean = tnt.GetBean(request.CONN_SYS_NAME);
                var dbHelper = bean.DbHelper;

                //转换参数类型 
                var par = bean.GetDbPar(request.PARMS_WHERE);
               
                switch (request.REQUEST_TYPE)
                {
                    //查询数据
                    case RequestType.DataTable:
                        replay.DATA_TABLE = dbHelper.GetDataTable(sql, par);
                        replay.COUNT = replay.DATA_TABLE?.Rows.Count ?? 0;
                        break;
                    //按页查询数据
                    case RequestType.DataTableByPage:
                        replay.SUM = bean.Count(sql, request.PARMS_WHERE);//总数
                        //var par1 = bean.GetDbPar(request.PARMS_WHERE)
                        //replay.SUM = dbHelper.GetDataTable(sql, par1).DefaultView.Count
                        if (replay.SUM > 0)
                        {
                            //总数大于每页行数. 分页查询
                            if (replay.SUM > request.SIZE) replay.DATA_TABLE = bean.SelectByPage(sql, request.PAGE, request.SIZE, request.PARMS_WHERE);
                            //总数小于每页行数，并且页数为1时，查询所有数据
                            else if (request.PAGE == 1) replay.DATA_TABLE = dbHelper.GetDataTable(sql, par);
                        }
                        replay.COUNT = replay.DATA_TABLE?.Rows.Count ?? 0;
                        break;

                    //执行返回影响行数的Sql语句（一般用于增删改）
                    case RequestType.Execute:
                        replay.COUNT = dbHelper.Execute(sql, par);
                        break;
                    //查询单值
                    case RequestType.ExecuteScalar:
                        replay.VALUE = dbHelper.ExecuteScalar(sql, par);
                        break;
                    default:
                        break;
                }
                //判断数据
                if (replay.COUNT == 0)
                {
                    replay.REPLEY_CODE = StatusCode.NoData;
                    replay.INFO = "This Query :" + entity.QUERY_ID + ", no data";
                }
                else
                {
                    replay.REPLEY_CODE = StatusCode.OK;
                    replay.INFO = "This Query :" + entity.QUERY_ID + ", is success";
                }
            }
            return replay;
        }

        /// <summary>
        /// 获取默认版本
        /// </summary>
        /// <param name="version"></param>
        /// <returns></returns>
        public string GetDefaultVer()
        {
            return _defaultVer;
        }

       
        public abstract string GetWebQuerySql(string queryId, string version, string dbKey, string sysName);
    }
}
