using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO.Ports;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LidarLD06
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {

        #region INotifyPropertyChanged members
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

        private SerialPort portSerie = new SerialPort();
        private const int LENGTH = 25;

        ucVertex[] vertexList = new ucVertex[LENGTH];
        ucRadarItem[] radarList = new ucRadarItem[LENGTH];

        public MainWindow()
        {
            DataContext = this;
            InitializeComponent();

            for (int i = 0; i < vertexList.Length; i++)
            {
                vertexList[i] = new ucVertex();
                vertexList[i].ID = i;
                myCanvas.Children.Add(vertexList[i]);
                vertexList[i].Visibility = Visibility.Collapsed;
            }

            for (int i = 0; i < radarList.Length; i++)
            {
                radarList[i] = new ucRadarItem();
                myCanvas.Children.Add(radarList[i]);
                radarList[i].Visibility = Visibility.Collapsed;
            }
            color[0] = System.Windows.Media.Brushes.Blue;
            color[1] = System.Windows.Media.Brushes.Green;
            color[2] = System.Windows.Media.Brushes.Yellow;
            color[3] = System.Windows.Media.Brushes.Red;
            color[4] = System.Windows.Media.Brushes.Black;
            color[5] = System.Windows.Media.Brushes.Azure;
            color[6] = System.Windows.Media.Brushes.Violet;
            color[7] = System.Windows.Media.Brushes.YellowGreen;
            color[8] = System.Windows.Media.Brushes.Tomato;
            color[9] = System.Windows.Media.Brushes.LightGray;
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

        private void cbSerialPort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbSerialPort.SelectedItem != null)
            {
                btSerialOpen.IsEnabled = true;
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
                    portSerie.PortName = (string)cbSerialPort.SelectedValue;
                    portSerie.BaudRate = (int)cbSerialBaudRate.SelectedValue;
                    portSerie.Parity = Parity.None;
                    portSerie.DataBits = 8;
                    portSerie.StopBits = StopBits.One;
                    portSerie.Handshake = Handshake.None;
                    portSerie.Close();
                    portSerie.Open();
                    this.portSerie.DataReceived += new SerialDataReceivedEventHandler(SerialDataReceived);
                    btSerialClose.IsEnabled = true;
                    btSerialOpen.IsEnabled = false;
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
            btSerialOpen.IsEnabled = true;
            btSerialClose.IsEnabled = false;
        }
        private string data_received = "";
        private char[] delimiters = { ':', '|', ';' };
        System.Windows.Media.Brush[] color = new System.Windows.Media.Brush[10];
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
                    String[] dataSplit = data_received.Split('\n');
                    data_received = data_received.Substring(dataSplit[0].Length + 1);
                    if (dataSplit[0].Length > 1)
                    {
                        Application.Current.Dispatcher.Invoke(new Action(() =>
                        {
                            lbConsole.Items.Add(dataSplit[0]);
                            if (lbConsole.Items.Count > 35)
                            {
                                lbConsole.Items.RemoveAt(0);
                            }
                        }));
                        dataSplit[0] = dataSplit[0].Remove(dataSplit[0].Length - 1, 1);

                        if (dataSplit[0].StartsWith('>'))
                        {
                            String[] data = dataSplit[0].Split(delimiters);

                            if (data[0] == ">obs")
                            {
                                int x, y;
                                int.TryParse(data[1], out x);
                                int.TryParse(data[2], out y);
                                Application.Current.Dispatcher.Invoke(new Action(() =>
                                {
                                    vertexList[0].Xpixel = 500 + x;
                                    vertexList[0].Ypixel = 500 + y;
                                    vertexList[0].Visibility = Visibility.Visible;
                                }));
                            }
                            if (data[0] == ">points")
                            {
                                Application.Current.Dispatcher.Invoke(new Action(() =>
                                {
                                    int r = 0;
                                    int angle, distance = 0;
                                    for (int i = 1; i < data.Length - 1; i += 2)
                                    {
                                        int.TryParse(data[i], out angle);
                                        int.TryParse(data[i + 1], out distance);
                                        radarList[r].Angle = angle / 100;
                                        radarList[r].Distance = distance;
                                        radarList[r++].Visibility = Visibility.Visible;
                                    }
                                }));

                            }
                        }
                    }
                }
            }
        }
    }
}
