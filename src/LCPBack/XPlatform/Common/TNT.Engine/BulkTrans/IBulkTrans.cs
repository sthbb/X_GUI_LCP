using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using TNT.Engine.Entity;

namespace TNT.Engine.BulkTrans
{
    interface IBulkTrans
    {
        /// <summary>
        /// 直接批量插入
        /// </summary>
        /// <param name="table"></param>
        /// <param name="tableName"></param>
        /// <param name="columnMatch">插入栏位匹配<table栏位,tableName栏位>,可null</param>
        /// <param name="con">是否有外部连接及事务</param>
        /// <returns></returns>
        int InsertBulkTrans(DataTable table, string tableName, Dictionary<string, string> columnMatch, Tuple<DbConnection, DbTransaction> con);
        /// <summary>
        /// 批量比较插入
        /// </summary>
        /// <param name="table">待更新数据(包含比较栏位数据)</param>
        /// <param name="tableName">插入表名</param>
        /// <param name="columnMatch">插入栏位匹配<table栏位,tableName栏位>,可null</param>
        /// <param name="where">比较条件(tableName栏位、比较符、table栏位)</param>
        /// <param name="con">是否有外部连接及事务</param>
        /// <param name="releaseResouceList">其它非con事务内的资源待释放列表</param>
        /// <returns></returns>
        int InsertBatchTrans(DataTable table, string tableName, Dictionary<string, string> columnMatch, (string, OperatorType, string)[] where, Tuple<DbConnection, DbTransaction> con, ref List<string> releaseResouceList);
        /// <summary>
        /// 批量比较更新
        /// </summary>
        /// <param name="table">待更新数据(包含比较栏位数据)</param>
        /// <param name="tableName">更新表名</param>
        /// <param name="columnMatch">更新栏位<table栏位,tableName栏位></param>
        /// <param name="where">比较条件(tableName栏位、比较符、table栏位)</param>
        /// <param name="con">是否有外部连接及事务</param>
        /// <returns></returns>
        int UpdateBatchTrans(DataTable table, string tableName, Dictionary<string, string> columnMatch, (string, OperatorType, string)[] where, Tuple<DbConnection, DbTransaction> con, ref List<string> releaseResouceList);
        /// <summary>
        /// 批量比较插入或更新
        /// </summary>
        /// <param name="table">待插入或更新数据(包含比较栏位数据)</param>
        /// <param name="tableName">插入或更新表名</param>
        /// <param name="insColumnMatch">插入栏位<table栏位,tableName栏位></param>
        /// <param name="updColumnMatch">更新栏位<table栏位,tableName栏位></param>
        /// <param name="where">比较条件(tableName栏位、比较符、table栏位)</param>
        /// <param name="con">是否有外部连接及事务</param>
        /// <returns></returns>
        (int insCount, int updCount) InsAndUpdBatchTrans(DataTable table, string tableName, Dictionary<string, string> insColumnMatch, Dictionary<string, string> updColumnMatch, (string, OperatorType, string)[] where, Tuple<DbConnection, DbTransaction> con, ref List<string> releaseResouceList);
        /// <summary>
        /// 事务提交或回滚后的非本事务内的资源释放(为了辅助批量作业事务运行，加入了一些非事务内的资源，这些资源因参与到本事务中，事务未提交或回滚时不能立即释放，需事务提交或回滚时才能释放)
        /// </summary>
        /// <param name="releaseResouceList"></param>
        /// <returns></returns>
        void ReleaseResouce(List<string> releaseResouceList);
    }
}
