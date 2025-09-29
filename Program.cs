using System;
using System.IO;
using System.IO.Compression;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using EXM_Bios_Collection_Tool.Services;
using EXM_Bios_Collection_Tool.Models;

namespace EXMDataCollector
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== EXM Data Collector Tool ===");
            Console.WriteLine();

            var biosCollector = new BiosCollector();
            var systemCollector = new SystemInfoCollector();
            var dataExporter = new DataExporter();


            // Check if laptop
            bool isLaptop = systemCollector.IsLaptop();
            if (isLaptop)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("⚠️  WARNING: Laptop detected!");
                Console.WriteLine();
                Console.WriteLine("This tool is designed for desktop gaming PCs only.");
                Console.WriteLine("Laptop BIOS data may not be compatible with our optimization database.");
                Console.WriteLine();
                Console.ResetColor();
                Console.WriteLine("Do you want to continue anyway? (y/n)");

                var response = Console.ReadKey(true);
                if (response.Key != ConsoleKey.Y)
                {
                    Console.WriteLine();
                    Console.WriteLine("Exiting...");
                    Thread.Sleep(1000);
                    return;
                }
                Console.WriteLine();
                Console.WriteLine("Continuing with data collection...");
                Console.WriteLine();
            }


            // Validate required files
            if (!biosCollector.ValidateRequiredFiles())
            {
                Console.Clear();
                Console.WriteLine("It seems that you do not have all the required files to run this app.");
                Console.WriteLine("Please make sure you have all the installed files.");
                Thread.Sleep(1000);
                Console.ReadKey();
                return;
            }

            // Extract NVRAM
            var nvramMetadata = biosCollector.ExtractNvramSync();

            // Create system data object
            var systemData = new SystemData
            {
                SubmissionInfo = new SubmissionInfo(),
            };

            Console.WriteLine("Collecting System Info...");
            Thread.Sleep(1000);

            // Collect all system information
            Console.WriteLine("Collecting system information...");

            systemData.Bios = await systemCollector.CollectBiosInfoAsync();
            systemData.CollectionStatus.Bios = "success";

            systemData.Motherboard = await systemCollector.CollectMotherboardInfoAsync();
            systemData.CollectionStatus.Motherboard = "success";

            systemData.Cpu = await systemCollector.CollectCpuInfoAsync();
            systemData.CollectionStatus.Cpu = "success";

            systemData.Memory = await systemCollector.CollectMemoryInfoAsync();
            systemData.CollectionStatus.Memory = "success";

            systemData.Gpu = await systemCollector.CollectGpuInfoAsync();
            systemData.CollectionStatus.Gpu = "success";

            systemData.Storage = await systemCollector.CollectStorageInfoAsync();
            systemData.CollectionStatus.Storage = systemData.Storage.Count > 0 ? "success" : "partial";

            systemData.System = await systemCollector.CollectSystemInfoAsync();
            systemData.CollectionStatus.System = "success";

            systemData.Display = await systemCollector.CollectDisplayInfoAsync();
            systemData.CollectionStatus.Display = "success";

            systemData.HardwareIds = await systemCollector.CollectHardwareIdsAsync();

            systemData.CollectionStatus.Nvram = nvramMetadata.ExportSuccessful ? "success" : "failed";

            Console.WriteLine("System information collected successfully");
            Console.WriteLine();

            // Get clean model name and rename nvram.txt
            string nvramFileName = RenameNvramFile(systemCollector, systemData.Motherboard);


            // Export to JSON
            await dataExporter.ExportToJsonAsync(systemData);

            // Create ZIP file
            Console.WriteLine("Creating export package...");
            CreateExportZip(nvramFileName);

            Console.WriteLine();
            Console.WriteLine("=== Collection Complete ===");
            Console.WriteLine($"Submission ID: {systemData.SubmissionInfo.SubmissionId}");
            Console.WriteLine($"Export package created: export.zip");
            Console.WriteLine();
            Console.WriteLine("Opening folder location...");

            Thread.Sleep(2000);

            // Open the folder containing the ZIP
            OpenFolderLocation();

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }


        private static string RenameNvramFile(SystemInfoCollector collector, MotherboardInfo motherboardInfo)
        {
            try
            {
                if (!File.Exists("nvram.txt"))
                {
                    Console.WriteLine("Warning: nvram.txt not found, cannot rename");
                    return "nvram.txt";
                }

                string cleanModel = collector.GetCleanMotherboardModel(motherboardInfo);
                string newFileName = $"{cleanModel}_nvram.txt";

                // Delete target file if it exists
                if (File.Exists(newFileName))
                {
                    File.Delete(newFileName);
                }

                // Rename the file
                File.Move("nvram.txt", newFileName);
                Console.WriteLine($"NVRAM file renamed to: {newFileName}");

                return newFileName;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error renaming NVRAM file: {ex.Message}");
                return "nvram.txt"; // Fall back to original name
            }
        }


        private static void CreateExportZip(string nvramFileName)
        {
            try
            {
                // Delete existing export.zip if it exists
                if (File.Exists("export.zip"))
                {
                    File.Delete("export.zip");
                }

                // Create the ZIP file
                using (var archive = ZipFile.Open("export.zip", ZipArchiveMode.Create))
                {
                    // Add system-data.json
                    if (File.Exists("system-data.json"))
                    {
                        archive.CreateEntryFromFile("system-data.json", "system-data.json");
                    }

                    // Add renamed nvram file
                    if (File.Exists(nvramFileName))
                    {
                        archive.CreateEntryFromFile(nvramFileName, nvramFileName);
                    }
                    else
                    {
                        Console.WriteLine($"Warning: {nvramFileName} not found, cannot add to ZIP");
                    }
                }

                Console.WriteLine("Export package created successfully: export.zip");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating export package: {ex.Message}");
            }
        }

        private static void OpenFolderLocation()
        {
            try
            {
                string currentDirectory = Directory.GetCurrentDirectory();
                Process.Start("explorer.exe", currentDirectory);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error opening folder: {ex.Message}");
            }
        }
    }
}