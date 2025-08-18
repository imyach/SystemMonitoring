using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;
using System.Diagnostics;
using System.Management;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.ObjectModel;
using SystemMonitoring.Utilities;
using System.Windows.Data;
namespace SystemMonitoring.ViewModel
{
    internal class DisksPageVM : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private string _nameDisk, _typeDisk, _container, _idDisk, _physicalDriveId, _fullName;
        private int _activeTime;
        private DiskItem _selectedDisk;
        public DiskItem SelectedDisk
        {
            get => _selectedDisk;
            set
            {
                _selectedDisk = value;
                OnPropertyChanged();
                LoadDiskInfo();
                FilterProcesses();
            }
        }
        public ObservableCollection<DiskInfo> _allInfo;
        public ObservableCollection<DiskInfo> AllInfo
        {
            get => _allInfo;
            set
            {
                _allInfo = value;
                OnPropertyChanged();
            }
        }
        public string NameDisk { get => _nameDisk; set { _nameDisk = value; OnPropertyChanged(); } }
        public string IdDisk { get => _idDisk; set { _idDisk = value; OnPropertyChanged(); } }
        public string TypeDisk { get => _typeDisk; set { _typeDisk = value; OnPropertyChanged(); } }
        public int ActiveTime { get => _activeTime; set { _activeTime = value; OnPropertyChanged(); } }
        public string Container { get => _container; set { _container = value; OnPropertyChanged(); } }
        public string PhysicalDriveId { get => _physicalDriveId; set { _physicalDriveId = value; OnPropertyChanged(); } }
        public string FullName { get => _fullName; set { _fullName = value; OnPropertyChanged(); } }
        public ICollectionView ActiveDisk { get; private set; }
        private List<DiskItem> _nameDisks;
        public List<DiskItem> NameDisks { get => _nameDisks; set { _nameDisks = value; OnPropertyChanged(); } }
        public DisksPageVM()
        {
            AllInfo = new ObservableCollection<DiskInfo>();
            ActiveDisk = CollectionViewSource.GetDefaultView(AllInfo);
            ActiveDisk.Filter = FilterProcess;
            GetNamesDisks();
        }


        async void LoadDiskInfo()
        {
            await Task.Run(() => { });
            if (SelectedDisk == null)
            {
                //Очищаем данные.
                NameDisk = string.Empty;
                IdDisk = string.Empty;
                TypeDisk = string.Empty;
                Container = string.Empty;
                PhysicalDriveId = string.Empty;
                return;
            }

            try
            {
                using (var logicalDiskSearcher = new ManagementObjectSearcher($"SELECT * FROM Win32_LogicalDisk WHERE DeviceID = '{SelectedDisk.Value}'"))
                {
                    using (var logicalDisks = logicalDiskSearcher.Get())
                    {
                        if (logicalDisks.Count > 0)
                        {
                            var logicalDisk = logicalDisks.Cast<ManagementObject>().FirstOrDefault();
                            if (logicalDisk != null)
                            {
                                NameDisk = logicalDisk["Description"]?.ToString();
                                IdDisk = logicalDisk["DeviceID"]?.ToString();
                                FullName = NameDisk + " " + IdDisk;
                                GetPhysicalDriveFromLogical(SelectedDisk.Value);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке данных диска {ex.Message}");
                NameDisk = "Ошибка";
                IdDisk = "Ошибка";
                TypeDisk = "Ошибка";
                Container = "Ошибка";
                PhysicalDriveId = "Ошибка";
            }
        }
        private void GetPhysicalDriveFromLogical(string logicalDeviceId)
        {
            try
            {
                using (var partitionSearcher = new ManagementObjectSearcher($"ASSOCIATORS OF {{Win32_LogicalDisk.DeviceID='{logicalDeviceId.Replace("\\", "\\\\")}'}} WHERE AssocClass = Win32_LogicalDiskToPartition"))
                {
                    using (var partitions = partitionSearcher.Get())
                    {
                        if (partitions.Count > 0)
                        {
                            foreach (var partition in partitions.Cast<ManagementObject>())
                            {
                                using (var diskDriveSearcher = new ManagementObjectSearcher($"ASSOCIATORS OF {{Win32_DiskPartition.DeviceID='{partition["DeviceID"]?.ToString().Replace("\\", "\\\\")}'}} WHERE AssocClass = Win32_DiskDriveToDiskPartition"))
                                {
                                    using (var diskDrives = diskDriveSearcher.Get())
                                    {
                                        foreach (var diskDrive in diskDrives.Cast<ManagementObject>())
                                        {
                                            PhysicalDriveId = diskDrive["DeviceID"]?.ToString();
                                            Container = Math.Round(Convert.ToDecimal(diskDrive["Size"])/(1024*1024*1024),2).ToString();
                                            TypeDisk = DiskTypeHelper.GetDiskType(diskDrive["DeviceID"]?.ToString());
                                            return;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении данных физического диска: {ex.Message}");
                PhysicalDriveId = "Ошибка";
                Container = "Ошибка";
                TypeDisk = "Ошибка";
            }
        }

        private void FilterProcesses()
        {
            ActiveDisk.Refresh();
        }
        private void GetNamesDisks()
        {
            NameDisks = new List<DiskItem>();
            foreach (ManagementObject name in new ManagementObjectSearcher("SELECT * FROM Win32_LogicalDisk").Get().Cast<ManagementObject>())
            {
                NameDisks.Add(new DiskItem { DisplayName = name["Description"] + " " + name["DeviceID"], Value = name["DeviceID"].ToString() });
            }
        }
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private bool FilterProcess(object obj)
        {
            if (SelectedDisk == null) return true;
            var process = obj as DiskInfo;
            return process != null && process.IdDisk.Equals(SelectedDisk.Value, StringComparison.OrdinalIgnoreCase);
        }
    }
    public class DiskInfo
    {
        public string IdDisk { get; set; }
        // Другие свойства
    }

    public class DiskItem
    {
        public string DisplayName { get; set; }
        public string Value { get; set; }
        public override string ToString()
        {
            return DisplayName;
        }
    }

}
