using System;
using System.Collections.Generic;
using System.Data.Common;
using TNT.Engine.Description;
using TNT.Engine.Entity;

namespace TNT.Engine.Action.SqlStrComm
{
    public interface ISqlComm
    {

        /// <summary>
        /// 插入
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="model"></param>
        /// <returns></returns>
        ValueTuple<string, List<DbParameter>> Insert<T>(EntityBean<T> model) where T : new();
        /// <summary>
        /// 按条件删除数据
        /// </summary>
        /// <param name="TableName"></param>
        /// <param name="Where"></param>
        /// <returns></returns>
        ValueTuple<string, List<DbParameter>> Del(string TableName, List<EntityProperty> Where);
        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="TableName"></param>
        /// <param name="KeyValue"></param>
        /// <param name="Where"></param>
        /// <param name="other"></param>
        /// <returns></returns>
        ValueTuple<string, List<DbParameter>> Update(string TableName, List<EntityProperty> KeyValue, List<EntityProperty> Where, string other = default);
        /// <summary>
        /// 按条件判断是否存在
        /// </summary>
        /// <param name="TableName"></param>
        /// <param name="Where"></param>
        /// <returns></returns>
        ValueTuple<string, List<DbParameter>> Exits(string TableName, List<EntityProperty> Where);
        /// <summary>
        /// 查找数据
        /// </summary>
        /// <param name="TableName"></param>
        /// <param name="Name"></param>
        /// <param name="Where"></param>
        /// <returns></returns>
        ValueTuple<string, List<DbParameter>> Select(string TableName, List<EntityProperty> Name, List<EntityProperty> Where, string other);
        /// <summary>
        /// 获取最新的N条记录
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="count"></param>
        /// <returns></returns> 
        ValueTuple<string, List<DbParameter>> TopData(string TableName, int count, List<EntityProperty> Name, List<EntityProperty> Where, string other);
        /// <summary>
        ///  获取最新的N条记录
        /// </summary>
        /// <param name="count"></param>
        /// <param name="selectSql"></param>
        /// <returns></returns>
        string TopData(int count, string selectSql);
        /// <summary>
        /// 分页查询语句
        /// </summary>
        /// <param name="TableName"></param>
        /// <param name="page"></param>
        /// <param name="count"></param>
        /// <param name="Name"></param>
        /// <param name="Where"></param>
        /// <returns></returns>
        string SelectByPage(string selectSql, int page, int count);
        /// <summary>
        /// 查询行数
        /// </summary>
        /// <param name="selectSql"></param>
        /// <returns></returns>
        ValueTuple<string, List<DbParameter>> SelectCount(string TableName, List<EntityProperty> Where, string other);
        string SelectCount(string sql);
        /// <summary>
        /// 添加order by ,一般分页查询会需要加
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="orderByList"></param>
        /// <returns></returns>
        string AppendOrderBy(string sql, params ValueTuple<string, string>[] orderBy);
        /// <summary>
        /// 转换类型
        /// </summary>
        /// <param name="lf"></param>
        /// <returns></returns>
        List<DbParameter> ConvertToParList(List<EntityProperty> lf);
        /// <summary>
        /// 自动生成字段，默认不处理
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="model"></param>
        /// <returns></returns>
        ValueTuple<string, string> GetAutoincrementInsertStr<T>(EntityBean<T> model) where T : new();

        /// <summary>
        /// 按照参数拼装字段名
        /// </summary>
        /// <param name="lf"></param>
        /// <returns></returns>
        string GetNameStr(List<EntityProperty> lf);
        /// <summary>
        /// 获取操作符号
        /// </summary>
        /// <param name="operatorType"></param>
        /// <returns></returns>
        string GetOperatorStr(OperatorType operatorType);

        /// <summary>
        /// NameConstructor 
        /// 有时字段名或表明无意中使用了关键字，执行SQL语句时会报错，在SQL Server Sqlite中用[]包裹即可，但在Oracle中需要用""包裹。
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        string nc(string name);
        /// <summary>
        /// 参数前缀
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        string pc(string name);

        /// <summary>
        /// 查询新插入的自增长字段
        /// </summary>
        /// <param name="TableName"></param>
        /// <returns></returns>
        string GetAutoincrementID(string TableName);

        /// <summary>
        /// 判断表是否存在, 不同数据库不同的语句, 需分别重载此方法编写Sql语句
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        string ExitsTable(string tableName);
        /// <summary>
        /// 返回表信息
        /// </summary>
        /// <param name="TableName"></param>
        /// <returns></returns>
        string GetTableDes(string TableName);
        /// <summary>
        /// 获得参数
        /// </summary>
        /// <param name="entityProperty"></param>
        /// <param name="parPrefix"></param>
        /// <returns></returns>
        DbParameter GetPar(EntityProperty entityProperty, string parPrefix = "");
        /// <summary>
        /// 获得表注释
        /// </summary>
        /// <param name="TableName"></param>
        /// <returns></returns>
        string GetColumnRemarks(string TableName);
        /// <summary>
        /// 获得所有表信息
        /// </summary>
        /// <returns></returns>
        string GetAllTableName();

        /// <summary>
        /// 获得所有视图信息
        /// </summary>
        /// <returns></returns>
        string GetAllViewName();

        /// <summary>
        /// 根据表名获视图获取列名
        /// </summary>
        /// <param name="tableName">表名获视图名</param>
        /// <returns></returns>
        string GetColumnNameByTableName(string tableName);

        /// <summary>
        /// 获取当前用户表信息(TabelName、ColumnName)
        /// </summary>
        /// <returns></returns>
        string GetAllTabelInfo();

        /// <summary>
        /// 拼接sql语句(Insert)
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="PARMS">参数(Key、Value)</param>
        /// <returns></returns>
        string GetSpliceInsertSql(string tableName, params ValueTuple<string, object>[] PARMS_WHERE);
        /// <summary>
        /// 拼接sql语句(Delete)
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="PARMS_WHERE">条件参数(Key、Value)</param>
        /// <returns></returns>
        string GetSpliceDeleteSql(string tableName, params ValueTuple<string, OperatorType, object>[] PARMS_WHERE);

        /// <summary>
        /// 拼接sql语句(Update)
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="PARMS_CONTENT">条件参数(Key、Value)</param>
        /// <param name="PARMS_WHERE">更新字段参数(Key、Value)</param>
        /// <returns></returns>
        string GetSpliceUpdateSql(string tableName, Dictionary<string, object> PARMS_CONTENT, params ValueTuple<string, OperatorType, object>[] PARMS_WHERE);

        /// <summary>
        /// 拼接sql语句(Select)
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="cacheColumnName">redis字段</param>
        /// <param name="columnName">字段</param>
        /// <param name="PARMS_WHERE">条件</param>
        /// <returns></returns>
        string GetSpliceSelectSql(string tableName, string cacheColumnName, string columnName, params (string, OperatorType, object)[] PARMS_WHERE);

        /// <summary>
        /// 拼接sql语句(Top)
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="topRows">行数</param>
        /// <param name="cacheColumnName">redis字段</param>
        /// <param name="columnName">传参字段</param>
        /// <param name="sortDic">排序</param>
        /// <param name="PARMS_WHERE">条件</param>
        /// <returns></returns>
        string GetSpliceSelectTopSql(string tableName, int topRows, string cacheColumnName, string columnName, params (string, object)[] PARMS_WHERE);
        /// <summary>
        /// 获取数据库当前时间
        /// </summary>
        /// <returns></returns>
        string GetDbCurDateTime();
        /// <summary>
        /// 建立存储过程 out 参数
        /// </summary>
        /// <param name="paramName"></param>
        /// <returns></returns>
        DbParameter CreateOutParamter(string paramName);


    }
}