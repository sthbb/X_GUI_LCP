using FreeRedis;
using Nebula.Next.Common.Model;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Nebula.Next.Common.RedisCommon
{
    /// <summary>
    /// 单例使用
    /// </summary>
    public class Message
    {
        private const string QUEEN_REQ = "XQUEEN_REQ";
        private const string QUEEN_RESP = "XQUEEN_RESP";
        private readonly RequestMessageListener requestMessageListener;
        private readonly ResponseMessageListener responseMessageListener;
        //private readonly Log log;
        private readonly RedisHelper redisHelper;

        public bool IsActive
        {
            get
            {
                return redisHelper.IsActive;
            }
        }

        public Message(RedisHelper redisHelperArg, Log loggerArg)
        {
            this.redisHelper = redisHelperArg;
            //this.log = logArg;
            requestMessageListener = new RequestMessageListener(QUEEN_REQ, redisHelperArg, loggerArg);
            responseMessageListener = new ResponseMessageListener(QUEEN_RESP, redisHelperArg, loggerArg);
        }

        private Task<(bool isOK, string body)> InternalSendAsync(string consumerId, string command, string content, TimeSpan? timeout)
        {
            Dictionary<string, string> fieldValues = new Dictionary<string, string>();
            var messageId = Guid.NewGuid().ToString("N");
            fieldValues.Add("Id", messageId);
            fieldValues.Add("ConsumerId", consumerId);
            fieldValues.Add("Type", "call");
            fieldValues.Add("Command", command);
            fieldValues.Add("Content", content);
            var messageState = this.responseMessageListener.StartListenAsync(messageId);
            this.redisHelper.XAdd(QUEEN_REQ, fieldValues);
            if (!timeout.HasValue)
            {
                timeout = TimeSpan.FromSeconds(10);
            };
            messageState.Wait(timeout.Value);
            this.responseMessageListener.RemoveFromWaitList(messageId);
            return Task.FromResult((messageState.IsOK, messageState.Body));
        }

        /// <summary>
        /// 广播消息
        /// </summary>
        /// <param name="command">命令</param>
        /// <param name="content">内容</param>
        public void Boradcast(string command, string content)
        {
            Dictionary<string, string> fieldValues = new Dictionary<string, string>();
            fieldValues.Add("Id", Guid.NewGuid().ToString("N"));
            fieldValues.Add("Type", "broadcast");
            fieldValues.Add("Command", command);
            fieldValues.Add("Content", content);
            this.redisHelper.XAdd(QUEEN_REQ, fieldValues);
        }

        /// <summary>
        /// 发送信息
        /// </summary>
        /// <param name="consumerId">消费者Id</param>
        /// <param name="command">命令</param>
        /// <param name="content">内容</param>
        /// <param name="timeout">超时时间，default = 10s</param>
        /// <returns></returns>
        public async Task<MessageResponse<string>> SendAsync(string consumerId, string command, string content, TimeSpan? timeout = null)
        {
            return await SendAsync<string>(consumerId, command, content, timeout);
        }

        /// <summary>
        /// 发送信息
        /// </summary>
        /// <param name="consumerId">消费者Id</param>
        /// <param name="command">命令</param>
        /// <param name="content">内容</param>
        /// <param name="timeout">超时时间，default = 10s</param>
        public async Task<MessageResponse<T>> SendAsync<T>(string consumerId, string command, string content, TimeSpan? timeout = null)
        {
            var result = await InternalSendAsync(consumerId, command, content, timeout);
            var response = new MessageResponse<T>
            {
                IsRequestOK = result.isOK
            };
            if (result.isOK)
            {
                response.Body = System.Text.Json.JsonSerializer.Deserialize<MessageBody<T>>(result.body);
            }
            return response;
        }

        public async Task<T> SendWithResultAsync<T>(string consumerId, string command, string content, TimeSpan? timeout = null)
        {
            var (isOK, body) = await InternalSendAsync(consumerId, command, content, timeout);
            if (!isOK)
            {
                throw new AppException("Failed communication with target");
            }
            var messageBody = System.Text.Json.JsonSerializer.Deserialize<MessageBody<T>>(body);
            if (!messageBody.IsSuccess)
            {
                throw new AppException(messageBody.Code, messageBody.Message);
            }
            return messageBody.Data;
        }

        public async Task<string> SendWithResultAsync(string consumerId, string command, string content, TimeSpan? timeout = null)
        {
            return await SendWithResultAsync<string>(consumerId, command, content, timeout);
        }

        public bool IsSubscribe(string consumerId)
        {
            return requestMessageListener.IsSubscribe(consumerId);
        }

        /// <summary>
        /// 订阅消息
        /// </summary>
        /// <param name="consumerId">消费者Id</param>
        /// <param name="action">参数1：command，参数2：content，参数3：返回的结果</param>
        /// <returns></returns>
        public bool Subscribe(string consumerId, Func<string, string, MessageBody<object>> action)
        {
            return requestMessageListener.Subscribe(consumerId, action);
        }

        /// <summary>
        /// 取消订阅
        /// </summary>
        /// <param name="consumerId">消费者Id</param>
        /// <returns></returns>
        public bool Desubscribe(string consumerId)
        {
            return requestMessageListener.Desubscribe(consumerId);
        }

        private class RequestMessageListener
        {
            private readonly ConcurrentDictionary<string, Func<string, string, MessageBody<object>>> actions;
            private Task listenTask;
            private AutoResetEvent autoReset = new AutoResetEvent(true);
            private CancellationTokenSource cancellationToken;
            private readonly Log logger;
            private readonly RedisHelper redisHelper;
            private string queueName;
            private string lastId = "$";

            public RequestMessageListener(string queueNameArg, RedisHelper redisHelperArg, Log logArg)
            {
                actions = new ConcurrentDictionary<string, Func<string, string, MessageBody<object>>>();
                queueName = queueNameArg;
                this.redisHelper = redisHelperArg;
                this.logger = logArg;
            }
            public bool IsSubscribe(string key)
            {
                return actions.Any(m => m.Key == key);
            }

            public bool Subscribe(string consumerId, Func<string, string, MessageBody<object>> action)
            {
                bool result;
                //判断是否存在
                if (actions.TryGetValue(consumerId, out Func<string, string, MessageBody<object>> originBag))
                {
                    //更新
                    result = actions.TryUpdate(consumerId, action, originBag);
                }
                else
                {
                    //添加
                    result = actions.TryAdd(consumerId, action);
                }
                if (result)
                {
                    this.StartListenAsync();
                }
                return result;
            }

            public bool Desubscribe(string consumerId)
            {
                var result = actions.TryRemove(consumerId, out Func<string, string, MessageBody<object>> _);
                if (result && !actions.Any())
                {
                    cancellationToken.Cancel();
                }
                return result;
            }

            private void StartListenAsync()
            {
                if (!actions.Any())
                {
                    return;
                }
                if (listenTask == null || (listenTask != null && (listenTask.IsCanceled || listenTask.IsCompleted)) || cancellationToken == null || (cancellationToken != null && cancellationToken.IsCancellationRequested))
                {
                    autoReset.WaitOne();
                    try
                    {
                        if (cancellationToken == null || (cancellationToken != null && cancellationToken.IsCancellationRequested))
                        {
                            cancellationToken = new CancellationTokenSource();
                        }
                        if (listenTask == null || (listenTask != null && (listenTask.IsCanceled || listenTask.IsCompleted)))
                        {
                            listenTask = Task.Run(() =>
                            {
                                this.ReceiveStreamMessageAsync();
                            }, cancellationToken.Token);
                        }
                    }
                    catch
                    {
                        throw;
                    }
                    finally
                    {
                        autoReset.Set();
                    }
                }
            }


            private void ReceiveStreamMessageAsync()
            {
                while (true)
                {
                    if (!actions.Any() || cancellationToken.IsCancellationRequested)
                    {
                        break;
                    }
                    StreamsEntry result;
                    try
                    {
                        result = redisHelper.XRead(queueName, this.lastId, 25000);
                    }
                    catch (Exception ex)
                    {
                        this.logger.AddError("Error on read request message", ex);
                        if (cancellationToken.IsCancellationRequested)
                        {
                            break;
                        }
                        Thread.Sleep(60000);
                        continue;
                    }
                    if (result != null)
                    {
                        ProcessStreamEntry(result);
                        this.lastId = result.id;
                    }
                    Thread.Sleep(10);
                }
            }

            private void ProcessStreamEntry(StreamsEntry streamsEntry)
            {
                if (streamsEntry == null)
                {
                    return;
                }
                string id = null;
                string type = null;
                string consumerId = null;
                string command = null;
                string content = null;
                for (var i = 0; i < streamsEntry.fieldValues.Length; i += 2)
                {
                    switch (streamsEntry.fieldValues[i].ToString())
                    {
                        case "Id":
                            id = streamsEntry.fieldValues[i + 1].ToString();
                            break;
                        case "Type":
                            type = streamsEntry.fieldValues[i + 1].ToString();
                            break;
                        case "ConsumerId":
                            consumerId = streamsEntry.fieldValues[i + 1].ToString();
                            break;
                        case "Command":
                            command = streamsEntry.fieldValues[i + 1].ToString();
                            break;
                        case "Content":
                            content = streamsEntry.fieldValues[i + 1].ToString();
                            break;
                    }
                }
                if (type == "broadcast")
                {
                    if (actions.Any())
                    {
                        Task.Run(() =>
                        {
                            foreach (var action in actions)
                            {
                                try
                                {
                                    //广播模式不需要返回
                                    action.Value.Invoke(command, content);
                                }
                                catch (Exception ex)
                                {
                                    this.logger.AddError($"Error on read broadcast message, Id = {id} Consumer Id = {action.Key}", ex);
                                }
                            }
                        });
                    }
                }
                else if (type == "call")
                {
                    if (!actions.TryGetValue(consumerId, out Func<string, string, MessageBody<object>> action))
                    {
                        return;
                    }
                    string streamId = streamsEntry.id;
                    Task.Run(() =>
                    {
                        try
                        {
                            var result = action.Invoke(command, content);
                            Dictionary<string, string> fieldValues = new Dictionary<string, string>();
                            fieldValues.Add("Id", id);
                            fieldValues.Add("ConsumerId", consumerId);
                            fieldValues.Add("XId", streamId);
                            if (result != null)
                            {
                                fieldValues.Add("Body", System.Text.Json.JsonSerializer.Serialize(result));
                            }
                            this.redisHelper.XAdd(QUEEN_RESP, fieldValues);
                        }
                        catch (Exception ex)
                        {
                            this.logger.AddError($"Error on read call message, Id = {id} Consumer Id = {consumerId}", ex);
                        }
                    });
                }
            }
        }

        private class ResponseMessageListener
        {
            private ConcurrentDictionary<string, MessageState> waitlist;
            private Task listenTask;
            private readonly AutoResetEvent autoReset = new(true);
            private CancellationTokenSource cancellationToken;
            private readonly Log logger;
            private readonly RedisHelper redisHelper;
            private readonly string queueName;
            private string lastId = "$";

            public ResponseMessageListener(string queueNameArg, RedisHelper redisHelperArg, Log logArg)
            {
                waitlist = new ConcurrentDictionary<string, MessageState>();
                queueName = queueNameArg;
                this.redisHelper = redisHelperArg;
                this.logger = logArg;
            }

            public MessageState StartListenAsync(string messageId)
            {
                var messageState = new MessageState();
                waitlist.TryAdd(messageId, messageState);
                if (waitlist.Count > 1000)
                {
                    waitlist.TryRemove(waitlist.First().Key, out MessageState _messageState);
                    _messageState.Dispose();
                    _messageState = null;
                }
                if (listenTask == null || (listenTask != null && (listenTask.IsCanceled || listenTask.IsCompleted)) || cancellationToken == null || (cancellationToken != null && cancellationToken.IsCancellationRequested))
                {
                    autoReset.WaitOne();
                    try
                    {
                        if (cancellationToken == null || (cancellationToken != null && cancellationToken.IsCancellationRequested))
                        {
                            cancellationToken = new CancellationTokenSource();
                        }
                        if (listenTask == null || (listenTask != null && (listenTask.IsCanceled || listenTask.IsCompleted)))
                        {
                            listenTask = Task.Run(() =>
                            {
                                this.ReceiveStreamMessageAsync();
                            }, cancellationToken.Token);
                        }
                    }
                    catch
                    {
                        throw;
                    }
                    finally
                    {
                        autoReset.Set();
                    }
                }
                return messageState;
            }

            private void ReceiveStreamMessageAsync()
            {
                while (true)
                {
                    if (!waitlist.Any() || cancellationToken.IsCancellationRequested)
                    {
                        break;
                    }
                    StreamsEntry result;
                    try
                    {
                        result = redisHelper.XRead(queueName, this.lastId, 25000);
                    }
                    catch (Exception ex)
                    {
                        this.logger.AddError("Error on read response message", ex);
                        if (cancellationToken.IsCancellationRequested)
                        {
                            break;
                        }
                        Thread.Sleep(60000);
                        continue;
                    }
                    if (result != null)
                    {
                        ProcessStreamEntry(result);
                        this.lastId = result.id;
                    }
                    Thread.Sleep(10);
                }
            }

            private void ProcessStreamEntry(StreamsEntry streamsEntry)
            {
                if (streamsEntry == null)
                {
                    return;
                }
                string id = null;
                string body = null;
                for (var i = 0; i < streamsEntry.fieldValues.Length; i += 2)
                {
                    switch (streamsEntry.fieldValues[i].ToString())
                    {
                        case "Id":
                            id = streamsEntry.fieldValues[i + 1].ToString();
                            break;
                        case "Body":
                            body = streamsEntry.fieldValues[i + 1].ToString();
                            break;
                    }
                }
                if (!string.IsNullOrWhiteSpace(id))
                {
                    //this.RemoveFromWaitList(id);
                    //responses.TryAdd(id, body);
                    //if (responses.Count > 2000)
                    //{
                    //    waitlist.TryRemove(responses.First().Key, out DateTime _);
                    //}
                    if (waitlist.TryGetValue(id, out var messageState))
                    {
                        messageState.IsOK = true;
                        messageState.Body = body;
                        messageState.Release();
                    }
                }
            }

            public bool RemoveFromWaitList(string messageId)
            {
                var result = waitlist.TryRemove(messageId, out var messageState);
                if (result)
                {
                    messageState.Dispose();
                }
                if (result && !waitlist.Any())
                {
                    cancellationToken.Cancel();
                }
                return result;
            }

            //public (bool isExists, string value) GetResponse(string messageId)
            //{
            //    if (responses.TryRemove(messageId, out string value))
            //    {
            //        return (true, value);
            //    }
            //    else
            //    {
            //        return (false, null);
            //    }
            //}
        }

        private class MessageState : IDisposable
        {
            private AutoResetEvent autoResetEvent;
            public MessageState()
            {
                autoResetEvent = new AutoResetEvent(false);
            }

            public void Wait(TimeSpan timeSpan)
            {
                autoResetEvent.WaitOne(timeSpan);
            }

            public void Release()
            {
                autoResetEvent.Set();
            }

            public void Dispose()
            {
                if (autoResetEvent != null)
                {
                    autoResetEvent.Dispose();
                    autoResetEvent = null;
                }
            }

            public bool IsOK
            {
                get; set;
            }

            public string Body
            {
                get; set;
            }
        }
    }
}
