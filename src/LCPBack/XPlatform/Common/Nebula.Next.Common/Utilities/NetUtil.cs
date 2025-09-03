using System.Net;
using System.Net.Sockets;

namespace Nebula.Next.Common.Utilities
{
    public class NetUtil
    {
        #region 获取本机的计算机名
        public static string LocalHostName
        {
            get { return Dns.GetHostName(); }
        }
        #endregion

        #region 获取本机的局域网IP
        /// <summary>
        /// 获取本机的局域网IP
        /// </summary>        
        public static string LanIp
        {
            get
            {
                string Ip = "";
                //获取本机的IP列表,IP列表中的第一项是局域网IP，第二项是广域网IP
                IPAddress[] addressList = Dns.GetHostEntry(Dns.GetHostName()).AddressList;

                //如果本机IP列表为空，则返回空字符串
                if (addressList.Length < 1)
                {
                    return "";
                }

                foreach (IPAddress item in addressList)
                {
                    if (item.AddressFamily == AddressFamily.InterNetwork)
                    {
                        Ip = item.ToString();
                    }
                }

                //返回本机的局域网IP
                return Ip;
            }
        }
        #endregion

        #region 获取本机在Internet网络的广域网IP
        /// <summary>
        /// 获取本机在Internet网络的广域网IP
        /// </summary>        
        public static string WanIp
        {
            get
            {
                //获取本机的IP列表,IP列表中的第一项是局域网IP，第二项是广域网IP
                IPAddress[] addressList = Dns.GetHostEntry(Dns.GetHostName()).AddressList;

                //如果本机IP列表小于2，则返回空字符串
                if (addressList.Length < 2)
                {
                    return "";
                }

                //返回本机的广域网IP
                return addressList[1].ToString();
            }
        }
        #endregion
    }
}
