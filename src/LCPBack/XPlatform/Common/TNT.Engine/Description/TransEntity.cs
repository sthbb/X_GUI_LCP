using System.Collections.Generic;
using System.Data.Common;
using TNT.Engine.DataBaseComm;
using TNT.Engine.Entity;

namespace TNT.Engine.Description
{
    public class TransEntity
    {
        public TransType transType;
        public IDbHelper dbHelper;
        public (string, List<DbParameter>) transSqlStr;

        /// <summary>
        /// 从EntityInfo获得要执行的Sql
        /// </summary>
        /// <param name="entityInfo"></param>
        public void SetTransEntity<T>(T entity, TransType transType) where T : class, new()
        {
            var bean = tnt.GetBean<T>();
            dbHelper = bean.DbHelper;
            switch (transType)
            {
                case TransType.Delete:
                    transSqlStr = bean.DelCmd(entity);
                    break;
                case TransType.Insert:
                    transSqlStr = bean.InsertCmd(entity);
                    break;
                case TransType.Update:
                    transSqlStr = bean.UpdateCmd(entity);
                    break;
                default:
                    break;
            }
        }

    }
}
