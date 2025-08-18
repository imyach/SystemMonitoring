using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemMonitoring.Utilities
{
    internal class StartupItem
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public string Location { get; set; }
    }
}
