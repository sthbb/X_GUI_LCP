using System;
using System.Security.Cryptography;
using System.Text;

namespace TNT.Engine.Utilities
{
    public class CipherAes
    {
        /// <summary>
        /// 使用密钥解密字符串
        /// </summary>
        /// <param name="toEncrypt"></param>
        /// <param name="keyBase64String"></param>
        /// <param name="ivBase64String"></param>
        /// <returns></returns>
        public static string Encrypt(string toEncrypt, string keyBase64String, string ivBase64String)
        {
            return Encrypt(toEncrypt, Convert.FromBase64String(keyBase64String), Convert.FromBase64String(ivBase64String));
        }
        /// <summary>
        /// 使用密钥解密字符串
        /// </summary>
        /// <param name="toEncrypt"></param>
        /// <param name="key"></param>
        /// <param name="iv"></param>
        /// <returns></returns>
        public static string Encrypt(string toEncrypt, byte[] key, byte[] iv)
        {
            byte[] toEncryptArray = UTF8Encoding.UTF8.GetBytes(toEncrypt);
            RijndaelManaged rDel = new RijndaelManaged();
            rDel.Key = key;
            rDel.IV = iv;
            rDel.Mode = CipherMode.CBC;
            rDel.Padding = PaddingMode.PKCS7;
            ICryptoTransform cTransform = rDel.CreateEncryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        }
        /// <summary>
        /// 使用密钥加密字符串
        /// </summary>
        /// <param name="toDecrypt"></param>
        /// <param name="keyBase64String"></param>
        /// <param name="ivBase64String"></param>
        /// <returns></returns>
        public static string Decrypt(string toDecrypt, string keyBase64String, string ivBase64String)
        {
            return Decrypt(toDecrypt, Convert.FromBase64String(keyBase64String), Convert.FromBase64String(ivBase64String));
        }
        /// <summary>
        /// 使用密钥加密字符串
        /// </summary>
        /// <param name="toDecrypt"></param>
        /// <param name="key"></param>
        /// <param name="iv"></param>
        /// <returns></returns>
        public static string Decrypt(string toDecrypt, byte[] key, byte[] iv)
        {
            Rijndael crypt = Rijndael.Create();
            crypt.Key = key;
            crypt.IV = iv;
            crypt.Mode = CipherMode.CBC;
            crypt.Padding = PaddingMode.PKCS7;
            var decryptor = crypt.CreateDecryptor();
            byte[] toDecryptArray = Convert.FromBase64String(toDecrypt);
            byte[] resultArray = decryptor.TransformFinalBlock(toDecryptArray, 0, toDecryptArray.Length);
            return Encoding.Default.GetString(resultArray);
        }
    }
}
