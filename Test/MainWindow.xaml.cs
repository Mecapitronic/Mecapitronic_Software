using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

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

        private SerialPort portSerie = new SerialPort();
        private const int LENGTH = 50;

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
                vertexList[i].Visibility = Visibility.Visible;
            }

            for (int i = 0; i < radarList.Length; i++)
            {
                radarList[i] = new ucRadarItem();
                myCanvas.Children.Add(radarList[i]);
                radarList[i].Visibility = Visibility.Visible;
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
        }
        private string data_received = "";
        int counter = 0;
        int counter2 = 0;
        float last = 0;
        int lastnum = 0;
        int counter3 = 0;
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
                    String[] dataSplited = data_received.Split('\n');
                    data_received = data_received.Substring(dataSplited[0].Length + 1);
                    if (dataSplited[0].Length > 1)
                    {
                        dataSplited[0] = dataSplited[0].Remove(dataSplited[0].Length - 1, 1);

                        if (dataSplited[0].Contains(';'))
                        {
                            String[] data = dataSplited[0].Split(';');
                            if (data.Length >= 6)
                            {
                                int i = 0;
                                int num = 0;
                                float angle = 0;
                                int dist = 0;
                                int conf = 0;
                                float x, y = 0;
                                float.TryParse(data[i++].Replace('.', ','), out angle);
                                int.TryParse(data[i++], out dist);
                                int.TryParse(data[i++], out conf);
                                int.TryParse(data[i++], out num);
                                float.TryParse(data[i++].Replace('.', ','), out x);
                                float.TryParse(data[i++].Replace('.', ','), out y);

                                angle /= 100f;
                                Application.Current.Dispatcher.Invoke(new Action(() =>
                                {          
                                    if(num==0)
                                    {
                                        for (int j = 0; j < lastnum*2; j++)
                                        {

                                            radarList[j].Angle = 0;
                                            radarList[j].Distance = 0;
                                            vertexList[j].Xpixel =0;
                                            vertexList[j].Ypixel = 0;
                                        }
                                    }
                                    radarList[num].Angle = (int)angle;
                                    radarList[num].Distance = dist;
                                    if (Math.Abs(last - angle) > 12)
                                    {
                                        counter3++;
                                        if (counter3 >= color.Length)
                                        { counter3 = 0; }
                                    }
                                    radarList[num].Color = color[counter3];
                                    last = angle;
                                    vertexList[num].Xpixel = x + 500;
                                    vertexList[num].Ypixel = y + 500;
                                }));

                                counter++;
                                if (counter >= radarList.Length)
                                { counter = 0; }

                                counter2++;
                                if (counter2 >= vertexList.Length)
                                { counter2 = 0; }
                                lastnum = num;
                            }
                        }
                    }
                }
            }
        }
    }
}
