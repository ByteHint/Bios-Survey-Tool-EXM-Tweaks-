using EXM_Bios_Collection_Tool.Models;
using System;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Threading;

namespace EXM_Bios_Collection_Tool.Services
{
    internal class BiosCollector : IBiosCollector
    {
        private readonly string[] _requiredFiles =
        {
            "export.bat",
            "SCEWIN_64.exe",
            "amifldrv64.sys",
            "amigendrv64.sys"
        };

        public bool ValidateRequiredFiles()
        {
            foreach (string file in _requiredFiles)
            {
                if (!File.Exists(file))
                {
                    Console.WriteLine($"Error: Required file '{file}' not found");
                    return false;
                }
            }
            return true;
        }

        public NvramMetadata ExtractNvramSync()
        {
            try
            {
                Console.WriteLine("Starting NVRAM extraction...");
                Console.WriteLine("A window will pop up shortly, please wait...");
                Thread.Sleep(1000);

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = "export.bat",
                    UseShellExecute = true,
                    CreateNoWindow = false
                };

                using (Process process = Process.Start(startInfo))
                {
                    process.WaitForExit();
                }

                // Verify nvram.txt was created
                if (File.Exists("nvram.txt"))
                {
                    Console.WriteLine($"NVRAM extraction completed successfully");
                    Console.Clear();

                    FileInfo fileInfo = new FileInfo("nvram.txt");
                    string hash = CalculateSHA256Hash("nvram.txt");

                    var metadata = new NvramMetadata
                    {
                        SizeBytes = fileInfo.Length,
                        ExportSuccessful = true,
                        ExportMethod = "SCEWIN_64",
                        FileHash = $"sha256:{hash}"
                    };

                    Thread.Sleep(1000);
                    return metadata;
                }
                else
                {
                    Console.WriteLine("Error: nvram.txt was not created");
                    return new NvramMetadata
                    {
                        ExportSuccessful = false,
                        ExportMethod = "SCEWIN_64"
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during NVRAM extraction: {ex.Message}");
                return new NvramMetadata
                {
                    ExportSuccessful = false,
                    ExportMethod = "SCEWIN_64"
                };
            }
        }

        private string CalculateSHA256Hash(string filePath)
        {
            using (var sha256 = SHA256.Create())
            {
                using (var stream = File.OpenRead(filePath))
                {
                    byte[] hash = sha256.ComputeHash(stream);
                    return BitConverter.ToString(hash).Replace("-", "").ToLower().Substring(0, 16);
                }
            }
        }
    }
}