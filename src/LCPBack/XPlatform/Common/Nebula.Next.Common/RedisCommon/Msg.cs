using Microsoft.Extensions.Options;
using Nebula.Next.Common.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Nebula.Next.Common.RedisCommon
{
    public class Msg : BaseCommon
    {
        Log _log;
        #region Bease
        public Msg(IOptions<AppSettings> options, Log log) : base(options)
        {
            _log = log;
            //回调线程,接收到回复,唤醒挂起的请求
            //自身的监听线程, 处理RPC回复信息
            //唤醒等待的RPC调用线程
            Task.Factory.StartNew(() =>
            {
                while (true)
                {
                    try
                    {
                        var reply = ListPop<RpcMsgEntity>($"RpcReply_{appSettings.AppName}");
                        if (null == reply)
                        {
                            Thread.Sleep(30);
                            continue;
                        }
                        if (RpcEventQueue.TryRemove(reply.MsgGId, out var rpcEntity))
                        {
                            rpcEntity.ReplyEntity = reply.ReplyEntity;
                            rpcEntity.ReplyTime = reply.ReplyTime;
                            rpcEntity.WakeUp();
                            _log.AddTrace($"收到RpcReply回调，唤醒等待队列", tag: reply.MsgGId.ToString(), eventType: "RpcReply");
                        }
                        else _log.AddTrace($"RpcEventQueue队列中不存在此[{reply.MsgGId}]消息ID", tag: reply.MsgGId.ToString(), eventType: "RpcReply");
                    }
                    catch (Exception ex) { _log.AddError(ex.ToString(), eventType: "RpcReply"); }
                }
            }, TaskCreationOptions.LongRunning);

        }
        /// <summary>
        /// RPC监听队列. 提供给其他程序调用
        /// </summary>
        /// <param name="Key"></param>
        /// <param name="RpcReceiveCallback"></param>
        public void AddListMonitor(string Key, Func<string, string> RpcReceiveCallback)
        {
            //服务端接收请求并返回消息
            Task.Factory.StartNew(() =>
            {
                while (true)
                {
                    try
                    {
                        var request = ListPop<RpcMsgEntity>($"RpcRequest_{Key}");
                        if (null == request)
                        {
                            Thread.Sleep(30);
                            continue;
                        }
                        Task.Run(() =>
                        {
                            try
                            {
                                _log.AddTrace($"收到RpcRequest调用请求", tag: request.MsgGId.ToString(), eventType: "RpcRequest");
                                var replyEntity = RpcReceiveCallback?.Invoke(request.RequestEntity);
                                _log.AddTrace($"RpcRequest调用请求处理完毕", tag: request.MsgGId.ToString(), eventType: "RpcRequest");
                                if (!string.IsNullOrWhiteSpace(replyEntity))
                                {
                                    request.ReplyEntity = replyEntity;
                                    request.ReplyTime = DateTime.Now;
                                    ListAdd(request.ReplyKey, request);
                                    _log.AddTrace($"放入[{request.ReplyKey}]RpcReply回复队列", tag: request.MsgGId.ToString(), eventType: "RpcRequest");
                                }
                                else _log.AddError($"reply 消息为空!", tag: request.MsgGId.ToString(), eventType: "RpcRequest");
                            }
                            catch (Exception ex) { _log.AddError(ex.ToString(), tag: request.MsgGId.ToString(), eventType: "RpcRequest"); }
                        });
                    }
                    catch (Exception ex) { _log.AddError(ex.ToString(), eventType: "RpcRequest"); }

                }
            }, TaskCreationOptions.LongRunning);
        }
        void PopMsg<T>(Action<T> action, string QueueKey, CancellationTokenSource TokenSource)
        {
            if (null == action) throw new Exception("请设定队列消耗者");
            Task.Factory.StartNew(async () =>
            {
                while (!TokenSource.IsCancellationRequested)
                {
                    try
                    {
                        var res = ListPopNB<T>(QueueKey);
                        if (null == res)
                        {
                            await Task.Delay(50);
                            continue;
                        }
                        _log.AddTrace($"执行[{QueueKey}]消息回调", eventType: "PopMsg");
                        action?.Invoke(res);
                        _log.AddTrace($"执行[{QueueKey}]消息回调完成", eventType: "PopMsg");
                    }
                    catch (Exception ex)
                    {
                        _log.AddError(ex.ToString(), tag: "Redis", eventType: "PopMsg");
                    }
                }
            }, TokenSource.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
        }
        #endregion

        #region 向设备发送消息队列  
        /// <summary>
        /// 将消息放入发送队列
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="eqpId"></param>
        /// <param name="msg"></param>
        public void SendToEqp(string eqpId, byte[] msg)
        {
            _log.AddTrace($"执行[ListAdd]消息发送", tag: eqpId, eventType: "SendToEqp");
            ListAdd($"{eqpId}_Send", msg);
            _log.AddTrace($"执行[ListAdd]消息发送OK", tag: eqpId, eventType: "SendToEqp");
        }

        public void SendToEqpNonStd<T>(string eqpId, T msg)
        {
            _log.AddTrace($"执行[ListAdd]消息发送", tag: eqpId, eventType: "SendToEqpNonStd");
            ListAdd($"{eqpId}_Send_NonStd", msg);
            _log.AddTrace($"执行[ListAdd]消息发送OK", tag: eqpId, eventType: "SendToEqpNonStd");
        }

        public void SendToEqp_RMS(string eqpId, byte[] msg)
        {
            _log.AddTrace($"执行[ListAdd]消息发送", tag: eqpId, eventType: "SendToEqp");
            ListAdd($"{eqpId}_Send_RMS", msg);
            _log.AddTrace($"执行[ListAdd]消息发送OK", tag: eqpId, eventType: "SendToEqp");
        }

        public void SendToEqp_FDC(string eqpId, byte[] msg)
        {
            _log.AddTrace($"执行[ListAdd]消息发送", tag: eqpId, eventType: "SendToEqp");
            ListAdd($"{eqpId}_Send_FDC", msg);
            _log.AddTrace($"执行[ListAdd]消息发送OK", tag: eqpId, eventType: "SendToEqp");
        }

        /// <summary>
        /// 将消息放入发送队列(Host主动发送消息)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="eqpId"></param>
        /// <param name="msg"></param>
        public void SendToInterfaceForFdc<T>(string eqpId, T msg)
        {
            _log.AddTrace($"执行[ListAdd]消息发送", tag: eqpId, eventType: "SendToInterfaceForFdc");
            ListAdd($"Send_InterfaceForFdc", msg);
            _log.AddTrace($"执行[ListAdd]消息发送OK", tag: eqpId, eventType: "SendToInterfaceForFdc");
        }

        /// <summary>
        /// 将消息放入发送队列(Host主动发送消息)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="eqpId"></param>
        /// <param name="msg"></param>
        public void SendTraceDataToFdc<T>(string eqpId, T msg)
        {
            _log.AddTrace($"执行[ListAdd]消息发送", tag: eqpId, eventType: "SendTraceDataToFdc");
            ListAdd($"FDC_TRACE", msg);
            _log.AddTrace($"执行[ListAdd]消息发送OK", tag: eqpId, eventType: "SendTraceDataToFdc");
        }

        public void SendEventDataToFdc<T>(string eqpId, T msg)
        {
            _log.AddTrace($"执行[ListAdd]消息发送", tag: eqpId, eventType: "SendTraceDataToFdc");
            ListAdd($"FDC_EVENT_ROUTE", msg);
            _log.AddTrace($"执行[ListAdd]消息发送OK", tag: eqpId, eventType: "SendTraceDataToFdc");
        }

        /// <summary>
        /// Host消耗发送队列里的数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="eqpId"></param>
        /// <param name="action"></param>
        public void HostPopMsg<T>(Action<T> action, string eqpId, CancellationTokenSource Token) => PopMsg(action, $"{eqpId}_Send", Token);
        public void HostPopMsgRMS<T>(Action<T> action, string eqpId, CancellationTokenSource Token) => PopMsg(action, $"{eqpId}_Send_RMS", Token);
        public void HostPopMsgFDC<T>(Action<T> action, string eqpId, CancellationTokenSource Token) => PopMsg(action, $"{eqpId}_Send_FDC", Token);

        /// <summary>
        /// 剧本消耗发送队列里的数据(Host主动发送消息)，并将消息发送给Eqp
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="action"></param>
        /// <param name="eqpId"></param>
        /// <param name="Token"></param>
        public void HostPopMsgNonStd<T>(Action<T> action, string eqpId, CancellationTokenSource Token) => PopMsg(action, $"{eqpId}_Send_NonStd", Token);


        public void HostPopMsgForFdc<T>(Action<T> action, CancellationTokenSource Token) => PopMsg(action, $"Send_InterfaceForFdc", Token);
        #endregion

        #region 向设备回复消息队列  
        /// <summary>
        /// 将消息放入发送队列
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="eqpId"></param>
        /// <param name="msg"></param>
        public void ReplyToEqp(string eqpId, byte[] msg)
        {
            _log.AddTrace($"执行[ListAdd]消息发送", tag: eqpId, eventType: "ReplyToEqp");
            ListAdd($"{eqpId}_Reply", msg);
            _log.AddTrace($"执行[ListAdd]消息发送OK", tag: eqpId, eventType: "ReplyToEqp");
        }

        /// <summary>
        /// Host消耗发送队列里的数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="eqpId"></param>
        /// <param name="action"></param>
        public void HostPopReplyMsg<T>(Action<T> action, string eqpId, CancellationTokenSource Token) => PopMsg(action, $"{eqpId}_Reply", Token);
        #endregion

        #region 接收设备消息队列
        /// <summary>
        /// Host将接收到的设备消息放入接收队列
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="eqpId"></param>
        /// <param name="svcName">区分接收到的信息给那个服务使用（CENARIO/RMS/FDC）</param>
        /// <param name="msg"></param>
        public void ReceiveEqpMsg(string eqpId, string svcName, byte[] msg) => ListAdd($"{eqpId}_{svcName}", msg);
       
        /// <summary>
        /// 服务消耗接收队列里的消息(各类服务去消耗：SCENARIO/RMS/FDC等等)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="eqpId"></param>
        /// <param name="svcName">Receive/RMS/FDC</param>
        /// <param name="action"></param>
        public void ServicePopMsg<T>(Action<T> action, string eqpId, string svcName, CancellationTokenSource Token) => PopMsg(action, $"{eqpId}_{svcName}", Token);

        #endregion

        #region IFS向剧本发送消息队列 
        /// <summary>
        /// 将消息放入发送队列
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="hostScnioId"></param>
        /// <param name="msg"></param>
        public void SendToHostScnio<T>(string hostScnioId, T msg)
        {
            _log.AddTrace($"执行[ListAdd]消息发送", tag: hostScnioId, eventType: "SendToHostScnio");
            ListAdd($"{hostScnioId}_Send", msg);
            _log.AddTrace($"执行[ListAdd]消息发送OK", tag: hostScnioId, eventType: "SendToHostScnio");
        }

        /// <summary>
        /// Host消耗发送队列里的数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="action"></param>
        /// <param name="hostScnioId"></param>
        /// <param name="Token"></param>
        public void HostScnioPopMsg<T>(Action<T> action, string hostScnioId, CancellationTokenSource Token) => PopMsg(action, $"{hostScnioId}_Send", Token);

        #endregion

        #region 剧本向IFS回复消息队列  
        /// <summary>
        /// 将消息放入发送队列
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="hostIfsId"></param>
        /// <param name="msg"></param>
        public void ReplyToIfsMsg<T>(string hostIfsId, T msg)
        {
            _log.AddTrace($"执行[ListAdd]消息发送", tag: hostIfsId, eventType: "ReplyToIfsMsg");
            ListAdd($"{hostIfsId}_Reply", msg);
            _log.AddTrace($"执行[ListAdd]消息发送OK", tag: hostIfsId, eventType: "ReplyToIfsMsg");
        }

        /// <summary>
        /// Host消耗发送队列里的数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="hostIfsId"></param>
        /// <param name="action"></param>
        public void IfsMsgPopReplyMsg<T>(Action<T> action, string hostIfsId, CancellationTokenSource Token) => PopMsg(action, $"{hostIfsId}_Reply", Token);



        #endregion

        #region IFS接收消息队列

        /// <summary>
        /// 剧本服务将消息放入接收队列
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="hostScnioId"></param>
        /// <param name="msg"></param>
        public void ReceiveIfsMsg<T>(string hostScnioId, T msg)
        {
            _log.AddTrace($"执行[ListAdd]消息发送", tag: hostScnioId, eventType: "ReceiveIfsMsg");
            ListAdd($"{hostScnioId}_Receive", msg);
            _log.AddTrace($"执行[ListAdd]消息发送OK", tag: hostScnioId, eventType: "ReceiveIfsMsg");
        }
        /// <summary>
        /// IFS服务消耗接收队列里的消息
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="hostScnioId"></param>
        /// <param name="action"></param>
        public void IfsPopMsg<T>(Action<T> action, string hostScnioId, CancellationTokenSource Token) => PopMsg(action, $"{hostScnioId}_Receive", Token);

        #endregion

        #region RPC 等待调用  
        static ConcurrentDictionary<Guid, RpcMsgEntity> RpcEventQueue = new ConcurrentDictionary<Guid, RpcMsgEntity>();
        /// <summary>
        /// 发送RPC消息
        /// </summary>
        /// <typeparam name="Request"></typeparam>
        /// <typeparam name="Reply"></typeparam>
        /// <param name="requestEntity"></param>
        /// <param name="RpcRequestName"></param>
        /// <returns></returns>
        public Reply RpcSendMsg<Request, Reply>(Request requestEntity, string eqpId, string RpcRequestName)
        {
            string reply = RpcSendMsg(JsonConvert.SerializeObject(requestEntity), eqpId, RpcRequestName);
            if (null == reply || reply == default) return default;
            return JsonConvert.DeserializeObject<Reply>(reply);
        }
        /// <summary>
        /// 发送RPC消息
        /// </summary>
        /// <param name="requestStr"></param>
        /// <param name="RpcRequestName"></param>
        /// <returns></returns>
        public string RpcSendMsg(string requestStr, string eqpId, string RpcRequestName)
        {
            RpcMsgEntity rpcMsg = new RpcMsgEntity()
            {
                RequestTime = DateTime.Now,
                MsgGId = Guid.NewGuid(),
                ReplyKey = $"RpcReply_{appSettings.AppName}",
                RequestKey = $"RpcRequest_{RpcRequestName}",
                Timeout = appSettings.RpcTimeout,
                RequestEntity = requestStr
            };
            RpcEventQueue.TryAdd(rpcMsg.MsgGId, rpcMsg);
            _log.AddTrace($"执行[ListAdd]消息发送", tag: rpcMsg.RequestKey, eventType: "RpcSendMsg");
            //_log.AddInfo($"[Host -> Rpc][{rpcMsg.RequestEntity}]", tag: rpcMsg.RequestKey, _logType: "RPC", eventType: "RpcSendMsg");
            _log.AddInfo($"[Host -> Rpc][{rpcMsg.RequestEntity}]", tag: eqpId, _logType: "RPC", eventType: "RpcSendMsg");
            ListAdd(rpcMsg.RequestKey, rpcMsg);
            _log.AddTrace($"执行[ListAdd]消息发送OK,开始挂起等待返回消息", tag: rpcMsg.RequestKey, eventType: "RpcSendMsg");
            rpcMsg.Wait();
            if (string.IsNullOrWhiteSpace(rpcMsg.ReplyEntity))
            {
                _log.AddTrace($"返回消息为空，返回默认值，{rpcMsg.RequestTime}", tag: rpcMsg.RequestKey, eventType: "RpcSendMsg");
                //_log.AddInfo($"返回消息为空，返回默认值，{rpcMsg.RequestTime}", tag: rpcMsg.RequestKey, _logType: "RPC", eventType: "RpcReciveMsg");
                _log.AddInfo($"返回消息为空，返回默认值，{rpcMsg.RequestTime}", tag: eqpId, _logType: "RPC", eventType: "RpcReciveMsg");
                return default;
            }
            else
            {
                _log.AddTrace($"收到返回消息[{rpcMsg.ReplyEntity}]", tag: rpcMsg.RequestKey, eventType: "RpcSendMsg");
                //_log.AddInfo($"[Host <- Rpc][{rpcMsg.ReplyEntity}]", tag: rpcMsg.RequestKey, _logType: "RPC", eventType: "RpcReciveMsg");
                _log.AddInfo($"[Host <- Rpc][{rpcMsg.ReplyEntity}]", tag: eqpId, _logType: "RPC", eventType: "RpcReciveMsg");
                return rpcMsg.ReplyEntity;
            }
        }
        /// <summary>
        /// 发送RPC消息
        /// </summary>
        /// <typeparam name="Request"></typeparam>
        /// <typeparam name="Reply"></typeparam>
        /// <param name="requestEntity"></param>
        /// <param name="RpcRequestName"></param>
        /// <returns></returns>
        public Reply RpcSendMsg<Request, Reply>(Request requestEntity, string RpcRequestName)
        {
            string reply = RpcSendMsg(JsonConvert.SerializeObject(requestEntity), RpcRequestName);
            if (null == reply || reply == default) return default;
            return JsonConvert.DeserializeObject<Reply>(reply);
        }

        /// <summary>
        /// 发送RPC消息
        /// </summary>
        /// <param name="requestStr"></param>
        /// <param name="RpcRequestName"></param>
        /// <param name="RetryCount">重试次数</param>
        /// <returns>返回结果，如超时返回空</returns>
        public string RpcSendMsg(string requestStr, string RpcRequestName, int RetryCount = 0)
        {
            RpcMsgEntity rpcMsg = new RpcMsgEntity()
            {
                RequestTime = DateTime.Now,
                MsgGId = Guid.NewGuid(),
                ReplyKey = $"RpcReply_{appSettings.AppName}",
                RequestKey = $"RpcRequest_{RpcRequestName}",
                Timeout = appSettings.RpcTimeout,
                RequestEntity = requestStr
            };
            do
            {
                RpcEventQueue.TryAdd(rpcMsg.MsgGId, rpcMsg);
                _log.AddTrace($"执行[ListAdd]消息发送,第{RetryCount}次", tag: rpcMsg.RequestKey, eventType: "RpcSendMsg");
                _log.AddInfo($"[Host -> MQ][{rpcMsg.RequestEntity}]", tag: rpcMsg.RequestKey, _logType: "MQ", eventType: "RpcSendMsg");
                ListAdd(rpcMsg.RequestKey, rpcMsg);
                _log.AddTrace($"执行[ListAdd]消息发送OK,开始挂起等待返回消息,第{RetryCount}次", tag: rpcMsg.RequestKey, eventType: "RpcSendMsg");
                rpcMsg.Wait();
                RetryCount--;
            }
            while (RetryCount >= 0 && string.IsNullOrWhiteSpace(rpcMsg.ReplyEntity));
            if (string.IsNullOrWhiteSpace(rpcMsg.ReplyEntity))
            {
                _log.AddTrace($"返回消息为空，返回默认值，{rpcMsg.RequestTime},重试{RetryCount}次", tag: rpcMsg.RequestKey, eventType: "RpcSendMsg");
                _log.AddInfo($"返回消息为空，返回默认值，{rpcMsg.RequestTime},重试{RetryCount}次", tag: rpcMsg.RequestKey, _logType: "MQ", eventType: "RpcReciveMsg");
                return default;
            }
            else
            {
                _log.AddTrace($"收到返回消息[{rpcMsg.ReplyEntity}]", tag: rpcMsg.RequestKey, eventType: "RpcSendMsg");
                _log.AddInfo($"[Host <- MQ][{rpcMsg.ReplyEntity}]", tag: rpcMsg.RequestKey, _logType: "MQ", eventType: "RpcReciveMsg");
                return rpcMsg.ReplyEntity;
            }
        }
        #endregion

        #region 根据设备获取对应的服务中心
        //Scnio服务中心
        public bool AddEqpScnioServiceMapping<T>(string dKey, T dValue) => DictAdd(RedisKey.Basic_EqpScnioMapping, dKey, dValue);
        public string GetEqpScnioMapping(string eqpId) => DictGet<string, string>(RedisKey.Basic_EqpScnioMapping, eqpId);
        public long RemoveEqpScnioMapping(string[] eqpIds) => HDel(RedisKey.Basic_EqpScnioMapping, eqpIds);
        //Host服务中心
        public bool AddEqpHostServiceMapping<T>(string dKey, T dValue) => DictAdd(RedisKey.Basic_EqpHostMapping, dKey, dValue);
        public string GetEqpHostMapping(string eqpId) => DictGet<string, string>(RedisKey.Basic_EqpHostMapping, eqpId);
        public long RemoveEqpHostMapping(string[] eqpIds) => HDel(RedisKey.Basic_EqpHostMapping, eqpIds);
        //Rms服务中心
        public bool AddEqpRMSServiceMapping<T>(string dKey, T dValue) => DictAdd(RedisKey.Basic_EqpRMSMapping, dKey, dValue);
        public string GetEqpRMSMapping(string eqpId) => DictGet<string, string>(RedisKey.Basic_EqpRMSMapping, eqpId);
        public long RemoveEqpRMSMapping(string[] eqpIds) => HDel(RedisKey.Basic_EqpRMSMapping, eqpIds);
        //Fdc服务中心
        public bool AddEqpFDCServiceMapping<T>(string dKey, T dValue) => DictAdd(RedisKey.Basic_EqpFDCMapping, dKey, dValue);
        public string GetEqpFDCMapping(string eqpId) => DictGet<string, string>(RedisKey.Basic_EqpFDCMapping, eqpId);
        public long RemoveEqpFDCMapping(string[] eqpIds) => HDel(RedisKey.Basic_EqpFDCMapping, eqpIds);

        #endregion

        #region 获取EES Server监听的设备列表
        public List<string> GetEESMonitorEqpList() => HKeys(RedisKey.Basic_EESMonitorEqpList).ToList();

        public bool AddEESMonitorEqpList(string eqps) => DictAdd(RedisKey.Basic_EESMonitorEqpList, eqps, eqps);

        public long RemoveEESMonitorEqpList(string[] eqps) => HDel(RedisKey.Basic_EESMonitorEqpList, eqps);
        #endregion

        #region EqpWaferProcess
        public bool AddEqpWaferProcess<T>(string eqpId, T dValue) => DictAdd(RedisKey.Basic_EqpWaferProcess, eqpId, dValue);
        public T GetEqpWaferProcess<T>(string eqpId) => DictGet<string, T>(RedisKey.Basic_EqpWaferProcess, eqpId);
        public long RemoveEqpWaferProcess(string[] eqpIds) => HDel(RedisKey.Basic_EqpWaferProcess, eqpIds);
        #endregion

        #region 删除消息队列
        public void DelHostActiveKey(string eqpId) => Remove($"{eqpId}_Send_NonStd", $"{eqpId}_Receive");

        public void DelServiceActiveKey(string eqpId) => Remove($"{eqpId}_Send", $"{eqpId}_Reply");
        #endregion

        #region Demo
        public void SendToDemo<T>(string QueueKey, T msg) => ListAdd(QueueKey, msg);
        public void DemoPopMsg<T>(Action<T> action, string QueueKey, CancellationTokenSource Token) => PopMsg(action, QueueKey, Token);
        #endregion

        #region EqpReConnect
        public void SendEqpReConnect<T>(string dKey, T msg)
        {
            ListAdd($"{dKey}_SendEqpReConnect", msg);
        }
        public void PopMsgEqpReConnect<T>(Action<T> action, string dKey, CancellationTokenSource Token)
            => PopMsg(action, $"{dKey}_SendEqpReConnect", Token);

        public void DelEqpReConnect(string dKey) => Remove($"{dKey}_SendEqpReConnect");
        #endregion

        #region EqpDisConnect
        public void SendEqpDisConnect<T>(string dKey, T msg)
        {
            ListAdd($"{dKey}_SendEqpDisConnect", msg);
        }

        public void PopMsgEqpDisConnect<T>(Action<T> action, string dKey, CancellationTokenSource Token)
            => PopMsg(action, $"{dKey}_SendEqpDisConnect", Token);
        #endregion

        #region EqpConnectStatus
        public void SendEqpConnectStatus<T>(string dKey, T msg)
        {
            ListAdd($"{dKey}_SendEqpConnectStatus", msg);
        }

        public void DelEqpConnectStatus(string dKey) => Remove($"{dKey}_SendEqpConnectStatus");

        public void PopMsgEqpConnectStatus<T>(Action<T> action, string dKey, CancellationTokenSource Token)
            => PopMsg(action, $"{dKey}_SendEqpConnectStatus", Token);
        #endregion

        #region ListAddCommon
        public void ListAddCommon<T>(string dKey, T msg)
        {
            ListAdd($"{dKey}", msg);
        }
        public void PopMsgCommon<T>(Action<T> action, string dKey, CancellationTokenSource Token)
           => PopMsg(action, $"{dKey}", Token);
        #endregion
    }
    public class RpcMsgEntity
    {
        public int Timeout = 30;
        AutoResetEvent WaitEvent = new AutoResetEvent(false);
        public void Wait() => WaitEvent.WaitOne(Timeout * 1000);
        public void WakeUp() => WaitEvent.Set();
        /// <summary>
        /// 消息ID
        /// </summary>
        public Guid MsgGId { get; set; }
        /// <summary>
        /// 请求队列Key
        /// </summary>
        public string RequestKey { get; set; }
        /// <summary>
        /// 请求实体
        /// </summary>
        public string RequestEntity { get; set; }
        /// <summary>
        /// 请求时间
        /// </summary>
        public DateTime RequestTime { get; set; }
        /// <summary>
        /// 返回队列Key
        /// </summary>
        public string ReplyKey { get; set; }
        /// <summary>
        /// 返回消息实体
        /// </summary>
        public string ReplyEntity { get; set; }
        /// <summary>
        /// 返回时间
        /// </summary>
        public DateTime ReplyTime { get; set; }
    }
    public class ResponseEntity
    {
        public virtual string result { get; set; }

        public virtual string resultDetail { get; set; }

        public virtual string replyMessage { get; set; }
        public virtual string errorMsg { get; set; }

        public virtual string key { get; set; }

        public virtual DataTable data { get; set; }
    }
}
