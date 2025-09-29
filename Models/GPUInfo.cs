using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXM_Bios_Collection_Tool.Models
{
    public class GpuInfo
    {
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public int MemoryMb { get; set; }
        public string DriverVersion { get; set; }
        public string PciDeviceId { get; set; }
    }
}
