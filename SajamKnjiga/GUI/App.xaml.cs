using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Core.Services;

namespace GUI
{

    public partial class App : Application
    {
        public static SajamService Servis { get; } = new SajamService();
    }
}
