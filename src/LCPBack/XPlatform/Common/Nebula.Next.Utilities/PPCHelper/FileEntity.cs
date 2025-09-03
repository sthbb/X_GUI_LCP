using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nebula.Next.Utilities.PPCHelper
{
    public class FileEntity
    {
        public virtual string? FileName { get; set; }

        public virtual int FileLength { get; set; }

        public virtual byte[]? Info { get; set; }

        public virtual byte[]? FileContent { get; set; }
    }
}
