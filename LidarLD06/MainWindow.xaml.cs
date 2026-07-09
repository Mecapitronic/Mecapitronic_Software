using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Reflection.Metadata;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace LidarLD06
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

        private SerialPort portSerie = new SerialPort();
        private const int LENGTH = 26;
        private Boolean IsOpen = false;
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
                    IsOpen = true;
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
            IsOpen = false;
            portSerie.Close();
            data_received = "";
            btSerialOpen.IsEnabled = true;
            btSerialClose.IsEnabled = false;
        }

        private void btSerialClear_Click(object sender, RoutedEventArgs e)
        {
            lbConsole.Items.Clear();
            foreach (var item in vertexList)
            {
                item.Visibility = Visibility.Collapsed;
                item.Xpixel = 0;
                item.Ypixel = 0;
                item.Xrobot = 1000;
                item.Yrobot = 1000;
            }
            foreach (var item in radarList)
            {
                item.Visibility = Visibility.Collapsed;
                item.Angle = 0;
                item.Distance = 0;
            }
        }

        private string data_received = "";
        private char[] delimiters = { ':', '|' , ';'};
        int lastnum1 = 0;
        int lastnum2 = 0;
        System.Windows.Media.Brush[] color = new System.Windows.Media.Brush[10];
        private void SerialDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (portSerie.IsOpen && IsOpen)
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
                        Application.Current?.Dispatcher.Invoke(new Action(() =>
                        {
                            lbConsole.Items.Add(dataSplited[0]);
                            if (lbConsole.Items.Count > 250)
                            {
                                lbConsole.Items.RemoveAt(0);
                            }
                        }));
                        dataSplited[0] = dataSplited[0].Remove(dataSplited[0].Length - 1, 1);

                        if (dataSplited[0].StartsWith('>'))
                        {
                            String[] data = dataSplited[0].Split(delimiters);

                            if (data[0].StartsWith(">obs"))
                            {
                                int num = 0;
                                double x, y;
                                int.TryParse(data[0].Remove(0, 4), out num);
                                double.TryParse(data[1], out x);
                                double.TryParse(data[2], out y);
                                Application.Current?.Dispatcher.Invoke(new Action(() =>
                                {
                                    vertexList[num].Xpixel = x;
                                    vertexList[num].Ypixel = y;
                                    vertexList[num].Visibility = Visibility.Visible;
                                }));
                            }
                            if (data[0] == ">points")
                            {
                                Application.Current?.Dispatcher.Invoke(new Action(() =>
                                {
                                    int r = 0;
                                    double angle, distance = 0;
                                    for (int i = 1; i < data.Length - 1; i += 2)
                                    {
                                        double.TryParse(data[i], out angle);
                                        double.TryParse(data[i + 1], out distance);
                                        radarList[r].Angle = angle / 100;
                                        radarList[r].Distance = distance / 4;
                                        radarList[r++].Visibility = Visibility.Visible;
                                    }
                                }));

                            }
                            if (data[0] == ">robot")
                            {
                                int x, y;
                                int.TryParse(data[1], out x);
                                int.TryParse(data[2], out y);
                                Application.Current?.Dispatcher.Invoke(new Action(() =>
                                {
                                    foreach (var item in vertexList)
                                    {
                                        item.Xrobot = x;
                                        item.Yrobot = y;
                                    }
                                }));
                            }
                            /*
                            if (data.Length == 4)
                            {
                                int i = 0;
                                int num = 0;
                                float angle = 0;
                                int dist = 0;
                                int conf = 0;
                                int.TryParse(data[i++], out num);
                                float.TryParse(data[i++].Replace('.', ','), out angle);
                                int.TryParse(data[i++], out dist);
                                int.TryParse(data[i++], out conf);

                                angle /= 100f;
                                angle = 360 - angle;
                                Application.Current?.Dispatcher.Invoke(new Action(() =>
                                {
                                    if (num == 0)
                                    {
                                        for (int j = 0; j < radarList.Length; j++)
                                        {
                                            if (radarList[j].Distance == 0 && radarList[j].Angle == 0) break;
                                            radarList[j].Angle = 0;
                                            radarList[j].Distance = 0;
                                            //radarList[j].Visibility = Visibility.Collapsed;
                                        }
                                    }
                                    radarList[num].Angle = angle;
                                    radarList[num].Distance = dist;
                                    radarList[num].Visibility = Visibility.Visible;
                                    lastnum1 = num;
                                }));

                            }
                            else if (data.Length == 3)
                            {
                                int i = 0;
                                int num = 0;
                                float x, y = 0;
                                int.TryParse(data[i++], out num);
                                float.TryParse(data[i++].Replace('.', ','), out x);
                                float.TryParse(data[i++].Replace('.', ','), out y);
                                Application.Current?.Dispatcher.Invoke(new Action(() =>
                                {
                                    if (num == 0)
                                    {
                                        for (int j = 0; j < vertexList.Length; j++)
                                        {
                                            if (vertexList[j].Xpixel == 0 && vertexList[j].Ypixel == 0) break;
                                            vertexList[j].Xpixel = 0;
                                            vertexList[j].Ypixel = 0;
                                            //vertexList[j].Visibility = Visibility.Collapsed;
                                        }
                                    }
                                    vertexList[num].Xpixel = 500 + x;
                                    vertexList[num].Ypixel = 500 + y;
                                    vertexList[num].Visibility = Visibility.Visible;
                                    lastnum2 = num;

                                }));
                            }
                            */
                        }
                    }
                }
            }
        }
    }
}
