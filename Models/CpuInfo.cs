using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXM_Bios_Collection_Tool.Models
{
    public class CpuInfo
    {
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public string Architecture { get; set; }
        public int Cores { get; set; }
        public int LogicalProcessors { get; set; }
        public int MaxClockMhz { get; set; }
        public string Socket { get; set; }
    }
}
