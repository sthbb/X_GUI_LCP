using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nebula.Next.Common.Model
{
    public class AppException : Exception
    {
        public AppException()
        {

        }

        /// <summary>
        /// 错误编码
        /// </summary>
        public string ErrorCode
        {
            get;
            set;
        }

        public AppException(string message)
            : this(null, message)
        {

        }

        public AppException(string errorCode, string message)
            : base(message)
        {
            this.ErrorCode = errorCode;
        }

        public AppException(string message, Exception innerException)
            : this(null, message, innerException)
        {

        }

        public AppException(string errorCode, string message, Exception innerException)
            : base(message, innerException)
        {
            this.ErrorCode = errorCode;
        }
    }
}
