using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using MecaSim.Classes;

namespace MecaSim.UserControls
{
    /// <summary>
    /// Logique d'interaction pour ucFirmwareInterface.xaml
    /// </summary>
    public partial class ucFirmwareInterface : UserControl
    {
        public ucFirmwareInterface()
        {
            InitializeComponent();
        }

        public bool threadIsRunning = false;
        private void OnOff_Checked(object sender, RoutedEventArgs e)
        {
            if (!threadIsRunning)
            {
                FirmwareRobot.InitDsPIC();
                threadIsRunning = true;
                Thread.Sleep(1);
            }
            threadIsRunning = true;
            Start.IsEnabled = true;
            Start.IsChecked = false;
        }

        private void OnOff_Unchecked(object sender, RoutedEventArgs e)
        {
            FirmwareRobot.AbortFirmware();
            threadIsRunning = false;
            Start.IsChecked = false;
            Start.IsEnabled = false;
        }

        private void Start_Checked(object sender, RoutedEventArgs e)
        {
            if (FirmwareRobot.Get_START() == false)
            {
                FirmwareRobot.Set_START(true);
                Start.IsEnabled = false;
            }
            Start.IsEnabled = false;
        }

        private void Start_Unchecked(object sender, RoutedEventArgs e)
        {
            
        }

    }
}
