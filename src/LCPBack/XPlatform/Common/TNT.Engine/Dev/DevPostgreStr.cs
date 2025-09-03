using System;
using System.Text;
using TNT.Engine.Description;
using TNT.Engine.Entity;

namespace TNT.Engine.Dev.SqlStrComm
{
    public class DevPostgreStr : DevCmdBase
    {
        public override string CreateTable<T>(EntityBean<T> model)
        {
            StringBuilder sbSql = new StringBuilder();
            StringBuilder keySql = new StringBuilder();
            sbSql.Append($"CREATE TABLE  {nc(model.TableName)} (");
            model.All.ForEach(f =>
            {
                var valueType = GetTypeOnSql(f.PropertyType);
                //默认值设置
                string defaultValue = "";
                switch (f.DataFieldType)
                {
                    case DefaultValue.Autoincrement:
                        valueType = "serial";
                        break;
                    //当期时间
                    case DefaultValue.DateTimeDefaultNow:
                        defaultValue = "DEFAULT CURRENT_TIMESTAMP(0)";  //(0) 取值时的精度
                        break;
                    case DefaultValue.Default:
                    default:
                        break;
                }
                //字段名, 类型
                sbSql.Append($" {nc(f.Name)} {valueType} ");
                //主键
                if (f.IsKey)
                {
                    //sbSql.Append($" PRIMARY KEY {defaultValue} NOT NULL ");
                    sbSql.Append($" {defaultValue} NOT NULL ");
                    keySql.Append($" {nc(f.Name)},");
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(defaultValue))
                    {
                        sbSql.Append("DEFAULT NULL");
                    }
                    else sbSql.Append(defaultValue);
                }
                sbSql.Append(",");
            });
            if (keySql.Length > 0)
            {
                sbSql.Append($"CONSTRAINT {model.TableName}_PK  PRIMARY KEY({keySql.ToString().TrimEnd(',')}),");
            }
            return sbSql.ToString().TrimEnd(',') + ");";
        }

        public override string GetTypeOnSql(Type t)
        {
            var sqlType = "";
            var csType = t.ToString().ToUpper().
                Replace("SYSTEM.", "").
                Replace("NULLABLE`1", "").
                Replace("[", "").
                Replace("]", "");
            switch (csType)
            {
                case "BOOLEAN":
                    sqlType = "bool";
                    break;
                case "BYTE":
                case "SBYTE":
                    sqlType = "INT2";
                    break;
                case "UINT32":
                case "UINT16":
                case "INT16":
                case "INT32":
                    sqlType = "INT4";
                    break;
                case "INT64":
                case "LONG":
                    sqlType = "INT8";
                    break;
                case "SINGLE":
                case "FLOAT":
                case "UINT64":
                    sqlType = "FLOAT4";
                    break;
                case "DOUBLE":
                    sqlType = "FLOAT8";
                    break;
                case "DECIMAL":
                    sqlType = "NUMERIC";
                    break;
                case "DATETIME":
                    sqlType = "TIMESTAMP WITHOUT TIME ZONE";//日期时间中不带时区
                    break;
                case "BYTE[]":
                    sqlType = "BYTEA";
                    break;
                case "CHAR":
                    sqlType = "CHAR";
                    break;
                case "OBJECT":
                    sqlType = "TEXT";
                    break;
                case "GUID":
                case "STRING":
                default:
                    if (csType.Contains("EXTENSIONS") && t.BaseType.ToString().ToUpper() == "SYSTEM.ENUM")
                    {
                        sqlType = "INT4";
                    }
                    else sqlType = "VARCHAR(50)";
                    break;
            }
            return sqlType;
        }

        public override string nc(string name)
        {
            return $" \"{name}\" ";
        }




        /*
bool 	bool 	  	 
int2 	short 	  	byte, sbyte, int, long, float, double, decimal, string
int4 	int 	  	byte, short, long, float, double, decimal, string
int8 	long 	  	long, byte, short, int, float, double, decimal, string
float4 	float 	  	double
float8 	double 	  	 
numeric 	decimal 	  	byte, short, int, long, float, double, string
money 	decimal 	  	 
text 	string 	  	char[]
varchar 	string 	  	char[]
bpchar 	string 	  	char[]
citext 	string 	  	char[]
json 	string 	  	char[]
jsonb 	string 	  	char[]
xml 	string 	  	char[]
point 	NpgsqlPoint 	  	string
lseg 	NpgsqlLSeg 	  	string
path 	NpgsqlPath 	  	 
polygon 	NpgsqlPolygon 	  	 
line 	NpgsqlLine 	  	string
circle 	NpgsqlCircle 	  	string
box 	NpgsqlBox 	  	string
bit(1) 	bool 	  	BitArray
bit(n) 	BitArray 	  	 
varbit 	BitArray 	  	 
hstore 	IDictionary<string, string> 	  	string
uuid 	Guid 	  	string
cidr 	NpgsqlInet 	  	string
inet 	IPAddress 	NpgsqlInet 	string
macaddr 	PhysicalAddress 	  	string
tsquery 	NpgsqlTsQuery 	  	 
tsvector 	NpgsqlTsVector 	  	 
date 	DateTime 	NpgsqlDate 	 
interval 	TimeSpan 	NpgsqlTimeSpan 	 
timestamp 	DateTime 	NpgsqlDateTime 	 
timestamptz 	DateTime 	NpgsqlDateTime 	DateTimeOffset
time 	TimeSpan 	  	 
timetz 	DateTimeOffset 	  	DateTimeOffset, DateTime, TimeSpan
bytea 	byte[] 	  	 
oid 	uint 	  	 
xid 	uint 	  	 
cid 	uint 	  	 
oidvector 	uint[] 	  	 
name 	string 	  	char[]
(internal) char 	char 	  	byte, short, int, long
geometry (PostGIS) 	PostgisGeometry 	  	 
record 	object[] 	  	 
composite types 	T 	  	 
range subtypes 	NpgsqlRange 	  	 
enum types 	TEnum 	  	 
array types 	Array (of child element type) 	  	 
         */

    }
}
