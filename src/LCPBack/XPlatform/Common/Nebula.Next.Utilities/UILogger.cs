using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;

namespace Nebula.Next.Utilities
{
    public class LogEntity
    {
        public string? Title { get; set; }
        public string? LogType { get; set; }
        public string? MessageID { get; set; }
        public string? Message { get; set; }
        public string? FileName { get; set; }
    }
    public class UILogger
    {
        private static readonly UILogger m_This = new();
        BlockingCollection<LogEntity>? LogQueue;
        BlockingCollection<LogEntity>? TraceQueue;

        /// <summary>
        /// 
        /// </summary>
        public static UILogger This {
            get { return m_This; }
        }
        public const string Query = "Query";
        public const string Message = "Message";
        public const string TRACE = "Trace";
        //private const string TRACE_CATORY = "EES"
        private const string DATE_FORMAT = "yyyy-MM-dd HH:mm:ss.FFF";
        private const string LOG_FORMAT = "[{0}][{1}.{2}()] {3}";
        private const string LOG_FORMAT_EX = "[{0}][{1}.{2}()] {3}({4})";
        private const string FILE_FORMAT = "{0}_{1}.log";
        private static readonly string DIR = AppDomain.CurrentDomain.SetupInformation.ApplicationBase + @"\log\";
        private readonly string aSend = " [ UI -> Server ] ";
        private readonly string aReply = " [ UI <- Server ] ";
        private readonly string sSelf = "[Server]";

        /// <summary>
        /// 
        /// </summary>
        public UILogger()
        {
            if (!Directory.Exists(DIR + Query))
            {
                Directory.CreateDirectory(DIR + Query);
            }
            if (!Directory.Exists(DIR + Message))
            {
                Directory.CreateDirectory(DIR + Message);
            }
            if (!Directory.Exists(DIR + TRACE))
            {
                Directory.CreateDirectory(DIR + TRACE);
            }
            InitLogQueue();
        }

        public void InitLogQueue()
        {
            LogQueue = new BlockingCollection<LogEntity>();
            TraceQueue = new BlockingCollection<LogEntity>();
            Task.Factory.StartNew(() =>
            {
                //GetConsumingEnumerable从集合中取出一个以供消费,当集合为空时会挂起等待
                foreach (LogEntity log in LogQueue.GetConsumingEnumerable())
                {
                    try
                    {
                        string m_Title = "";
                        string aTempMessage = string.Empty;
                        if (log.LogType == "receive")
                        {
                            m_Title = aSend;
                        }
                        else if (log.LogType == "send")
                        {
                            m_Title = aReply;
                        }
                        else
                        {
                            m_Title = sSelf;
                        }
                        string mTitle = "[" + log.Title + "]";
                        string mMessageID = "[MessageID=" + log.MessageID + "]";
                        aTempMessage = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.ms") + "]" + mMessageID + m_Title + log.Message;

                        string aLogPath = DIR + log.Title;
                        //int LogBackUp = 7
                        //int CheckTemp = 0
                        //CheckTemp = CheckTemp - LogBackUp
                        string TempData = DateTime.Now.ToString("yyyy_MM_dd_HH");
                        //string DeletempData = DateTime.Now.AddDays(CheckTemp).ToString("yyyy_MM_dd_HH")
                        string m_FileName = mTitle + "_" + TempData;
                        //string m_DeleteFileName = mTitle + "_" + DeletempData
                        string Filename = aLogPath + "\\" + m_FileName + ".log";
                        //string DeleteFilename = aLogPath + "\\" + m_DeleteFileName + ".log"
                        //if (File.Exists(DeleteFilename))
                        //{//
                        //    File.Delete(DeleteFilename)
                        //}//
                        WriteFile(Filename, aTempMessage);
                    }
                    catch (Exception err) { Debug.WriteLine("[ Log ] " + err.Message); }
                }

            });
            Task.Factory.StartNew(() =>
            {
                foreach (LogEntity log in TraceQueue.GetConsumingEnumerable())
                {
                    WriteFile(log.FileName??"", log.Message??"");
                }

            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="msg"></param>

        static void WriteFile(string fileName, string msg)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(msg))
                {
                    FileStream fs;
                    if (File.Exists(fileName))
                    {
                        fs = new FileStream(fileName, FileMode.Append, FileAccess.Write, FileShare.Write, 512, true);
                    }
                    else
                    {
                        fs = new FileStream(fileName, FileMode.Create, FileAccess.Write, FileShare.Write, 512, true);
                    }
                    using (fs) 
                    using (StreamWriter sw = new(fs))
                    {
                        sw.WriteLine(msg);
                        sw.Flush();
                       
                    }
                }
            }
            catch (Exception err) { Debug.WriteLine("[ Log ] " + err.Message); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="aTitle"></param>
        /// <param name="aType">send/receive/self</param>
        /// <param name="aMessageID"></param>
        /// <param name="aMessage"></param>
        public void Log(string aTitle, string aType, string aMessageID, string aMessage)
        {
            try
            {
                if (LogQueue == null) return;
                LogQueue.Add(new LogEntity()
                {
                    Message = aMessage,
                    LogType = aType,
                    MessageID = aMessageID,
                    Title = aTitle
                });
            }
            catch (Exception err) { Debug.WriteLine("[ Log ] " + err.Message); }
        }


        public void Trace(string message)
        {
            try
            {
                var stackTrace = new StackTrace(new StackFrame(1)).GetFrame(0);

                if (stackTrace == null)
                {
                    return;
                }
                var methodbase = stackTrace.GetMethod();
                if (methodbase == null)
                {
                    return ;
                }
                var classname = methodbase.ReflectedType;
                if (classname == null)
                {
                    return;
                }
                string method = methodbase.Name;
                string className = classname.ToString();
                string procName = methodbase.Module.ToString();
                string mesg = string.Format(LOG_FORMAT, DateTime.Now.ToString(DATE_FORMAT), className, method, message);
                Debug.WriteLine("[E]" + mesg);
                string filename = DIR + TRACE + @"\" + string.Format(FILE_FORMAT, procName, DateTime.Now.ToString("yyyy_MM_dd"));
                if (TraceQueue == null) return;
                TraceQueue.Add(new LogEntity()
                {
                    Message = mesg,
                    FileName = filename
                });
            }
            catch (Exception err) { Debug.WriteLine("[ Log ] " + err.Message); }
        }

        public void Trace(Exception ex)
        {
            try
            {

                var stackTrace = new StackTrace(new StackFrame(1)).GetFrame(0);

                if (stackTrace == null)
                {
                    return;
                }
                var methodbase = stackTrace.GetMethod();
                if (methodbase == null)
                {
                    return;
                }
                var classname = methodbase.ReflectedType;
                if (classname == null)
                {
                    return;
                }
                string method = methodbase.Name;
                string className = classname.ToString();
                string procName = methodbase.Module.ToString();
                string mesg = string.Format(LOG_FORMAT_EX, DateTime.Now.ToString(DATE_FORMAT), className, method, ((ex.InnerException != null) ? GetInnerExceptionMsg(ex) : ex.Message), ex.StackTrace);
                Debug.WriteLine("[E]" + mesg);
                string filename = DIR + TRACE + @"\" + string.Format(FILE_FORMAT, procName, DateTime.Now.ToString("yyyy_MM_dd"));
                if (TraceQueue == null) return;
                TraceQueue.Add(new LogEntity()
                {
                    Message = mesg,
                    FileName = filename
                });
            }
            catch (Exception err) { Debug.WriteLine("[ Log ] " + err.Message); }
        }

        private string GetInnerExceptionMsg(System.Exception ex)
        {
            return (ex.InnerException != null) ? ex.Message + "(" + ex.StackTrace + ")" + ">>>" + GetInnerExceptionMsg(ex.InnerException) : ex.Message + "(" + ex.StackTrace + ")";
        }
    }
}
