using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;

namespace SystemMonitoring.Utilities
{
    public static class DiskTypeHelper
    {
        public static string GetDiskType(string deviceID)
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher($"SELECT * FROM Win32_DiskDrive WHERE DeviceID = '{deviceID.Replace("\\", "\\\\")}'"))
                {
                    using (var disks = searcher.Get())
                    {
                        foreach (var disk in disks.Cast<ManagementObject>())
                        {
                            if (disk["MediaType"] != null)
                            {
                                var mediaType = disk["MediaType"].ToString().ToLower();
                                if (mediaType.Contains("ssd") || mediaType.Contains("solid state disk") || mediaType.Contains("nvme"))
                                    return "SSD";
                                else if (mediaType.Contains("hdd") || mediaType.Contains("fixed hard disk media"))
                                    return "HDD";
                                else if (mediaType.Contains("removable"))
                                {
                                    return "Сменный";
                                }
                            }
                            if (disk["Model"] != null)
                            {
                                var model = disk["Model"].ToString().ToLower();
                                if (model.Contains("ssd") || model.Contains("solid state disk") || model.Contains("nvme"))
                                    return "SSD";
                                else if (model.Contains("hdd"))
                                    return "HDD";

                            }
                        }
                    }
                }
            }
            catch (ManagementException ex)
            {
                Console.WriteLine($"Ошибка WMI: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Общая ошибка: {ex.Message}");
            }
            return "Unknown";
        }
        public static Dictionary<string, string> GetDisksTypes()
        {
            var disksTypes = new Dictionary<string, string>();
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive"))
                {
                    using (var disks = searcher.Get())
                    {
                        foreach (var disk in disks.Cast<ManagementObject>())
                        {
                            var deviceID = disk["DeviceID"]?.ToString();
                            if (!string.IsNullOrEmpty(deviceID))
                            {
                                disksTypes.Add(deviceID, GetDiskType(deviceID));
                            }
                        }
                    }
                }

            }
            catch (ManagementException ex)
            {
                Console.WriteLine($"Ошибка WMI: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Общая ошибка: {ex.Message}");
            }
            return disksTypes;
        }
    }
}
