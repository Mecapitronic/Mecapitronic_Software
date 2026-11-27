using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO.Ports;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MecaSim.Classes;

namespace MecaSim.UserControls
{
    /// <summary>
    /// Logique d'interaction pour ucSerialCom.xaml
    /// </summary>
    public partial class ucSerialCom : UserControl, INotifyPropertyChanged
    {
        public static readonly DependencyProperty IsTrRxExpandedProperty =
            DependencyProperty.Register(nameof(IsTrRxExpanded), typeof(bool), typeof(ucSerialCom), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public bool IsTrRxExpanded
        {
            get => (bool)GetValue(IsTrRxExpandedProperty);
            set => SetValue(IsTrRxExpandedProperty, value);
        }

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
        public event MyEventHandler MyEvent;
        #endregion

        private SerialPort portSerie = new SerialPort();
        public ucSerialCom()
        {
            DataContext = this;
            InitializeComponent();
        }

        private ObservableCollection<string> mSerialPortList = new ObservableCollection<string>();
        public ObservableCollection<string> SerialPortList
        {
            get { return mSerialPortList; }
            set
            {
                mSerialPortList = value;
                OnPropertyChanged("SerialPortList");
            }
        }

        private string title = "Title";
        public string Title
        {
            get { return title; }
            set
            {
                title = value;
                OnPropertyChanged("Title");
            }
        }

        private int baudRate = 0;
        public int BaudRate
        {
            get { return baudRate; }
            set
            {
                baudRate = value;
                OnPropertyChanged("BaudRate");
            }
        }

        public bool IsOpen
        {
            get { return portSerie.IsOpen; }
        }

        private void cbSerialPort_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            SerialPortList.Clear();
            if (cbSerialPort.SelectedItem == null)
            {
                btSerialOpen.IsEnabled = false;
            }
            foreach (var item in SerialPort.GetPortNames())
            {
                SerialPortList.Add(item);
            }
        }

        private void btSerialOpen_Click(object sender, RoutedEventArgs e)
        {
            if (!portSerie.IsOpen)
            {
                try
                {
                    portSerie.PortName = (string)cbSerialPort.SelectedValue;
                    portSerie.BaudRate = (int)cbSerialBaudRate.SelectedValue;
                    portSerie.Parity = (Parity)cbSerialParity.SelectedValue;
                    portSerie.DataBits = (int)cbSerialDataSize.SelectedValue;
                    portSerie.StopBits = (StopBits)cbSerialStopBits.SelectedValue;
                    portSerie.Handshake = Handshake.None;
                    portSerie.Close();
                    portSerie.Open();
                    this.portSerie.DataReceived += new SerialDataReceivedEventHandler(SerialDataReceived);
                }
                catch (UnauthorizedAccessException ex)
                {
                    MessageBox.Show("1 : " + ex.Message);
                    return;
                }
                catch (System.IO.IOException ex)
                {
                    MessageBox.Show("2 : " + ex.Message);
                    return;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("3 : " + ex.Message);
                    return;
                }
                cbSerialPort.IsEnabled = false;
                cbSerialBaudRate.IsEnabled = false;
                cbSerialParity.IsEnabled = false;
                cbSerialDataSize.IsEnabled = false;
                cbSerialStopBits.IsEnabled = false;

                btSerialOpen.IsEnabled = false;
                btSerialClose.IsEnabled = true;
            }
            else
            {
                MessageBox.Show("4 : " + "SerialPort is already opened !");
            }
        }

        MyEventArgs args = new MyEventArgs("UARTSerial", "");
        private bool first = false;
        private string data_received = "";
        private void SerialDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (portSerie.IsOpen)
            {
                int btr = portSerie.BytesToRead;
                string buffer = portSerie.ReadExisting();

                data_received += buffer.ToString();
                if (data_received.Contains('\n'))
                {
                    if (!first)
                        first = true;
                    String[] dataSplited = data_received.Split('\n');
                    data_received = data_received.Substring(dataSplited[0].Length + 1);
                    
                    Application.Current?.Dispatcher.Invoke(new Action(() => {
                        tbRX.Clear();
                        tbRX.AppendText(dataSplited[0]);
                    }));


                    // Update the event args
                    args.Data = (dataSplited[0]+'\n').ToString();

                    // raise the event with the arguments
                    MyEvent(this, args);
                }
            }
            else
            {
                data_received = "";
                first = false;
            }
        }

        private void btSerialClose_Click(object sender, RoutedEventArgs e)
        {
            portSerie.Close();

            cbSerialPort.IsEnabled = true;
            cbSerialBaudRate.IsEnabled = true;
            cbSerialParity.IsEnabled = true;
            cbSerialDataSize.IsEnabled = true;
            cbSerialStopBits.IsEnabled = true;

            btSerialOpen.IsEnabled = true;
            btSerialClose.IsEnabled = false;
        }

        private void cbSerialPort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbSerialPort.SelectedItem != null)
            {
                btSerialOpen.IsEnabled = true;
            }
        }

        private void btTxUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (portSerie.IsOpen)
            {
                string toSend = tbTX.Text;
                if (!toSend.EndsWith('\n'))
                {
                    toSend += '\n';
                }
                toSend = toSend.Replace("\r", "");
                byte[] bytes = Encoding.UTF8.GetBytes(toSend);
                portSerie.Write(bytes, 0, bytes.Length);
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
            args.Data = toSend;

            // raise the event with the arguments
            MyEvent(this, args);
        }

        private void btRxClear_Click(object sender, RoutedEventArgs e)
        {
            tbRX.Clear();
        }
    }
}
