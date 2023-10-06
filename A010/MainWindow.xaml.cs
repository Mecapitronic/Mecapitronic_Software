using HelixToolkit.Wpf;
using ScatterPlotDemo;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO.Ports;
using System.Linq;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace A010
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

        private readonly int length = 625;

        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;

            Data = Enumerable.Range(0, length).Select(i => new Point3D(i, i, i)).ToArray();
            Values = Enumerable.Range(0, Data.Length).Select(i => (double)(i)/ Data.Length).ToArray();

            UpdateModel();
        }

        public Point3D[] Data { get; set; }

        public double[] Values { get; set; }

        public Model3DGroup Lights
        {
            get
            {
                var group = new Model3DGroup();
                group.Children.Add(new AmbientLight(Colors.White));
                return group;
            }
        }

        public Brush SurfaceBrush
        {
            get
            {
                // return BrushHelper.CreateGradientBrush(Colors.White, Colors.Blue);
                return GradientBrushes.RainbowStripes;
                // return GradientBrushes.BlueWhiteRed;
            }
        }

        private void UpdateModel()
        {

            //Data.Append(new Point3D(RandomNumberGenerator.GetInt32(Data.Length), RandomNumberGenerator.GetInt32(Data.Length), RandomNumberGenerator.GetInt32(Data.Length)));

            //var rnd = new Random();
            //this.Values = Data.Select(d => rnd.NextDouble()).ToArray();

            OnPropertyChanged("Data");
            OnPropertyChanged("Values");
            OnPropertyChanged("SurfaceBrush");
        }

        private void FileExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private SerialPort portSerie = new SerialPort();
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

        private void btSerialClear_Click(object sender, RoutedEventArgs e)
        {
            lbConsole.Items.Clear();
            for (int i = 0; i < Data.Length; i++)
            {
                Data[i].X = RandomNumberGenerator.GetInt32(Data.Length);
                Data[i].Y = RandomNumberGenerator.GetInt32(Data.Length);
                Data[i].Z = RandomNumberGenerator.GetInt32(Data.Length);
            }
            //Values = Enumerable.Range(0, Data.Length).Select(i => (Data[i].X* Data[i].X + Data[i].Y * Data[i].Y+ Data[i].Z * Data[i].Z)/(3* Data.Length* Data.Length)).ToArray();
            UpdateModel();
        }

        private string data_received = "";
        private char[] delimiters = { ':', '|', ';' };
        int lastnum1 = 0;
        int lastnum2 = 0;
        System.Windows.Media.Brush[] color = new System.Windows.Media.Brush[10];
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
                    if (dataSplited[0].Length > 1)
                    {
                        Application.Current.Dispatcher.Invoke(new Action(() =>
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

                            if (data[0] == ">p" && data.Length==5)
                            {
                                Application.Current.Dispatcher.Invoke(new Action(() =>
                                {
                                    /*int r = 0;
                                    double angle, distance = 0;
                                    for (int i = 1; i < data.Length - 1; i += 2)
                                    {
                                        double.TryParse(data[i], out angle);
                                        double.TryParse(data[i + 1], out distance);
                                    }*/
                                    int num = 0;
                                    double x, y, z=0;
                                    int.TryParse(data[1], out num);
                                    double.TryParse(data[2], out x);
                                    double.TryParse(data[3], out y);
                                    double.TryParse(data[4], out z);
                                    Data[num].X = x;
                                    Data[num].Y = y;
                                    Data[num].Z = z;
                                }));

                            }
                        }
                    }
                }
            }
        }
    }
}