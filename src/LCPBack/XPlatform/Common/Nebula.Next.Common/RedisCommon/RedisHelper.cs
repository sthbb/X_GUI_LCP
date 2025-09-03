using FreeRedis;
using Microsoft.Extensions.Options;
using Nebula.Next.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nebula.Next.Common.RedisCommon
{

    public class RedisHelper : IDisposable
    {
        private readonly AppSettings appSettings;
        private readonly RedisClient redisClient;

        public RedisHelper(IOptions<AppSettings> appSettingsArg)
        {
            this.appSettings = appSettingsArg.Value;
            int redisLength = appSettings.ConnStr.RedisConfig.ClusterArray.Count;
            if (redisLength < 1)
            {
                throw new Exception("Please check the redis configuration");
            }
            else if (redisLength == 1)
            {
                redisClient = new RedisClient($"{appSettings.ConnStr.RedisConfig.ClusterArray.First()},{appSettings.ConnStr.RedisConfig.BasicConfig}");
            }
            else if (redisLength < 6)
            {
                throw new Exception("The redis cluster should have more than 6 nodes");
            }
            else
            {
                List<ConnectionStringBuilder> lsRedisCluster = new List<ConnectionStringBuilder>();
                appSettings.ConnStr.RedisConfig.ClusterArray.ToList().ForEach(r => lsRedisCluster.Add(ConnectionStringBuilder.Parse($"{r},{appSettings.ConnStr.RedisConfig.BasicConfig}")));
                redisClient = new RedisClient(lsRedisCluster.ToArray());
            }
        }

        public bool IsActive
        {
            get
            {
               return redisClient?.Ping() == "PONG" ? true : false;
            }
        }

        #region stream队列操作
        /// <summary>
        /// 添加消息队列
        /// </summary>
        /// <param name="keyName">键值</param>
        /// <param name="fieldValues">消息值</param>
        /// <returns></returns>
        protected string XAdd(string keyName, Dictionary<string, string> fieldValues) => redisClient.XAdd(keyName, fieldValues);

        /// <summary>
        /// 添加消息
        /// </summary>
        /// <returns></returns>
        public string XAdd<T>(string key, Dictionary<string, T> fieldValues, long maxlen = 500, string id = "*") => redisClient.XAdd(key, maxlen, id, fieldValues);

        public string XAdd<T>(string key, string field, T value, string id = "*", long maxlen = 500, params object[] fieldValues) => redisClient.XAdd(key, maxlen, id, field, value, fieldValues);

        public StreamsEntry XRead(string key, string id, long block = 0) => redisClient.XRead(block, key, id);

        /// <summary>
        /// 消费指定组消息
        /// </summary>
        /// <param name="keyName">键值</param>
        /// <param name="groupName">组名称</param>
        /// <param name="consumerName">消费者名称</param>
        /// <param name="readCount">读取条数</param>
        /// <param name="block">等待时长单位毫秒</param>
        protected StreamsEntry XReadGroup(string keyName, string groupName, string consumerName, int readCount = 1, int block = 0) => redisClient.XReadGroup(groupName, consumerName, block, keyName, ">");

        /// <summary>
        /// 标记消息被处理
        /// </summary>
        /// <param name="keyName"></param>
        /// <param name="groupName"></param>
        /// <param name="ids"></param>
        protected long XAck(string keyName, string groupName, params string[] ids) => redisClient.XAck(keyName, groupName, ids);

        /// <summary>
        /// 同时消费多个组的消息
        /// </summary>
        /// <param name="count"></param>
        /// <param name="block"></param>
        /// <param name="keyIds"></param>
        /// <returns></returns>
        public StreamsEntryResult[] XRead(long count, long block, Dictionary<string, string> keyIds) => redisClient.XRead(count, block, keyIds);
        #endregion

        public void Dispose()
        {
            if (redisClient == null)
            {
                return;
            }
            redisClient.Dispose();
        }
    }
}
