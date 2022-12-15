using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO.Ports;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MecaSim.UserControls
{
    /// <summary>
    /// Logique d'interaction pour ucSerialCom.xaml
    /// </summary>
    public partial class ucSerialCom : UserControl, INotifyPropertyChanged
    {
        #region INotifyPropertyChanged members
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

        private SerialPort portSerie;

        public ucSerialCom()
        {
            InitializeComponent();
            mySerialCom.DataContext = this;

            portSerie = new SerialPort();
            cbSerialSpeed.Items.Add("2400");
            cbSerialSpeed.Items.Add("4800");
            cbSerialSpeed.Items.Add("9600");
            cbSerialSpeed.Items.Add("19200");
            cbSerialSpeed.Items.Add("38400");
            cbSerialSpeed.Items.Add("115200");
            cbSerialSpeed.Items.Add("125000");
            cbSerialSpeed.Items.Add("250000");
            cbSerialSpeed.SelectedIndex = 5;
            btSerialOpen.IsEnabled = true;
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
                    portSerie.PortName = cbSerialPort.SelectedItem.ToString();
                    portSerie.BaudRate = Convert.ToInt32(cbSerialSpeed.SelectedItem);
                    //if (parity)
                    portSerie.Parity = Parity.Odd;
                    //else
                    //    _portSerie.Parity = Parity.None;
                    portSerie.DataBits = 8;
                    portSerie.StopBits = StopBits.One;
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
                cbSerialSpeed.IsEnabled = false;
                btSerialClose.IsEnabled = true;
                btSerialOpen.IsEnabled = false;
            }
            else
            {
                MessageBox.Show("4 : " + "SerialPort is already opened !");
            }
        }

        private bool first = false;
        private void SerialDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (portSerie.IsOpen)
            {
                var b = portSerie.BytesToRead;
                string buffer = portSerie.ReadExisting();
                if (!first)
                {
                    if (!buffer.Contains("\n"))
                    {
                        buffer = "";
                    }
                    else
                    {
                        buffer = "";
                        first = true;
                    }
                }
                Application.Current.Dispatcher.Invoke(new System.Action(() => { tbRX.AppendText(buffer); }));                
            }
            else
            {
                first = false;
            }
        }

        private void btSerialClose_Click(object sender, RoutedEventArgs e)
        {
            cbSerialPort.IsEnabled = true;
            cbSerialSpeed.IsEnabled = true;
            portSerie.Close();
            btSerialClose.IsEnabled = false;
            btSerialOpen.IsEnabled = true;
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
            if(portSerie.IsOpen)
                portSerie.Write(tbTX.Text + '\r' + '\n');
        }

        private void btTxClear_Click(object sender, RoutedEventArgs e)
        {
            tbTX.Clear();
        }

        private void btRxUpdate_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btRxClear_Click(object sender, RoutedEventArgs e)
        {
            tbRX.Clear();
        }
    }
}
