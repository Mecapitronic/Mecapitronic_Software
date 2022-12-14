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
            DispatcherTimer timerUI = new DispatcherTimer();
            timerUI.Interval = TimeSpan.FromMilliseconds(100);
            timerUI.Tick += timerUI_Tick;
            timerUI.Start();
        }

        void timerUI_Tick(object sender, EventArgs e)
        {
            if (threadIsRunning)
            {
                StringBuilder text;
                int capacity = 128;
                text = new StringBuilder(capacity);
                FirmwareRobot.GetLCDText(0, text);
                if (text.Length > 0)
                    Ligne_1.Content = text.ToString(0, 20);

                text = new StringBuilder(capacity);
                FirmwareRobot.GetLCDText(1, text);
                if (text.Length > 0)
                    Ligne_2.Content = text.ToString(0, 20);

                text = new StringBuilder(capacity);
                FirmwareRobot.GetLCDText(2, text);
                if (text.Length > 0)
                    Ligne_3.Content = text.ToString(0, 20);

                text = new StringBuilder(capacity);
                FirmwareRobot.GetLCDText(3, text);
                if (text.Length > 0)
                    Ligne_4.Content = text.ToString(0, 20);
            }
        }

        public bool threadIsRunning = false;
        Thread threadFirmware;
        private void OnOff_Checked(object sender, RoutedEventArgs e)
        {
            if (!threadIsRunning)
            {
                FirmwareRobot.InitDsPIC();
                threadFirmware = new Thread(new ThreadStart(FirmwarePILOT));
                threadFirmware.Name = "threadFirmwarePILOT";
                threadFirmware.Start();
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
            threadFirmware.Join();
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

        private void FirmwarePILOT()
        {
            int fw = FirmwareRobot.Firmware();
            //When Firmware return, it has been stopped by user or by end of pilot
            threadIsRunning = false;
        }

    }
}
