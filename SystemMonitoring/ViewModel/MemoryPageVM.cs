using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;
using SystemMonitoring.Utilities;

namespace SystemMonitoring.ViewModel
{
    internal class MemoryPageVM : ViewModelBase
    {
        private string _quanityMemory, _speed, _usingMemory, _availableMemory;
        int _procentUsing;

        public string QuanityMemory { get => _quanityMemory; set => SetProperty(ref _quanityMemory, value);}
        public string UsingMemory { get => _usingMemory; set => SetProperty(ref _usingMemory, value);}
        public string AvailableMemory { get => _availableMemory; set => SetProperty(ref _availableMemory, value);}
        public string Speed { get => _speed; set => SetProperty(ref _speed, value);} 
        public int ProcentUsing { get => _procentUsing; set => SetProperty(ref _procentUsing, value);}

        private  PerformanceCounter availableCounter;

        public MemoryPageVM()
        {
            LoadMemoryInfo();
            DispatcherTimer timer = new DispatcherTimer{Interval = TimeSpan.FromSeconds(1)};
            timer.Tick += Timer_Tick;
            timer.Start();
        } 
  
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (availableCounter != null)
            AvailableMemory = Math.Round(Convert.ToDouble(availableCounter.NextValue()) / 1024, 1).ToString();
            UsingMemory = (Convert.ToDecimal(QuanityMemory) - Convert.ToDecimal(AvailableMemory)).ToString();
            ProcentUsing = Convert.ToInt32(Math.Round(Convert.ToDecimal(UsingMemory) / (Convert.ToDecimal(QuanityMemory) / 100), 0).ToString());
        }

        async void LoadMemoryInfo()
        {
            await Task.Run(() => {
                availableCounter = new PerformanceCounter("Memory", "Available MBytes");
                QuanityMemory = Math.Round(Convert.ToDecimal(new ManagementObjectSearcher("SELECT * FROM Win32_ComputerSystem")
            .Get().Cast<ManagementObject>().FirstOrDefault()["TotalPhysicalMemory"]) / (1024 * 1024 * 1024), 1).ToString();
                Speed = new ManagementObjectSearcher("SELECT * FROM Win32_PhysicalMemory").Get().Cast<ManagementObject>().FirstOrDefault()["Speed"].ToString() + " МГц";
            });
        }
    }
}
