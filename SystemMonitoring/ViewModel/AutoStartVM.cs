using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using SystemMonitoring.Utilities;


namespace SystemMonitoring.ViewModel
{
    internal class AutoStartVM : ViewModelBase
    {
        private ObservableCollection<StartupItem> _startupApps;

        //Список в DataGrid
        public ObservableCollection<StartupItem> StartupApps { get => _startupApps; set { SetProperty(ref _startupApps, value);LoadStartupApps();}}

        public AutoStartVM()
        {
            StartupApps = new ObservableCollection<StartupItem>();   
        }

        //Получение элементов автозагрузки
        async void LoadStartupApps()
        {
            await Task.Run(() =>
            {
                var startupItems = new List<StartupItem>();

                ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_StartupCommand");
                foreach (ManagementObject obj in searcher.Get().Cast<ManagementObject>())
                {
                    startupItems.Add(new StartupItem
                    {
                        Name = obj["Name"].ToString(),
                        Location = obj["Location"].ToString(),
                        Path = obj["Command"].ToString()
                    });
                }
                App.Current.Dispatcher.Invoke(() =>
                {
                    StartupApps.Clear();
                    foreach (var item in startupItems)
                    {
                        StartupApps.Add(item);
                    }
                });
            });
        }
    }
}

