using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using TNT.Engine.Action;
using TNT.Engine.Entity;
using TNT.Engine.Utilities;


namespace TNT.Engine.SqlStrComm.MultiTable
{
    ////===============================================================================================================================////
    ////===============================================================================================================================////
    ////调用示例:
    ////参照SQL:（非postgre sql）
    ////string sql= "SELECT T1.TASK_ID,T2.TASK_GROUP,T2.TASK_NAME+'-'+T2.TASK_VERSION TASK_NAME,T1.RUN_SEQ, " +
    ////   "       'N' LIMIT_RUN ,T3.SQL_CONTENT FROM_SQL_CONTENT,T4.SQL_CONTENT TO_SQL_CONTENT " +
    ////   " FROM E_TASK_RUN_MATCH T1 " +
    ////   " INNER JOIN E_TASK T2 ON T1.TASK_ID = T2.TASK_ID " +
    ////   " LEFT JOIN E_TASK_FROM T3 ON T3.FROM_ID=T2.FROM_ID " +
    ////   " LEFT JOIN E_TASK_TO T4 ON T4.TO_ID = T2.TO_ID " +
    ////   $"WHERE T1.TASK_MATCH_ID = '{taskMatchId}' ORDER BY T1.TASK_ID ";

    ////如果多表查询中没有同名表格，则可以不必输入表格别名，但调用方法中如果有other..的参数，这个里面的栏位前要带别名（如果不是自己设的别名，则可以调用 multi.GetTableAlias<ETaskEntity>()来获取别名）
    ////注意：只有带other..的参数的内容才会有可能显式的用到别名，其它的参数其栏位信息前可带或可不带别名,
    ////注意：当前访问数据库是postgre, 在other参数内容中，需做数据库相关的改写才行,所以尽量不要写other ,会降低数据库无关性
    //MultiTableSelect multi = tnt.GetSelectMulti();
    //multi.SelectColumn<ETaskRunMatchEntity>("T1", "'N' \"LIMIT_RUN\"", "TASK_ID", "RUN_SEQ");//T1 可以不输入，可为空，系统会自动生成对应别名。当前表实体所有栏位都显示可用*代替 ，TASK_ID = T1.TASK_ID
    //multi.SelectColumn<ETaskEntity>("T2", "T2.\"TASK_NAME\"||'-'||T2.\"TASK_VERSION\" \"TASK_NAME\" ", "TASK_GROUP");
    //multi.SelectColumn<ETaskFromEntity>("T3", "T3.\"SQL_CONTENT\" \"FROM_SQL_CONTENT\"");
    //multi.SelectColumn<ETaskToEntity>("T4", "T4.\"SQL_CONTENT\" \"TO_SQL_CONTENT\"");
    //multi.FromTableJoin<ETaskRunMatchEntity, ETaskEntity>("T1", "T2",JoinType.InnerJoin,"",("TASK_ID", "TASK_ID"));//T1，T2的别名可都为空，因前面有设置好别名，系统会自动获取到，如果有同名表，则必须输入指定别名
    //multi.FromTableJoin<ETaskEntity, ETaskFromEntity>("", "", JoinType.LeftJoin, "", ("FROM_ID",OperatorType.Equal, "FROM_ID"));//别名输入规则同上，在此方法中别名都设为空(T2,T3)
    //multi.FromTableJoin<ETaskEntity, ETaskToEntity>("", "", JoinType.LeftJoin, "", ("TO_ID", "TO_ID"));//别名输入规则同上，在此方法中别名都设为空(T2,T4)
    //multi.Where<ETaskRunMatchEntity>("T1","ORDER BY T1.\"TASK_ID\" ", ("TASK_MATCH_ID", "3913898d-bb71-4862-8868-6366d78d3afb"));//where 可以没有，

    //DataTable dt = tnt.SelectMultiByPage(multi, 1, 2);//分页查询
    ////DataTable dt = tnt.SelectMulti(multi);
    //List<TaskExtraVM> vm = dt.ToList<TaskExtraVM>();
    ////===============================================================================================================================////
    ////===============================================================================================================================////

    /// <summary>
    /// 可执行简单多表查询，不能包含有子查询的语句（如果子查询放在other字串中时则可查询，注意other 字符会降低不同数据库无关性功能)
    /// </summary>
    public class MultiTableSelect
    {
        private readonly Dictionary<string, DatabaseBean> _dicConnect;
        private string _dbKey;
        private DatabaseBean _dbBean;
        private string _other = "";
        private const string _AliasPre = "ALI_";//自动设置的表格别名前缀，最好特殊一点，能同手工设置的同名表的别名区别开来。
        private Dictionary<string, (string, List<string>)> _tableDic = new Dictionary<string, (string, List<string>)>();//别名,表名及表栏位list
        private Dictionary<string, (string, List<string>)> _SelectDic = new Dictionary<string, (string, List<string>)>();// 别名,other 及 列名list
        private Dictionary<string, (JoinType, ValueTuple<string, OperatorType, string>[], string)> _FromDic = new Dictionary<string, (JoinType, ValueTuple<string, OperatorType, string>[], string)>();//key： 别名1+','+别名2,()
        private Dictionary<string, ValueTuple<string, OperatorType, object>[]> _WhereDic = new Dictionary<string, ValueTuple<string, OperatorType, object>[]>();//key： 别名,()

        public MultiTableSelect(Dictionary<string, DatabaseBean> dicConnect) => _dicConnect = dicConnect;

        /// <summary>
        /// SELECT :查询栏位 
        /// </summary>
        /// <typeparam name="T">表实体</typeparam>
        /// <param name="sameTableAlias">多表查询中同名表的别名，不是同名表的可以不设置此别名，由系统自动生成</param>
        /// <param name="otherColumn">其它复杂栏位信息（如包含有表达式、聚合函数或栏位别名或 其它的栏位信息）</param>
        /// <param name="columns">查询的表栏位数组(栏位前可加别名前缀或不加)</param>
        /// <returns></returns>
        public MultiTableSelect SelectColumn<T>(string sameTableAlias, string otherColumn, params string[] columns) where T : class, new()
        {
            GetDbBean<T>();
            string alisno = sameTableAlias;
            if (string.IsNullOrEmpty(sameTableAlias))
                alisno = SetTableAlias<T>();//自动设置并获取别名
            else
                SetSameTableAlias<T>(sameTableAlias);//设置手工设置的同名表别名（当然，不是同名表也同样可以手工设置别名，一般来说没有必要去设）

            otherColumn = (otherColumn == null ? "" : otherColumn).Trim().TrimStart(',').TrimEnd(',');
            if (_SelectDic.ContainsKey(alisno))
            {
                (string other, List<string> column) = _SelectDic[alisno];
                if (columns != null && columns.Count() > 0) column.AddRange(columns);
                other += string.IsNullOrEmpty(other) ? otherColumn : "," + otherColumn;
                _SelectDic[alisno] = (other, column);
            }
            else
            {
                List<string> column = new List<string>();
                if (columns != null && columns.Count() > 0)
                    column = columns.ToList();
                _SelectDic.Add(alisno, (otherColumn, column));
            }
            return this;
        }

        /// <summary>
        /// FROM :添加两表关联 （注意表格关联的先后串联关系）
        /// </summary>
        /// <typeparam name="T1">表实体1，注意实体排序先后关系</typeparam>
        /// <typeparam name="T2">表实体2，注意实体排序先后关系</typeparam>
        /// <param name="sameTableAlias1">对应T1：多表查询中同名表的别名，不是同名表的一般不需设置此别名</param>
        /// <param name="sameTableAlias2">对应T2：多表查询中同名表的别名，不是同名表的一般不需设置此别名</param>
        /// <param name="joinType">表连接方式： T1 joinType T2</param>
        /// <param name="otherOn">手工输入的其它条件（可在此写常量参数，条件栏位前最好带上表格别名）</param>
        /// <param name="joinOn">表连接条件 on( 注意on条件不要写常量参数，必须写两表关联栏位，关联栏位前可加别名前缀或不加)</param>
        /// <returns></returns>
        public MultiTableSelect FromTableJoin<T1, T2>(string sameTableAlias1, string sameTableAlias2, JoinType joinType, string otherOn, params ValueTuple<string, string>[] joinOn) where T1 : class, new() where T2 : class, new()
        {
            List<ValueTuple<string, OperatorType, string>> tWhere = new List<(string, OperatorType, string)>();
            if (joinOn != null)
                foreach (var p in joinOn)
                    tWhere.Add((p.Item1, OperatorType.Equal, p.Item2));
            return FromTableJoin<T1, T2>(sameTableAlias1, sameTableAlias2, joinType, otherOn, tWhere.ToArray());
        }

        /// <summary>
        /// FROM :添加两表关联 （注意表格关联的先后串联关系）
        /// </summary>
        /// <typeparam name="T1">表实体1，注意实体排序先后关系</typeparam>
        /// <typeparam name="T2">表实体2，注意实体排序先后关系</typeparam>
        /// <param name="sameTableAlias1">对应T1：多表查询中同名表的别名，不是同名表的可以不设置此别名</param>
        /// <param name="sameTableAlias2">对应T2：多表查询中同名表的别名，不是同名表的可以不设置此别名</param>
        /// <param name="joinType">表连接方式： T1 joinType T2 </param>
        /// <param name="otherOn">手工输入的其它条件（可在此写常量参数，条件栏位前最好带上表格别名）</param>
        /// <param name="joinOn">表连接条件 on( 注意on条件不要写常量参数，必须写两表关联栏位，关联栏位前可加别名前缀或不加)</param>
        /// <returns></returns>
        public MultiTableSelect FromTableJoin<T1, T2>(string sameTableAlias1, string sameTableAlias2, JoinType joinType, string otherOn, params ValueTuple<string, OperatorType, string>[] joinOn) where T1 : class, new() where T2 : class, new()
        {
            GetDbBean<T1>();
            GetDbBean<T2>();
            string Alias1 = sameTableAlias1;
            string Alias2 = sameTableAlias2;
            if (string.IsNullOrEmpty(sameTableAlias1))
                Alias1 = SetTableAlias<T1>();//自动设置并获取别名
            else
                SetSameTableAlias<T1>(sameTableAlias1);

            if (string.IsNullOrEmpty(sameTableAlias2))
                Alias2 = SetTableAlias<T2>();//自动设置并获取别名
            else
                SetSameTableAlias<T2>(sameTableAlias2);

            if (_FromDic.ContainsKey(Alias1 + "," + Alias2))
                throw new System.Exception("请不要重要添加两表关联关系");
            _FromDic.Add(Alias1 + "," + Alias2, (joinType, joinOn, otherOn));
            return this;
        }

        /// <summary>
        /// WHERE: 添加where
        /// </summary>
        /// <typeparam name="T">表实体(条件相关的实体)</typeparam>
        /// <param name="tableAlias">表实体T的别名</param>
        /// <param name="other">手输其它条件（多表时注意条件前要加表的别名）</param>
        /// <param name="vtWhere">WHERE 条件（注意条件要写常量参数，不能写两表关联项，条件栏位前可加别名前缀或不加）</param>
        /// <returns></returns>
        public MultiTableSelect Where<T>(string tableAlias = "", string other = "", params ValueTuple<string, object>[] vtWhere) where T : class, new()
        {
            return Where<T>(tableAlias, other, TntUtility.getEqualPar(vtWhere));
        }

        /// <summary>
        /// WHERE: 添加where
        /// </summary>
        /// <typeparam name="T">表实体(条件相关的实体)</typeparam>
        /// <param name="tableAlias">表实体T的别名</param>
        /// <param name="other">手输其它条件（注意条件前要加表的别名及AND，GROUP BY 及 ORDER BY 也可放在这里面）</param>
        /// <param name="vtWhere">WHERE 条件（注意条件要写常量参数，不能写两表关联项，条件栏位前可加别名前缀或不加）</param>
        /// <returns></returns>
        public MultiTableSelect Where<T>(string tableAlias = "", string other = "", params ValueTuple<string, OperatorType, object>[] vtWhere) where T : class, new()
        {
            if (!string.IsNullOrEmpty(other))
                _other += " " + other;
            string alisno = tableAlias;
            if (string.IsNullOrEmpty(tableAlias))
            {
                alisno = GetTableAlias<T>();
            }
            if (string.IsNullOrEmpty(alisno))
            {
                throw new System.Exception("请先添加表的关联关系!");
            }
            ValueTuple<string, OperatorType, object>[] vtWhere2;
            if (_WhereDic.TryGetValue(alisno, out vtWhere2))
            {
                List<(string, OperatorType, object)> list = vtWhere2.ToList();
                list.AddRange(vtWhere);
                _WhereDic[alisno] = list.ToArray();
            }
            else
            {
                _WhereDic.Add(alisno, vtWhere);
            }
            return this;
        }

        /// <summary>
        /// 获取多表查询SQL及参数array
        /// </summary>
        /// <returns></returns>
        public (string, IDataParameter[]) GetMultiSelectSql()
        {
            if (_SelectDic.Count == 0 || _FromDic.Count == 0)
                throw new System.Exception("请先设置查询栏位或相关表!");
            string selectSql = GetSelectCol();
            string fromSql = GetFromSql();
            (string whereSql, IDataParameter[] par) = GetWhereSql();
            whereSql = string.IsNullOrEmpty(whereSql) ? "" : " WHERE " + whereSql;
            string strcmd = $" SELECT {selectSql} FROM {fromSql} {whereSql}";
            return (strcmd, par);
        }
        /// <summary>
        /// 获取多表查询总行数SQL
        /// </summary>
        /// <returns></returns>
        public (string, IDataParameter[]) GetMultiSelectSqlTotal()
        {
            (string strcmd, IDataParameter[] par) = GetMultiSelectSql();
            var sql = _dbBean.SqlStr.SelectCount(strcmd);
            return (sql, par);
        }

        /// <summary>
        /// 获取DatabaseBean
        /// </summary>
        /// <returns></returns>
        public DatabaseBean GetBean() => _dbBean;

        /// <summary>
        /// 获取表格别名
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public string GetTableAlias<T>() where T : class, new()
        {
            string tableName = new T().GetType()?.GetCustomAttr<TableNameAttribute>(typeof(TableNameAttribute))?.TableName ?? "";
            foreach (var item in _tableDic)
            {
                if (item.Value.Item1 == tableName) return item.Key;
            }
            return "";
        }

        private string GetSelectCol()
        {
            StringBuilder strBuilder = new StringBuilder();
            foreach (var item in _SelectDic)
            {
                item.Value.Item2?.ForEach(x =>
                {
                    if (x.IndexOf(".") != -1)//有加别名前缀
                        strBuilder.Append(x.Split(".")[0] + "." + _dbBean.SqlStr.nc(x.Split(".")[1]) + ",");
                    else
                        strBuilder.Append(item.Key + "." + _dbBean.SqlStr.nc(x).TrimStart() + ",");
                });
                if (!string.IsNullOrEmpty(item.Value.Item1)) strBuilder.Append(item.Value.Item1 + ",");
            }
            return strBuilder.ToString().TrimEnd(',') + System.Environment.NewLine;
        }

        private string GetFromSql()
        {
            //Dictionary<string, (JoinType, ValueTuple<string, OperatorType, string>[])> _FromDic
            StringBuilder strBuilder = new StringBuilder();
            List<string> existAlias = new List<string>();
            foreach (var item in _FromDic)
            {
                string[] aliasArr = item.Key.Split(",");
                (string tableName1, List<string> columns1) = _tableDic[aliasArr[0]];
                (string tableName2, List<string> columns2) = _tableDic[aliasArr[1]];
                if (!existAlias.Contains(aliasArr[0]) && !existAlias.Contains(aliasArr[1]))
                {
                    existAlias.Add(aliasArr[0]);
                    existAlias.Add(aliasArr[1]);
                    strBuilder.Append($" {_dbBean.SqlStr.nc(tableName1)} AS {aliasArr[0]} " + System.Environment.NewLine);

                    strBuilder.Append($"{GetJoinTypeStr(item.Value.Item1)}{_dbBean.SqlStr.nc(tableName2)} AS {aliasArr[1]} ");
                    strBuilder.Append(GetOnSql(item.Value.Item2, item.Value.Item3, columns1, columns2, aliasArr[0], aliasArr[1]));
                    strBuilder.Append(System.Environment.NewLine);
                }
                else if (existAlias.Contains(aliasArr[0]) && !existAlias.Contains(aliasArr[1]))
                {
                    existAlias.Add(aliasArr[1]);
                    strBuilder.Append($"{GetJoinTypeStr(item.Value.Item1)}{_dbBean.SqlStr.nc(tableName2)} AS {aliasArr[1]} ");
                    strBuilder.Append(GetOnSql(item.Value.Item2, item.Value.Item3, columns1, columns2, aliasArr[0], aliasArr[1]));
                    strBuilder.Append(System.Environment.NewLine);
                }
                else
                {
                    throw new System.Exception("表格关联有误!");
                }
            }
            return strBuilder.ToString();
        }

        private (string, DbParameter[]) GetWhereSql()
        {
            //Dictionary<string, ValueTuple<string, OperatorType, object>[]> _WhereDic
            StringBuilder strBuilder = new StringBuilder();
            List<DbParameter> listParam = new List<DbParameter>();
            bool isFirst = true;
            foreach (var item in _WhereDic)
            {
                List<(string, OperatorType, object)> list = item.Value.ToList();
                list.ForEach(x =>
                {
                    strBuilder.Append(isFirst ? " " : " AND ");
                    isFirst = false;
                    string paramLeft = "";
                    string paramRigth = "";
                    if (x.Item1.IndexOf(".") != -1)//如果有加别名前缀
                    {
                        string[] colArr = x.Item1.Split(".");
                        paramLeft = $"{colArr[0]}.{_dbBean.SqlStr.nc(colArr[1]).TrimStart()}";
                        paramRigth = _dbBean.SqlStr.pc(colArr[1]);
                    }
                    else
                    {
                        paramLeft = $"{item.Key}.{_dbBean.SqlStr.nc(x.Item1).TrimStart()}";
                        paramRigth = _dbBean.SqlStr.pc(x.Item1);
                    }

                    if (x.Item2.Equals(OperatorType.Between))
                    {
                        strBuilder.Append($"{paramLeft} {_dbBean.SqlStr.GetOperatorStr(OperatorType.GreaterEqual)} {paramRigth + "X"}");
                        strBuilder.Append($" AND {paramLeft} {_dbBean.SqlStr.GetOperatorStr(OperatorType.LessEqual)} {paramRigth}");
                    }
                    else if (x.Item2.Equals(OperatorType.In) || x.Item2.Equals(OperatorType.NotIn))
                    {
                        int count = ((List<string>)x.Item3).Count;
                        List<string> inList = new List<string>();
                        for (int i = 0; i < count; i++)
                        {
                            inList.Add($"{_dbBean.SqlStr.pc(x.Item1)}_IN{(i + 1)}");
                        }
                        strBuilder.Append($" {paramLeft} {_dbBean.SqlStr.GetOperatorStr(x.Item2)} ({string.Join(',', inList)})");
                    }
                    else
                    {
                        strBuilder.Append($"{paramLeft} {_dbBean.SqlStr.GetOperatorStr(x.Item2)} {paramRigth}");
                    }
                });
                DbParameter[] subParam = _dbBean.GetDbPar(list.ToArray());
                listParam.AddRange(subParam);
            }
            string strCmd = strBuilder.ToString();
            if (string.IsNullOrEmpty(strCmd)) strCmd = " 1=1 ";
            if (!string.IsNullOrEmpty(_other))
                strCmd += _other;
            return (strCmd, listParam.ToArray());
        }

        private string GetJoinTypeStr(JoinType joinType)
        {
            switch (joinType)
            {
                case JoinType.FullJoin: return " FULL JOIN ";
                case JoinType.InnerJoin: return " INNER JOIN ";
                case JoinType.LeftJoin: return " LEFT JOIN ";
                case JoinType.RightJoin: return " RIGHT JOIN ";
            }
            return "";
        }

        private string GetOnSql(ValueTuple<string, OperatorType, string>[] onArray, string other, List<string> columns1, List<string> columns2, string aliasno1, string aliasno2)
        {
            bool existOn = false;
            StringBuilder strBuilder = new StringBuilder();
            foreach (var item in onArray)
            {
                //如果条件栏位前都有加上别名前缀
                if (item.Item1.IndexOf(".") != -1 && item.Item3.IndexOf(".") != -1)
                {
                    string[] colArr1 = item.Item1.Split(".");
                    string[] colArr2 = item.Item3.Split(".");
                    strBuilder.Append($"{colArr1[0]}.{_dbBean.SqlStr.nc(colArr1[1]).TrimStart()} {_dbBean.SqlStr.GetOperatorStr(item.Item2)} {colArr2[0]}.{_dbBean.SqlStr.nc(colArr2[1]).TrimStart()} ");
                    continue;
                }
                //下面是没有加别名前缀
                bool flag1 = columns1.Contains(item.Item1);//左侧条件表达式栏位在表格1栏位名称内存在否
                bool flag2 = columns2.Contains(item.Item3);//右侧条件表达式栏位在表格2栏位名称内存在否
                strBuilder.Append(existOn ? " AND " : "");
                existOn = true;
                if (flag1 && flag2)
                    strBuilder.Append($"{aliasno1}.{_dbBean.SqlStr.nc(item.Item1).TrimStart()} {_dbBean.SqlStr.GetOperatorStr(item.Item2)} {aliasno2}.{_dbBean.SqlStr.nc(item.Item3).TrimStart()} ");
                else if (!flag1 || !flag2)//不存在，则变换表格查询是否有条件互换情况
                {
                    flag1 = columns1.Contains(item.Item3);
                    flag2 = columns2.Contains(item.Item1);
                    if (flag1 && flag2)
                        strBuilder.Append($"{aliasno2}.{_dbBean.SqlStr.nc(item.Item1).TrimStart()} {_dbBean.SqlStr.GetOperatorStr(item.Item2)} {aliasno1}.{_dbBean.SqlStr.nc(item.Item3).TrimStart()} ");
                    else
                        throw new System.Exception("表格关联条件匹配有误!");
                }
                else
                    throw new System.Exception("表格关联条件匹配有误!");
            }

            string str = strBuilder.ToString();
            if (string.IsNullOrEmpty(str) && !string.IsNullOrEmpty(other))
            {
                str = other.Trim().ToUpper().StartsWith("AND ") ? $" ON 1=1 {other}" : $" ON {other} ";
            }
            else if (!string.IsNullOrEmpty(str) && !string.IsNullOrEmpty(other))
            {
                if (!string.IsNullOrEmpty(other))
                    other = other.Trim().ToUpper().StartsWith("AND ") ? other : " AND " + other;
                str = $" ON {str} {other} ";
            }
            else if (!string.IsNullOrEmpty(str) && string.IsNullOrEmpty(other))
            {
                str = $" ON {str} ";
            }
            return str;
        }

        private void GetDbBean<T>() where T : class, new()
        {
            string dbKey = new T().GetType()?.GetCustomAttr<DataBaseAttribute>(typeof(DataBaseAttribute))?.ConfigName ?? "";
            if (string.IsNullOrWhiteSpace(dbKey)) throw new System.Exception("请添加ConnectInfo");
            if (_dbBean == null)
            {
                if (!_dicConnect.ContainsKey(dbKey)) throw new System.Exception("请添加ConnectInfo");
                _dbKey = dbKey;
                _dbBean = _dicConnect[dbKey];
            }
            if (_dbKey != dbKey) throw new System.Exception("关联表不在同一个数据库内!");
        }

        /// <summary>
        /// 设置同名表格别名
        /// </summary>
        /// <param name="alias">手工设置别名(主要多表查询时有多个同名表时，里手工定义同名表的不同别名)</param>
        /// <returns></returns>
        private void SetSameTableAlias<T>(string alias) where T : class, new()
        {
            if (_tableDic.ContainsKey(alias)) return;
            string tableName = new T().GetType()?.GetCustomAttr<TableNameAttribute>(typeof(TableNameAttribute))?.TableName ?? "";
            _tableDic.Add(alias, (tableName, GetColumnList(tableName)));
        }
        /// <summary>
        /// 设置表格别名并返回
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="canAdd"></param>
        /// <returns></returns>
        private string SetTableAlias<T>() where T : class, new()
        {
            //var bean = new EntityBean<T>();
            string tableName = new T().GetType()?.GetCustomAttr<TableNameAttribute>(typeof(TableNameAttribute))?.TableName ?? "";
            foreach (var item in _tableDic)//如果存在同表格名的，则直接返回此表别名
            {
                if (item.Value.Item1 == tableName && !item.Key.StartsWith(_AliasPre)) return item.Key;//不查找手工设置的别名表
            }
            string alias = _AliasPre + _tableDic.Count() + 1;
            _tableDic.Add(alias, (tableName, GetColumnList(tableName)));
            return alias;
        }



        private List<string> GetColumnList(string tableName)
        {
            var strCmd = _dbBean.SqlStr.GetTableDes(tableName);
            DataTable dt = _dbBean.DbHelper.GetDataTable(strCmd);
            List<string> list = new List<string>();
            foreach (DataColumn col in dt.Columns)
            {
                list.Add(col.ColumnName);
            }
            return list;
        }
    }


}
