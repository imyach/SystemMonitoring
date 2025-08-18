using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using SystemMonitoring.Utilities;

namespace SystemMonitoring.ViewModel
{
    internal class MainWindowVM: NavigationVM
    {
        private BitmapImage _timeIcon;
        private string _timer, _date;
        public BitmapImage TimeIcon { get => _timeIcon; set => SetProperty(ref _timeIcon,value);}
        public string Timer { get => _timer; set => SetProperty(ref _timer, value);}
        public string Date { get => _date; set => SetProperty(ref _date, value);}

        public ICommand CloseApp { get; set; }
        public ICommand MouseDown { get; set; }
        public ICommand HideApp { get; set; }
        public ICommand FullApp { get; set; }


        public MainWindowVM(MainWindow main, MouseButtonEventArgs eventArgs)
        {
            Tick();
            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();

            CloseApp = new RelayCommand(param => 
            { 
                CloseAppMethod(main, null); 
            });
            
            MouseDown = new RelayCommand(param =>
            {
                MouseDownMethod(main, eventArgs);
            });

            HideApp = new RelayCommand(param => 
            {
                HideAppMethod(main, null);
            });
            FullApp = new RelayCommand(param => 
            {
                FullAppMethod(main, null);
            });
      }

        bool isNormal = true;

        private void CloseAppMethod(MainWindow sender, EventArgs e)
        {
            sender.Close();
        }

        private void MouseDownMethod(MainWindow sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                sender.DragMove();

                if (sender.WindowState == WindowState.Maximized)
                {
                    isNormal = false;
                } 
            }
        }

        private void HideAppMethod(MainWindow sender, EventArgs e)
        {
            sender.WindowState = WindowState.Minimized;
        }

        private void FullAppMethod(MainWindow sender, EventArgs e)
        {
            if (!isNormal)
            {
                sender.WindowState = WindowState.Normal;
                isNormal = true;
            }
            else
            {
                sender.WindowState = WindowState.Maximized;
                isNormal = false;
            }
        }

        void Timer_Tick(object sender, EventArgs e)
        {
            Tick();
        }
        private void Tick()
        {
            Timer = DateTime.Now.ToString("HH:mm:ss");
            Date = DateTime.Now.ToString("dd MMMM yyyy");


            if (Convert.ToInt32(DateTime.Now.ToString("HH")) >= 5 && Convert.ToInt32(DateTime.Now.ToString("HH")) < 10)
            {
                TimeIcon = new BitmapImage(new Uri(@"pack://application:,,,/SystemMonitoring;component/Images/Time/icons8-sunrise-100.png", UriKind.Absolute));
            }
            else if (Convert.ToInt32(DateTime.Now.ToString("HH")) >= 10 && Convert.ToInt32(DateTime.Now.ToString("HH")) < 18)
            {
                TimeIcon = new BitmapImage(new Uri(@"pack://application:,,,/SystemMonitoring;component/Images/Time/icons8-солнце-96.png", UriKind.Absolute));
            }
            else if (Convert.ToInt32(DateTime.Now.ToString("HH")) >= 18 && Convert.ToInt32(DateTime.Now.ToString("HH")) < 22)
            {
                TimeIcon = new BitmapImage(new Uri(@"pack://application:,,,/SystemMonitoring;component/Images/Time/icons8-sunset-100.png", UriKind.Absolute));
            }
            else if (Convert.ToInt32(DateTime.Now.ToString("HH")) >= 22 || Convert.ToInt32(DateTime.Now.ToString("HH")) == 0)
            {
                TimeIcon = new BitmapImage(new Uri(@"pack://application:,,,/SystemMonitoring;component/Images/Time/icons8-луна-96.png", UriKind.Absolute));
            }
            else if (Convert.ToInt32(DateTime.Now.ToString("HH")) >= 0 && Convert.ToInt32(DateTime.Now.ToString("HH")) < 5)
            {
                TimeIcon = new BitmapImage(new Uri(@"pack://application:,,,/SystemMonitoring;component/Images/Time/icons8-луна-96.png", UriKind.Absolute));
            }
        }
    }
}
