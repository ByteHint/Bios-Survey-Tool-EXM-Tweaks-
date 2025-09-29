using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXM_Bios_Collection_Tool.Classes
{
    public class NVRAM
    {
        public static void ExtractNVRAM()
        {
            try
            {
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = "export.bat",
                    UseShellExecute = true
                };

                Console.WriteLine("A window will pop up shortly, please wait...");
                Thread.Sleep(2000);

                using (Process process = Process.Start(startInfo))
                {
                    process.WaitForExit();
                }

                if (!(File.Exists("nvram.txt")))
                {
                    throw new Exception("NVRAM Not Present");
                }

                Console.WriteLine("NVRAM has been exported.");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing export.bat: {ex.Message}");
            }

            Console.WriteLine("Press any key to continue...");
            Console.Read();
        }
    }
}


