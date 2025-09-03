using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nebula.Next.Common.Model
{
    public class MessageBody<T>
    {
        public static MessageBody<T> GetSuccessResult()
        {
            return new MessageBody<T>()
            {
                IsSuccess = true
            };
        }

        public static MessageBody<T> GetSuccessResult(T data)
        {
            return new MessageBody<T>()
            {
                IsSuccess = true,
                Data = data
            };
        }

        public static MessageBody<T> GetErrorResult(string message)
        {
            return new MessageBody<T>() { IsSuccess = false, Message = message };
        }
        public static MessageBody<T> GetErrorResult(string code, string message)
        {
            return new MessageBody<T>() { IsSuccess = false, Code = code, Message = message };
        }

        public bool IsSuccess
        {
            get; set;
        }

        public string Message
        {
            get; set;
        }

        public string Code
        {
            get; set;
        }

        public T Data
        {
            get; set;
        }
    }
}
