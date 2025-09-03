using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TNT.Engine.Entity;
using TNT.Engine.Utilities;

namespace TNT.Engine.Description
{
    public class EntityBean<T> where T : new()
    {
        /// <summary>
        /// 对应的实体对象
        /// </summary>
        public T myEntity;
        /// <summary>
        /// 数据库中的表名
        /// </summary>
        public string TableName;
        /// <summary>
        /// 所有字段
        /// </summary>
        public virtual List<EntityProperty> All
        {
            get
            {
                //将Model的属性放入List列表方便查询
                var tmp = new List<EntityProperty>();
                //GetFields取字段,不带get set; 
                //GetProperties取属性, 带有get set  
                var eType = myEntity.GetType();
                var PropertiesAll = eType.GetProperties();
                foreach (PropertyInfo pi in PropertiesAll)
                {
                    tmp.Add(new EntityProperty().GetInfo(pi, myEntity));
                }
                return tmp.Where(p => !p.IsNoField).ToList();
            }
        }
        /// <summary>
        /// 剔除Null和默认值
        /// int类型默认值为0，如果剔除了将不能更新为0， 所以这里int类型的不做处理。
        /// </summary>
        public List<EntityProperty> AllWithOutNullAndDefault
        {
            get
            {
                return All.Where(p =>
                {
                    switch (p.Value)
                    {
                        case DateTime dateN when dateN <= default(DateTime):
                        case string val when string.IsNullOrEmpty(val):
                        case Guid guid when guid == default:
                        case null:
                            //空值和Null值不插入 
                            return false;
                        default:
                            return true;
                    }
                }).ToList();
            }
        }
        /// <summary>
        /// 主键
        /// </summary>
        public List<EntityProperty> PK { get { return All.Where(p => p.IsKey).ToList(); } }

        /// <summary>
        /// 非主键字段
        /// </summary>
        public List<EntityProperty> Other { get { return All.Where(p => !p.IsKey).ToList(); } }

        /// <summary>
        /// 非主键字段
        /// </summary>
        public List<EntityProperty> OtherWithOutNullAndDefault { get { return AllWithOutNullAndDefault.Where(p => !p.IsKey).ToList(); } }


        public List<EntityProperty> GetEntityProperties(GenParType genParType)
        {
            switch (genParType)
            {
                case GenParType.AllWithOutNullAndDefault:
                    return AllWithOutNullAndDefault;
                case GenParType.OtherWithOutNullAndDefault:
                    return OtherWithOutNullAndDefault;
                case GenParType.ALL:
                    return All;
                case GenParType.Other:
                    return Other;
                case GenParType.PK:
                default:
                    return PK;
            }
        }

        /// <summary>
        /// 数据库类型
        /// </summary>
        public string DefaultKey;


        /// <summary>
        /// 数据对象的实体描述
        /// </summary>
        /// <param name="baseEntity">数据对象</param>
        /// <param name="isGetDbConfig">是否获得数据库对象</param>
        public EntityBean(T baseEntity = default(T))
        {
            if (baseEntity == null)
            {
                myEntity = new T();
            }
            else myEntity = baseEntity;
            var eType = myEntity.GetType();
            #region 获取表名
            //1.获取标签里的表名
            var tableAttribute = eType.GetCustomAttr<TableNameAttribute>(typeof(TableNameAttribute));
            //2.如果标注里有指定表名则按照标注
            if (tableAttribute != null) TableName = tableAttribute.TableName;
            //3.如果标签里没有设置表名,则将默认以类名作为表名
            else
            {
                //通过反射获取类名,作为表名 
                TableName = eType.Name;
                //Fix bug, 泛型model反射取得的类名会带有`1字符
                if (TableName.IndexOf('`') > 0) TableName = TableName.Substring(0, TableName.IndexOf('`'));
            }
            #endregion 
            var dbAttribute = eType.GetCustomAttr<DataBaseAttribute>(typeof(DataBaseAttribute));
            DefaultKey = dbAttribute?.ConfigName;
        }


    }

}
