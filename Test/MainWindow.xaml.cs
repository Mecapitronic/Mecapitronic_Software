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
                Lidar.Add(new PolarPoint(0, 0));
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
                    portSerie.PortName = tbPort.Text;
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
            data_received = "";
            for (int i = 0; i < Lidar.Count; i++)
            {
                Lidar[i].Radius = 0;
                OnPropertyChanged("Lidar");
            }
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
        int counter = 0;
        private void SerialDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (portSerie.IsOpen)
            {
                int btr = portSerie.BytesToRead;
                string buffer = portSerie.ReadExisting();

                data_received += buffer.ToString();
                string txt = data_received.ReplaceLineEndings();
                while (data_received.Contains('\n'))
                {
                    String[] dataSplited = data_received.Split('\n');
                    data_received = data_received.Substring(dataSplited[0].Length + 1);
                    if (dataSplited[0].Length > 1)
                    {
                        dataSplited[0] = dataSplited[0].Remove(dataSplited[0].Length - 1, 1);

                        if (dataSplited[0].Contains(';'))
                        {
                            String[] data = dataSplited[0].Split(';');
                            if (data.Length == 5)
                            {
                                int i = 0;
                                int num = 0;
                                float angle = 0;
                                int dist = 0;
                                int conf = 0;
                                float x, y = 0;
                                //int.TryParse(data[i++], out num);
                                float.TryParse(data[i++].Replace('.', ','), out angle);
                                int.TryParse(data[i++], out dist);
                                int.TryParse(data[i++], out conf);
                                float.TryParse(data[i++].Replace('.', ','), out x);
                                float.TryParse(data[i++].Replace('.', ','), out y);

                                angle /= 100f;
                                Lidar[counter].AngleDeg = angle;
                                Lidar[counter].Radius = dist;
                                OnPropertyChanged("Lidar");
                                counter++;
                                if (counter >= Lidar.Count)
                                { counter = 0; }
                                }
                                }
                                }
                            }
                        }
                    }
                    OnPropertyChanged("Lidar");
                }
            }
        }

    }
}
