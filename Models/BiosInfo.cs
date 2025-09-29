using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXM_Bios_Collection_Tool.Models
{
    public class BiosInfo
    {
        public string Version { get; set; }
        public string Date { get; set; }
        public string Vendor { get; set; }
        public string SmbiosVersion { get; set; }
    }
}
