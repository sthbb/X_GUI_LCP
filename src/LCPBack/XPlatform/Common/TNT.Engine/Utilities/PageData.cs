using System.Collections.Generic;

namespace TNT.Engine.Utilities
{
    public class PageData<T>
    {
        public int total { get; set; }
        public List<T> data { get; set; }
    }
}
