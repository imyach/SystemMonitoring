using SystemMonitoring.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using SystemMonitoring.Properties;
using SystemMonitoring.View;
using System.Windows;
using System.Windows.Controls;


namespace SystemMonitoring.ViewModel
{
    internal class NavigationVM : ViewModelBase
    {
        private object _nestedUserControl; // страницы

        public object NestedUserControl
        {
            get => _nestedUserControl;
            set => SetProperty(ref _nestedUserControl, value); // Изменено: используется SetProperty
        }
        public ICommand CPU_PageCommand { get; set; }
        public ICommand AutoStartCommand { get; set; }
        public ICommand TasksManagerCommand { get; set; }
        public ICommand WindowsCharacteristicsCommand { get; set; }
        public ICommand DeviceCharacteristicsCommand { get; set; }
        public ICommand MemoryPageCommand { get; set; }
        public ICommand DisksPageCommand { get; set; }
        public NavigationVM()
        {

            CPU_PageCommand = new RelayCommand(param => NestedUserControl = new CPU_PageVM());
            AutoStartCommand = new RelayCommand(param => NestedUserControl = new AutoStartVM());
            TasksManagerCommand = new RelayCommand(param => NestedUserControl = new TasksManagerVM());
            WindowsCharacteristicsCommand = new RelayCommand(param => NestedUserControl = new WindowsCharacteristicsVM());
            DeviceCharacteristicsCommand = new RelayCommand(param => NestedUserControl = new DeviceCharacteristicsVM());
            MemoryPageCommand = new RelayCommand(param => NestedUserControl = new MemoryPageVM());
            DisksPageCommand = new RelayCommand(param => NestedUserControl = new DisksPageVM());

            NestedUserControl= new DeviceCharacteristicsVM();
        }
    }
}
