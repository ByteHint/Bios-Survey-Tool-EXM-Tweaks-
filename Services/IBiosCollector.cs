using EXM_Bios_Collection_Tool.Models;

namespace EXM_Bios_Collection_Tool.Services
{
    public interface IBiosCollector
    {
        NvramMetadata ExtractNvramSync();
        bool ValidateRequiredFiles();
    }
}