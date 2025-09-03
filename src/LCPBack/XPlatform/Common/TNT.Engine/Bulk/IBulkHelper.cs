using System.Collections.Generic;
using System.Data;
using TNT.Engine.Entity;

namespace TNT.Engine.Bulk
{
    public interface IBulkHelper
    {
        /// <summary>
        /// 直接批量插入
        /// </summary>
        /// <param name="table"></param>
        /// <param name="tableName"></param>
        /// <param name="columnMatch"></param>
        /// <returns></returns>
        int InsertBulk(DataTable table, string tableName, Dictionary<string, string> columnMatch = default);
        /// <summary>
        /// 批量比较插入
        /// </summary>
        /// <param name="table">待更新数据(包含比较栏位数据)</param>
        /// <param name="tableName">插入表名</param>
        /// <param name="columnMatch">插入栏位</param>
        /// <param name="where">比较条件</param>
        /// <returns></returns>
        int InsertBatch(DataTable table, string tableName, Dictionary<string, string> columnMatch, params (string, OperatorType, string)[] where);
        /// <summary>
        /// 批量比较更新
        /// </summary>
        /// <param name="table">待更新数据(包含比较栏位数据)</param>
        /// <param name="tableName">更新表名</param>
        /// <param name="columnMatch">更新栏位</param>
        /// <param name="where">比较条件</param>
        /// <returns></returns>
        int UpdateBatch(DataTable table, string tableName, Dictionary<string, string> columnMatch, params (string, OperatorType, string)[] where);
        /// <summary>
        /// 批量比较插入或更新
        /// </summary>
        /// <param name="table">待插入或更新数据(包含比较栏位数据)</param>
        /// <param name="tableName">插入或更新表名</param>
        /// <param name="insColumnMatch">插入栏位</param>
        /// <param name="updColumnMatch">更新栏位</param>
        /// <param name="where">比较条件</param>
        /// <returns></returns>
        (int insCount, int updCount) InsAndUpdBatch(DataTable table, string tableName, Dictionary<string, string> insColumnMatch, Dictionary<string, string> updColumnMatch, params (string, OperatorType, string)[] where);
    }
}
