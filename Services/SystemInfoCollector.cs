using EXM_Bios_Collection_Tool.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;

namespace EXM_Bios_Collection_Tool.Services
{
    public class SystemInfoCollector
    {
        public async Task<BiosInfo> CollectBiosInfoAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    var biosInfo = new BiosInfo();
                    using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_BIOS"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            biosInfo.Version = obj["SMBIOSBIOSVersion"]?.ToString();
                            biosInfo.Vendor = obj["Manufacturer"]?.ToString();
                            biosInfo.Date = obj["ReleaseDate"]?.ToString();
                            biosInfo.SmbiosVersion = $"{obj["SMBIOSMajorVersion"]}.{obj["SMBIOSMinorVersion"]}";
                        }
                    }

                    Debug.WriteLine($"Version: {biosInfo.Version}");
                    Debug.WriteLine($"Vendor: {biosInfo.Vendor}");
                    Debug.WriteLine($"Date: {biosInfo.Date}");
                    Debug.WriteLine($"SMBIOS Version: {biosInfo.SmbiosVersion}");

                    return biosInfo;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error collecting BIOS info: {ex.Message}");
                    return new BiosInfo();
                }
            });
        }


        public async Task<MotherboardInfo> CollectMotherboardInfoAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    var motherboardInfo = new MotherboardInfo();
                    using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_BaseBoard"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            motherboardInfo.Manufacturer = obj["Manufacturer"]?.ToString();
                            motherboardInfo.ProductName = obj["Product"]?.ToString();
                            motherboardInfo.Model = obj["Product"]?.ToString();
                            motherboardInfo.SerialNumber = obj["SerialNumber"]?.ToString();
                            motherboardInfo.Brand = ExtractBrand(obj["Manufacturer"]?.ToString());
                        }
                    }
                    Debug.WriteLine($"Manufacturer: {motherboardInfo.Manufacturer}");
                    Debug.WriteLine($"Product Name: {motherboardInfo.ProductName}");
                    Debug.WriteLine($"Model: {motherboardInfo.Model}");
                    Debug.WriteLine($"Serial Number: {motherboardInfo.SerialNumber}");
                    Debug.WriteLine($"Brand: {motherboardInfo.Brand}");

                    return motherboardInfo;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error collecting motherboard info: {ex.Message}");
                    return new MotherboardInfo();
                }
            });
        }

        public async Task<CpuInfo> CollectCpuInfoAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    var cpuInfo = new CpuInfo();
                    using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Processor"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            cpuInfo.Name = obj["Name"]?.ToString()?.Trim();
                            cpuInfo.Manufacturer = obj["Manufacturer"]?.ToString();
                            cpuInfo.Architecture = obj["AddressWidth"]?.ToString() == "64" ? "x64" : "x86";
                            cpuInfo.Cores = Convert.ToInt32(obj["NumberOfCores"]);
                            cpuInfo.LogicalProcessors = Convert.ToInt32(obj["NumberOfLogicalProcessors"]);
                            cpuInfo.MaxClockMhz = Convert.ToInt32(obj["MaxClockSpeed"]);
                            cpuInfo.Socket = obj["SocketDesignation"]?.ToString();
                        }
                    }

                    Debug.WriteLine($"Name: {cpuInfo.Name}");
                    Debug.WriteLine($"Manufacturer: {cpuInfo.Manufacturer}");
                    Debug.WriteLine($"Architecture: {cpuInfo.Architecture}");
                    Debug.WriteLine($"Cores: {cpuInfo.Cores}");
                    Debug.WriteLine($"Logical Processors: {cpuInfo.LogicalProcessors}");
                    Debug.WriteLine($"Max Clock MHz: {cpuInfo.MaxClockMhz}");
                    Debug.WriteLine($"Socket: {cpuInfo.Socket}");

                    return cpuInfo;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error collecting CPU info: {ex.Message}");
                    return new CpuInfo();
                }
            });
        }

        public async Task<MemoryInfo> CollectMemoryInfoAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    var memoryInfo = new MemoryInfo();

                    using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PhysicalMemory"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            long capacity = Convert.ToInt64(obj["Capacity"]);
                            var module = new MemoryModule
                            {
                                SizeGb = (int)(capacity / 1024 / 1024 / 1024),
                                SpeedMhz = Convert.ToInt32(obj["Speed"]),
                                Manufacturer = obj["Manufacturer"]?.ToString()?.Trim(),
                                PartNumber = obj["PartNumber"]?.ToString()?.Trim()
                            };
                            memoryInfo.Modules.Add(module);
                            memoryInfo.TotalBytes += capacity;
                        }
                    }

                    memoryInfo.ModulesCount = memoryInfo.Modules.Count;
                    memoryInfo.TotalGb = (int)(memoryInfo.TotalBytes / 1024 / 1024 / 1024);

                    Debug.WriteLine($"Total GB: {memoryInfo.TotalGb}");
                    Debug.WriteLine($"Total Bytes: {memoryInfo.TotalBytes}");
                    Debug.WriteLine($"Modules Count: {memoryInfo.ModulesCount}");
                    foreach (var module in memoryInfo.Modules)
                    {
                        Debug.WriteLine($"  Module - Size: {module.SizeGb}GB, Speed: {module.SpeedMhz}MHz, Manufacturer: {module.Manufacturer}, Part: {module.PartNumber}");
                    }

                    return memoryInfo;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error collecting memory info: {ex.Message}");
                    return new MemoryInfo();
                }
            });
        }

        public async Task<GpuInfo> CollectGpuInfoAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    var gpuInfo = new GpuInfo();
                    using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_VideoController"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            gpuInfo.Name = obj["Name"]?.ToString();
                            gpuInfo.Manufacturer = obj["AdapterCompatibility"]?.ToString();
                            gpuInfo.DriverVersion = obj["DriverVersion"]?.ToString();
                            gpuInfo.MemoryMb = Convert.ToInt32(Convert.ToInt64(obj["AdapterRAM"]) / 1024 / 1024);
                            gpuInfo.PciDeviceId = obj["PNPDeviceID"]?.ToString();
                            break; // Get primary GPU only
                        }
                    }

                    Debug.WriteLine($"Name: {gpuInfo.Name}");
                    Debug.WriteLine($"Manufacturer: {gpuInfo.Manufacturer}");
                    Debug.WriteLine($"Driver Version: {gpuInfo.DriverVersion}");
                    Debug.WriteLine($"Memory MB: {gpuInfo.MemoryMb}");
                    Debug.WriteLine($"PCI Device ID: {gpuInfo.PciDeviceId}");

                    return gpuInfo;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error collecting GPU info: {ex.Message}");
                    return new GpuInfo();
                }
            });
        }

        public async Task<SystemInfo> CollectSystemInfoAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    var systemInfo = new SystemInfo();
                    using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            systemInfo.WindowsVersion = obj["Caption"]?.ToString();
                            systemInfo.BuildNumber = obj["BuildNumber"]?.ToString();
                            systemInfo.Architecture = obj["OSArchitecture"]?.ToString();
                            systemInfo.Language = obj["Locale"]?.ToString();
                            long totalMemory = Convert.ToInt64(obj["TotalVisibleMemorySize"]) * 1024;
                            systemInfo.TotalMemoryGb = (int)(totalMemory / 1024 / 1024 / 1024);
                        }
                    }

                    try
                    {
                        using (var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                        {
                            if (key != null)
                            {
                                systemInfo.Version = key.GetValue("DisplayVersion")?.ToString() ??
                                                   key.GetValue("ReleaseId")?.ToString() ??
                                                   "Unknown";
                            }
                        }
                    }
                    catch (Exception regEx)
                    {
                        Debug.WriteLine($"Error reading registry for Windows version: {regEx.Message}");
                        systemInfo.Version = "Unknown";
                    }



                    Debug.WriteLine($"Windows Version: {systemInfo.WindowsVersion}");
                    Debug.WriteLine($"Build Number: {systemInfo.BuildNumber}");
                    Debug.WriteLine($"Version: {systemInfo.Version}");
                    Debug.WriteLine($"Architecture: {systemInfo.Architecture}");
                    Debug.WriteLine($"Language: {systemInfo.Language}");
                    Debug.WriteLine($"Total Memory GB: {systemInfo.TotalMemoryGb}");

                    return systemInfo;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error collecting system info: {ex.Message}");
                    return new SystemInfo();
                }
            });
        }

        public async Task<List<StorageInfo>> CollectStorageInfoAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    var storageList = new List<StorageInfo>();

                    using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            var storage = new StorageInfo
                            {
                                Model = obj["Model"]?.ToString(),
                                Type = obj["MediaType"]?.ToString() ?? "Fixed hard disk media",
                                SizeGb = Convert.ToInt32(Convert.ToInt64(obj["Size"]) / 1024 / 1024 / 1024),
                                Interface = obj["InterfaceType"]?.ToString() ?? "Unknown"
                            };
                            storageList.Add(storage);

                            Debug.WriteLine($"Storage - Model: {storage.Model}, Type: {storage.Type}, Size: {storage.SizeGb}GB, Interface: {storage.Interface}");
                        }
                    }

                    return storageList;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error collecting storage info: {ex.Message}");
                    return new List<StorageInfo>();
                }
            });
        }

        public async Task<HardwareIds> CollectHardwareIdsAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    var hardwareIds = new HardwareIds();

                    // Get Motherboard ID
                    using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_BaseBoard"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            hardwareIds.MotherboardId = obj["Product"]?.ToString();
                            break;
                        }
                    }

                    // Get CPU ID
                    using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Processor"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            hardwareIds.CpuId = obj["ProcessorId"]?.ToString();
                            break;
                        }
                    }

                    // Get GPU ID
                    using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_VideoController"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            hardwareIds.GpuId = obj["PNPDeviceID"]?.ToString();
                            break;
                        }
                    }

                    Debug.WriteLine($"Motherboard ID: {hardwareIds.MotherboardId}");
                    Debug.WriteLine($"CPU ID: {hardwareIds.CpuId}");
                    Debug.WriteLine($"GPU ID: {hardwareIds.GpuId}");

                    return hardwareIds;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error collecting hardware IDs: {ex.Message}");
                    return new HardwareIds();
                }
            });
        }

        public bool IsLaptop()
        {
            try
            {
                // Check chassis type
                using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_SystemEnclosure"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        if (obj["ChassisTypes"] != null)
                        {
                            ushort[] chassisTypes = (ushort[])obj["ChassisTypes"];
                            // Laptop chassis types: 8, 9, 10, 11, 12, 14, 18, 21, 30, 31, 32
                            foreach (var type in chassisTypes)
                            {
                                if (type == 8 || type == 9 || type == 10 || type == 11 ||
                                    type == 12 || type == 14 || type == 18 || type == 21 ||
                                    type == 30 || type == 31 || type == 32)
                                {
                                    return true;
                                }
                            }
                        }
                    }
                }

                // Additional check: battery presence
                using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Battery"))
                {
                    if (searcher.Get().Count > 0)
                    {
                        return true;
                    }
                }

                return false;
            }
            catch
            {
                return false; // Assume desktop if detection fails
            }
        }

        public string GetCleanMotherboardModel(MotherboardInfo motherboardInfo)
        {
            if (motherboardInfo?.Model == null)
                return "unknown";

            string model = motherboardInfo.Model.ToUpper();

            // Extract chipset model - Intel and AMD desktop chipsets
            string[] desktopChipsets = { 
        // Intel
        "Z890", "Z790", "Z690", "Z590", "Z490",
        "B760", "B660", "B560", "B460",
        "H770", "H670", "H610", "H510",
        // AMD
        "X870", "X670", "X570", "X470", "X370",
        "B850", "B650", "B550", "B450", "B350",
        "A620", "A520"
    };

            foreach (var chipset in desktopChipsets)
            {
                if (model.Contains(chipset))
                {
                    return chipset.ToLower();
                }
            }

            // If no known desktop chipset found, use full sanitized model
            string sanitized = model
                .Replace(" ", "_")
                .Replace("-", "_")
                .Replace("(", "")
                .Replace(")", "")
                .Replace("/", "");

            // Take first 30 characters
            return sanitized.Length > 30 ? sanitized.Substring(0, 30).ToLower() : sanitized.ToLower();
        }




        public async Task<DisplayInfo> CollectDisplayInfoAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    var displayInfo = new DisplayInfo();
                    int monitorCount = 0;

                    using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_VideoController"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            if (monitorCount == 0) // Primary display
                            {
                                int width = Convert.ToInt32(obj["CurrentHorizontalResolution"]);
                                int height = Convert.ToInt32(obj["CurrentVerticalResolution"]);
                                displayInfo.PrimaryResolution = $"{width}x{height}";
                                displayInfo.ColorDepth = Convert.ToInt32(obj["CurrentBitsPerPixel"]);
                            }
                            monitorCount++;
                        }
                    }

                    displayInfo.MonitorsDetected = monitorCount;

                    Debug.WriteLine($"Primary Resolution: {displayInfo.PrimaryResolution}");
                    Debug.WriteLine($"Color Depth: {displayInfo.ColorDepth}");
                    Debug.WriteLine($"Monitors Detected: {displayInfo.MonitorsDetected}");

                    return displayInfo;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error collecting display info: {ex.Message}");
                    return new DisplayInfo();
                }
            });
        }



        private string ExtractBrand(string manufacturer)
        {
            if (string.IsNullOrEmpty(manufacturer)) return "Unknown";

            manufacturer = manufacturer.ToUpper();
            if (manufacturer.Contains("ASUS")) return "ASUS";
            if (manufacturer.Contains("MSI")) return "MSI";
            if (manufacturer.Contains("GIGABYTE")) return "Gigabyte";
            if (manufacturer.Contains("ASROCK")) return "ASRock";
            if (manufacturer.Contains("EVGA")) return "EVGA";

            return manufacturer;
        }
    }
}