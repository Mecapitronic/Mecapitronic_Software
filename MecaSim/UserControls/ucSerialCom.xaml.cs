using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
using System.IO;
using System.IO.Ports;
using System.Collections.ObjectModel;
using System.ComponentModel;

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

        private void SerialDataReceived(object sender, SerialDataReceivedEventArgs e)
        {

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
    }
}
