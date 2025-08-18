using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;
using SystemMonitoring.Utilities;
using System.Management;
using Microsoft.VisualBasic;
using System.Diagnostics;
using SystemMonitoring.View;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Data;
using System.Windows.Input;
using System.Runtime.InteropServices;

namespace SystemMonitoring.ViewModel
{
    internal class TasksManagerVM : ViewModelBase
    {
        public ObservableCollection<ProgrammInTaskManager> _allProcesses;
        private string _searchText, _quanityProgramm;
        private ICollectionView _activeProcess;
        
        //Список в DataGrid
        public ObservableCollection<ProgrammInTaskManager> AllProcesses { get => _allProcesses; set { _allProcesses = value; SetProperty(ref _allProcesses, value); LoadTaskManager(); } }    
        public string SearchText{ get => _searchText; set {_searchText = value; SetProperty(ref _searchText ,value); FilterProcesses();}}
        public string QuanityProgramm { get => _quanityProgramm; set { _quanityProgramm = value; SetProperty(ref _quanityProgramm, value);}}
        public ICollectionView ActiveProcess { get => _activeProcess; private set { _activeProcess = value; SetProperty(ref _activeProcess, value);}}
        public ICommand UpdateList { get; set; }

        public TasksManagerVM()
        {
            AllProcesses = new ObservableCollection<ProgrammInTaskManager>();

            ActiveProcess = CollectionViewSource.GetDefaultView(_allProcesses);
            ActiveProcess.Filter = FilterProcess;

            UpdateList = new RelayCommand(o => 
            {
                LoadTaskManager();
            });
        }

        //Загрузка всех процессов
        async void LoadTaskManager()
        {
            await Task.Run(() =>
            {
                var programms = new List<ProgrammInTaskManager>();
                foreach (Process process in Process.GetProcesses().Cast<Process>())
                {
                    programms.Add(new ProgrammInTaskManager
                    {
                        NameProgramm = process.ProcessName.ToString(),
                        MemoryUsed = $"{Math.Round(process.WorkingSet64 / (1024f * 1024f), 2)} Мб",
                    });
                }
                App.Current.Dispatcher.Invoke(() =>
                {
                    _allProcesses.Clear();
                    foreach (var programm in programms) 
                    { 
                        _allProcesses.Add(programm);
                    }
                });
                QuanityProgramm = "Запущено процессов: " + $"{Process.GetProcesses().Length}";
                OnPropertyChanged(nameof(QuanityProgramm));

            });
        }

        //Поиск определенного процесса
        private bool FilterProcess(object obj)
        {
            if (string.IsNullOrEmpty(SearchText)) return true;
            var process = obj as ProgrammInTaskManager;
            return process != null && process.NameProgramm.ToLower().Contains(SearchText.ToLower());
        }

        //Обновление процессов после введения символов в строку поиска
        private void FilterProcesses()
        {
            ActiveProcess.Refresh();
        }
    }
}

