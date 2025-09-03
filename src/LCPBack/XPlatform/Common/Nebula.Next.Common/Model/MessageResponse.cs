using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nebula.Next.Common.Model
{

    public class MessageResponse<T>
    {
        public bool IsRequestOK
        {
            get; set;
        }

        public MessageBody<T> Body
        {
            get; set;
        }
    }
}
