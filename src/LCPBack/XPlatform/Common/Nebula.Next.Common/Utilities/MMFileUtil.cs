using System;
using System.IO.MemoryMappedFiles;

namespace Nebula.EAP.Core.Common.Utilities
{
    public struct DataValve
    {
        public int ComprValve { get; set; }
        public int AchieveStatus { get; set; }
    }

    public class MMFileUtil
    {
        /// <summary>
        /// 内存映射文件的容量
        /// </summary>
        private const int FileSize = 1024 * 1024;
        private static MemoryMappedFile file = null;
        private static MemoryMappedViewAccessor accessor = null;

        /// <summary>
        /// 初始化内存映射文件
        /// </summary>
        public static void InitMemoryMappedFile()
        {
            file = MemoryMappedFile.CreateOrOpen("UseMMFProcess", FileSize);
            accessor = file.CreateViewAccessor();
            //UILogger.This.Trace("内存文件创建或连接成功[" + DateTime.Now.ToString() + "]. ");
        }

        /// <summary>
        /// 要共享的数据对象
        /// </summary>
        private static DataValve data;

        /// <summary>
        /// 返回最新的显示数据
        /// </summary>
        private static int QueryComprData()
        {
            return data.ComprValve;
        }

        /// <summary>
        /// 返回特定的状态值
        /// </summary>
        /// <returns></returns>
        private static int QueryAchieveStatus()
        {
            return data.AchieveStatus;
        }

        /// <summary>
        /// 根据用户输入更新数据
        /// </summary>
        private static void UpdateData(int val, int status)
        {
            data.ComprValve = val;
            data.AchieveStatus = status;
        }

        /// <summary>
        /// 保存数据到内存地址
        /// </summary>
        /// <param name="obj"></param>
        public static void SaveComprValue(int obj, int status)
        {
            try
            {
                UpdateData(obj, status);
                accessor.Write<DataValve>(0, ref data);
                //UILogger.This.Trace("保存数据[" + obj.ToString() + "," + status.ToString()  + "]到内存地址[UseMMFProcess].");
            }
            catch (Exception ex)
            {
                //UILogger.This.Trace(ex.Message);
            }
        }

        /// <summary>
        /// 从内存地址读取数据
        /// </summary>
        public static DataValve LoadComprValue()
        {
            accessor.Read<DataValve>(0, out data);
            var val = new DataValve();
            val.ComprValve = QueryComprData();
            val.AchieveStatus = QueryAchieveStatus();
            return val;
        }

        /// <summary>
        /// 释放内存共享对象
        /// </summary>
        public static void Dispose()
        {
            if (accessor != null)
                accessor.Dispose();

            if (file != null)
                file.Dispose();
        }
    }
}
