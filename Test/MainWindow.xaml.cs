using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO.Ports;
using System.Windows;

namespace Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {

        #region INotifyPropertyChanged members
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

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

        private SerialPort portSerie = new SerialPort();

        public MainWindow()
        {
            for (int i = 0; i < 360; i++)
            {
                Lidar.Add(new PolarPoint(0, i));
                //Déclaration du DataContext
                DataContext = this;
            }
            InitializeComponent();
        }

        private void btSerialOpen_Click(object sender, RoutedEventArgs e)
        {
            if (!portSerie.IsOpen)
            {
                try
                {
                    portSerie.PortName = "COM14";
                    portSerie.BaudRate = (int)cbSerialBaudRate.SelectedValue;
                    portSerie.Parity = Parity.None;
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
            }
            else
            {
                MessageBox.Show("4 : " + "SerialPort is already opened !");
            }
        }
        private void btSerialClose_Click(object sender, RoutedEventArgs e)
        {
            portSerie.Close();
        }
        private string data_received = "";
        private ObservableCollection<PolarPoint> mlidar = new ObservableCollection<PolarPoint>();
        public ObservableCollection<PolarPoint> Lidar
        {
            get { return mlidar; }
            set
            {
                mlidar = value;
                OnPropertyChanged("Lidar");
            }
        }
        private void SerialDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (portSerie.IsOpen)
            {
                int btr = portSerie.BytesToRead;
                string buffer = portSerie.ReadExisting();

                data_received += buffer.ToString();
                while (data_received.Contains('\n'))
                {
                    String[] dataSplited = data_received.Split('\n');
                    data_received = data_received.Substring(dataSplited[0].Length + 1);
                    if (dataSplited[0].Length > 0 && dataSplited[0].Length < 10)
                    {
                        if (dataSplited[0].Contains(';'))
                        {
                            String[] data = dataSplited[0].Split(';');
                            int angle = 0;
                            int dist = 0;
                            int.TryParse(data[0], out angle);
                            int.TryParse(data[1], out dist);
                            if (angle >= 0 && angle < 360)// && dist>0 && dist<1500)
                            {
                                Lidar[angle].Radius = dist;
                                //OnPropertyChanged("Lidar");
                            }
                        }
                    }
                }
                OnPropertyChanged("Lidar");
            }
        }

    }
}
