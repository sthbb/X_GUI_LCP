using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Reflection;
using TNT.Engine.Action;
using TNT.Engine.Description;
using TNT.Engine.Entity;
using TNT.Engine.SqlStrComm.MultiTable;
using TNT.Engine.Utilities;

namespace TNT.Engine
{
    public static class tnt
    {
        #region 增删改
        /// <summary>
        /// 保存
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <param name="keyName"></param>
        /// <returns></returns>
        public static bool Save<T>(T entity) where T : class, new()
        {
            var bean = GetBean<T>();
            if (bean.IsExits(entity)) return bean.Update(entity);
            else return bean.Insert(entity);
        }
        /// <summary>
        /// 插入
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static bool Insert<T>(T entity) where T : class, new()
        {
            return GetBean<T>().Insert(entity);
        }

        /// <summary>
        /// 插入
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="tableName">目标表名</param>
        /// <param name="insData">匿名数据对象</param>
        /// <param name="colMatch">匿名数据栏位与插入目标表栏位匹配</param>
        /// <returns></returns>
        public static bool Insert(string dbKey, string tableName, object insData, Dictionary<string, string> colMatch = default)
        {
            TableInfo tableInfo = GetTableInfo(dbKey, tableName);
            return GetBean(dbKey).Insert(dbKey, tableInfo, insData, colMatch);
        }
        /// <summary>
        /// 插入
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="tableInfo"></param>
        /// <param name="insData"></param>
        /// <param name="colMatch"></param>
        /// <returns></returns>
        public static bool Insert(string dbKey, TableInfo tableInfo, object insData, Dictionary<string, string> colMatch = default)
        {
            return GetBean(dbKey).Insert(dbKey, tableInfo, insData, colMatch);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <param name="dbKey"></param>
        /// <param name="whereType"></param>
        /// <returns></returns>
        public static bool Del<T>(T entity, GenParType whereType = GenParType.PK) where T : class, new()
        {
            return GetBean<T>().Del(entity, whereType);
        }
        /// <summary>
        /// 根据参数条件删除
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dbKey"></param>
        /// <param name="vtWhere"></param>
        /// <returns></returns>
        public static bool Del<T>(params ValueTuple<string, object>[] vtWhere) where T : class, new()
        {
            return GetBean<T>().Del<T>(vtWhere);
        }
        /// <summary>
        /// 更新
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <param name="dbKey"></param>
        /// <param name="updatePropertyType"></param>
        /// <param name="vtWhere">更新条件</param>
        /// <returns></returns>
        public static bool Update<T>(T entity, GenParType updatePropertyType = GenParType.Other, params ValueTuple<string, object>[] vtWhere) where T : class, new()
        {
            return GetBean<T>().Update(entity, updatePropertyType, vtWhere);
        }
        /// <summary>
        /// 更新表
        /// </summary>
        /// <param name="dbKey">数据库KEY</param>
        /// <param name="tableName">更新表名</param>
        /// <param name="updData">更新数据</param>
        /// <param name="colMatch">更新数据与目标表栏位匹配</param>
        /// <param name="other">直接书写条件</param>
        /// <param name="vtWhere">比较条件</param>
        /// <returns></returns>
        public static bool Update(string dbKey, string tableName, object updData, Dictionary<string, string> colMatch = default, string other = default, params ValueTuple<string, object>[] vtWhere)
        {
            TableInfo tableInfo = GetTableInfo(dbKey, tableName);
            return GetBean(dbKey).Update(dbKey, tableInfo, updData, colMatch, other, vtWhere);
        }

        public static bool Update(string dbKey, TableInfo tableInfo, object updData, Dictionary<string, string> colMatch = default, string other = default, params ValueTuple<string, object>[] vtWhere)
        {
            return GetBean(dbKey).Update(dbKey, tableInfo, updData, colMatch, other, vtWhere);
        }

        /// <summary>
        /// 根据Model判断是否存在
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <param name="dbKey"></param>
        /// <param name="whereType"></param>
        /// <returns></returns>
        public static bool IsExits<T>(T entity, GenParType whereType = GenParType.PK) where T : class, new()
        {
            return GetBean<T>().IsExits(entity, whereType);
        }
        /// <summary>
        /// 根据自定义条件查询是否存在
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="vtWhere"></param>
        /// <returns></returns>
        public static bool IsExits<T>(params ValueTuple<string, object>[] vtWhere) where T : class, new()
        {
            return GetBean<T>().IsExits<T>(vtWhere);
        }

        /// <summary>
        /// 根据自定义条件查询是否存在
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="vtWhere"></param>
        /// <returns></returns>
        public static bool IsExits<T>(params ValueTuple<string, OperatorType, object>[] vtWhere) where T : class, new()
        {
            return GetBean<T>().IsExits<T>(vtWhere);
        }
        #endregion

        #region 查询

        /// <summary>
        /// 根据实体查询
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <param name="other"></param>
        /// <param name="whereType"></param>
        /// <returns></returns>
        public static List<T> Select<T>(T entity, string other = "", GenParType whereType = GenParType.PK) where T : class, new()
        {
            return GetBean<T>().Select(entity, other, whereType).ToList<T>();
        }
        /// <summary>
        /// 根据条件查询
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="other"></param>
        /// <param name="vtWhere"></param>
        /// <returns></returns>
        public static List<T> SelectByOperator<T>(string other, params ValueTuple<string, OperatorType, object>[] vtWhere) where T : class, new()
        {
            return GetBean<T>().Select<T>(other, vtWhere).ToList<T>();
        }
        public static List<T> SelectByOperator<T>(params ValueTuple<string, OperatorType, object>[] vtWhere) where T : class, new()
        {
            return SelectByOperator<T>("", vtWhere);
        }
        public static List<T> Select<T>(string other, params ValueTuple<string, object>[] vtWhere) where T : class, new()
        {
            return SelectByOperator<T>(other, TntUtility.getEqualPar(vtWhere));
        }
        public static List<T> Select<T>(params ValueTuple<string, object>[] vtWhere) where T : class, new()
            => SelectByOperator<T>(TntUtility.getEqualPar(vtWhere));


        /// <summary>
        /// 安装语句查询行数
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="selectSql"></param>
        /// <param name="vtWhere"></param>
        /// <returns></returns>
        public static int SelectCount(string dbKey, string selectSql, params ValueTuple<string, object>[] vtWhere)
            => GetBean(dbKey).Count(selectSql, vtWhere);
        /// <summary>
        /// 语句查询行数
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="selectSql"></param>
        /// <param name="vtWhere">要显式赋于比较条件</param>
        /// <returns></returns>
        public static int SelectCountByOperator(string dbKey, string selectSql, params ValueTuple<string, OperatorType, object>[] vtWhere)
           => GetBean(dbKey).CountByOperator(selectSql, vtWhere);
        /// <summary>
        /// 查询行数
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="other"></param>
        /// <param name="vtWhere"></param>
        /// <returns></returns>
        public static int SelectCountSingleTable<T>(string other, params ValueTuple<string, object>[] vtWhere) where T : class, new()
            => GetBean<T>().CountSingleTable<T>(other, vtWhere);
        /// <summary>
        /// 查询行数 ，带比较符号时调用
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="other"></param>
        /// <param name="vtWhere"></param>
        /// <returns></returns>
        public static int SelectCountSingleTableByOperator<T>(string other, params ValueTuple<string, OperatorType, object>[] vtWhere) where T : class, new()
           => GetBean<T>().CountSingleTableByOperator<T>(other, vtWhere);
        /// <summary>
        /// 获得前N条信息
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <param name="count"></param>
        /// <param name="other"></param>
        /// <param name="whereType"></param>
        /// <returns></returns>
        public static List<T> SelectTop<T>(T entity, int count = 0, string other = "", GenParType whereType = GenParType.PK) where T : class, new()
        {
            return GetBean<T>().SelectTop(entity, count, other, whereType).ToList<T>();
        }
        public static List<T> SelectTopByOperator<T>(int count, string other, params ValueTuple<string, OperatorType, object>[] vtWhere) where T : class, new()
        {
            return GetBean<T>().SelectTop<T>(count, other, vtWhere).ToList<T>();
        }
        public static List<T> SelectTopByOperator<T>(int count, params ValueTuple<string, OperatorType, object>[] vtWhere) where T : class, new()
        {
            return SelectTopByOperator<T>(count, "", vtWhere);
        }
        public static List<T> SelectTop<T>(int count, params ValueTuple<string, object>[] vtWhere) where T : class, new()
        {
            return SelectTopByOperator<T>(count, TntUtility.getEqualPar(vtWhere));
        }
        public static List<T> SelectTop<T>(int count, string other, params ValueTuple<string, object>[] vtWhere) where T : class, new()
        {
            return SelectTopByOperator<T>(count, other, TntUtility.getEqualPar(vtWhere));
        }
        /// <summary>
        /// 获取前count行
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="count"></param>
        /// <param name="selectSql"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public static DataTable SelectTop(string dbKey, int count, string selectSql, params ValueTuple<string, object>[] vtPar)
        {
            return GetBean(dbKey).SelectTop(count, selectSql, vtPar);
        }

        public static string AppendOrderBy(string dbKey, string selectSql, params ValueTuple<string, string>[] orderBy)
        {
            return GetBean(dbKey).AppendOrderBy(selectSql, orderBy);
        }
        /// <summary>
        /// 获取Model
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param> 
        /// <returns></returns>
        public static bool GetModel<T>(T entity) where T : class, new()
        {
            return GetBean<T>().GetModel(entity);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="assemblyString"></param>
        /// <param name="className"></param>
        /// <returns></returns>
        public static object GetEntityByName(string assemblyString, string className)
        {
            var ass = Assembly.Load(assemblyString);
            Type type = ass.GetType(className);
            var entity = Activator.CreateInstance(type);
            return entity;
        }
        /// <summary>
        /// 手动查询获得Model
        /// 注意：只返回第一条符合条件的数据，如需多条请使用Select
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="vtWhere">查询条件</param>
        /// <returns></returns>
        public static ValueTuple<bool, T> GetModelByOperator<T>(string other, params ValueTuple<string, OperatorType, object>[] vtWhere) where T : class, new()
        {
            return GetBean<T>().GetModel<T>(other, vtWhere);
        }
        public static ValueTuple<bool, T> GetModelByOperator<T>(params ValueTuple<string, OperatorType, object>[] vtWhere) where T : class, new()
        {
            return GetModelByOperator<T>("", vtWhere);
        }
        public static ValueTuple<bool, T> GetModel<T>(string other, params ValueTuple<string, object>[] vtWhere) where T : class, new()
        {
            return GetModelByOperator<T>(other, TntUtility.getEqualPar(vtWhere));
        }
        public static ValueTuple<bool, T> GetModel<T>(params ValueTuple<string, object>[] vtWhere) where T : class, new()
        {
            return GetModel<T>("", vtWhere);
        }
        #endregion

        #region 分页查询 2021-12-9
        /// <summary>
        /// 分页查询（返回DataTable）
        /// </summary>
        /// <param name="dbKey">连接字符串Key</param>
        /// <param name="selectSql">查询语句</param>
        /// <param name="page">页数</param>
        /// <param name="vtWhere">查询参数</param>
        /// <returns></returns>
        public static DataTable SelectByPage(string dbKey, string selectSql, int page, int size, params ValueTuple<string, object>[] vtWhere)
            => GetBean(dbKey).SelectByPage(selectSql, page, size, vtWhere);
        /// <summary>
        /// 分页查询,带条件符号类型（返回DataTable）
        /// </summary>
        /// <param name="dbKey">连接字符串Key</param>
        /// <param name="selectSql">查询语句</param>
        /// <param name="page">查询页</param>
        /// <param name="vtWhere">查询参数(要手工赋于条件等式)</param>
        /// <returns></returns>
        public static DataTable SelectByPageByOperator(string dbKey, string selectSql, int page, int size, params ValueTuple<string, OperatorType, object>[] vtWhere)
           => GetBean(dbKey).SelectByPageByOperator(selectSql, page, size, vtWhere);
        /// <summary>
        ///  SQL分页查询(未指定泛型，数据转匿名类对象)
        /// </summary>
        /// <param name="dbKey">连接字符串Key</param>
        /// <param name="selectSql">查询语句</param>
        /// <param name="page">查询页</param>
        /// <param name="size">每页行数</param>
        /// <param name="vtWhere"></param>
        /// <returns></returns>
        public static PageData<object> SelectByPageToObj(string dbKey, string selectSql, int page, int size, params ValueTuple<string, object>[] vtWhere)
        {
            int total = SelectCount(dbKey, selectSql, vtWhere);
            List<object> list = SelectByPage(dbKey, selectSql, page, size, vtWhere).ToObjList();
            return new PageData<object>() { total = total, data = list };
        }
        /// <summary>
        /// SQL分页查询
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dbKey">连接字符串Key</param>
        /// <param name="selectSql">查询语句</param>
        /// <param name="page">查询页</param>
        /// <param name="size">每页行数</param>
        /// <param name="vtWhere"></param>
        /// <returns></returns>
        public static PageData<T> SelectByPage<T>(string dbKey, string selectSql, int page, int size, params ValueTuple<string, object>[] vtWhere) where T : new()
        {
            int total = SelectCount(dbKey, selectSql, vtWhere);
            List<T> list = SelectByPage(dbKey, selectSql, page, size, vtWhere).ToList<T>();
            return new PageData<T>() { total = total, data = list };
        }
        /// <summary>
        /// SQL分页查询,带条件符号类型
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dbKey">连接字符串Key</param>
        /// <param name="selectSql">查询语句</param>
        /// <param name="page">查询页</param>
        /// <param name="size">每页行数</param>
        /// <param name="vtWhere"></param>
        /// <returns></returns>
        public static PageData<T> SelectByPageByOperator<T>(string dbKey, string selectSql, int page, int size, params ValueTuple<string, OperatorType, object>[] vtWhere) where T : new()
        {
            int total = SelectCountByOperator(dbKey, selectSql, vtWhere);
            List<T> list = SelectByPageByOperator(dbKey, selectSql, page, size, vtWhere).ToList<T>();
            return new PageData<T>() { total = total, data = list };
        }
        /// <summary>
        /// 实体分页查询
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="page">查询页</param>
        /// <param name="size">每页行数</param>
        /// <param name="orderBy">排序栏位（栏位，DESC/ASC 或""）</param>
        /// <param name="vtWhere"></param>
        /// <returns></returns>
        public static PageData<T> SelectByPage<T>(int page, int size, List<(string, string)> orderBy = default, params ValueTuple<string, object>[] vtWhere) where T : class, new()
        {
            int total = SelectCountSingleTable<T>("", vtWhere);
            return SelectByPage<T>(page, size, total, orderBy, TntUtility.getEqualPar(vtWhere));
        }
        /// <summary>
        /// 实体分页查询,带条件符号类型
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="page">查询页</param>
        /// <param name="size">每页行数</param>
        /// <param name="orderBy">排序栏位（栏位，DESC/ASC 或""）</param>
        /// <param name="vtWhere"></param>
        /// <returns></returns>
        public static PageData<T> SelectByPageByOperator<T>(int page, int size, List<(string, string)> orderBy = default, params ValueTuple<string, OperatorType, object>[] vtWhere) where T : class, new()
        {
            int total = SelectCountSingleTableByOperator<T>("", vtWhere);
            return SelectByPage<T>(page, size, total, orderBy, vtWhere);
        }

        private static PageData<T> SelectByPage<T>(int page, int size, int total, List<(string, string)> orderBy = default, params ValueTuple<string, OperatorType, object>[] vtWhere) where T : class, new()
        {
            string tableName = GetTableName<T>();
            string dbKey = new T().GetType()?.GetCustomAttr<DataBaseAttribute>(typeof(DataBaseAttribute))?.ConfigName ?? "";
            if (string.IsNullOrWhiteSpace(dbKey)) throw new System.Exception("请添加ConnectInfo");

            string sql = GetBean(dbKey).GetSpliceSelectSql(tableName, "", "*", vtWhere);
            if (orderBy != null && orderBy.Count > 0)
                sql = AppendOrderBy(dbKey, sql, orderBy.ToArray());
            List<T> list = SelectByPageByOperator(dbKey, sql, page, size, vtWhere).ToList<T>();
            return new PageData<T>() { total = total, data = list };
        }
        #endregion

        #region 多表查询
        /// <summary>
        /// 获得多表查询处理类：MultiTableSelect
        /// </summary>
        /// <returns></returns>
        public static MultiTableSelect GetSelectMulti()
        {
            return new MultiTableSelect(dicConnect);
        }
        /// <summary>
        /// 多表查询
        /// </summary>
        /// <param name="multi"></param>
        /// <returns></returns>
        public static DataTable SelectMulti(MultiTableSelect multi)
        {
            DatabaseBean bean = multi.GetBean();
            (string strCmd, IDataParameter[] vtPar) = multi.GetMultiSelectSql();
            return bean.DbHelper.GetDataTable(strCmd, vtPar);
        }
        /// <summary>
        ///  多表分页查询
        /// </summary>
        /// <param name="multi"></param>
        /// <param name="page"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public static DataTable SelectMultiByPage(MultiTableSelect multi, int page, int count)
        {
            DatabaseBean bean = multi.GetBean();
            (string strCmd, IDataParameter[] vtPar) = multi.GetMultiSelectSql();
            strCmd = bean.SqlStr.SelectByPage(strCmd, page, count);
            return bean.DbHelper.GetDataTable(strCmd, vtPar);
        }
        /// <summary>
        /// 获取多表查询总行数SQL
        /// </summary>
        /// <param name="multi"></param>
        /// <returns></returns>
        public static int GetMultiSelectTotal(MultiTableSelect multi)
        {
            (string strCmd, IDataParameter[] vtPar) = multi.GetMultiSelectSqlTotal();
            return multi.GetBean().DbHelper.ExecuteScalar<int>(strCmd, vtPar);
        }

        #endregion


        #region 扩展方法，查询表信息  
        /// <summary>
        /// 判断表是否存在
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static bool ExitsTable<T>() where T : class, new()
        {
            return GetBean<T>().ExitsTable(GetTableName<T>());
        }
        /// <summary>
        /// 查询表是否存在，注意防注入
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public static bool ExitsTable(string dbKey, string tableName)
        {
            return GetBean(dbKey).ExitsTable(tableName);
        }
        /// <summary>
        /// 查询表信息
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static DataTable GetTableDes<T>() where T : class, new()
        {
            return GetBean<T>().GetTableDes(GetTableName<T>());
        }
        /// <summary>
        /// 查询表信息，注意防注入。
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public static DataTable GetTableDes(string dbKey, string tableName)
        {
            return GetBean(dbKey).GetTableDes(tableName);
        }
        /// <summary>
        /// 获得表注释信息
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static DataTable GetColumnRemarks<T>() where T : class, new()
        {
            return GetBean<T>().GetColumnRemarks(GetTableName<T>());
        }
        /// <summary>
        /// 获得表注释信息
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public static DataTable GetColumnRemarks(string dbKey, string tableName)
        {
            return GetBean(dbKey).GetColumnRemarks(tableName);
        }
        /// <summary>
        /// 获得所有表名
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static DataTable GetAllTableName<T>() where T : class, new()
        {
            return GetBean<T>().GetAllTableName();
        }
        /// <summary>
        /// 获得所有表名
        /// </summary>
        /// <param name="dbKey"></param>
        /// <returns></returns>
        public static DataTable GetAllTableName(string dbKey)
        {
            return GetBean(dbKey).GetAllTableName();
        }

        /// <summary>
        /// 获得所有视图名
        /// </summary>
        /// <param name="dbKey"></param>
        /// <returns></returns>
        public static DataTable GetAllViewName(string dbKey)
        {
            return GetBean(dbKey).GetAllViewName();
        }

        /// <summary>
        /// 获取当前用户表及对应栏位信息(TabelName、ColumnName)
        /// </summary>
        /// <returns></returns>
        public static DataTable GetAllTableInfo(string dbKey)
        {
            return GetBean(dbKey).GetAllTableInfo();
        }
        /// <summary>
        /// 根据表名获视图获取列名
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public static DataTable GetColumnNameByTableName(string dbKey, string tableName)
        {
            return GetBean(dbKey).GetColumnNameByTableName(tableName);
        }

        /// <summary>
        /// 获得表信息，带有注释
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public static TableInfo GetTableInfo(string dbKey, string tableName)
        {
            var bean = GetBean(dbKey);
            var tableInfo = GetTableDes(dbKey, tableName);
            var dtRemarks = GetColumnRemarks(dbKey, tableName);
            return new TableInfo(tableInfo, dtRemarks, bean.DbType) { ConnStrKey = dbKey, TableName = tableName };
        }
        /// <summary>
        /// 获得数据库当前时间
        /// </summary>
        /// <param name="dbKey"></param>
        /// <returns></returns>
        public static DateTime GetDbCurDateTime(string dbKey)
        {
            return GetBean(dbKey).GetDbCurDateTime();
        }
        #endregion

        #region 执行自定义SQL语句
        /// <summary>
        /// 执行SQL语句 返回第一行第一列值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dbKey"></param>
        /// <param name="strCmd"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public static T ExecuteScalar<T>(string dbKey, string strCmd, params ValueTuple<string, object>[] vtPar)
        {
            var bean = GetBean(dbKey);
            return bean.DbHelper.ExecuteScalar<T>(strCmd, bean.GetDbPar(vtPar));
        }

        /// <summary>
        /// 执行SQL语句 返回受影响行数 [SELECT 不会返回影响行]
        /// </summary>
        /// <param name="cmd">SQL语句</param>
        /// <returns>返回受影响行数 [SELECT 不会返回影响行]</returns>
        public static int Execute(string dbKey, string strCmd, params ValueTuple<string, object>[] vtPar)
        {
            var bean = GetBean(dbKey);
            return bean.DbHelper.Execute(strCmd, bean.GetDbPar(vtPar));
        }
        /// <summary>
        /// 执行SQL语句 返回结果集
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="strCmd"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public static DataTable GetDataTable(string dbKey, string strCmd, params ValueTuple<string, object>[] vtPar)
        {
            var bean = GetBean(dbKey);
            return bean.DbHelper.GetDataTable(strCmd, bean.GetDbPar(vtPar));
        }
        /// <summary>
        /// 执行SQL语句 返回结果集
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="strCmd"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public static DataTable GetDataTableByOperator(string dbKey, string strCmd, params ValueTuple<string, OperatorType, object>[] vtPar)
        {
            var bean = GetBean(dbKey);
            return bean.DbHelper.GetDataTable(strCmd, bean.GetDbPar(vtPar));
        }
        /// <summary>
        /// 批量插入数据(直接插入)
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="tableName"></param>
        /// <param name="table"></param>
        /// <param name="columnMatch"></param>
        /// <returns></returns>
        public static int BulkWriteToDatabase(string dbKey, string tableName, DataTable table, Dictionary<string, string> columnMatch = default)
        {
            var bean = GetBean(dbKey);
            return bean.BulkHelper.InsertBulk(table, tableName, columnMatch);
        }

        /// <summary>
        /// 批量比较后插入
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="tableName">插入表名</param>
        /// <param name="table">插入来源数据，包含比较数据列</param>
        /// <param name="columnMatch">插入栏位与来源数据栏位匹配<源栏位，插入栏位></param>
        /// <param name="PARMS_WHERE">比较条件(插入栏位、比较符、源栏位),不存在时插入</param>
        /// <returns></returns>
        public static int BulkInsert(string dbKey, string tableName, DataTable table, Dictionary<string, string> columnMatch, params ValueTuple<string, OperatorType, string>[] PARMS_WHERE)
        {
            var bean = GetBean(dbKey);
            return bean.BulkHelper.InsertBatch(table, tableName, columnMatch, PARMS_WHERE);
        }
        /// <summary>
        /// 批量更新
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="tableName">更新表名</param>
        /// <param name="table">更新来源数据，包含比较数据列</param>
        /// <param name="columnMatch">更新栏位与来源数据栏位匹配<源栏位，更新栏位></param>
        /// <param name="PARMS_WHERE">比较条件(更新栏位、比较符、源栏位)，存在则更新</param>
        /// <returns></returns>
        public static int BulkUpdate(string dbKey, string tableName, DataTable table, Dictionary<string, string> columnMatch, params ValueTuple<string, OperatorType, string>[] PARMS_WHERE)
        {
            var bean = GetBean(dbKey);
            return bean.BulkHelper.UpdateBatch(table, tableName, columnMatch, PARMS_WHERE);
        }

        /// <summary>
        /// 批量插入或更新(存在则更新，不存在则插入)
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="tableName">表名</param>
        /// <param name="table">来源数据，包含比较数据列</param>
        /// <param name="insColumnMatch">插入栏位与来源数据栏位匹配<源栏位，插入栏位></param>
        /// <param name="updColumnMatch">更新栏位与来源数据栏位匹配<源栏位，更新栏位></param>
        /// <param name="PARMS_WHERE">比较条件(保存栏位、比较符、源栏位)</param>
        /// <returns></returns>
        public static (int InsCount, int UpdCount) BulkInsAndUpd(string dbKey, string tableName, DataTable table, Dictionary<string, string> insColumnMatch, Dictionary<string, string> updColumnMatch, params ValueTuple<string, OperatorType, string>[] PARMS_WHERE)
        {
            var bean = GetBean(dbKey);
            return bean.BulkHelper.InsAndUpdBatch(table, tableName, insColumnMatch, updColumnMatch, PARMS_WHERE);
        }

        /// <summary>
        /// 拼接sql语句(Insert)
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="tableName">表名</param>
        /// <param name="PARMS">参数(Key、Value)</param>
        /// <returns></returns>
        public static int SpliceSqlInsert(string dbKey, string tableName, params ValueTuple<string, object>[] PARMS_WHERE)
        {
            var bean = GetBean(dbKey);
            string strCmd = bean.GetSpliceInsertSql(tableName, PARMS_WHERE);
            return bean.DbHelper.Execute(strCmd, bean.GetDbPar(PARMS_WHERE));
        }
        /// <summary>
        /// 拼接sql语句(Update)
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="tableName">表名</param>
        /// <param name="PARMS_CONTENT">更新字段参数(Key、Value)</param>
        /// <param name="PARMS_WHERE">条件参数(Key、Value)</param>
        /// <returns></returns>
        public static int SpliceSqlUpdate(string dbKey, string tableName, Dictionary<string, object> PARMS_CONTENT, params (string, object)[] PARMS_WHERE)
        {
            return SpliceSqlUpdateByOperator(dbKey, tableName, PARMS_CONTENT, TntUtility.getEqualPar(PARMS_WHERE));
        }
        /// <summary>
        /// 拼接sql语句(Update)
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="tableName">表名</param>
        /// <param name="PARMS_CONTENT">更新字段参数(Key、Value)</param>
        /// <param name="PARMS_WHERE">条件参数(Key、Value)</param>
        /// <returns></returns>
        public static int SpliceSqlUpdateByOperator(string dbKey, string tableName, Dictionary<string, object> PARMS_CONTENT, params (string, OperatorType, object)[] PARMS_WHERE)
        {
            var bean = GetBean(dbKey);
            string strCmd = bean.GetSpliceUpdateSql(tableName, PARMS_CONTENT, PARMS_WHERE);
            IDataParameter[] updParam = bean.GetDbPar(TntUtility.DictionaryToValueTuple(PARMS_CONTENT));
            IDataParameter[] whrParam = bean.GetDbPar(PARMS_WHERE);
            List<IDataParameter> paramList = new List<IDataParameter>();
            paramList.AddRange(updParam);
            paramList.AddRange(whrParam);
            return bean.DbHelper.Execute(strCmd, paramList.ToArray());
        }
        /// <summary>
        /// 拼接sql语句(Select)
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="tableName">表名</param>
        /// <param name="cacheColumnName">redis字段</param>
        /// <param name="columnName">字段</param>
        /// <param name="PARMS_WHERE">条件</param>
        /// <returns></returns>
        public static DataTable SpliceSqlSelect(string dbKey, string tableName, string cacheColumnName, string columnName, params (string, object)[] PARMS_WHERE)
        {
            return SpliceSqlSelectByOperator(dbKey, tableName, cacheColumnName, columnName, TntUtility.getEqualPar(PARMS_WHERE));
        }
        /// <summary>
        /// 拼接sql语句(Select)
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="tableName">表名</param>
        /// <param name="cacheColumnName">redis字段</param>
        /// <param name="columnName">字段</param>
        /// <param name="PARMS_WHERE">条件</param>
        /// <returns></returns>
        public static DataTable SpliceSqlSelectByOperator(string dbKey, string tableName, string cacheColumnName, string columnName, params (string, OperatorType, object)[] PARMS_WHERE)
        {
            var bean = GetBean(dbKey);
            string strCmd = bean.GetSpliceSelectSql(tableName, cacheColumnName, columnName, PARMS_WHERE);
            return bean.DbHelper.GetDataTable(strCmd, bean.GetDbPar(PARMS_WHERE));
        }
        /// <summary>
        /// 拼接sql语句(Delete)
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="tableName">表名</param>
        /// <param name="PARMS_WHERE">条件参数(Key、Value)</param>
        /// <returns></returns>
        public static int SpliceSqlDelete(string dbKey, string tableName, params (string, object)[] PARMS_WHERE)
        {
            return SpliceSqlDeleteByOperator(dbKey, tableName, TntUtility.getEqualPar(PARMS_WHERE));
        }
        /// <summary>
        /// 拼接sql语句(Delete)
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="tableName">表名</param>
        /// <param name="PARMS_WHERE">条件参数(Key、Value)</param>
        /// <returns></returns>
        public static int SpliceSqlDeleteByOperator(string dbKey, string tableName, params (string, OperatorType, object)[] PARMS_WHERE)
        {
            var bean = GetBean(dbKey);
            string strCmd = bean.GetSpliceDeleteSql(tableName, PARMS_WHERE);
            return bean.DbHelper.Execute(strCmd, bean.GetDbPar(PARMS_WHERE));
        }

        #endregion


        #region 调用Procedure
        /// <summary>
        /// 调用存储过程返回DataTable,注意如果是ORACLE ,存储过程的最后一个参数需为 OUT SYS_REFCURSOR 类型
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="ProcedureName"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public static DataTable ProcedureRetDataTable(string dbKey, string ProcedureName, params ValueTuple<string, object>[] vtPar)
        {
            var bean = GetBean(dbKey);
            List<IDataParameter> listParams = new List<IDataParameter>();
            if (vtPar != null && vtPar.Length > 0)
                listParams.AddRange(bean.GetDbPar(vtPar));
            if (bean.DbType == TntDbType.ORACLE)
                listParams.Add(new OracleParameter("result", OracleDbType.RefCursor, ParameterDirection.Output));//这个result名称可随意定，后台存储过程的这个参数名与result不一致也没有关系，但其它参数则不行
            return bean.DbHelper.ProcedureRetDataTable(ProcedureName, listParams.ToArray());
        }
        /// <summary>
        /// 调用存储过程返回影响行数，注意存储过程最后一个参数名固定为ResultNum， 是传出参数out,且此参数在vtPar不存在，系统自动添加
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="ProcedureName"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public static int ProcedureRetNum(string dbKey, string ProcedureName, params ValueTuple<string, object>[] vtPar)
        {
            var bean = GetBean(dbKey);
            return bean.ProcedureRetNum(ProcedureName, bean.GetDbPar(vtPar));
        }
        /// <summary>
        /// 执行存储过程,返回所有参数
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="ProcedureName"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public static DataTable ProcedureRetParameter(string dbKey, string ProcedureName, params ValueTuple<string, object>[] vtPar)
        {
            var bean = GetBean(dbKey);
            return bean.DbHelper.ProcedureRetParameter(ProcedureName, bean.GetDbPar(vtPar));
        }
        /// <summary>
        /// 调用存储过程返回受影响的行数(ExecuteNonQuery 执行存储过程总是会返回-1，确认不会有问题可调用此方法,可用ProcedureRetNum代替)
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="ProcedureName"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public static int ProcedureNonQuery(string dbKey, string ProcedureName, params ValueTuple<string, object>[] vtPar)
        {
            var bean = GetBean(dbKey);
            return bean.DbHelper.ProcedureNonQuery(ProcedureName, bean.GetDbPar(vtPar));
        }

        #endregion



        #region Base
        public static readonly Dictionary<string, DatabaseBean> dicConnect = new Dictionary<string, DatabaseBean>();
        /// <summary>
        /// 向TNT添加数据库连接信息
        /// </summary>
        /// <param name="dbKey">数据库key</param>
        /// <param name="connstr">数据库连接字串</param>
        /// <param name="dbType">数据库类型</param>
        public static void AddConnectInfo(string dbKey, string connstr, TntDbType? dbType)
        {
            if (ContainsKey(dbKey)) dicConnect.Remove(dbKey);
            dicConnect.Add(dbKey, new DatabaseBean(dbType, connstr));
        }
        /// <summary>
        /// 判断tnt是否存在某数据库连接
        /// </summary>
        /// <param name="dbKey"></param>
        /// <returns></returns>
        public static bool ContainsKey(string dbKey) => dicConnect.ContainsKey(dbKey);
        /// <summary>
        /// 移除数据库连接信息
        /// </summary>
        /// <param name="dbKey"></param>
        /// <returns></returns>
        public static bool RemoveConnectInfo(string dbKey)
        {
            return dicConnect.Remove(dbKey);
        }
        public static DatabaseBean GetBean<T>() where T : class, new()
        {
            string dbKey = new T().GetType()?.GetCustomAttr<DataBaseAttribute>(typeof(DataBaseAttribute))?.ConfigName ?? "";

            if (string.IsNullOrWhiteSpace(dbKey)) throw new System.Exception("请添加ConnectInfo");
            return GetBean(dbKey);
        }
        public static string GetTableName<T>() where T : class, new()
        {
            return new T().GetType()?.GetCustomAttr<TableNameAttribute>(typeof(TableNameAttribute))?.TableName ?? "";
        }
        public static DatabaseBean GetBean(string dbKey)
        {
            if (!dicConnect.ContainsKey(dbKey)) throw new System.Exception("请添加ConnectInfo");
            else return dicConnect[dbKey];
        }

        /// <summary>
        /// 设置日期格式转字符串格式(此为默认格式：日期转换为字符串后存储，以使不同数据库存储相同的内容 ) 2022-4-17 
        /// </summary>
        public static void SetDateToString() => DatetimeSaveType.SetDateToString();
        /// <summary>
        /// 设置日期以原日期格式保存(如果数据库与实体栏柆都是日期格式，则需设置此模式，因ORACLE与POSTGRE 不能直接将字符串保存为日期格式，也不能直接比较)
        /// </summary>
        public static void SetDateToDate() => DatetimeSaveType.SetDateToDate();
        /// <summary>
        /// 是否为 以日期数据格式保存
        /// </summary>
        public static void IsDateToDate() => DatetimeSaveType.IsDateToDate();
        /// <summary>
        /// 是否为日期转字符串格式保存
        /// </summary>
        public static void IsDateToString() => DatetimeSaveType.IsDateToString();

        /// <summary>
        /// DataTable转换为List
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static List<T> ToList<T>(this DataTable dt) where T : new()
        {
            List<T> ls = new List<T>();
            foreach (DataRow dr in dt.Rows)
            {
                T temp = new T();
                ls.Add(dr.ToPropertyModel<T>(dt.Columns, temp));
            }
            return ls;
        }

        /// <summary>
        /// DataTable转换为List(没有泛型，转换成匿名类)
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static List<Object> ToObjList(this DataTable data)
        {
            var objectList = new List<Object>();
            foreach (DataRow row in data?.Rows)
            {
                dynamic dataItem = new ExpandoObject();
                var dataItemDic = dataItem as IDictionary<string, object>;
                foreach (DataColumn col in data.Columns)
                {
                    var name = col.ColumnName;
                    dataItemDic[name] = row[name];
                }
                objectList.Add(dataItem);
            }
            return objectList;
        }
        #endregion
    }
}
