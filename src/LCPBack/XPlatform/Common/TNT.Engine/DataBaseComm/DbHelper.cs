using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using TNT.Engine.Entity;
using TNT.Engine.Utilities;

namespace TNT.Engine.DataBaseComm
{

    /// <summary>
    /// ADO.Net 统一数据库访问类, 只需实例时传入DB类型
    /// </summary>
    /// <typeparam name="Conn"></typeparam>
    /// <typeparam name="Comm"></typeparam>
    /// <typeparam name="Da"></typeparam>
    public class DbHelper<Conn, Comm, Adapter, Reader, Parameter> : IDbHelper
        where Conn : DbConnection, new()
        where Comm : DbCommand, new()
        where Adapter : DbDataAdapter, new()
        where Reader : DbDataReader
        where Parameter : DbParameter, new()
    {
        /// <summary>
        /// 连接字符串
        /// </summary>
        public string ConnectionStr { get; set; }
        /// <summary>
        /// 数据库类型
        /// </summary>
        public TntDbType? DbType { get; set; }

        /// <summary>
        /// 构造方法
        /// </summary>
        /// <param name="ConnStr">连接字符串</param>
        public DbHelper(string ConnStr, TntDbType? tntDbType)
        {
            ConnectionStr = ConnStr;
            DbType = tntDbType;
        }

        /// <summary>
        /// 返回数据库连接和事务
        /// </summary>
        /// <returns></returns>
        public Tuple<DbConnection, DbTransaction> GetTransactionConnection()
        {
            var conn = new Conn();
            conn.ConnectionString = ConnectionStr;
            conn.Open();
            var trans = conn.BeginTransaction();
            return Tuple.Create<DbConnection, DbTransaction>(conn, trans);
        }

        /// <summary>
        ///  执行SQL语句 返回受影响行数 [SELECT 不会返回影响行]
        /// </summary>
        /// <param name="StrSql">SQL语句</param>
        /// <param name="ConnStr">连接字符串</param> 
        /// <returns>返回受影响行数 [SELECT 不会返回影响行]</returns>
        public int Execute(string StrSql, params IDataParameter[] par)
        {
            if (string.IsNullOrWhiteSpace(StrSql)) throw new Exception("StrSql 不能为空");
            using (Conn conn = new Conn())
            {
                conn.ConnectionString = ConnectionStr;
                using (Comm cmd = new Comm())
                {
                    BindByName(cmd);
                    if (null != par && par.Any()) cmd.Parameters.AddRange(par);
                    cmd.CommandText = StrSql;
                    cmd.Connection = conn;
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// 调用存储过程
        /// </summary>
        /// <param name="ProcedureName"></param>
        /// <param name="par"></param>
        /// <returns></returns>
        public DbParameterCollection Procedure(string ProcedureName, params IDataParameter[] par)
        {
            using (Conn conn = new Conn())
            {
                conn.ConnectionString = ConnectionStr;
                using (Comm cmd = new Comm())
                {
                    BindByName(cmd);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = ProcedureName;
                    cmd.Connection = conn;
                    if (null != par && par.Any()) cmd.Parameters.AddRange(par);
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    cmd.ExecuteNonQuery();
                    return cmd.Parameters;
                }
            }
        }
        /// <summary>
        /// 调用存储过程返回参数列表
        /// </summary>
        /// <param name="ProcedureName"></param>
        /// <param name="par"></param>
        /// <returns></returns>
        public DataTable ProcedureRetParameter(string ProcedureName, params IDataParameter[] par) => ConvertDbParameterCollectionToDataTable(Procedure(ProcedureName, par));
        /// <summary>
        /// 调用存储过程返回影响行参数
        /// </summary>
        /// <param name="ProcedureName"></param>
        /// <param name="retParamName"></param>
        /// <param name="par"></param>
        /// <returns></returns>
        public int ProcedureRetNum(string ProcedureName, string retParamName, params IDataParameter[] par) 
        { 
            DbParameterCollection paramColl = Procedure(ProcedureName, par);
            return int.Parse(paramColl[retParamName].Value?.ToString()??"-1");
        }
        /// <summary>
        /// 调用存储过程返回DataTable
        /// </summary>
        /// <param name="ProcedureName"></param>
        /// <param name="par"></param>
        /// <returns></returns>
        public DataTable ProcedureRetDataTable(string ProcedureName, params IDataParameter[] par)
        {
            using (Conn conn = new Conn())
            {
                conn.ConnectionString = ConnectionStr;
                using (Comm cmd = new Comm())
                {
                    BindByName(cmd);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = ProcedureName;
                    cmd.Connection = conn;
                    if (null != par && par.Any()) cmd.Parameters.AddRange(par);
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    DbDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                    return this.ConvertDataReaderToDataTable(dr);
                }
            }
        }

        /// <summary>
        /// 调用存储过程返回受影响的行数
        /// </summary>
        /// <param name="ProcedureName"></param>
        /// <param name="par"></param>
        /// <returns></returns>
        public int ProcedureNonQuery(string ProcedureName, params IDataParameter[] par)
        {
            using (Conn conn = new Conn())
            {
                conn.ConnectionString = ConnectionStr;
                using (Comm cmd = new Comm())
                {
                    BindByName(cmd);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = ProcedureName;
                    cmd.Connection = conn;
                    if (null != par && par.Any()) cmd.Parameters.AddRange(par);
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// 执行事务Sql语句
        /// </summary>
        /// <param name="StrSql"></param>
        /// <param name="conn"></param>
        /// <param name="trans"></param>
        /// <returns></returns>
        public int Execute(string StrSql, DbConnection conn, DbTransaction trans, params IDataParameter[] par)
        {
            if (trans == null) throw new Exception("Transaction 不能为空");
            using (Comm cmd = new Comm())
            {
                BindByName(cmd);
                if (null != par && par.Any()) cmd.Parameters.AddRange(par);
                cmd.CommandText = StrSql;
                cmd.Connection = conn;
                cmd.Transaction = trans;
                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery();
            }

        }

        /// <summary>
        /// 执行SQL语句 返回第一行第一列值
        /// </summary>
        /// <param name="SqlString">SQL语句</param>
        /// <returns>返回第一行第一列值</returns>
        public object ExecuteScalar(string StrSql, params IDataParameter[] par)
        {
            if (string.IsNullOrWhiteSpace(StrSql)) throw new Exception("StrSql 不能为空");
            using (Conn conn = new Conn())
            {
                conn.ConnectionString = ConnectionStr;
                using (Comm cmd = new Comm())
                {
                    BindByName(cmd);
                    if (null != par && par.Any()) cmd.Parameters.AddRange(par);
                    cmd.CommandText = StrSql;
                    cmd.Connection = conn;
                    try
                    {
                        if (conn.State == ConnectionState.Closed) conn.Open();
                    }
                    catch (Exception ex)
                    {
                        Trace.WriteLine(ex.ToString());
                    }
                    return cmd.ExecuteScalar();
                }
            }
        }
        public T ExecuteScalar<T>(string StrSql, params IDataParameter[] par) => ExecuteScalar(StrSql, par).ConvertType<T>();

        /// <summary>
        /// 获得一组数据
        /// </summary>
        /// <param name="StrSql"></param>
        /// <returns></returns>
        public DataTable GetDataTable(string StrSql, params IDataParameter[] par)
        {
            if (string.IsNullOrWhiteSpace(StrSql)) return null;
            using (Conn conn = new Conn())
            {
                conn.ConnectionString = ConnectionStr;
                using (Comm cmd = new Comm())
                {
                    BindByName(cmd);
                    if (null != par && par.Any()) cmd.Parameters.AddRange(par);
                    cmd.CommandText = StrSql;
                    cmd.Connection = conn;
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    using (Adapter da = new Adapter())
                    {
                        da.SelectCommand = cmd;
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        return dt;
                    }
                }
            }  
        }

        private void BindByName(DbCommand cmd)
        {
            if (DbType == TntDbType.ORACLE)
            {
                ((OracleCommand)cmd).BindByName = true;
            }
        }

        public string ExecuteAnonymous(string StrSql, string parOutName, string parStatusName, params IDataParameter[] par)
        {
            if (string.IsNullOrWhiteSpace(StrSql)) return null;
            using (Conn conn = new Conn())
            {
                conn.ConnectionString = ConnectionStr;
                using (Comm cmd = new Comm())
                {
                    BindByName(cmd);
                    if (null != par && par.Any()) cmd.Parameters.AddRange(par);
                    var outPar = new Parameter();
                    outPar.ParameterName = parOutName;
                    outPar.DbType = System.Data.DbType.String;
                    outPar.Size = 32000;
                    outPar.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outPar);
                    var statusPar = new Parameter();
                    statusPar.ParameterName = parStatusName;
                    statusPar.DbType = System.Data.DbType.Int32;
                    statusPar.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(statusPar);
                    cmd.CommandText = StrSql;
                    cmd.Connection = conn;
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    cmd.ExecuteNonQuery();
                    var status = cmd.Parameters[parStatusName].Value.ToString();
                    if (status == "0")
                    {
                        return cmd.Parameters[parOutName].Value.ToString();
                    }
                    else throw new Exception("无返回数据!");

                }
            }
        }

        /// <summary>
        /// 测试数据库是否可以连接
        /// </summary>
        /// <returns></returns>
        public bool IsConnected()
        {
            using (Conn conn = new Conn())
            {
                try
                {
                    conn.ConnectionString = ConnectionStr;
                    conn.Open();
                    return true;
                }
                catch { return false; }
            }
        }

        /// <summary>
        /// 获得DataSet, 返回多组数据集时适用
        /// </summary>
        /// <param name="StrSql"></param>
        /// <returns></returns>
        public DataSet GetDataSet(string StrSql, params IDataParameter[] par)
        {
            if (string.IsNullOrWhiteSpace(StrSql)) return null;
            using (Conn conn = new Conn())
            {
                conn.ConnectionString = ConnectionStr;
                using (Comm cmd = new Comm())
                {
                    BindByName(cmd);
                    if (null != par && par.Any()) cmd.Parameters.AddRange(par);
                    cmd.CommandText = StrSql;
                    cmd.Connection = conn;
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    using (Adapter da = new Adapter())
                    {
                        da.SelectCommand = cmd;
                        var ds = new DataSet();
                        da.Fill(ds);
                        return ds;
                    }
                }
            }
        }

        /// <summary>
        /// 返回表信息.
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public DataTable GetTableDes(string StrSql)
        {
            if (string.IsNullOrWhiteSpace(StrSql)) return null;
            using (Conn conn = new Conn())
            {
                conn.ConnectionString = ConnectionStr;
                using (Comm cmd = new Comm())
                {
                    cmd.CommandText = StrSql;
                    cmd.Connection = conn;
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    using (var sdr = cmd.ExecuteReader(CommandBehavior.KeyInfo))
                    {
                        return sdr.GetSchemaTable();  //获得表的结构
                    }
                }
            }
        }

        /// <summary>
        /// 将DbDataReader转换成DataTable
        /// </summary>
        /// <param name="dataReader"></param>
        /// <returns></returns>
        public DataTable ConvertDataReaderToDataTable(DbDataReader dataReader)
        {
            ///定义DataTable
            DataTable datatable = new DataTable();

            try
            {    ///动态添加表的数据列
                for (int i = 0; i < dataReader.FieldCount; i++)
                {
                    DataColumn myDataColumn = new DataColumn();
                    myDataColumn.DataType = dataReader.GetFieldType(i);
                    myDataColumn.ColumnName = dataReader.GetName(i);
                    datatable.Columns.Add(myDataColumn);
                }

                ///添加表的数据
                while (dataReader.Read())
                {
                    DataRow myDataRow = datatable.NewRow();
                    for (int i = 0; i < dataReader.FieldCount; i++)
                    {
                        myDataRow[i] = dataReader[i];
                    }
                    datatable.Rows.Add(myDataRow);
                    myDataRow = null;
                }
                ///关闭数据读取器
                dataReader.Close();
                return datatable;
            }
            catch (Exception ex)
            {
                ///抛出类型转换错误
                throw new Exception(ex.Message, ex);
            }
        }
        public DataTable ConvertDbParameterCollectionToDataTable(DbParameterCollection parColl)
        {
            ///定义DataTable
            DataTable datatable = new DataTable();
            try
            {
                foreach (DbParameter dbPar in parColl)
                {
                    DataColumn myDataColumn = new DataColumn();
                    myDataColumn.DataType = dbPar.DbType.GetType();
                    myDataColumn.ColumnName = dbPar.ParameterName;
                    datatable.Columns.Add(myDataColumn);
                }
                DataRow myDataRow = datatable.NewRow();
                foreach (DbParameter dbPar in parColl)
                {
                    myDataRow[dbPar.ParameterName] = dbPar.Value;
                }
                datatable.Rows.Add(myDataRow);
                myDataRow = null;
                parColl.Clear();
                parColl = null;
                return datatable;
            }
            catch (Exception ex)
            {
                ///抛出类型转换错误
                throw new Exception(ex.Message, ex);
            }
        }

       
    }
}
