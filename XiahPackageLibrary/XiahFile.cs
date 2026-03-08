using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XiahPackageLibrary
{
    public class XiahFile
    {
        public XiahFileType Type { get; set; }
        public int DataLength { get; set; }
        public byte[] Data { get; set; }
        public int ID { get; set; }
    }
}
