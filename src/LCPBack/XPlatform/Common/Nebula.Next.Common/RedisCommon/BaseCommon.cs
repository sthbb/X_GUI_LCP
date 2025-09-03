using FreeRedis;
using Microsoft.Extensions.Options;
using Nebula.Next.Common.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Nebula.Next.Common.RedisCommon
{
    public class BaseCommon
    {
        RedisClient cSRedis;
        public AppSettings appSettings;
        public string AppName;
        public BaseCommon(IOptions<AppSettings> options)
        {
            appSettings = options.Value;
            cSRedis = null;
            int serCount = appSettings.ConnStr.RedisConfig.ClusterArray.Count;
            if (serCount < 1) throw new Exception("请添Redis服务器配置");
            else if (serCount == 1)
            {
                //当只有一台服务器时,以普通模式连接Redis 
                var connStr = $"{appSettings.ConnStr.RedisConfig.ClusterArray.First()},{appSettings.ConnStr.RedisConfig.BasicConfig}";
                cSRedis = new RedisClient(connStr);
            }
            else
            {
                List<ConnectionStringBuilder> lsRedisCluster = new List<ConnectionStringBuilder>();
                appSettings.ConnStr.RedisConfig.ClusterArray.ToList().ForEach(r => lsRedisCluster.Add(ConnectionStringBuilder.Parse($"{r},{appSettings.ConnStr.RedisConfig.BasicConfig}")));
                if (lsRedisCluster.Count < 6) throw new Exception("请添加正确的Redis集群配置");
                cSRedis = new RedisClient(lsRedisCluster.ToArray());
            }
            //自定义Json序列化与反序列化容器
            cSRedis.Serialize = obj =>
            {
                var strJson = JsonConvert.SerializeObject(obj);
                return strJson;
            };
            cSRedis.Deserialize = (json, type) =>
            {
                var t = JsonConvert.DeserializeObject(json, type);
                return t;
            };
            //r.Notice += (s, e) => Trace.WriteLine(e.Log);

            AppName = appSettings.AppName;
        }
        #region base 
        /// <summary>
        /// 判断当前库是否连接正常
        /// </summary>
        public bool IsActive { get => cSRedis?.Ping() == "PONG" ? true : false; }
        /// <summary>
        /// 获得对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        public T Get<T>(RedisKey key) => cSRedis.Get<T>(key.ToString());
        /// <summary>
        /// 删除指定Key与值
        /// </summary>
        /// <param name="key"></param>
        protected long Remove(params RedisKey[] key) => cSRedis.Del(key.Select(a => a.ToString()).ToArray());
        /// <summary>
        /// 删除指定Key与值
        /// </summary>
        /// <param name="key"></param>
        protected long Remove(params string[] key) => cSRedis.Del(key);
        /// <summary>
        /// 插入数据
        /// </summary>
        /// <param name="key"></param>
        /// <param name="data"></param>
        /// <param name="timeOut"></param>
        protected void Add(RedisKey key, object data, int timeOut = -1) => cSRedis.Set(key.ToString(), data, timeOut);

        #endregion

        #region Set
        /// <summary>
        /// 返回集合中的所有成员
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        protected string[] SGet(RedisKey key) => cSRedis.SMembers(key.ToString());

        /// <summary>
        /// 向集合添加一个或多个成员
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        protected long SAdd<T>(RedisKey key, params T[] data) => cSRedis.SAdd(key.ToString(), data);

        /// <summary>
        /// 移除集合中一个或多个成员
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        protected long SRemove<T>(RedisKey key, params T[] data) => cSRedis.SRem(key.ToString(), data);
        #endregion

        #region List



        /// <summary>
        /// 在List右边插入数据
        /// </summary>
        /// <typeparam name="V"></typeparam>
        /// <param name="key"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public long ListAdd<V>(string key, V data) => cSRedis.RPush(key, data);
        /// <summary>
        /// 在List右边插入数据 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="data"></param>
        public long ListAdd<K, V>(K key, V data) => ListAdd(key.ToString(), data);


        /// <summary>
        /// 从左边取出并删除一条数据
        /// 注意, 当队列里无元素时, 将会阻塞挂起,等待超时时间后继续, 超时后,返回Null
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="timeOut">单位:秒</param>
        /// <returns></returns>
        protected V ListPop<K, V>(K key) => cSRedis.LPop<V>(key.ToString());
        protected V ListPop<V>(string key) => ListPop<string, V>(key);
        /// <summary>
        /// 非阻塞方法 
        /// 从左边取出并删除一条数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        protected T ListPopNB<T>(string key)
        {
            if (!cSRedis.Exists(key)) return default;
            return cSRedis.LPop<T>(key);
        }
        /// <summary>
        /// 批量取出队列里的数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="maxCount"></param>
        /// <returns></returns>
        public List<T> ListPopAll<T>(string key, long maxCount = 1000)
        {
            long count = cSRedis.LLen(key);
            if (count > maxCount) count = maxCount;
            var res = cSRedis.LRange<T>(key, 0, count - 1)?.ToList();
            cSRedis.LTrim(key, count, -1);
            return res;
        }

        /// <summary>
        /// 获取List的数据，不清除List
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        public List<T> ListPopAllCache<T>(string key)
        {
            long count = cSRedis.LLen(key);
            var res = cSRedis.LRange<T>(key, 0, count - 1)?.ToList();
            return res;
        }

        /// <summary>
        /// 获取List的数据SIZE
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public long ListLen(string key)
        {
            return cSRedis.LLen(key);
        }

        #endregion

        #region Hash
        /// <summary>
        /// 检查给定 key 是否存在
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        protected bool KeyExists(string key) => cSRedis.Exists(key);
        /// <summary>
        /// 判断指定Key是否存在
        /// </summary>
        /// <typeparam name="RK">枚举或String</typeparam>
        /// <typeparam name="VK">枚举或String</typeparam>
        /// <param name="rkey">RedisKey 相当于表名</param>
        /// <param name="vkey">表中的主键名称</param>
        /// <returns></returns>
        protected bool DictExists<RK, VK>(RK rkey, VK vkey) => cSRedis.HExists(rkey.ToString(), vkey.ToString());
        /// <summary>
        /// 向指定Key添加数据
        /// </summary>
        /// <typeparam name="RK">枚举或String</typeparam>
        /// <typeparam name="VK">枚举或String</typeparam>
        /// <typeparam name="V">取出的值Model或JsonString</typeparam>
        /// <param name="rkey">RedisKey 相当于表名</param>
        /// <param name="dKey">表中的主键名称</param>
        /// <param name="dValue"></param>
        /// <returns>添加成功返回True, 如已经存在且旧值已被新值覆盖,返回False</returns>
        protected bool DictAdd<RK, VK, V>(RK rkey, VK dKey, V dValue) => cSRedis.HSet(rkey.ToString(), dKey.ToString(), dValue) == 1;
        /// <summary>
        /// 从指定表中获取数据
        /// </summary>
        /// <typeparam name="RK">枚举或String</typeparam>
        /// <typeparam name="VK">枚举或String</typeparam>
        /// <typeparam name="V">取出的值Model或JsonString</typeparam>
        /// <param name="rkey">RedisKey 相当于表名</param>
        /// <param name="dKey">表中的主键名称</param>
        /// <returns></returns>
        protected V DictGet<RK, VK, V>(RK rkey, VK dKey) => cSRedis.HGet<V>(rkey.ToString(), dKey.ToString());
        /// <summary>
        /// 获取所有
        /// </summary>
        /// <typeparam name="RK">枚举或String</typeparam>
        /// <typeparam name="V">取出的值Model或JsonString</typeparam>
        /// <param name="rkey">RedisKey 相当于表名</param>
        /// <returns></returns>
        protected Dictionary<string, V> DicGetAll<RK, V>(RK rkey) => cSRedis.HGetAll<V>(rkey.ToString());

        /// <summary>
        /// 获取所有
        /// </summary>
        /// <typeparam name="RK">枚举或String</typeparam>
        /// <typeparam name="V">取出的值Model或JsonString</typeparam>
        /// <param name="rkey">RedisKey 相当于表名</param>
        /// <returns></returns>
        protected V[] HValAll<V>(RedisKey rkey) => cSRedis.HVals<V>(rkey.ToString());

        /// <summary>
        /// 获取Key中的所有域(字段)
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        protected string[] HKeys(RedisKey rkey) => cSRedis.HKeys(rkey.ToString());

        /// <summary>
        /// 删除一个或多个哈希表字段
        /// </summary>
        /// <param name="key">不含prefix前辍</param>
        /// <param name="fields">字段</param>
        /// <returns></returns>
        protected long HDel(RedisKey rkey, params string[] dkey) => cSRedis.HDel(rkey.ToString(), dkey);
        #region 重载 默认RedisKey枚举      

        protected bool DictExists<VK>(RedisKey rkey, VK vkey) => DictExists<RedisKey, VK>(rkey, vkey);

        protected bool DictAdd<VK, V>(RedisKey rkey, VK dKey, V dValue) => DictAdd<RedisKey, VK, V>(rkey, dKey, dValue);

        protected V DictGet<VK, V>(RedisKey rkey, VK dKey) => DictGet<RedisKey, VK, V>(rkey, dKey);

        protected Dictionary<string, V> DicGetAll<V>(RedisKey rkey) => DicGetAll<RedisKey, V>(rkey);
        #endregion

        #region 重载 默认StringKey
        protected bool DictExists(string rkey, string vkey) => DictExists<string, string>(rkey, vkey);

        protected bool DictAdd<V>(string rkey, string dKey, V dValue) => DictAdd<string, string, V>(rkey, dKey, dValue);

        protected V DictGet<V>(string rkey, string dKey) => DictGet<string, string, V>(rkey, dKey);

        protected Dictionary<string, V> DicGetAll<V>(string rkey) => DicGetAll<string, V>(rkey);
        #endregion

        #endregion

        #region Subscribe & Publish 



        /// <summary>
        /// 订阅一组消息,并调用统一的Action处理
        /// </summary>
        /// <param name="cb"></param>
        /// <param name="channels"></param>
        /// <returns></returns>
        protected IDisposable Subscribe(Action<string, object> cb, params string[] channels) => cSRedis.Subscribe(channels, cb);
        /// <summary>
        /// 扩展Subscribe 将Obj反序列化为对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="cb"></param>
        /// <param name="channels"></param>
        /// <returns></returns>
        protected IDisposable Subscribe<T>(Action<string, T> cb, params string[] channels) =>
            Subscribe((s, o) => cb.Invoke(s, JsonConvert.DeserializeObject<T>(o.ToString())), channels);
        /// <summary>
        /// 发布消息
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        protected long Publish<T>(TopicKey channel, string appName, T m) => cSRedis.Publish($"{channel}_{appName}", JsonConvert.SerializeObject(m));
        /// <summary>
        /// 发布String消息
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="appName"></param>
        /// <param name="m"></param>
        /// <returns></returns>
        protected long Publish(TopicKey channel, string appName, string m) => cSRedis.Publish($"{channel}_{appName}", m);
        #endregion 
    }
}
/*
 * 
           RedisHelper.Set("test1", DateTime.Now);
           Console.WriteLine(RedisHelper.Get("test1")); 
           //RuntimeInformation.ProcessArchitecture.ToString

           //list 列表  它的底层实际上是个链表结构。有序 
           RedisHelper.RPush("list", "第二个元素");
           RedisHelper.LInsertBefore("list", "第二个元素", "我是新插入的第二个元素！");
           Console.WriteLine($"list的长度为{RedisHelper.LLen("list")}");
           //Console.WriteLine($"list的长度为{RedisHelper.LLenAsync("list")}");//异步
           Console.WriteLine($"list的第二个元素为{RedisHelper.LIndex("list", 1)}");
           //Console.WriteLine($"list的第二个元素为{RedisHelper.LIndexAsync("list",1)}");//异步

           //hash 哈希 键值对, 字典类型
           RedisHelper.HSet("person", "name", "zhulei");
           RedisHelper.HSet("person", "sex", "男");
           RedisHelper.HSet("person", "age", "28");
           RedisHelper.HSet("person", "adress", "hefei");
           Console.WriteLine($"person这个哈希中的age为{RedisHelper.HGet<int>("person", "age")}");
           //Console.WriteLine($"person这个哈希中的age为{RedisHelper.HGetAsync<int>("person", "age")}");//异步


           //set 集合 无序集合
           RedisHelper.SAdd("students", "zhangsan", "lisi");
           RedisHelper.SAdd("students", "wangwu");
           RedisHelper.SAdd("students", "zhaoliu");
           Console.WriteLine($"students这个集合的大小为{RedisHelper.SCard("students")}");
           Console.WriteLine($"students这个集合是否包含wagnwu:{RedisHelper.SIsMember("students", "wangwu")}");
           */
//zset 有序集合

/*
 　      对于string 数据类型，因为string 类型是二进制安全的，可以用来存放图片，视频等内容，另外由于Redis的高性能读写功能，而string类型的value也可以是数字，可以用作计数器（INCR,DECR），比如分布式环境中统计系统的在线人数，秒杀等。

　　     对于 hash 数据类型，value 存放的是键值对，比如可以做单点登录存放用户信息。

　　     对于 list 数据类型，可以实现简单的消息队列，另外可以利用lrange命令，做基于redis的分页功能

　　     对于 set 数据类型，由于底层是字典实现的，查找元素特别快，另外set 数据类型不允许重复，利用这两个特性我们可以进行全局去重，比如在用户注册模块，判断用户名是否注册；另外就是利用交集、并集、差集等操作，可以计算共同喜好，全部的喜好，自己独有的喜好等功能。

　　     对于 zset 数据类型，有序的集合，可以做范围查找，排行榜应用，取 TOP N 操作等。

 */
/*
RedisHelper.Subscribe(
    ("chan1", msg => Console.WriteLine("chan1---->" + msg.Body)),
    ("chan2", msg => Console.WriteLine(msg.Body)));
RedisHelper.PSubscribe(new[] { "test*", "*test001", "test*002" }, msg =>
{
    Console.WriteLine($"PSUB   {msg.MessageId}:{msg.Body}    {msg.Pattern}: chan:{msg.Channel}");
});
Task.Run(() =>
{
    while (true)
    {
        RedisHelper.Publish("chan1", DateTime.Now.ToString("s"));
        RedisHelper.Publish("test1", DateTime.Now.ToString("s"));
        Thread.Sleep(1000);
    }
});

RedisHelper.CacheShell("key_date", 10, () => DateTime.Now);
//流式管道执行
var ret1 = RedisHelper.StartPipe().Set("a", "1").Get("a").EndPipe();
var ret2 = RedisHelper.StartPipe(p => p.Set("a", "1").Get("a"));

var ret3 = RedisHelper.StartPipe().Get("b").Get("a").Get("a").EndPipe();

Console.WriteLine("Thread Count:{0}", ExtendEnvironment.ActiveThreadCount);
*/
