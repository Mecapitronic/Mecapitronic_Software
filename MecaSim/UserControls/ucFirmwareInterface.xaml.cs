using System;
using System.ComponentModel;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using MecaSim.Classes;

namespace MecaSim.UserControls
{
    /// <summary>
    /// Logique d'interaction pour ucFirmwareInterface.xaml
    /// </summary>
    public partial class ucFirmwareInterface : UserControl, INotifyPropertyChanged
    {
        #region INotifyPropertyChanged members
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

        #region Event Handler
        public delegate void MyEventHandler(object sender, MyEventArgs e);
        public event MyEventHandler UARTEvent;
        public event MyEventHandler UIEvent;
        #endregion

        public ucFirmwareInterface()
        {
            InitializeComponent();
            DispatcherTimer timerUI = new DispatcherTimer();
            timerUI.Interval = TimeSpan.FromMilliseconds(40);
            timerUI.Tick += timerUI_Tick;
            timerUI.Start();
            TeamColorA.IsChecked = true;

            DispatcherTimer timerUART = new DispatcherTimer();
            timerUART.Interval = TimeSpan.FromMilliseconds(40); //40ms = 25fps
            timerUART.Tick += TimerUART_Tick;
            timerUART.Start();
        }

        private string[] messageUart = new string[100];
        private int indexLecture = 0;
        MyEventArgs argsUART = new MyEventArgs("UART_Simulation", "");
        private void TimerUART_Tick(object sender, EventArgs e)
        {
            if (threadIsRunning)
            {
                while (indexLecture != FirmwareRobot.IndexUart())
                {
                    StringBuilder message = new StringBuilder(128);
                    FirmwareRobot.MessageUart(indexLecture++, message);
                    if (indexLecture >= 100)
                        indexLecture = 0;

                    //Application.Current.Dispatcher.Invoke(new Action(() => { tbRX.Clear(); tbRX.AppendText(message.ToString()); }));
                    tbRX.Clear(); tbRX.AppendText(message.ToString());
                    // Update the event args
                    argsUART.Data = message.ToString();

                    // raise the event with the arguments
                    UARTEvent(this, argsUART);
                };
            }
            else
            {
                indexLecture = 0;
            }

        }

        MyEventArgs argsUI = new MyEventArgs("UI_Simulation", "");
        void timerUI_Tick(object sender, EventArgs e)
        {
            if (threadIsRunning)
            {
                StringBuilder text;
                int capacity = 128;
                text = new StringBuilder(capacity);
                FirmwareRobot.GetLCDText(0, text);
                if (text.Length > 0 && text.Length <=20)
                    Ligne_1.Content = text.ToString();

                text = new StringBuilder(capacity);
                FirmwareRobot.GetLCDText(1, text);
                if (text.Length > 0 && text.Length <= 20)
                    Ligne_2.Content = text.ToString();

                text = new StringBuilder(capacity);
                FirmwareRobot.GetLCDText(2, text);
                if (text.Length > 0 && text.Length <= 20)
                    Ligne_3.Content = text.ToString();

                text = new StringBuilder(capacity);
                FirmwareRobot.GetLCDText(3, text);
                if (text.Length > 0 && text.Length <= 20)
                    Ligne_4.Content = text.ToString();

                int time = FirmwareRobot.GetTime();

                lblCurrentTime.Content = string.Format("Current Time : {0} {1} ms", (int)(time / 1000), (time - ((int)(time / 1000)) * 1000));

                // raise the event with the arguments
                UIEvent(this, argsUI);
            }
        }

        public bool threadIsRunning = false;
        Thread threadFirmware;
        private void OnOff_Checked(object sender, RoutedEventArgs e)
        {
            if (!threadIsRunning)
            {
                threadFirmware = new Thread(new ThreadStart(FirmwarePILOT));
                threadFirmware.Name = "threadFirmwarePILOT";
                threadFirmware.Start();
                threadIsRunning = true;
                Thread.Sleep(1);
                //Start.IsEnabled = true;
                //Start.IsChecked = false;
                btTxUpdate.IsEnabled = true;
                //TeamColorA.IsEnabled = true;
                //TeamColorB.IsEnabled = true;
                //ModeTest.IsEnabled = true;
                FirmwareRobot.SetStartPin((bool)Start.IsChecked);
                FirmwareRobot.SetModePin((bool)ModeTest.IsChecked);
                FirmwareRobot.SetSelectPin(!(bool)TeamColorA.IsChecked);
            }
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
            //Start.IsChecked = false;
            //Start.IsEnabled = false;
            btTxUpdate.IsEnabled = false;
            //TeamColorA.IsEnabled = false;
            //TeamColorB.IsEnabled = false;
            //ModeTest.IsChecked = false;
            //ModeTest.IsEnabled = false;
        }

        private void Start_Checked(object sender, RoutedEventArgs e)
        {
            FirmwareRobot.SetStartPin(true);
            //Start.IsEnabled = false;
            //TeamColorA.IsEnabled = false;
            //TeamColorB.IsEnabled = false;
            //btTxUpdate.IsEnabled = false;
            //ModeTest.IsEnabled = false;
        }

        private void Start_Unchecked(object sender, RoutedEventArgs e)
        {
            FirmwareRobot.SetStartPin (false);
        }
        private void ModeTest_Checked(object sender, RoutedEventArgs e)
        {
            FirmwareRobot.SetModePin(true);
        }

        private void ModeTest_Unchecked(object sender, RoutedEventArgs e)
        {
            FirmwareRobot.SetModePin(false);
        }

        private void Recalage_Checked(object sender, RoutedEventArgs e)
        {
            FirmwareRobot.SetRecalagePin(true);
        }

        private void Recalage_Unchecked(object sender, RoutedEventArgs e)
        {
            FirmwareRobot.SetRecalagePin(false);
        }

        private void FirmwarePILOT()
        {
            int fw = FirmwareRobot.Firmware();
            //When Firmware return, it has been stopped by user or by end of pilot
            threadIsRunning = false;
        }

        private void TeamColorA_Checked(object sender, RoutedEventArgs e)
        {
            FirmwareRobot.SetSelectPin(false);
            if (TeamColorB != null) TeamColorB.IsChecked = false;
        }

        private void TeamColorB_Checked(object sender, RoutedEventArgs e)
        {
            FirmwareRobot.SetSelectPin(true);
            if (TeamColorA != null) TeamColorA.IsChecked = false;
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
                FirmwareRobot.SendUART(txMessage);
            }
        }

        private void btTxClear_Click(object sender, RoutedEventArgs e)
        {
            tbTX.Clear();
        }

        private void btRxUpdate_Click(object sender, RoutedEventArgs e)
        {
            string toSend = tbRX.Text;
            if (!toSend.EndsWith('\n'))
            {
                toSend += '\n';
            }
            toSend = toSend.Replace("\r", "");

            // Update the event args
            argsUART.Data = toSend;

            // raise the event with the arguments
            UARTEvent(this, argsUART);
        }

        private void btRxClear_Click(object sender, RoutedEventArgs e)
        {
            tbRX.Clear();
        }

    }
}
