using Nebula.Next.Common.RedisCommon;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Nebula.Next.Common.Utilities
{
    public class ExtendProcess
    {
        Log _log;
        public ExtendProcess(Log log)
        {
            _log = log;
        }
        public int CurrentProcessID { get => Process.GetCurrentProcess().Id; }
        public string Execute(string cmd, string arguments, string workingDirectory = "", int milliseconds = 10000)
        {
            _log.AddTrace($"Run Cmd:{cmd} {arguments} WorkingDirectory:{workingDirectory}");
            var rValue = "";
            using (Process p = new Process())
            {
                p.StartInfo.FileName = cmd;
                p.StartInfo.Arguments = arguments;
                p.StartInfo.UseShellExecute = false;
                p.StartInfo.RedirectStandardOutput = true;
                p.StartInfo.WorkingDirectory = workingDirectory;
                p.Start();
                p.WaitForExit(milliseconds);
                rValue = p.StandardOutput.ReadToEnd();
            }
            return rValue;
        }

        public Dictionary<int, ProgramInfo> GetProgramInfos(params int[] pids)
        {
            var resList = new Dictionary<int, ProgramInfo>();
            var args = $"-o pid,pcpu,rss -p {string.Join(",", pids)} -h";
            var res = Execute("ps", args, "/bin");
            res?.Split('\r', '\n').ToList().Where(w => !string.IsNullOrWhiteSpace(w)).ToList().ForEach(l =>
            {
                var resL = l.Split(' ').ToList().Where(w => !string.IsNullOrWhiteSpace(w)).ToList();
                if (resL.Count > 2)
                {
                    var info = new ProgramInfo()
                    {
                        pid = int.Parse(resL[0]),
                        cpu = decimal.Parse(resL[1]),
                        rss = int.Parse(resL[2]),
                        time = DateTime.Now
                    };
                    resList.Add(info.pid, info);
                }
            });
            return resList;
        }
    }
    public class ProgramInfo
    {
        public int pid;
        public decimal cpu;
        public decimal mem;
        public int rss;
        public DateTime time;
    }
    public class ProgramChartData
    {
        public string name;
        public string path;
        public string status;
        public string cmd;
        public int pid;

        int MaxCount = 20;
        int MaxAllCount = 60;
        public Queue<decimal> cpu = new Queue<decimal>();
        public Queue<int> rss = new Queue<int>();
        public Queue<decimal> mem = new Queue<decimal>();
        public Queue<string> time = new Queue<string>();

        public void AddData(ProgramInfo info)
        {
            pid = info.pid;
            status = "running";
            cpu.Enqueue(info.cpu);
            rss.Enqueue(info.rss);
            mem.Enqueue(info.mem);
            time.Enqueue(info.time.ToString("MM/dd HH:mm:ss"));
            if (cpu.Count > MaxCount) cpu.Dequeue();
            if (rss.Count > MaxCount) rss.Dequeue();
            if (mem.Count > MaxCount) mem.Dequeue();
            if (time.Count > MaxCount) time.Dequeue();
        }
        public void AddAllData(ProgramInfo info)
        {
            pid = info.pid;
            status = "running";
            cpu.Enqueue(info.cpu);
            rss.Enqueue(info.rss);
            mem.Enqueue(info.mem);
            time.Enqueue(info.time.ToString("MM/dd HH:mm:ss"));
            if (cpu.Count > MaxAllCount) cpu.Dequeue();
            if (rss.Count > MaxAllCount) rss.Dequeue();
            if (mem.Count > MaxAllCount) mem.Dequeue();
            if (time.Count > MaxAllCount) time.Dequeue();
        }
        public void ClearData()
        {
            cpu.Clear();
            rss.Clear();
            time.Clear();
            status = "stopped";
            pid = 0;
        }
        public override string ToString()
        {
            return JsonConvert.SerializeObject(new
            {
                pid,
                name,
                status,
                path,
                cmd,
                Cpu = cpu.ToArray(),
                Rss = rss.ToArray(),
                Time = time.ToArray()
            });
        }

    }
}
