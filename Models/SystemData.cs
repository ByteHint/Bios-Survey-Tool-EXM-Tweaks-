using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXM_Bios_Collection_Tool.Models
{
    public class SystemData
    {
        public BiosInfo Bios { get; set; }
        public SubmissionInfo SubmissionInfo { get; set; }
        public MotherboardInfo Motherboard { get; set; }
        public CpuInfo Cpu { get; set; }
        public MemoryInfo Memory { get; set; }
        public GpuInfo Gpu { get; set; }
        public List<StorageInfo> Storage { get; set; }
        public SystemInfo System { get; set; }
        public DisplayInfo Display { get; set; }
        public HardwareIds HardwareIds { get; set; }
        public CollectionStatus CollectionStatus { get; set; }

        public SystemData()
        {
            Storage = new List<StorageInfo>();
            CollectionStatus = new CollectionStatus();
        }
    }

    public class SubmissionInfo
    {
        public DateTime Timestamp { get; set; }
        public string SubmissionId { get; set; }
        public string ToolVersion { get; set; }

        public SubmissionInfo()
        {
            Timestamp = DateTime.UtcNow;
            ToolVersion = "1.0.0";
            SubmissionId = GenerateSubmissionId();
        }

        private string GenerateSubmissionId()
        {
            string timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
            string random = Guid.NewGuid().ToString().Substring(0, 4).ToUpper();
            return $"EXM_{timestamp}_{random}";
        }
    }

    public class HardwareIds
    {
        public string MotherboardId { get; set; }
        public string CpuId { get; set; }
        public string GpuId { get; set; }
    }
}
