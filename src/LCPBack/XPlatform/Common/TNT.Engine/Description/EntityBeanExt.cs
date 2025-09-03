using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace TNT.Engine.Description
{
    public class EntityBeanExt<T> : EntityBean<T> where T : new()
    {

        public TableInfo tableInfo;
        /// <summary>
        /// 匿名类对象
        /// </summary>
        public object anonymousObj;
        /// <summary>
        /// 栏柆匹配
        /// </summary>
        public Dictionary<string, string> colMatch;
        bool isInsert;
        /// <summary>
        /// 数据对象的实体描述
        /// </summary
        /// <param name="dbKey">数据库类型</param>
        /// <param name="tableInfo">表格信息</param>
        /// <param name="anonymousObj">匿名数据对象</param>
        /// <param name="colMatch">栏位匹配</param>
        /// <param name="isInsert">是否插入</param>
        public EntityBeanExt(string dbKey, TableInfo tableInfo, object anonymousObj, Dictionary<string, string> colMatch = default, bool isInsert = false)
        {
            this.DefaultKey = dbKey;
            this.tableInfo = tableInfo;
            this.TableName = tableInfo.TableName;
            this.anonymousObj = anonymousObj;
            this.colMatch = colMatch;
            this.isInsert = isInsert;
        }
        /// <summary>
        /// 所有字段
        /// </summary>
        public override List<EntityProperty> All
        {
            get
            {
                var tmp = new List<EntityProperty>();
                tableInfo?.Columns.ForEach(x => tmp.Add(new EntityProperty().GetInfo(x, anonymousObj, colMatch, isInsert)));
                return tmp;
            }
        }
        /// <summary>
        /// 获取字段（一般更新）
        /// </summary>
        /// <returns></returns>
        public List<EntityProperty> GetEntityProperties()
        {
            PropertyInfo[] properties = anonymousObj.GetType().GetProperties();
            return Other.Where(p =>
            {
                if (colMatch.ContainsKey(p.Name))//如果存在匹配栏位
                {
                    return properties.Any(x => x.Name == colMatch[p.Name]);//看匹配对应栏位在更新数据中是否存在
                }
                return properties.Any(x => x.Name == p.Name);//直接查看更新数据中是否存在此栏位
            }).ToList();
        }

    }
}
