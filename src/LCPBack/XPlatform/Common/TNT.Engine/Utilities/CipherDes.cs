using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace TNT.Engine.Utilities
{
    public class CipherDes
    {
        public byte[] EncryptionIV4;

        public byte[] SecretKey;

        public CipherDes(string keyFilePath)
        {
            EncryptionIV4 = new byte[] { 0, 0, 0, 0, 0, 0, 0, 0 };
            SecretKey = LoadKeyFromFile(keyFilePath);
        }

        public CipherDes(byte[] secretKey)
        {
            EncryptionIV4 = new byte[] { 0, 0, 0, 0, 0, 0, 0, 0 };
            SecretKey = secretKey;
        }


        private static byte[] LoadKeyFromFile(string path)
        {
            byte[] bytes = ByteHelper.LoadFile(path); //大小是263
            int index = 169; //固定位置
            byte[] keyBytes2 = new byte[8];
            Array.Copy(bytes, index, keyBytes2, 0, 8);
            return keyBytes2;
        }

        /// <summary>
        /// 解密
        /// </summary>
        public string Decrypt(string source)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(source); //ByteHelper.HexToBytes(source);
            var bytesList = ByteHelper.GetBytesList(bytes);//每8个byte为一组
            string decryptResult = "";
            for (int i = 0; i < bytesList.Count; i++)
            {
                byte[] decryptResultPartBytes = DESDecrypt(bytesList[i].ToArray(), SecretKey, EncryptionIV4);//解密
                string decryptResultPart = ByteHelper.BytesToString(decryptResultPartBytes);
                decryptResult += decryptResultPart;
            }
            return decryptResult;
        }

        /// <summary>
        /// 加密
        /// </summary>
        /// <param name="source"></param>
        public string Encrypt(string source)
        {
            byte[] userBytes = Encoding.UTF8.GetBytes(source);//Encoding.GetEncoding("GBK").GetBytes(source);
            var bytesList = ByteHelper.GetBytesList(userBytes);//每8个byte为一组
            if (userBytes.Length % 8 == 0)//不知道是否有必要
            {
                bytesList.Add(new List<byte>() { 8, 8, 8, 8, 8, 8, 8, 8 });
            }
            string encryptResult = "";
            for (int i = 0; i < bytesList.Count; i++)
            {
                byte[] encryptResultPartBytes = DESEncrypt(bytesList[i].ToArray(), SecretKey, EncryptionIV4);//加密
                string encryptResultPart = ByteHelper.BytesToHex(encryptResultPartBytes);
                encryptResult += encryptResultPart;
            }
            return encryptResult;
        }

        /// <summary>
        /// C# DES加密方法
        /// </summary>
        /// <param name="by">要加密的字符串</param>
        /// <param name="key">密钥</param>
        /// <param name="iv">向量</param>
        /// <returns>加密后的字符串</returns>
        public static byte[] DESEncrypt(byte[] by, byte[] key, byte[] iv)
        {
            using (DESCryptoServiceProvider sa
                = new DESCryptoServiceProvider { Key = key, IV = iv })
            {
                if (by.Length % 8 == 0)//已经对其
                {
                    //sa.Mode = CipherMode.CBC;
                    sa.Padding = PaddingMode.None;//默认是PKCS7，在by没有对其时使用
                }
                using (ICryptoTransform ct = sa.CreateEncryptor())
                {
                    using (var ms = new MemoryStream())
                    {
                        using (var cs = new CryptoStream(ms, ct, CryptoStreamMode.Write))
                        {
                            try
                            {
                                cs.Write(by, 0, by.Length);
                                cs.FlushFinalBlock();
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex);
                            }
                        }
                        return ms.ToArray();
                    }
                }
            }
        }

        /// <summary>
        /// C# DES解密方法
        /// </summary>
        /// <param name="byt">待解密的字符串</param>
        /// <param name="key">密钥</param>
        /// <param name="iv">向量</param>
        /// <returns>解密后的字符串</returns>
        public static byte[] DESDecrypt(byte[] by, byte[] key, byte[] iv)
        {
            using (DESCryptoServiceProvider sa =
                new DESCryptoServiceProvider
                { Key = key, IV = iv })
            {
                if (by.Length % 8 == 0)//已经对其
                {
                    //sa.Mode = CipherMode.CBC;
                    sa.Padding = PaddingMode.None;//默认是PKCS7，在by没有对其时使用
                }
                using (ICryptoTransform ct = sa.CreateDecryptor())
                {
                    using (var ms = new MemoryStream())
                    {
                        using (var cs = new CryptoStream(ms, ct, CryptoStreamMode.Write))
                        {
                            try
                            {
                                cs.Write(by, 0, by.Length);
                                cs.FlushFinalBlock();
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex);
                                return null;
                            }
                        }
                        return ms.ToArray();
                    }
                }
            }
        }
    }

    public static class ByteHelper
    {
        public static byte[] LoadFile(string path)
        {
            FileStream fs = new FileStream(path, FileMode.Open);
            //获取文件大小
            long size = fs.Length;
            byte[] array = new byte[size];
            //将文件读到byte数组中
            fs.Read(array, 0, array.Length);
            fs.Close();

            return array;
        }

        /// <summary>
        /// 每8个byte为一组
        /// </summary>
        /// <param name="userBytes"></param>
        /// <returns></returns>
        public static List<List<byte>> GetBytesList(byte[] userBytes)
        {
            List<List<byte>> bytesList = new List<List<byte>>();
            List<byte> temp = null;
            for (int i = 0; i < userBytes.Length; i++)
            {
                int j = i % 8;
                if (j == 0)
                {
                    if (temp != null)
                    {
                        bytesList.Add(temp);
                    }
                    temp = new List<byte>();
                }
                if (temp != null)
                {
                    temp.Add(userBytes[i]);
                }
            }
            if (temp != null)
            {
                bytesList.Add(temp);
            }
            return bytesList;
        }

        public static string BytesToString(byte[] bytes)
        {
            List<byte> list = new List<byte>();
            foreach (byte b in bytes)
            {
                if (b > 8)
                {
                    list.Add(b);
                }
            }
            return Encoding.GetEncoding("GBK").GetString(list.ToArray());
        }

        public static byte[] HexToBytes(string hex)
        {
            hex = hex.ToUpper();
            int len = (hex.Length / 2);
            byte[] result = new byte[len];
            char[] achar = hex.ToCharArray();
            for (int i = 0; i < len; i++)
            {
                int pos = i * 2;
                string by = new string(new char[] { achar[pos], achar[pos + 1] });
                result[i] = Convert.ToByte(by, 16);
            }
            return result;
        }

        public static string BytesToHex(byte[] bytes)
        {
            StringBuilder ret = new StringBuilder();
            foreach (byte b in bytes)
            {
                ret.AppendFormat("{0:X2}", b); //{0:X2} 大写
            }
            var hex = ret.ToString();
            return hex;
        }
    }
}