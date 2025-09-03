using System;
using System.Collections.Generic;
using System.Text;
using TNT.Engine.Description;

namespace TNT.Engine.Dev.SqlStrComm
{
    public abstract class DevCmdBase
    {
        /// <summary>
        /// 创建表操作, 不同数据库不同的语句, 需分别重载此方法编写Sql语句
        /// </summary> 
        /// <param name="model"></param>
        /// <returns></returns>
        public abstract string CreateTable<T>(EntityBean<T> model) where T : new();

        /// <summary>
        /// 获得C#类型对应的数据库类型.
        /// </summary>
        /// <param name="t"></param>
        /// <returns></returns>
        public abstract string GetTypeOnSql(Type t);

        /// <summary>
        /// NameConstructor 
        /// 有时字段名或表明无意中使用了关键字，执行SQL语句时会报错，在SQL Server Sqlite中用[]包裹即可，但在Oracle中需要用""包裹。
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public virtual string nc(string name)
        {
            return $" [{name}] ";
        }

        /// <summary>
        /// 按照参数拼装字段名
        /// </summary>
        /// <param name="lf"></param>
        /// <returns></returns>
        public virtual string GetNameStr(List<EntityProperty> lf)
        {
            StringBuilder sbName = new StringBuilder();
            lf.ForEach(f =>
            {
                sbName.Append(nc(f.Name) + ",");
            });
            return sbName.ToString().TrimEnd(',');
        }

    }
}