using MecaSim.Classes;
using System;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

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
            TeamColorA.IsChecked = true;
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

                int time = FirmwareRobot.CurrentTime();

                lblCurrentTime.Content = string.Format("Current Time : {0} {1} ms", (int)(time / 1000), (time - ((int)(time / 1000)) * 1000));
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
            btTxUpdate.IsEnabled = true;
        }
        public void StopFirmwareRobot()
        {
            if (threadIsRunning)
            {
                FirmwareRobot.AbortFirmware();
                threadFirmware.Join();
            }
            threadIsRunning = false;
        }

        private void OnOff_Unchecked(object sender, RoutedEventArgs e)
        {
            StopFirmwareRobot();
            Start.IsChecked = false;
            Start.IsEnabled = false;
            btTxUpdate.IsEnabled = false;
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

        private void TeamColorA_Checked(object sender, RoutedEventArgs e)
        {
            FirmwareRobot.Set_SELECT(false);
            TeamColorB.IsChecked = false;
        }

        private void TeamColorB_Checked(object sender, RoutedEventArgs e)
        {
            FirmwareRobot.Set_SELECT(true);
            TeamColorA.IsChecked = false;
        }

        private void btTxUpdate_Click(object sender, RoutedEventArgs e)
        {

            if (!string.IsNullOrEmpty(tbTX.Text))
            {
                string toSend = tbTX.Text;
                if (!toSend.EndsWith('\n'))
                {
                    toSend += '\n';
                }
                toSend = toSend.Replace("\r", "");
                StringBuilder txMessage = new StringBuilder(toSend);
                FirmwareRobot.Send_UART(txMessage);
            }
        }

        private void btTxClear_Click(object sender, RoutedEventArgs e)
        {
            tbTX.Clear();
        }

        private void btRxClear_Click(object sender, RoutedEventArgs e)
        {
            tbRX.Clear();
        }
    }
}
