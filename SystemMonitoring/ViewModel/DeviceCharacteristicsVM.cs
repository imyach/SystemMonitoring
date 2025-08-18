using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using SystemMonitoring.Utilities;

namespace SystemMonitoring.ViewModel
{
    internal class DeviceCharacteristicsVM : ViewModelBase
    {
        private string _deviceName, _processor, _ram, _typeSystem;

        public string DeviceName { get => _deviceName; set => SetProperty(ref _deviceName, value);}
        public string Processor { get => _processor; set => SetProperty(ref _processor, value);}
        public string Ram { get => _ram; set => SetProperty(ref _ram, value);}
        public string TypeSystem { get => _typeSystem; set => SetProperty(ref _typeSystem, value);}

        public DeviceCharacteristicsVM()
        {
            LoadDeviceCharacteristicsInfo();
        }

        async void LoadDeviceCharacteristicsInfo()
        {
            await Task.Run(() => {
                DeviceName = GetDeviceName();
                Processor = GetProcessor();
                Ram = GetRAM();
                TypeSystem = GetTypeSystem();
            }
            );
        }

        //Получение имени устройства
        private string GetDeviceName()
        {
            try
            {
                var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_ComputerSystem");
                var computerSystem = searcher.Get().Cast<ManagementObject>().FirstOrDefault();
                if (computerSystem != null && computerSystem["Name"] != null)
                {
                    string name = computerSystem["Name"]?.ToString();
                    return name;
                }
                return "Не удалось получить имя устройства";
            }
            catch (ManagementException ex)
            {
                return $"Ошибка при получении имени: {ex.Message}";
            }
        }

        //Получение название процессора
        private string GetProcessor()
        {
            try
            {
                var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Processor");
                var computerProcessor = searcher.Get().Cast<ManagementObject>().FirstOrDefault();
                if (computerProcessor != null && computerProcessor["Name"] != null)
                {
                    string processor = computerProcessor["Name"]?.ToString();
                    return processor;
                }
                return "Не удалось получить имя процессора";
            }
            catch (ManagementException ex)
            {
                return $"Ошибка при получении имени процессора: {ex.Message}";
            }
        }

        //Получение типа системы
        private string GetTypeSystem()
        {
            try
            {
                var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem");
                var computerProcessor = searcher.Get().Cast<ManagementObject>().FirstOrDefault();
                var searcherProcessor = new ManagementObjectSearcher("SELECT * FROM Win32_Processor");
                var computerProcessorS = searcherProcessor.Get().Cast<ManagementObject>().FirstOrDefault();
                if (computerProcessor != null && computerProcessor["OSArchitecture"] != null)
                {
                    if (computerProcessorS != null && computerProcessorS["Architecture"] != null)
                    {
                        string processor = computerProcessor["OSArchitecture"]?.ToString();
                        string processorS = GetProcessorArchitectureName(Convert.ToInt32(computerProcessorS["Architecture"]))?.ToString();
                        return $"{processor} операционная система, процессор {processorS}";
                    }
                }
                return "Не удалось получить тип системы";
            }
            catch (ManagementException ex)
            {
                return $"Ошибка при получении типа системы: {ex.Message}";
            }
        }

        //Получение типа системы
        private string GetProcessorArchitectureName(int a)
        {
            switch (a)
            {
                case 1: return "x86";
                case 9: return "x64";
                default: return $"Неизвестная архитектура ({a})";
            }
        }
        
        //Получение оперативной памяти
        private string GetRAM()
        {
            try
            {
                var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_ComputerSystem");
                var computerSystem = searcher.Get().Cast<ManagementObject>().FirstOrDefault();
                if (computerSystem != null && computerSystem["TotalPhysicalMemory"] != null)
                {
                    var totalMemory = computerSystem["TotalPhysicalMemory"];
                    decimal q = Convert.ToDecimal(totalMemory);
                    return $"{Math.Round(q / (1024 * 1024 *1024),1) } Гб";
                }
                return "Не удалось получить объем памяти";
            }
            catch (ManagementException ex)
            {
                return $"Ошибка при получении памяти: {ex.Message}";
            }
            catch (InvalidCastException ex)
            {
                return $"Ошибка приведения типа памяти: {ex.Message}";
            }
        }
    }
}
