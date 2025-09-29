using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXM_Bios_Collection_Tool.Models
{
    public class SystemInfo
    {
        public string WindowsVersion { get; set; }
        public string BuildNumber { get; set; }
        public string Version { get; set; }
        public string Architecture { get; set; }
        public string Language { get; set; }
        public int TotalMemoryGb { get; set; }
    }
}
