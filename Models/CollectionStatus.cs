using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXM_Bios_Collection_Tool.Models
{
    public class CollectionStatus
    {
        public string Motherboard { get; set; } = "pending";
        public string Bios { get; set; } = "pending";
        public string Nvram { get; set; } = "pending";
        public string Cpu { get; set; } = "pending";
        public string Memory { get; set; } = "pending";
        public string Gpu { get; set; } = "pending";
        public string Storage { get; set; } = "pending";
        public string System { get; set; } = "pending";
        public string Display { get; set; } = "pending";

    }
}
