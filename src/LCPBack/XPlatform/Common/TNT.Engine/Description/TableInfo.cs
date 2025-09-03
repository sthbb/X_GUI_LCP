using System;
using System.Collections.Generic;
using System.Data;
using TNT.Engine.Entity;

namespace TNT.Engine.Description
{
    public class TableInfo
    {
        public string TableName;
        public string Namespace;
        public string ConnStrKey;
        public string ClassName;
        public List<Column> Columns { get; }
        public TableInfo(DataTable tableInfo, DataTable remarks, TntDbType? dbType)
        {
            Columns = new List<Column>();
            foreach (DataRow dr in tableInfo.Rows)
            {
                var col = new Column()
                {
                    ColumnName = dr["ColumnName"]?.ToString(),
                    TypeName = dr["DataType"]?.ToString().Replace("System.", ""),
                    ColType = Type.GetType(dr["DataType"]?.ToString(), true, true)
                };
                bool.TryParse(dr["AllowDBNull"]?.ToString(), out col.AllowDBNull);
                bool.TryParse(dr["IsKey"]?.ToString(), out col.IsPK);
                var colRemark = remarks?.Select($"column_name='{col.ColumnName}'");
                if (colRemark != null && colRemark.Length > 0)
                {
                    col.Remarks = colRemark[0]["remarks"]?.ToString();
                }

                if (IsIdentity(dbType, dr))
                {
                    col.DefValue = DefaultValue.Autoincrement;
                }
                Columns.Add(col);
            }
        }
        public bool IsIdentity(TntDbType? dbType, DataRow dr)
        {
            switch (dbType)
            {
                //case TntDbType.MYSQL:
                case TntDbType.SQLITE:
                    return bool.TryParse(dr["IsAutoIncrement"]?.ToString(), out bool IsAutoIncrement) && IsAutoIncrement;
                case TntDbType.SQLSERVER:
                case TntDbType.ORACLE:
                default:
                    return bool.TryParse(dr["IsIdentity"]?.ToString(), out bool IsIdentity) && IsIdentity;
            }
        }
    }
    public class Column
    {
        public string ColumnName;
        public string TypeName;
        public Type ColType;
        public bool IsPK;
        public DefaultValue DefValue;
        public bool AllowDBNull;
        public string Remarks;

    }
}
