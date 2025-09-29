using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXM_Bios_Collection_Tool.Models
{
    public class MemoryInfo
    {
        public int TotalGb { get; set; }
        public long TotalBytes { get; set; }
        public int ModulesCount { get; set; }
        public List<MemoryModule> Modules { get; set; }

        public MemoryInfo()
        {
            Modules = new List<MemoryModule>();
        }
    }

    public class MemoryModule
    {
        public int SizeGb { get; set; }
        public int SpeedMhz { get; set; }
        public string Manufacturer { get; set; }
        public string PartNumber { get; set; }
    }

}
