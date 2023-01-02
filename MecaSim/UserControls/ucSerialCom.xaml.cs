using System;
using System.Collections.Generic;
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
        #region INotifyPropertyChanged members
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

        public event SerialDataReceivedEventHandler SerialDataReceivedEvent;

        private SerialPort portSerie = new SerialPort();
        public ucSerialCom()
        {
            InitializeComponent();
            mySerialCom.DataContext = this;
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
                SerialData.Clear();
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

        private bool first = false;
        private void SerialDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (portSerie.IsOpen)
            {
                int btr = portSerie.BytesToRead;
                string buffer = portSerie.ReadExisting();

                if (!first)
                {
                    if (!buffer.Contains('\n'))
                    {
                        buffer = "";
                    }
                    else
                    {
                        buffer = "";
                        first = true;
                    }
                }
                Application.Current.Dispatcher.Invoke(new Action(() => { tbRX.AppendText(buffer); }));
                AnalyseSerialData(buffer);
            }
            else
            {
                first = false;
            }
        }

        private char separator_line = '\n';
        private char separator_data = ';';
        private string serialdata = "";
        public void AnalyseSerialData(string buffer)
        {
            serialdata += buffer.Replace("\r", "");
            // Data frame :
            // [sync byte][data length byte][data bytes][checksum byte]
            // [data bytes] = X;Y;AngleDeg;StartX;StartY;EndX;EndY\n
            if (serialdata != String.Empty)
            {
                while (serialdata.Contains(separator_line))
                {
                    String[] lineSplited = serialdata.Split(separator_line);
                    //+ 1 to include the '\n' to remove
                    serialdata = serialdata.Substring(lineSplited[0].Length + 1);
                    if (lineSplited[0] != string.Empty)
                    {
                        if (log.Record)
                            log.Write(lineSplited[0]);

                        String[] dataSplited = lineSplited[0].Split(separator_data);

                        if (dataSplited.Length > 0)
                        {
                            var x = dataSplited[0];
                        }
                        if (dataSplited.Length > 1)
                        {
                            var y = dataSplited[1];
                        }
                        if (dataSplited.Length > 2)
                        {
                            var angle = dataSplited[2];
                        }
                        if (dataSplited.Length > 3)
                        {
                            var startX = dataSplited[3];
                        }
                        if (dataSplited.Length > 4)
                        {
                            var startY = dataSplited[4];
                        }
                        if (dataSplited.Length > 5)
                        {
                            var endX = dataSplited[5];
                        }
                        if (dataSplited.Length > 6)
                        {
                            var endY = dataSplited[6];
                        }
                        Application.Current.Dispatcher.Invoke(new Action(() =>
                        {
                            lblErreur.Content = lineSplited[0];
                            lblRxBytes.Content = serialdata.Length.ToString();
                        }));
                        //We fire the event to the parent so the data can be retrieved
                        if (SerialDataReceivedEvent != null)
                        {
                            SerialData.Add(lineSplited[0]);
                            SerialDataReceivedEvent(this, null);
                        }
                    }
                }
            }
        }
        public Log log;
        public List<string> SerialData = new List<string>();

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
                string send = tbTX.Text /*+ '\r'*/ + '\n';
                byte[] bytes = Encoding.ASCII.GetBytes(send);
                portSerie.Write(bytes, 0, bytes.Length);
            }
        }

        private void btTxClear_Click(object sender, RoutedEventArgs e)
        {
            tbTX.Clear();
        }

        private void btRxUpdate_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Dispatcher.Invoke(new Action(() => { AnalyseSerialData(tbRX.Text); }));
        }

        private void btRxClear_Click(object sender, RoutedEventArgs e)
        {
            tbRX.Clear();
        }
    }
}
