using SharpCompress.Common;
using SharpCompress.Writers;
using System.IO.Compression;
using System.Text;

namespace Nebula.Next.Utilities
{/// <summary>
/// 文件相关工具
/// </summary>
    public static class FileUtilPartial
    {
        #region - WriteFile(string fullFileName, byte[] bytes) : Bytes 写成文件.
        /// <summary>
        /// Bytes 单捞磐甫 颇老俊 敬促.
        /// </summary>
        /// <param name="fullFileName">粮犁窍芭唱 货肺 积己且 颇老疙</param>
        /// <param name="bytes">颇老俊 扁废且 单捞磐</param>
        public static void WriteFile(string fullFileName, byte[] bytes)
        {
            FileStream? fs = null;
            try
            {

                fullFileName = fullFileName.Replace('\0', ' ').Trim();

                FileInfo fi = new(fullFileName);
                if (fi.Directory != null && fi.Directory.Exists)
                    Directory.CreateDirectory(fi.Directory.FullName);
                fs = new FileStream(fullFileName, FileMode.Create, FileAccess.ReadWrite);
                fs.Write(bytes, 0, bytes.Length);
            }
            catch (Exception ex)
            {
                UILogger.This.Trace(ex.StackTrace ?? "");
                throw;
            }
            finally
            {
                if (fs != null) fs.Close();
            }
        }
        #endregion

        #region - WriteFile(string fullFileName, string bytesData) : string 写成文件.
        /// <summary>
        /// string 单捞磐甫 颇老俊 敬促.
        /// </summary>
        /// <param name="fullFileName">粮犁窍芭唱 货肺 积己且 颇老疙</param>
        /// <param name="bytesData">颇老俊 扁废且 单捞磐</param>
        /// <returns></returns>
        public static FileInfo WriteFile(string fullFileName, string bytesData, bool isHex)
        {
            FileStream? fs = null;
            try
            {
                fullFileName = fullFileName.Replace('\0', ' ').Trim();

                FileInfo fi = new(fullFileName);
                if (fi.Directory != null && fi.Directory.Exists)
                    Directory.CreateDirectory(fi.Directory.FullName);
                fs = new FileStream(fullFileName, FileMode.Create, FileAccess.ReadWrite);

                string[] strBuffer;
                if (isHex)
                {
                    //PPBody 以16进制上来
                    byte[] byteBuffer = StrToToHexByte(bytesData);
                    fs.Write(byteBuffer, 0, byteBuffer.Length);
                }
                else
                {
                    strBuffer = bytesData.Split(' ');

                    byte[] byteBuffer = new byte[strBuffer.Length];

                    for (int i = 0; i < strBuffer.Length; i++)
                    {
                        if (strBuffer[i] != "")
                            byteBuffer[i] = Convert.ToByte(strBuffer[i]);
                    }
                    fs.Write(byteBuffer, 0, byteBuffer.Length);
                }
            }
            catch (Exception ex)
            {
                UILogger.This.Trace(ex.StackTrace ?? "");
                throw;
            }
            finally
            {
                if (fs != null)
                    fs.Close();
            }

            return new FileInfo(fullFileName);
        }

        private static byte[] StrToToHexByte(string hexString)
        {
            try
            {
                hexString = hexString.Replace(" ", "");
                hexString = hexString.Replace("\n", "");
                if ((hexString.Length % 2) != 0)
                    hexString += " ";
                byte[] returnBytes = new byte[hexString.Length / 2];
                for (int i = 0; i < returnBytes.Length; i++)
                    returnBytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
                return returnBytes;
            }
            catch (Exception ex)
            {
                UILogger.This.Trace(ex.StackTrace ?? "");
                return Array.Empty<byte>();
            }
        }
        #endregion

        #region -  ReadFile(string fullFileName) : 读文件.
        public static string ReadFile(string fullFileName)
        {
            string readData;
            try
            {
                if (File.Exists(fullFileName))
                {
                    StreamReader sr = new(fullFileName);
                    readData = sr.ReadToEnd();
                    sr.Dispose();
                }
                else
                    readData = "File not exist! Path = " + @fullFileName;
            }
            catch (Exception ex)
            {
                UILogger.This.Trace(ex.StackTrace ?? "");
                readData = ex.Message;
            }

            return readData;
        }
        #endregion

        #region -  ReadFile(string fullFileName) : 读文件.
        public static byte[] ReadFileReturnBytes(string fullFileName)
        {
            byte[] bts;
            try
            {
                if (File.Exists(fullFileName))
                {
                    StreamReader sr = new(fullFileName);
                    Stream sss = sr.BaseStream;
                    bts = new byte[sss.Length];
                    sss.Read(bts, 0, bts.Length);
                    sr.Dispose();
                }
                else
                {
                    Exception exception = new("File not exist! Path = " + @fullFileName);
                    throw exception;
                }
            }
            catch (Exception ex)
            {
                UILogger.This.Trace(ex.StackTrace ?? "");
                throw;
            }

            return bts;
        }
        #endregion

        #region - GetDirectory(string fullFileName) : 获取文件路径名.
        /// <summary>
        ///  颇老捞 乐绰 叼泛配府狼 版肺甫 备茄促 
        /// </summary>
        /// <param name="fullFileName"></param>
        /// <returns></returns>
        public static string GetDirectory(string fullFileName)
        {
            string dir = String.Empty;
            try
            {
                FileInfo fi = new(fullFileName);
                dir = fi.DirectoryName ?? "";
            }
            catch (Exception ex)
            {
                UILogger.This.Trace(ex.StackTrace ?? "");
            }

            return dir;
        }
        #endregion

        #region - CompareFile(string sourceFile, string contrastFile) : 对比文件内容是否相同
        /**
         /// <summary>
        /// 比较两个文件内容是否相同(采用字节对比的方式，执行效率和速度比MD5快)
        /// </summary>
        /// <param name="sourceFile"></param>
        /// <param name="contrastFile"></param>
        /// <returns></returns>
        private static bool CompareByReadOnlySpan(string sourceFile, string contrastFile)
        {
            try
            {
                const int BYTES_TO_READ = 1024 * 10;

                using (FileStream sf = File.Open(sourceFile, FileMode.Open))
                using (FileStream cf = File.Open(contrastFile, FileMode.Open))
                {
                    byte[] sfZones = new byte[BYTES_TO_READ];
                    byte[] cfZones = new byte[BYTES_TO_READ];
                    while (true)
                    {
                        int len_sf = sf.Read(sfZones, 0, BYTES_TO_READ);
                        int len_cf = cf.Read(cfZones, 0, BYTES_TO_READ);
                        // 读入到字节数组中比较(ReadOnlySpan),字节数组可直接转换为ReadOnlySpan
                        if (!((ReadOnlySpan<byte>)sfZones).SequenceEqual((ReadOnlySpan<byte>)cfZones)) return false;
                        // 有文件读取到了末尾,退出while循环
                        if (len_sf == 0 || len_cf == 0) break;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                UILogger.This.Trace(ex.StackTrace);
                return false;
            }
        }
        

        /// <summary>
        /// 比较两个文件内容是否相同(采用MD5对比的方式)
        /// </summary>
        /// <param name="sourceFile"></param>
        /// <param name="contrastFile"></param>
        /// <returns></returns>
        //private static bool CompareByMD5(string sourceFile, string contrastFile)
        //{
        //    // 使用.NET内置的MD5库
        //    using (var md5 = MD5.Create())
        //    {
        //        byte[] sfZones, cfZones;
        //        using (var sf = File.Open(sourceFile, FileMode.Open))
        //        {
        //            // 以FileStream读取文件内容,计算HASH值
        //            sfZones = md5.ComputeHash(sf);
        //        }
        //        using (var cf = File.Open(contrastFile, FileMode.Open))
        //        {
        //            // 以FileStream读取文件内容,计算HASH值
        //            cfZones = md5.ComputeHash(cf);
        //        }
        //        // 将MD5结果(字节数组)转换成字符串进行比较
        //        return BitConverter.ToString(sfZones) == BitConverter.ToString(cfZones);
        //    }
        //}
        **/
        #endregion

        #region 修改大型文本文件
        /// <summary>
        /// 在文件流当前位置开始读取改行的内容 返回改行的长度
        /// </summary>  
        private static long ReadRow(FileStream fs20O, ref string s)
        {
            long len = 0;
            s = "";
            byte[] b = new byte[1];
            StringBuilder sb = new();
            while (true)
            {
                if (fs20O.Read(b, 0, 1) == -1) break;

                len++;
                string str = Encoding.Default.GetString(b);
                sb.Append(str);
                if ("\n".Equals(str))
                {
                    s = sb.ToString();
                    return len;
                }
            }

            return len;
        }

        /// <summary>
        /// 没有写完，结束符处理异常，暂时不用
        /// </summary>
        /// <param name="path"></param>
        /// <param name="tempList"></param>
        public async static Task OverWrite(string path, List<string[]> tempList)
        {
            try
            {
                bool exFlag = false;
                long len = 0;
                using (FileStream fs = new(path, FileMode.Open))
                {
                    string str = "";
                    while ((len = ReadRow(fs, ref str)) != -1)
                    {
                        if (str.Length == 0) continue;
                        if (str.ToString().Equals("end")) break;

                        //将每一行拆分，分隔符就是char 数组中的字符
                        string[] strArray = str.Split(new char[] { '\t', '\r', '\n', ' ' }, StringSplitOptions.RemoveEmptyEntries);

                        for (int counter = 0; counter < tempList.Count; counter++)
                        {
                            for (int i = 0; i < strArray.Length; i++)
                            {
                                if (strArray[0].ToString().Equals("#"))
                                    break;

                                else if (strArray.Length > 1 && strArray[1].ToString().Equals("="))
                                {
                                    if (strArray[i].Contains(tempList[counter][2]) && strArray[i].Length >= 8)
                                    {
                                        strArray[7] = tempList[counter][4];
                                        strArray[8] = tempList[counter][5];
                                        exFlag = true;
                                    }
                                    break;
                                }
                            }
                        }

                        //文件指针移动至行首
                        fs.Seek(-len, SeekOrigin.Current);
                        if (exFlag)
                        {
                            string wstr = String.Join(" ", strArray).PadRight(str.Length - 1, ' ') + "\n";
                            byte[] readWriteByte = Encoding.Default.GetBytes(wstr);
                            //会直接把原来内容替换
                            fs.Write(readWriteByte, 0, readWriteByte.Length);
                        }
                        //继续往下读取 直到行尾 把指针移到下一行行首
                        ReadRow(fs, ref str);
                    }
                }

                await Task.Delay(10);
            }
            catch (Exception ex)
            {
                UILogger.This.Trace(ex.StackTrace ?? "");
            }
        }

        #endregion

        #region -- 2020-09-22
        /// <summary>
        /// 这个函数把文件的每一行读入list
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public async static Task<List<string[]>> ReadInfoFromFile(string filePath)
        {
            try
            {
                var task = Task.Run(() =>
                {
                    if (File.Exists(filePath))
                    {

                        List<string[]> list = new();
                        // 打开文件时 一定要注意编码 也许你的那个文件并不是GBK编码的
                        using (StreamReader sr = new(filePath))//, Encoding.GetEncoding("GBK")
                        {

                            while (!sr.EndOfStream) //读到结尾退出
                            {
                                string temp = sr.ReadLine() ?? "";
                                //将每一行拆分，分隔符就是char 数组中的字符
                                string[] strArray = temp.Split(new char[] { '\t', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                                //将拆分好的string[] 存入list
                                list.Add(strArray);
                            }

                        }

                        return list;
                    }
                    else
                        return null;
                });

                return await task ?? new List<string[]>();
            }
            catch (Exception ex)
            {
                UILogger.This.Trace(ex.StackTrace ?? "");
                return new List<string[]>();
            }
        }

        /// <summary>
        /// 这个函数把list中的每一行写入文件
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="list"></param>
        public static void WriteInfoTofile(string filePath, List<string[]> list)
        {
            try
            {
                // 打开文件时 一定要注意编码 也许你的那个文件并不是GBK编码的
                using StreamWriter sw = new(filePath);//, false, Encoding.GetEncoding("GBK")
                                                      //一个string[] 是一行 
                foreach (string[] strArray in list)
                {
                    StringBuilder line = new();
                    int indexer = 1;
                    foreach (string temp in strArray)
                    {
                        if (!string.IsNullOrEmpty(temp) && strArray.Length == 9)
                        {
                            line = GetSwitchStr(line, temp, indexer);
                        }
                        else if (!string.IsNullOrEmpty(temp) && strArray.Length > 9)
                        {

                            if (indexer < 11)
                            {
                                line = GetSwitchStr(line, temp, indexer);
                            }
                            else
                            {
                                line.Append(temp.PadLeft(12));
                            }
                        }
                        else
                        {
                            line.Append(temp + " ");
                        }
                        indexer++;
                    }
                    sw.WriteLine(line);
                }
            }
            catch (Exception ex)
            {
                UILogger.This.Trace(ex.StackTrace ?? "");
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="line"></param>
        /// <param name="temp"></param>
        /// <param name="indexer"></param>
        /// <returns></returns>
        private static StringBuilder GetSwitchStr(StringBuilder line, string temp, int indexer)
        {
            try
            {
                switch (indexer)
                {
                    case 1:
                        if (temp.Length < 18)
                            line.Append(temp.PadRight(18));
                        else
                            line.Append(temp + " ");
                        break;
                    case 2:
                        line.Append(temp.PadRight(2));
                        break;
                    case 3:
                        if (temp.Length < 9)
                            line.Append(temp.PadRight(9));
                        else
                            line.Append(temp + " ");
                        break;
                    case 4:
                        if (temp.Length < 9)
                            line.Append(temp.PadRight(9));
                        else
                            line.Append(temp + " ");
                        break;
                    case 5:
                        if (temp.Length < 10)
                            line.Append(temp.PadRight(10));
                        else
                            line.Append(temp + " ");
                        break;
                    case 6:
                        if (temp.Length < 13)
                            line.Append(temp.PadRight(13));
                        else
                            line.Append(temp + " ");
                        break;
                    case 7:
                        if (temp.Length < 8)
                            line.Append(temp.PadRight(8));
                        else
                            line.Append(temp + " ");
                        break;
                    case 8:
                        if (temp.Contains('.'))
                        {
                            if (temp.Length < 9)
                                line.Append(temp.PadRight(9));
                            else
                                line.Append(temp + "  ");
                        }
                        else
                        {
                            if (temp.Length < 8)
                                line.Append(temp.PadRight(8));
                            else
                                line.Append(temp + "  ");
                        }
                        break;
                    case 9:
                        if (temp.Length < 10)
                            line.Append(temp.PadRight(10));
                        else
                            line.Append(temp + " ");
                        break;
                    case 10:
                        if (temp.Length < 10)
                            line.Append(temp.PadRight(10));
                        else
                            line.Append(temp + " ");
                        break;
                    case 11:
                        if (temp.Length < 10)
                            line.Append(temp.PadRight(10));
                        else
                            line.Append(temp + " ");
                        break;
                    case 12:
                        line.Append(temp);
                        break;
                }
            }
            catch (Exception ex)
            {
                UILogger.This.Trace(ex.StackTrace ?? "");
            }
            return line;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourceDirectory"></param>
        /// <returns></returns>
        public static string GetCompressFileName(string sourceDirectory)
        {
            string tgzName = string.Empty;
            try
            {
                //获取文件名
                DirectoryInfo root = new(sourceDirectory);
                FileInfo[] files = root.GetFiles();
                foreach (var element in files.Where(s => s.Name.Contains(".BND")))
                {
                    tgzName = element.Name.Replace(".BND", "");
                }

                if (tgzName == string.Empty)
                    tgzName = "temp";
            }
            catch
            {
                //异常
            }
            return tgzName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="startUp"></param>
        /// <param name="compressPath"></param>
        /// <param name="fileName"></param>
        /// <param name="del"></param>
        public static void CompressTar(string startUp, string compressPath, string fileName)
        {
            System.Diagnostics.Process? ps = null;
            try
            {
                ps = new System.Diagnostics.Process();

                ps.StartInfo.FileName = string.Format(@"{0}\\ExternalFile\7z.exe", startUp);
                if (!System.IO.File.Exists(ps.StartInfo.FileName))
                {
                    var exception = new Exception(string.Format("not exist convert tool.{0}", ps.StartInfo.FileName));
                    throw exception;
                }
                ps.StartInfo.Arguments = string.Format("a -r {0} {1}", fileName, compressPath + @"\*");
                ps.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;
                ps.Start();
                ps.WaitForExit();
            }
            catch (Exception ex)
            {
                var e = new Exception(ex.Message, ex.InnerException);
                throw e;
            }
            finally
            {
                if (ps != null)
                {
                    ps.Dispose();
                }
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="compressPath"></param>
        /// <param name="del"></param>
        public static void CompressGZip(string fileName, string compressPath)
        {
            try
            {
                byte[]? buffur = null;
                using (FileStream fs = new(compressPath, FileMode.Open, FileAccess.Read))
                {
                    buffur = new byte[fs.Length];
                    fs.Read(buffur, 0, (int)fs.Length);
                    fs.Close();
                }
                using MemoryStream ms = new();
                GZipStream compressedzipStream = new(ms, CompressionMode.Compress, true);
                compressedzipStream.Write(buffur, 0, buffur.Length);
                compressedzipStream.Close();

                using (FileStream fs = new(fileName, FileMode.Create, FileAccess.ReadWrite))
                {
                    fs.Write(ms.ToArray(), 0, ms.ToArray().Length);
                    fs.Close();
                }

            }
            catch (Exception ex)
            {
                var e = new Exception(ex.Message, ex.InnerException);
                throw e;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="tgzFileName"></param>
        /// <param name="sourceDirectory"></param>
        /// <param name="tgzName"></param>
        public static void TarCreateFromStream(string tgzFileName, string sourceDirectory, ref string tgzName)
        {
            try
            {
                tgzFileName += tgzName;
                WriterOptions options = new(CompressionType.Deflate)
                {
                    //解决中文文件夹乱码问题
                    ArchiveEncoding = new ArchiveEncoding() { Default = Encoding.UTF8 },
                    CompressionType = CompressionType.GZip
                };

                string filesPath = sourceDirectory;
                using var zip = File.OpenWrite(tgzFileName);
                using var zipWriter = WriterFactory.Open(zip, ArchiveType.Tar, options);
                zipWriter.WriteAll(filesPath, "*", SearchOption.AllDirectories);
            }
            catch (Exception ex)
            {
                UILogger.This.Trace(ex.StackTrace ?? "");
            }

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <param name="comparastr"></param>
        /// <returns></returns>
        public static byte[] ReadTGZ_File(string path, ref string comparastr)
        {

            try
            {
                string line = string.Empty;
                byte[] byData;
                using (FileStream fs = new(path, FileMode.Open, FileAccess.Read))
                {


                    int FileLength = (int)fs.Length;
                    BinaryReader brIn = new(fs);
                    byData = brIn.ReadBytes(FileLength);

                    List<string> target = new();
                    for (int i = 0; i < byData.Length; i++)
                    {
                        target.Add(byData[i].ToString());
                    }

                    line = string.Join(" ", target);

                    comparastr = Encoding.Default.GetString(byData);
                    brIn.Close();
                }

                comparastr = line;
                return byData;
            }
            catch (Exception ex)
            {
                UILogger.This.Trace(ex.StackTrace ?? "");
                return Array.Empty<byte>();
            }
        }

        /// <summary>
        /// 简单生成 程序文本文件
        /// </summary>
        /// <param name="fullName"></param>
        /// <param name="ppbodyStr"></param>
        /// <returns></returns>
        public static bool CreateRecipePPbody(string fullName, string ppbodyStr)
        {
            try
            {
                using (FileStream fs = new(fullName, FileMode.Create))
                {
                    byte[] data = System.Text.Encoding.Default.GetBytes(ppbodyStr);
                    fs.Write(data, 0, data.Length);
                    fs.Flush();
                    fs.Close();
                }
                return true;
            }
            catch (Exception ex)
            {
                UILogger.This.Trace(ex.StackTrace ?? "");
                return false;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        public static void DeleteRecipeFileByFolder(string path)
        {
            try
            {
                string[] strDirs = Directory.GetDirectories(path);
                string[] strFiles = Directory.GetFiles(path);
                foreach (string strFile in strFiles)
                {
                    File.Delete(strFile);
                }
                foreach (string strDir in strDirs)
                {
                    Directory.Delete(strDir, true);
                }
            }
            catch (Exception ex)
            {
                UILogger.This.Trace(ex.StackTrace ?? "");
            }
        }
        #endregion
    }
}
