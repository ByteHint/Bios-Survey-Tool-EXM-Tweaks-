using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXM_Bios_Collection_Tool.Models
{
    public class NvramMetadata
    {
        public long SizeBytes { get; set; }
        public bool ExportSuccessful { get; set; }
        public string ExportMethod { get; set; } = "SCEWIN_64";
        public string FileHash { get; set; }
    }
}
