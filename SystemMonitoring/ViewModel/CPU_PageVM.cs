using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using SystemMonitoring.Utilities;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Management;
using System.Windows.Threading;
using System.Diagnostics;
using System.Web.UI;

namespace SystemMonitoring.ViewModel
{
    internal class CPU_PageVM : ViewModelBase
    {

        private string _nameProcessor, _cores, _logicalProcessors;
        private float _speed, _usingResources;
        private int _processes;

        public string NameProcessor { get => _nameProcessor; set => SetProperty(ref _nameProcessor, value); }
        public string Cores { get => _cores; set => SetProperty(ref _cores, value); }
        public string LogicalProcessors { get => _logicalProcessors; set => SetProperty(ref _logicalProcessors, value); }
        public float UsingResources { get => _usingResources; set => SetProperty(ref _usingResources, value); }
        public float Speed { get => _speed; set => SetProperty(ref _speed, value); }
        public int Processes { get => _processes; set => SetProperty(ref _processes, value); }

        private static PerformanceCounter cpuCounter;


        public CPU_PageVM()
        {
            LoadCPUInfo();
			DispatcherTimer timer = new DispatcherTimer{Interval = TimeSpan.FromSeconds(1)};
            timer.Tick += Timer_Tick;
            timer.Start();
		}

        private void Timer_Tick(object sender, EventArgs e)
        {
            if(cpuCounter != null)
            UsingResources = (float)Math.Round(cpuCounter.NextValue(), 0);
            Processes = Process.GetProcesses().Length;      
        }

        async void LoadCPUInfo()
        {
			await Task.Run(() =>
			{
                cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
                var table = new ManagementObjectSearcher("SELECT * FROM Win32_Processor").Get();
				NameProcessor = table.Cast<ManagementObject>().FirstOrDefault()["Name"]?.ToString();
				Cores = table.Cast<ManagementObject>().FirstOrDefault()["NumberOfCores"]?.ToString();
				LogicalProcessors = table.Cast<ManagementObject>().FirstOrDefault()["NumberOfLogicalProcessors"]?.ToString();
				Speed = float.Parse(table.Cast<ManagementObject>().FirstOrDefault()["MaxClockSpeed"].ToString()) / 1000.0f;
			});
		}
    }
}


