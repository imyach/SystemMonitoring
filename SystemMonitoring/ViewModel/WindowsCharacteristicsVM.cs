using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using SystemMonitoring.Utilities;

namespace SystemMonitoring.ViewModel
{
    internal class WindowsCharacteristicsVM : ViewModelBase
    {
        private string _model, _version, _dateOfDownload, _manufacturer, _architecture;
        public string Model { get => _model; set => SetProperty(ref _model, value); }
        public string Version { get => _version; set => SetProperty(ref _version, value); }
        public string DateOfDownload { get => _dateOfDownload; set => SetProperty(ref _dateOfDownload, value); }
        public string Manufacturer { get => _manufacturer; set => SetProperty(ref _manufacturer, value); }
        public string Architecture { get => _architecture; set => SetProperty(ref _architecture, value); }


        public WindowsCharacteristicsVM()
        {
            LoadWindowsCharacteristicsInfo();
        }
        async void LoadWindowsCharacteristicsInfo()
        {
            await Task.Run(() => { 
            Model = GetModel();
            Version = GetVersion();
            DateOfDownload = GetDateOfDownload();
            Manufacturer = GetManufacturer();
            Architecture = GetArchitecture(); });
        }

        //Поиск архитектуры Windows
        private string GetArchitecture()
        {
            try
            {
                var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem");
                var computerSystem = searcher.Get().Cast<ManagementObject>().FirstOrDefault();
                if (computerSystem != null && computerSystem["OSArchitecture"] != null)
                {
                    string name = computerSystem["OSArchitecture"]?.ToString();
                    return name;
                }
                return "Не удалось получить архитектуру устройства";
            }
            catch (ManagementException ex)
            {
                return $"Ошибка при получении архитектуры: {ex.Message}";
            }
        }

        //Поиск производителя Windows
        private string GetManufacturer()
        {
            try
            {
                var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem");
                var computerSystem = searcher.Get().Cast<ManagementObject>().FirstOrDefault();
                if (computerSystem != null && computerSystem["Manufacturer"] != null)
                {
                    string name = computerSystem["Manufacturer"]?.ToString();
                    return name;
                }
                return "Не удалось получить производителя устройства";
            }
            catch (ManagementException ex)
            {
                return $"Ошибка при получении производителя: {ex.Message}";
            }
        }

        //Поиск даты установки Windows
        private string GetDateOfDownload()
        {
            try
            {
                var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem");
                var computerSystem = searcher.Get().Cast<ManagementObject>().FirstOrDefault();
                if (computerSystem != null && computerSystem["InstallDate"] != null)
                {
                    string name = computerSystem["InstallDate"]?.ToString();
                    DateTime installDate = ManagementDateTimeConverter.ToDateTime(name);
                    return installDate.ToString("dd.MM.yyyy");
                }
                return "Не удалось получить дату установки:";
            }
            catch (ManagementException ex)
            {
                return $"Ошибка при получении даты установки: {ex.Message}";
            }
        }

        //Поиск выпуска Windows
        private string GetModel()
        {
            try
            {
                var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem");
                var computerSystem = searcher.Get().Cast<ManagementObject>().FirstOrDefault();
                if (computerSystem != null && computerSystem["Caption"] != null)
                {
                    string name = computerSystem["Caption"]?.ToString();
                    return name;
                }
                return "Не удалось получить выпуск Windows";
            }
            catch (ManagementException ex)
            {
                return $"Ошибка при получении выпуска: {ex.Message}";
            }
        }

        //Поиск версии Windows
        private string GetVersion()
        {
            try
            {
                var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem");
                var computerSystem = searcher.Get().Cast<ManagementObject>().FirstOrDefault();
                if (computerSystem != null && computerSystem["Version"] != null)
                {
                    string name = computerSystem["Version"]?.ToString();
                    return name;
                }
                return "Не удалось получить версию Windows";
            }
            catch (ManagementException ex)
            {
                return $"Ошибка при получении версии Windows: {ex.Message}";
            }
        }
    }
}
