using EXM_Bios_Collection_Tool.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace EXM_Bios_Collection_Tool.Services
{
    public class DataExporter
    {
        private readonly JsonSerializerOptions _jsonOptions;

        public DataExporter()
        {
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        public async Task<bool> ExportToJsonAsync(SystemData data, string filename = "system-data.json")
        {
            try
            {
                string json = JsonSerializer.Serialize(data, _jsonOptions);
                await File.WriteAllTextAsync(filename, json);
                Console.WriteLine($"System data exported to {filename}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error exporting data: {ex.Message}");
                return false;
            }
        }

        public async Task<SystemData> ImportFromJsonAsync(string filename)
        {
            try
            {
                string json = await File.ReadAllTextAsync(filename);
                return JsonSerializer.Deserialize<SystemData>(json, _jsonOptions);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error importing data: {ex.Message}");
                return null;
            }
        }
    }
}
