using MecaSim.Classes;
using MecaSim.UserControls;
using System;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace MecaSim
{
    /// <summary>
    /// Logique d'interaction pour MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        /// <summary>
        /// Déclaration du LogManager
        /// </summary>
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public MainWindow()
        {
            log.Info("Info : Lancement de MecaSim");
            log.Debug("Debug : Lancement de MecaSim");
            log.Warn("Warn : Lancement de MecaSim");
            log.Error("Error : Lancement de MecaSim");
            InitializeComponent();
            FwInterface.DataContext = this;
            Map.DataContext = this;
            Robot.DataContext = this;
            SerialCom.DataContext = this;

            DispatcherTimer timerUARTSimulation = new DispatcherTimer();
            timerUARTSimulation.Interval = TimeSpan.FromMilliseconds(40); //40ms = 25fps
            timerUARTSimulation.Tick += timerUARTSimulation_Tick;
            timerUARTSimulation.Start();

            for (int i = 0; i < vertexList.Length; i++)
            {
                vertexList[i] = new ucVertex();
                vertexList[i].ID = i;
                Map.Children.Add(vertexList[i]);
                vertexList[i].MapPixelHeight = (int)Map.Height;
                vertexList[i].Visibility = Visibility.Collapsed;
                vertexList[i].MouseEnter += new MouseEventHandler(OnMouseEnterVertex);
            }
            for (int i = 0; i < circleList.Length; i++)
            {
                circleList[i] = new ucCircle();
                circleList[i].ID = i;
                Map.Children.Add(circleList[i]);
                circleList[i].MapPixelHeight = (int)Map.Height;
                circleList[i].Visibility = Visibility.Collapsed;
                circleList[i].MouseEnter += new MouseEventHandler(OnMouseEnterVertex);
            }
        }

        private void Map_MouseMove(object sender, MouseEventArgs e)
        {
            textBox_Mouse.Text = String.Format("X: {0}" + System.Environment.NewLine + "Y: {1}", pixel2mm((int)e.GetPosition(Map).X), pixel2mm((int)(Map.Height - e.GetPosition(Map).Y)));
        }

        public int pixel2mm(int pixel)
        {
            double _tmp = pixel;
            _tmp = _tmp * 3000 / Map.Height;
            return (int)_tmp;
        }

        public int mm2pixel(int mm)
        {
            double _tmp = mm * Map.Height / 3000;
            return (int)_tmp;
        }

        private void SerialCom_SerialDataReceivedEvent(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            ucSerialCom? sc = sender as ucSerialCom;
            if (sc != null && sc.SerialData.Capacity > 0)
            {
                String[] dataSplited = sc.SerialData[0].Split(';');
                sc.SerialData.RemoveAt(0);

                if (dataSplited.Length > 0)
                {
                    int var_out;
                    if (int.TryParse(dataSplited[0], out var_out))
                    {
                        Application.Current.Dispatcher.Invoke(new Action(() => { Robot.Xmm = var_out; }));
                    }
                }
                if (dataSplited.Length > 1)
                {
                    int var_out;
                    if (int.TryParse(dataSplited[1], out var_out))
                    {
                        Application.Current.Dispatcher.Invoke(new Action(() => { Robot.Ymm = var_out; }));
                    }
                }
                if (dataSplited.Length > 2)
                {
                    double var_out;
                    if (double.TryParse(dataSplited[2], out var_out))
                    {
                        Application.Current.Dispatcher.Invoke(new Action(() => { Robot.Angle = var_out; }));
                    }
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
            }
        }

        string[] messageUart = new string[100];
        int indexLecture = 0;
        private void timerUARTSimulation_Tick(object sender, EventArgs e)
        {
            if (FwInterface.threadIsRunning)
            {
                while (indexLecture != FirmwareRobot.IndexUart())
                {
                    StringBuilder message = new StringBuilder(128);
                    FirmwareRobot.MessageUart(indexLecture++, message);
                    SerialCom.AnalyseSerialData(message.ToString());
                    if (indexLecture >= 100)
                        indexLecture = 0;
                };
            }
            else
            {
                indexLecture = 0;
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            FwInterface.StopFirmwareRobot();
        }


        ucVertex[] vertexList = new ucVertex[32];
        ucCircle[] circleList = new ucCircle[24];
        private void VisiGraph_Checked(object sender, RoutedEventArgs e)
        {
            FirmwareRobot.InitMap();

            int i = 0;
            foreach (var vertex in vertexList)
            {
                vertex.Xmm = FirmwareRobot.GetVertex(i).point.x;
                vertex.Ymm = FirmwareRobot.GetVertex(i).point.y;
                i++;
                if (vertex.Xmm > 0 && vertex.Ymm > 0)
                {
                    vertex.Visibility = Visibility.Visible;
                }
                else
                {
                    vertex.Visibility = Visibility.Collapsed;
                }
            }
            i = 0;
            foreach (var circle in circleList)
            {
                circle.Xmm = FirmwareRobot.GetCircle(i).p.x;
                circle.Ymm = FirmwareRobot.GetCircle(i).p.y;
                circle.Radius = FirmwareRobot.GetCircle(i).r;
                i++;
                if (circle.Xmm > 0 && circle.Ymm > 0 && circle.Radius > 0)
                {
                    circle.Visibility = Visibility.Visible;
                }
                else
                {
                    circle.Visibility = Visibility.Collapsed;
                }
            }
        }

        private void VisiGraph_Unchecked(object sender, RoutedEventArgs e)
        {
            foreach (var vertex in vertexList)
            {
                vertex.Visibility = Visibility.Collapsed;
            }
            foreach (var circle in circleList)
            {
                circle.Visibility = Visibility.Collapsed;
            }
        }

        private void OnMouseEnterVertex(object sender, MouseEventArgs e)
        {
            if (sender.GetType() == typeof(ucVertex))
            {
                ucVertex vertex = (ucVertex)sender;
                if (vertex != null) { test.Content = "Vertex : " + vertex.ID.ToString(); }
            }
            if (sender.GetType() == typeof(ucCircle))
            {
                ucCircle circle = (ucCircle)sender;
                if (circle != null) { test.Content = "Circle : " + circle.ID.ToString(); }
            }
        }

        #region ToolBar
        private void btOpenLog_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btDeleteLog_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btRecordLog_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btStartLog_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btStopLog_Click(object sender, RoutedEventArgs e)
        {

        }
        #endregion

        private void sliderLog_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            textLog.Content = "Log : " + sliderLog.Value.ToString();
        }
    }
}
