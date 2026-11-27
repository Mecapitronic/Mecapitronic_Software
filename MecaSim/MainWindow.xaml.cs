using MecaSim.Classes;
using MecaSim.Strategy;
using MecaSim.UserControls;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace MecaSim
{
    /// <summary>
    /// Logique d'interaction pour MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer timerLogRecorder;
        private AsynchronousServer server;
        DispatcherTimer FakeRobotTimer;

        private MySettings Settings = MySettings.Read();

        public MainWindow()
        {
            if (System.Windows.SystemParameters.WorkArea.Bottom > 1400)
                GlobalFunctions.ChangeMapSize(1200, 1800);
            else if (System.Windows.SystemParameters.WorkArea.Bottom > 1000)
                GlobalFunctions.ChangeMapSize(800, 1200);
            else if (System.Windows.SystemParameters.WorkArea.Bottom > 800)
                GlobalFunctions.ChangeMapSize(600, 900);
            InitializeComponent();
            FwInterface.DataContext = this;
            Map.DataContext = this;
            Robot.DataContext = this;
            SerialComRobot.DataContext = this;
            SocketComEsp32Lidar.DataContext = this;
            //SerialComEsp32Lidar.DataContext = this;
            DataContext = this;

            LogRecorder.Initialisation();
            timerLogRecorder = new DispatcherTimer();
            timerLogRecorder.Interval = TimeSpan.FromMilliseconds(50); //40ms = 25fps
            timerLogRecorder.Tick += TimerLogRecorder_Tick;
            
            FakeRobotTimer = new DispatcherTimer();
            FakeRobotTimer.Interval = TimeSpan.FromMilliseconds(100);
            FakeRobotTimer.Tick += FakeRobotTimer_Tick;


            for (int i = 0; i < vertexList.Length; i++)
            {
                vertexList[i] = new ucVertex();
                vertexList[i].ID = i;
                vertexList[i].Name = "Vertex" + i;
                vertexList[i].ZIndex = 5;
                Map.Children.Add(vertexList[i]);
                vertexList[i].Xmm = 0;
                vertexList[i].Ymm = 0;
                vertexList[i].Visibility = Visibility.Collapsed;
                vertexList[i].MouseLeftButtonDown += new MouseButtonEventHandler(MapObjectMouseLeftButtonDown);
                vertexList[i].MouseRightButtonDown += new MouseButtonEventHandler(MapObjectMouseRightButtonDown);
            }
            for (int i = 0; i < circleList.Length; i++)
            {
                circleList[i] = new ucCircle();
                circleList[i].ID = i;
                //circleList[i].BackGround = Brushes.Green;
                circleList[i].Name = "Circle" + i;
                vertexList[i].ZIndex = 3;
                Map.Children.Add(circleList[i]);
                circleList[i].Radius = 1;
                circleList[i].Xmm = 0;
                circleList[i].Ymm = 0;
                circleList[i].Visibility = Visibility.Collapsed;
                circleList[i].MouseLeftButtonDown += new MouseButtonEventHandler(MapObjectMouseLeftButtonDown);
            }
            for (int i = 0; i < segmentList.Length; i++)
            {
                segmentList[i] = new ucSegment();
                segmentList[i].ID = i;
                segmentList[i].Color = Brushes.Red;
                segmentList[i].Name = "Segment" + i;
                Map.Children.Add(segmentList[i]);
                segmentList[i].Height = Map.Height;
                segmentList[i].Width = Map.Width;
                segmentList[i].X1mm = segmentList[i].Y1mm = segmentList[i].X2mm = segmentList[i].Y2mm = 0;
                segmentList[i].Visibility = Visibility.Collapsed;
                segmentList[i].MouseLeftButtonDown += new MouseButtonEventHandler(MapObjectMouseLeftButtonDown);
            }
            for (int i = 0; i < adjacencySegmentList.Length; i++)
            {
                adjacencySegmentList[i] = new ucSegment();
                adjacencySegmentList[i].ID = i;
                adjacencySegmentList[i].Color = Brushes.White;
                adjacencySegmentList[i].Name = "AdjacencySegment" + i;
                Map.Children.Add(adjacencySegmentList[i]);
                adjacencySegmentList[i].Height = Map.Height;
                adjacencySegmentList[i].Width = Map.Width;
                adjacencySegmentList[i].X1mm = adjacencySegmentList[i].Y1mm = adjacencySegmentList[i].X2mm = adjacencySegmentList[i].Y2mm = 0;
                adjacencySegmentList[i].Visibility = Visibility.Collapsed;
            }
            for (int i = 0; i < obstacleListRobot.Length; i++)
            {
                obstacleListRobot[i] = new ucCircle();
                obstacleListRobot[i].ID = i;
                obstacleListRobot[i].BackGround = Brushes.Black;
                obstacleListRobot[i].Name = "ObstacleRobot" + i;
                Map.Children.Add(obstacleListRobot[i]);
                obstacleListRobot[i].Visibility = Visibility.Collapsed;
            }
            for (int i = 0; i < obstacleListLidar.Length; i++)
            {
                obstacleListLidar[i] = new ucCircle();
                obstacleListLidar[i].ID = i;
                obstacleListLidar[i].BackGround = Brushes.Blue;
                obstacleListLidar[i].Name = "ObstacleLidar" + i;
                Map.Children.Add(obstacleListLidar[i]);
                obstacleListLidar[i].Visibility = Visibility.Collapsed;
            }
            server = new AsynchronousServer(findIP());
            server.MySocketEvent += Server_MySocketEvent;
        }

        private string findIP()
        {
            foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                Debug.WriteLine(ni.Name + " : " + ni.Description);
                if (ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211) // || ni.NetworkInterfaceType == NetworkInterfaceType.Ethernet)
                {
                    foreach (UnicastIPAddressInformation ip in ni.GetIPProperties().UnicastAddresses)
                    {
                        if (ip.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                        {
                            Debug.WriteLine("IP : " + ip.Address.ToString());
                            if (ip.Address.ToString().Contains("192.168."))
                            {
                                Debug.WriteLine("Found Server IP !");
                                return ip.Address.ToString();
                            }
                        }
                    }
                }
            }
            Debug.WriteLine("Server IP not founded, using 127.0.0.1 !");
            return "127.0.0.1";
        }

        [DllImport("iphlpapi.dll", ExactSpelling = true)]
        private static extern int SendARP(int DestIP, int SrcIP, [Out] byte[] pMacAddr, ref int PhyAddrLen);


        private void Server_MySocketEvent(object sender, MySocketEventArgs e)
        {
            Debug.WriteLine("I am connected to " + IPAddress.Parse(((IPEndPoint)e.Client.Client.RemoteEndPoint).Address.ToString()) + " on port number " + ((IPEndPoint)e.Client.Client.RemoteEndPoint).Port.ToString());

            try
            {
                IPAddress hostIPAddress = ((IPEndPoint)e.Client.Client.RemoteEndPoint).Address; // IPAddress.Parse("XXX.XXX.XXX.XX");
                byte[] ab = new byte[6];
                uint ipAddress = BitConverter.ToUInt32(hostIPAddress.GetAddressBytes(), 0);
                int len = ab.Length,
                    r = SendARP((int)ipAddress, 0, ab, ref len);
                Debug.WriteLine(BitConverter.ToString(ab, 0, 6));
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }

            if (((IPEndPoint)e.Client.Client.RemoteEndPoint).Address.ToString() == "192.168.137.101"
                || ((IPEndPoint)e.Client.Client.RemoteEndPoint).Address.ToString() == "192.168.43.101")
            {
                SocketComPAMI_1.NewClient(e.Client);
            }
            else if (((IPEndPoint)e.Client.Client.RemoteEndPoint).Address.ToString() == "192.168.137.102"
                || ((IPEndPoint)e.Client.Client.RemoteEndPoint).Address.ToString() == "192.168.43.102")
            {
                SocketComPAMI_2.NewClient(e.Client);
            }
            else if (((IPEndPoint)e.Client.Client.RemoteEndPoint).Address.ToString() == "192.168.137.103"
                || ((IPEndPoint)e.Client.Client.RemoteEndPoint).Address.ToString() == "192.168.43.103")
            {
                SocketComPAMI_3.NewClient(e.Client);
            }
            else if (((IPEndPoint)e.Client.Client.RemoteEndPoint).Address.ToString() == "192.168.137.104"
                || ((IPEndPoint)e.Client.Client.RemoteEndPoint).Address.ToString() == "192.168.43.104")
            {
                SocketComPAMI_4.NewClient(e.Client);
            }
            // Default ESP32 Adress : 192.168.137.110
            // Simulateur : 192.168.137.1
            // Mobile Access
            else if (((IPEndPoint)e.Client.Client.RemoteEndPoint).Address.ToString() == "192.168.137.110"
                || ((IPEndPoint)e.Client.Client.RemoteEndPoint).Address.ToString() == "192.168.43.110"
                )
            {
                //if ((bool)Esp32OmniSimulator.IsChecked == false)
                {
                    SocketComEsp32Omni.Stop();
                    SocketComEsp32Omni.NewClient(e.Client);
                }
            }
            else if (((IPEndPoint)e.Client.Client.RemoteEndPoint).Address.ToString() == "192.168.137.111"
                || ((IPEndPoint)e.Client.Client.RemoteEndPoint).Address.ToString() == "192.168.43.111")
            {
                SocketComEsp32Lidar.NewClient(e.Client);
                //LiDAR
            }
        }

        private void SocketComPAMI_1_MyEvent(object sender, MyEventArgs e)
        {
            FormatDataReceivedPAMI(e.Data, Pami_1);
        }
        private void SocketComPAMI_2_MyEvent(object sender, MyEventArgs e)
        {
            FormatDataReceivedPAMI(e.Data, Pami_2);
        }

        private void SocketComPAMI_3_MyEvent(object sender, MyEventArgs e)
        {
            FormatDataReceivedPAMI(e.Data, Pami_3);
        }

        private void SocketComPAMI_4_MyEvent(object sender, MyEventArgs e)
        {
            FormatDataReceivedPAMI(e.Data, Pami_4);
        }

        private void btServer_Click(object sender, RoutedEventArgs e)
        {
            if(server != null && !server.IsConnected)
            {
                server = new AsynchronousServer(findIP());
                server.MySocketEvent += Server_MySocketEvent;
            }
        }

        private void btClient_Click(object sender, RoutedEventArgs e)
        {
            SocketComPAMI_1.Stop();
            SocketComPAMI_2.Stop();
            SocketComPAMI_3.Stop();
            SocketComPAMI_4.Stop();
        }

        private void Map_MouseMove(object sender, MouseEventArgs e)
        {
            textBox_Mouse.Text = String.Format("Map Mouse : X= {0,-4}  Y= {1,-4}", pixel2mm((int)e.GetPosition(Map).X), pixel2mm((int)(Map.Height - e.GetPosition(Map).Y)));
        }

        Point mouseMap;
        private void Map_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            MenuItemRobotGoTo.Header = String.Format("Robot Go To X: {0} Y: {1}", pixel2mm((int)e.GetPosition(Map).X), pixel2mm((int)(Map.Height - e.GetPosition(Map).Y)));
            mouseMap.X = pixel2mm((int)e.GetPosition(Map).X);
            mouseMap.Y = pixel2mm((int)(Map.Height - e.GetPosition(Map).Y));
        }

        public int pixel2mm(int pixel)
        {
            double _tmp = pixel;
            _tmp = _tmp * 2000 / Map.Height;
            return (int)_tmp;
        }

        public int mm2pixel(int mm)
        {
            double _tmp = mm * Map.Height / 2000;
            return (int)_tmp;
        }

        private void SerialComEsp32Lidar_MyEvent(object sender, MyEventArgs e)
        {
            FormatDataReceivedEsp32Lidar(e.Data);
        }
        private void SocketComEsp32Lidar_MyEvent(object sender, MyEventArgs e)
        {
            FormatDataReceivedEsp32Lidar(e.Data);
        }

        private void SerialComRobot_MyEvent(object sender, MyEventArgs e)
        {
            FormatDataReceivedRobot(e.Data);
        }

        private void SocketComEsp32Omni_MyEvent(object sender, MyEventArgs e)
        {
            FormatDataReceivedEsp32Omni(e.Data);
        }

        private void FwInterface_UARTEvent(object sender, MyEventArgs e)
        {
            FormatDataReceivedRobot(e.Data);

            if (Robot != null)
            {
                if (SocketComEsp32Lidar.Connected)
                {
                    //RobotXYA:1500:1000:900
                    string toSend = "RobotXYA:";
                    toSend += ((int)(Robot.Xmm)).ToString();
                    toSend += ':';
                    toSend += ((int)(Robot.Ymm)).ToString();
                    toSend += ':';
                    toSend += ((int)(Robot.Angle * 100)).ToString();
                    toSend += '\n';
                    if (lastSend != toSend)
                    {
                        SocketComEsp32Lidar.Send(toSend);
                        lastSend = toSend;
                    }
                }
            }
        }

        private void FwInterface_UIEvent(object sender, MyEventArgs e)
        {
            int i = 0;
            foreach (var vertex in vertexList)
            {
                FirmwareRobot.t_vertex vertexR = FirmwareRobot.GetVertex(i);
                vertex.Xmm = vertexR.point.x;
                vertex.Ymm = vertexR.point.y;
                vertex.UpdateAdjacency(vertexR.adjacency);
                i++;
            }
            i = 0;
            foreach (var segment in adjacencySegmentList)
            {
                if (vertexList[0].IsAdjacentTo(i))
                {
                    segment.X1mm = vertexList[0].Xmm;
                    segment.Y1mm = vertexList[0].Ymm;
                    segment.X2mm = vertexList[i].Xmm;
                    segment.Y2mm = vertexList[i].Ymm;
                    segment.Visibility = Visibility.Visible;
                }
                else
                {
                    segment.Visibility = Visibility.Collapsed;
                }
                i++;
            }
            foreach (var obstacle in obstacleListRobot)
            {
                if (obstacle.Radius == 0 && obstacle.Visibility == Visibility.Visible)
                {
                    obstacle.Xmm = 0;
                    obstacle.Ymm = 0;
                    obstacle.Visibility = Visibility.Collapsed;
                }
            }

            if (Robot != null)
            {
                String toSend = "";
                if (Robot_2 != null & (bool)MenuItemFakeRobot2.IsChecked)
                {
                    double dist = Math.Sqrt((Robot_2.Xmm - Robot.Xmm) * (Robot_2.Xmm - Robot.Xmm) + (Robot_2.Ymm - Robot.Ymm) * (Robot_2.Ymm - Robot.Ymm));

                    double angle;
                    angle = Math.Atan2(Robot_2.Ymm - Robot.Ymm, Robot_2.Xmm - Robot.Xmm) * 180 / Math.PI;
                    angle -= Robot.Angle;

                    while (angle > 180) angle -= 360;
                    while (angle < -180) angle += 360;
                    toSend += "00" + ":" + ((int)Robot_2.Xmm).ToString() + ":" + ((int)Robot_2.Ymm).ToString() + '\n';
                }
                if (Robot_3 != null & (bool)MenuItemFakeRobot3.IsChecked)
                {
                    double dist = Math.Sqrt((Robot_3.Xmm - Robot.Xmm) * (Robot_3.Xmm - Robot.Xmm) + (Robot_3.Ymm - Robot.Ymm) * (Robot_3.Ymm - Robot.Ymm));

                    double angle;
                    angle = Math.Atan2(Robot_3.Ymm - Robot.Ymm, Robot_3.Xmm - Robot.Xmm) * 180 / Math.PI;
                    angle -= Robot.Angle;

                    while (angle > 180) angle -= 360;
                    while (angle < -180) angle += 360;
                    toSend += "01" + ":" + ((int)Robot_3.Xmm).ToString() + ":" + ((int)Robot_3.Ymm).ToString() + '\n';
                }

                if (FwInterface.threadIsRunning && toSend != "")
                {
                    StringBuilder txMessage = new StringBuilder(toSend);
                    //FirmwareRobot.SendUART2_str(txMessage);
                }
            }
        }

        private char separator_line = '\n';
        private char separator_data = ';';
        public void FormatDataReceivedRobot(string buffer)
        {
            buffer = buffer.Replace("\r", "");
            // Data frame :
            // [sync byte][data length byte][data bytes][checksum byte]
            // [data bytes] = X;Y;AngleDeg;StartX;StartY;EndX;EndY\n
            if (buffer != String.Empty)
            {
                while (buffer.Contains(separator_line))
                {
                    String[] lineSplited = buffer.Split(separator_line);
                    //+ 1 to include the '\n' to remove
                    buffer = buffer.Substring(lineSplited[0].Length + 1);
                    if (lineSplited[0] != string.Empty)
                    {
                        if (LogRecorder.Record)
                            LogRecorder.Write(lineSplited[0]);

                        String[] dataSplited = lineSplited[0].Split(separator_data);

                        if (dataSplited.Length > 0 && dataSplited[0] != "")
                        {
                            if (dataSplited[0] == "ACK")
                            {
                                //int var_ack;
                                //if (int.TryParse(dataSplited[1], out var_ack))
                                //{
                                Application.Current?.Dispatcher.Invoke(new Action(() => { FwInterface.lblCmdUart.Content = "Current UART CMD : " + dataSplited[1]; }));
                                break;
                                //}
                            }

                            int var_out;
                            if (int.TryParse(dataSplited[0], out var_out))
                            {
                                Application.Current?.Dispatcher.Invoke(new Action(() => { Robot.Xmm = var_out; }));
                            }
                        }
                        if (dataSplited.Length > 1 && dataSplited[1] != "")
                        {
                            int var_out;
                            if (int.TryParse(dataSplited[1], out var_out))
                            {
                                Application.Current?.Dispatcher.Invoke(new Action(() => { Robot.Ymm = var_out; }));
                            }
                        }
                        if (dataSplited.Length > 2 && dataSplited[2] != "")
                        {
                            double var_out;
                            if (double.TryParse(dataSplited[2], out var_out))
                            {
                                Application.Current?.Dispatcher.Invoke(new Action(() => { Robot.Angle = var_out; }));
                            }
                        }
                        if (dataSplited.Length > 3 && dataSplited[3] != "")
                        {
                            double var_out1, var_out2, var_out3;
                            String[] lidarSplited = dataSplited[3].Split(',');
                            if (lidarSplited.Length % 3 == 0)
                            {
                                for (int j = 0; j < lidarSplited.Length; j += 3)
                                {
                                    if (double.TryParse(lidarSplited[j + 2], out var_out3))
                                    {
                                        //No need to continue, Radius of obstacle is 0 because there is no obstacle
                                        if (var_out3 != 0)
                                        {
                                            if (double.TryParse(lidarSplited[j], out var_out1))
                                            {
                                                if (double.TryParse(lidarSplited[j + 1], out var_out2))
                                                {

                                                    Application.Current?.Dispatcher.Invoke(new Action(() =>
                                                    {
                                                        obstacleListRobot[j / 3].Radius = var_out3;

                                                        obstacleListRobot[j / 3].Xmm = (int)var_out1;
                                                        obstacleListRobot[j / 3].Ymm = (int)var_out2;
                                                        obstacleListRobot[j / 3].Radius = var_out3;
                                                        obstacleListRobot[j / 3].Visibility = Visibility.Visible;
                                                    }));
                                                    //addPoint(var_out1, var_out2);
                                                }
                                            }
                                        }
                                        else if (obstacleListRobot[j / 3].Visibility == Visibility.Visible)
                                        {
                                            Application.Current?.Dispatcher.Invoke(new Action(() =>
                                            {
                                                obstacleListRobot[j / 3].Visibility = Visibility.Collapsed;
                                            }));
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            Application.Current?.Dispatcher.Invoke(new Action(() =>
                            {
                                foreach (var item in obstacleListRobot)
                                {

                                    item.Visibility = Visibility.Collapsed;
                                }
                            }));
                        }/*
                        if (dataSplited.Length > 3 && dataSplited[3] != "")
                        {
                            double var_out1;
                            if (double.TryParse(dataSplited[3], out var_out1))
                            {
                                mecaPlot.addPoint("Position1", var_out1);
                            }
                        }
                        if (dataSplited.Length > 4 && dataSplited[4] != "")
                        {
                            double var_out1;
                            if (double.TryParse(dataSplited[4], out var_out1))
                            {
                                mecaPlot.addPoint("Vitesse1", var_out1);
                            }
                        }
                        if (dataSplited.Length > 5 && dataSplited[5] != "")
                        {
                            double var_out1;
                            if (double.TryParse(dataSplited[5], out var_out1))
                            {
                                mecaPlot.addPoint("Acceleration1", var_out1);
                            }
                        }
                        if (dataSplited.Length > 6 && dataSplited[6] != "")
                        {
                            double var_out1;
                            if (double.TryParse(dataSplited[6], out var_out1))
                            {
                                mecaPlot.addPoint("Position2", var_out1);
                            }

                        }
                        if (dataSplited.Length > 7 && dataSplited[7] != "")
                        {
                            double var_out1; if (double.TryParse(dataSplited[7], out var_out1))
                            { mecaPlot.addPoint("Vitesse2", var_out1); }
                        }
                        if (dataSplited.Length > 8 && dataSplited[8] != "")
                        {
                            double var_out1;

                            if (double.TryParse(dataSplited[8], out var_out1))
                            {
                                mecaPlot.addPoint("Acceleration2", var_out1);
                            }

                        }*/
                    }
                }
            }
        }

        // Used for reading Esp32Lidar datas
        public void FormatDataReceivedEsp32Lidar(string buffer)
        {
            buffer = buffer.Replace("\r", "");
            // Data frame :
            // [sync byte][data length byte][data bytes][checksum byte]
            // [data bytes] = X;Y;AngleDeg;StartX;StartY;EndX;EndY\n
            if (buffer != String.Empty)
            {
                while (buffer.Contains(separator_line))
                {
                    String[] lineSplited = buffer.Split(separator_line);
                    //+ 1 to include the '\n' to remove
                    buffer = buffer.Substring(lineSplited[0].Length + 1);

                    if (LogRecorder.Record)
                        LogRecorder.Write(lineSplited[0]);

                    string message = lineSplited[0];
                    if (lineSplited[0].StartsWith(">obs:"))
                    {
                        message = message.Replace(">obs:", "");
                        message = message.Replace("|xy", "");
                        message = message.Replace("\r", "");

                        String[] dataSplited = message.Split(':');
                        if (dataSplited.Length > 2)
                        {
                            double var_out1, var_out2;
                            int var_out3;

                            if (double.TryParse(dataSplited[0], out var_out1))
                            {
                                if (double.TryParse(dataSplited[1], out var_out2))
                                {
                                    if (int.TryParse(dataSplited[2], out var_out3))
                                    {
                                        Application.Current?.Dispatcher.Invoke(new Action(() =>
                                        {
                                            obstacleListLidar[var_out3].Radius = 20;
                                            obstacleListLidar[var_out3].Xmm = (int)var_out1;
                                            obstacleListLidar[var_out3].Ymm = (int)var_out2;
                                            obstacleListLidar[var_out3].Visibility = Visibility.Visible;
                                        }));
                                    }
                                }
                            }
                        }
                    }
                    if (lineSplited[0].StartsWith(">robot:") && !SerialComRobot.IsOpen)
                    {
                        message = message.Replace(">robot:", "");
                        message = message.Replace("|xy", "");
                        message = message.Replace("\r", "");

                        String[] dataSplited = message.Split(':');
                        if (dataSplited.Length > 1)
                        {
                            double var_out1, var_out2, var_out3;

                            if (double.TryParse(dataSplited[0], out var_out1))
                            {
                                if (double.TryParse(dataSplited[1], out var_out2))
                                {
                                    if (double.TryParse(dataSplited[2], out var_out3))
                                    {
                                        Application.Current?.Dispatcher.Invoke(new Action(() =>
                                        {
                                            Robot.Xmm = (int)var_out1;
                                            Robot.Ymm = (int)var_out2;
                                            Robot.Angle = (int)var_out3/100;
                                        }));
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        // Used for reading Esp32Lidar datas
        public void FormatDataReceivedEsp32Omni(string buffer)
        {
            buffer = buffer.Replace("\r", "");
            // Data frame :
            // [sync byte][data length byte][data bytes][checksum byte]
            // [data bytes] = X;Y;AngleDeg;StartX;StartY;EndX;EndY\n
            if (buffer != String.Empty)
            {
                while (buffer.Contains(separator_line))
                {
                    String[] lineSplited = buffer.Split(separator_line);
                    //+ 1 to include the '\n' to remove
                    buffer = buffer.Substring(lineSplited[0].Length + 1);

                    if (LogRecorder.Record)
                        LogRecorder.Write(lineSplited[0]);

                    string message = lineSplited[0];
                    if (lineSplited[0].StartsWith(">Position:"))
                    {
                        message = message.Replace(">Position:", "");
                        message = message.Replace("|xy", "");
                        message = message.Replace("\r", "");
                        message = message.Replace(".", ",");

                        String[] dataSplited = message.Split(':');
                        if (dataSplited.Length == 2)
                        {
                            double var_out1, var_out2;
                            if (double.TryParse(dataSplited[0], out var_out1))
                            {
                                if (double.TryParse(dataSplited[1], out var_out2))
                                {
                                    Application.Current?.Dispatcher.Invoke(new Action(() =>
                                    {
                                        Robot.Xmm = (int)var_out1;
                                        Robot.Ymm = (int)var_out2;
                                    }));
                                }
                            }
                        }
                    }
                    else if (lineSplited[0].StartsWith(">Orient:"))
                    {
                        message = message.Replace(">Orient:", "");
                        message = message.Replace("|xy", "");
                        message = message.Replace("\r", "");
                        message = message.Replace(".", ",");

                        String[] dataSplited = message.Split(':');
                        if (dataSplited.Length == 1)
                        {
                            double var_out1;

                            if (double.TryParse(dataSplited[0], out var_out1))
                            {
                                Application.Current?.Dispatcher.Invoke(new Action(() =>
                                {
                                    Robot.Angle = (int)var_out1;// / 100;
                                }));
                            }
                        }
                    }
                    else if (lineSplited[0].StartsWith(">Target:"))
                    {
                        message = message.Replace(">Target:", "");
                        message = message.Replace("|xy", "");
                        message = message.Replace("\r", "");
                        message = message.Replace(".", ",");

                        String[] dataSplited = message.Split(':');
                        if (dataSplited.Length == 2)
                        {
                            double var_out1, var_out2;
                            if (double.TryParse(dataSplited[0], out var_out1))
                            {
                                if (double.TryParse(dataSplited[1], out var_out2))
                                {
                                    Application.Current?.Dispatcher.Invoke(new Action(() =>
                                    {
                                        RobotTarget.Xmm = (int)var_out1;
                                        RobotTarget.Ymm = (int)var_out2;
                                    }));
                                }
                            }
                        }
                    }
                    else if (lineSplited[0].StartsWith(">TargetOrient:"))
                    {
                        message = message.Replace(">TargetOrient:", "");
                        message = message.Replace("|xy", "");
                        message = message.Replace("\r", "");
                        message = message.Replace(".", ",");

                        String[] dataSplited = message.Split(':');
                        if (dataSplited.Length == 1)
                        {
                            double var_out1;

                            if (double.TryParse(dataSplited[0], out var_out1))
                            {
                                Application.Current?.Dispatcher.Invoke(new Action(() =>
                                {
                                    RobotTarget.Angle = (int)var_out1;// / 100;
                                }));
                            }
                        }
                    }

                    else if (lineSplited[0].StartsWith("VertexList:"))
                    {
                        message = message.Replace("VertexList:", "");
                        message = message.Replace("|xy", "");
                        message = message.Replace("\r", "");
                        message = message.Replace(".", ",");
                        String[] dataSplited = message.Split(';');
                        Application.Current?.Dispatcher.Invoke(new Action(() =>
                                    {
                                        int i = 0;
                                        foreach (string s in dataSplited)
                                        {
                                            String[] dataSplited2 = s.Split(':');
                                            if (dataSplited2.Length == 3)
                                            {
                                                int var_out1, var_out2;
                                                ulong var_out3;
                                                if (int.TryParse(dataSplited2[0], out var_out1))
                                                {
                                                    if (int.TryParse(dataSplited2[1], out var_out2))
                                                    {
                                                        if (ulong.TryParse(dataSplited2[2], out var_out3))
                                                        {
                                                            vertexList[i].Xmm = var_out1;
                                                            vertexList[i].Ymm = var_out2;
                                                            vertexList[i].UpdateAdjacency(var_out3);
                                                            if ((bool)MenuItemVisibilityGraph.IsChecked)
                                                                vertexList[i].Visibility = Visibility.Visible;
                                                            i++;
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        if (i != 1)
                                        {
                                            for (int j = i; j < vertexList.Length; j++)
                                            {
                                                vertexList[j].Xmm = 0;
                                                vertexList[j].Ymm = 0;
                                                vertexList[j].Visibility = Visibility.Collapsed;
                                            }
                                        }
                                    }));
                    }

                    else if (lineSplited[0].StartsWith("SegmentList:"))
                    {
                        message = message.Replace("SegmentList:", "");
                        message = message.Replace("|xy", "");
                        message = message.Replace("\r", "");
                        message = message.Replace(".", ",");
                        String[] dataSplited = message.Split(';');
                        Application.Current?.Dispatcher.Invoke(new Action(() =>
                        {
                            int i = 0;
                            foreach (string s in dataSplited)
                            {
                                String[] dataSplited2 = s.Split(':');
                                if (dataSplited2.Length == 4)
                                {
                                    int var_out1, var_out2, var_out3, var_out4;
                                    if (int.TryParse(dataSplited2[0], out var_out1))
                                    {
                                        if (int.TryParse(dataSplited2[1], out var_out2))
                                        {
                                            if (int.TryParse(dataSplited2[2], out var_out3))
                                            {
                                                if (int.TryParse(dataSplited2[3], out var_out4))
                                                {
                                                    segmentList[i].X1mm = var_out1;
                                                    segmentList[i].Y1mm = var_out2;
                                                    segmentList[i].X2mm = var_out3;
                                                    segmentList[i].Y2mm = var_out4;
                                                    if ((bool)MenuItemVisibilityGraph.IsChecked)
                                                        segmentList[i].Visibility = Visibility.Visible;
                                                    i++;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            for (int j = i; j < segmentList.Length; j++)
                            {
                                segmentList[j].X1mm = 0;
                                segmentList[j].Y1mm = 0;
                                segmentList[j].X2mm = 0;
                                segmentList[j].Y2mm = 0;
                                segmentList[j].Visibility = Visibility.Collapsed;
                            }
                        }));
                    }

                    else if (lineSplited[0].StartsWith("CircleList:"))
                    {
                        message = message.Replace("CircleList:", "");
                        message = message.Replace("|xy", "");
                        message = message.Replace("\r", "");
                        message = message.Replace(".", ",");
                        String[] dataSplited = message.Split(';');
                        Application.Current?.Dispatcher.Invoke(new Action(() =>
                        {
                            int i = 0;
                            foreach (string s in dataSplited)
                            {
                                String[] dataSplited2 = s.Split(':');
                                if (dataSplited2.Length == 4)
                                {
                                    int var_out0, var_out1, var_out2;
                                    uint var_out3;
                                    if (int.TryParse(dataSplited2[0], out var_out0))
                                    {
                                        if (int.TryParse(dataSplited2[1], out var_out1))
                                        {
                                            if (int.TryParse(dataSplited2[2], out var_out2))
                                            {
                                                if (uint.TryParse(dataSplited2[3], out var_out3))
                                                {

                                                    if (var_out0 >= circleList.Length)
                                                        break;
                                                    circleList[var_out0].Radius = var_out3 + Robot.Marginmm + Robot.Radiusmm;
                                                    circleList[var_out0].Xmm = var_out1;
                                                    circleList[var_out0].Ymm = var_out2;
                                                    if ((bool)MenuItemVisibilityGraph.IsChecked)
                                                        circleList[i].Visibility = Visibility.Visible;
                                                    
                                                    if(i!=var_out0)
                                                    {
                                                        for (int j = i; j < var_out0; j++)
                                                        {
                                                            circleList[j].Xmm = 0;
                                                            circleList[j].Ymm = 0;
                                                            circleList[j].Radius = 0;
                                                            circleList[j].Visibility = Visibility.Collapsed;
                                                        }
                                                        i = var_out0;
                                                    }
                                                    i++;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }));
                    }

                    else if (lineSplited[0].StartsWith("ObstacleList:") || lineSplited[0].StartsWith(">ObsRob:"))
                    {
                        message = message.Replace("ObstacleList:", "");
                        message = message.Replace(">ObsRob:", "");
                        message = message.Replace("|xy", "");
                        message = message.Replace("\r", "");
                        message = message.Replace(".", ",");
                        String[] dataSplited = message.Split(';');
                        Application.Current?.Dispatcher.Invoke(new Action(() =>
                        {
                            int i = 0;
                            string textObs = "";
                            foreach (string s in dataSplited)
                            {
                                if (i >= obstacleListRobot.Length)
                                    break;
                                String[] dataSplited2 = s.Split(':');
                                if (dataSplited2.Length == 2 || dataSplited2.Length == 3)
                                {
                                    int var_out1, var_out2;
                                    uint var_out3;
                                    if (int.TryParse(dataSplited2[0], out var_out1))
                                    {
                                        if (int.TryParse(dataSplited2[1], out var_out2))
                                        {
                                            if (dataSplited2.Length == 3 && uint.TryParse(dataSplited2[2], out var_out3))
                                            {
                                                obstacleListRobot[i].Radius = var_out3 + Robot.Marginmm + Robot.Radiusmm;
                                            }
                                            else
                                            {
                                                obstacleListRobot[i].Radius = 150 + Robot.Marginmm + Robot.Radiusmm;
                                            }
                                            obstacleListRobot[i].Xmm = var_out1;
                                            obstacleListRobot[i].Ymm = var_out2;
                                            if ((bool)MenuItemVisibilityGraph.IsChecked && obstacleListRobot[i].Xmm != 0 && obstacleListRobot[i].Ymm != 0)
                                                obstacleListRobot[i].Visibility = Visibility.Visible;
                                            else
                                                obstacleListRobot[i].Visibility = Visibility.Collapsed;

                                            textObs += i + "] X=" + (int)obstacleListRobot[i].Xmm + " Y=" + (int)obstacleListRobot[i].Ymm + '\n';
                                            i++;
                                        }
                                    }
                                }
                            }
                            for (int j = i; j < obstacleListRobot.Length; j++)
                            {
                                obstacleListRobot[j].Xmm = 0;
                                obstacleListRobot[j].Ymm = 0;
                                obstacleListRobot[j].Radius = 0;
                                obstacleListRobot[j].Visibility = Visibility.Collapsed;
                                textObs += j + "] X=" + obstacleListRobot[j].Xmm + " Y=" + obstacleListRobot[j].Ymm + '\n';
                            }
                            txtObs.Text = textObs;
                        }));
                    }

                    else if (lineSplited[0].StartsWith("AdvRob:") || lineSplited[0].StartsWith(">AdvRob:"))
                    {
                        message = message.Replace("AdvRob:", "");
                        message = message.Replace(">AdvRob:", "");
                        message = message.Replace("|xy", "");
                        message = message.Replace("\r", "");
                        message = message.Replace(".", ",");
                        String[] dataSplited = message.Split(';');
                        Application.Current?.Dispatcher.Invoke(new Action(() =>
                        {
                            int i = 0;
                            foreach (string s in dataSplited)
                            {
                                String[] dataSplited2 = s.Split(':');
                                if (dataSplited2.Length == 2)// || dataSplited2.Length == 3)
                                {
                                    int var_out1, var_out2;
                                    //uint var_out3;
                                    if (int.TryParse(dataSplited2[0], out var_out1))
                                    {
                                        if (int.TryParse(dataSplited2[1], out var_out2))
                                        {
                                            if (Robot.IsSensorsVisible == Visibility.Visible)
                                                Robot.SetSensorsAngle(var_out1, var_out2);
                                            i++;
                                        }
                                    }
                                }
                            }
                        }));
                    }
                    
                    else if (lineSplited[0].StartsWith("RobotRadius:"))
                    {
                        message = message.Replace("RobotRadius:", "");
                        message = message.Replace("|xy", "");
                        message = message.Replace("\r", "");
                        message = message.Replace(".", ",");

                        String[] dataSplited = message.Split(':');
                        if (dataSplited.Length == 1)
                        {
                            double var_out1;
                            if (double.TryParse(dataSplited[0], out var_out1))
                            {
                                    Application.Current?.Dispatcher.Invoke(new Action(() =>
                                    {
                                        Robot.Radiusmm = (int)var_out1;
                                    }));                                
                            }
                        }
                    }

                    else if (lineSplited[0].StartsWith("RobotMargin:"))
                    {
                        message = message.Replace("RobotMargin:", "");
                        message = message.Replace("|xy", "");
                        message = message.Replace("\r", "");
                        message = message.Replace(".", ",");

                        String[] dataSplited = message.Split(':');
                        if (dataSplited.Length == 1)
                        {
                            double var_out1;
                            if (double.TryParse(dataSplited[0], out var_out1))
                            {
                                Application.Current?.Dispatcher.Invoke(new Action(() =>
                                {
                                    Robot.Marginmm = (int)var_out1;
                                }));
                            }
                        }
                    }

                    else if (lineSplited[0].StartsWith(">Orient:"))
                    {
                        message = message.Replace(">Orient:", "");
                        message = message.Replace("|xy", "");
                        message = message.Replace("\r", "");
                        message = message.Replace(".", ",");

                        String[] dataSplited = message.Split(':');
                        if (dataSplited.Length == 1)
                        {
                            double var_out1;

                            if (double.TryParse(dataSplited[0], out var_out1))
                            {
                                Application.Current?.Dispatcher.Invoke(new Action(() =>
                                {
                                    Robot.Angle = (int)var_out1;// / 100;
                                }));
                            }
                        }
                    }
                    else if (lineSplited[0].StartsWith(">linear.isRunning:"))
                    {
                        message = message.Replace(">linear.isRunning:", "");
                        message = message.Replace("|xy", "");
                        message = message.Replace("\r", "");
                        message = message.Replace(".", ",");

                        String[] dataSplited = message.Split(':');
                        if (dataSplited.Length == 1)
                        {
                            bool var_out1;
                            if (bool.TryParse(dataSplited[0], out var_out1))
                            {
                                Application.Current?.Dispatcher.Invoke(new Action(() =>
                                {
                                    lblMotionLinear.Content = "Motion Linear : " + (var_out1 ? "Running" : "Stopped");
                                }));
                            }
                        }
                    }
                    else if (lineSplited[0].StartsWith(">angular.isRunning:"))
                    {
                        message = message.Replace(">angular.isRunning:", "");
                        message = message.Replace("|xy", "");
                        message = message.Replace("\r", "");
                        message = message.Replace(".", ",");

                        String[] dataSplited = message.Split(':');
                        if (dataSplited.Length == 1)
                        {
                            bool var_out1;
                            if (bool.TryParse(dataSplited[0], out var_out1))
                            {
                                Application.Current?.Dispatcher.Invoke(new Action(() =>
                                {
                                    lblMotionAngular.Content = "Motion Angular : " + (var_out1 ? "Running" : "Stopped");
                                }));
                            }
                        }
                    }
                    else if (lineSplited[0].StartsWith(">OnHold:"))
                    {
                        message = message.Replace(">OnHold:", "");
                        message = message.Replace("|xy", "");
                        message = message.Replace("\r", "");
                        message = message.Replace(".", ",");

                        String[] dataSplited = message.Split(':');
                        if (dataSplited.Length == 1)
                        {
                            bool var_out1;
                            if (bool.TryParse(dataSplited[0], out var_out1))
                            {
                                Application.Current?.Dispatcher.Invoke(new Action(() =>
                                {
                                    lblOnHold.Content = "On Hold : " + (var_out1 ? "Holding" : "Run");
                                }));
                            }
                        }
                    }
                }
            }
        }

        public void FormatDataReceivedPAMI(string buffer, ucMapObject mapObject)
        {
            buffer = buffer.Replace("\r", "");
            // Data frame :
            // [sync byte][data length byte][data bytes][checksum byte]
            // [data bytes] = X;Y;AngleDeg;StartX;StartY;EndX;EndY\n
            if (buffer != String.Empty)
            {
                while (buffer.Contains(separator_line))
                {
                    String[] lineSplited = buffer.Split(separator_line);
                    //+ 1 to include the '\n' to remove
                    buffer = buffer.Substring(lineSplited[0].Length + 1);

                    string message = lineSplited[0];

                    if (message.StartsWith(">pos:"))
                    {
                        message = message.Replace(">pos:", "");
                        message = message.Replace("|xy", "");
                        message = message.Replace("\r", "");
                        message = message.Replace(".", ",");

                        String[] dataSplited = message.Split(':');

                        if (dataSplited.Length > 0 && dataSplited[0] != "")
                        {
                            double var_out;
                            if (double.TryParse(dataSplited[0], out var_out))
                            {
                                Application.Current?.Dispatcher.Invoke(new Action(() => { mapObject.Xmm = var_out; }));
                            }
                        }
                        if (dataSplited.Length > 1 && dataSplited[1] != "")
                        {
                            double var_out;
                            if (double.TryParse(dataSplited[1], out var_out))
                            {
                                Application.Current?.Dispatcher.Invoke(new Action(() => { mapObject.Ymm = var_out; }));
                            }
                        }/*
                        if (dataSplited.Length > 2 && dataSplited[2] != "")
                        {
                            double var_out;
                            
                            if (double.TryParse(dataSplited[2], out var_out))
                            {
                                Application.Current?.Dispatcher.Invoke(new Action(() => { mapObject.Angle = var_out; }));
                            }
                        }*/
                    }
                    else if (message.StartsWith(">ang:"))
                    {
                        message = message.Replace(">ang:", "");
                        message = message.Replace("|xy", "");
                        message = message.Replace("\r", "");
                        message = message.Replace(".", ",");

                        String[] dataSplited = message.Split(':');

                        if (dataSplited.Length > 0 && dataSplited[0] != "")
                        {
                            double var_out;
                            if (double.TryParse(dataSplited[0], out var_out))
                            {
                                Application.Current?.Dispatcher.Invoke(new Action(() => { mapObject.Angle = var_out; }));
                            }
                        }
                    }
                }
            }
        }

        private void SaveSettings()
        {
            Settings.ToggleSerialCom = (bool)ToggleSerialCom.IsChecked;
            Settings.ToggleRobotsCoord = (bool)ToggleRobotsCoord.IsChecked;
            Settings.ToggleMap = (bool)ToggleMap.IsChecked;
            Settings.TogglePAMI = (bool)TogglePAMI.IsChecked;
            Settings.ToggleFirmware = (bool)ToggleFirmware.IsChecked;

            Settings.Fake_Robot_Expander = Expander_Fake_Robot.IsExpanded;
            Settings.MenuItemFakeRobot2 = (bool)MenuItemFakeRobot2.IsChecked;
            Settings.MenuItemFakeRobot3 = (bool)MenuItemFakeRobot3.IsChecked;

            Settings.PAMI_Expander = Expander_PAMI.IsExpanded;
            Settings.Pami_1_Toggle = (bool)Pami_1_Toggle.IsChecked;
            Settings.Pami_2_Toggle = (bool)Pami_2_Toggle.IsChecked;
            Settings.Pami_3_Toggle = (bool)Pami_3_Toggle.IsChecked;
            Settings.Pami_4_Toggle = (bool)Pami_4_Toggle.IsChecked;

            Settings.Save();
        }

        private void LoadSettings()
        {
            ToggleSerialCom.IsChecked = Settings.ToggleSerialCom;
            ToggleRobotsCoord.IsChecked = Settings.ToggleRobotsCoord;
            ToggleMap.IsChecked = Settings.ToggleMap;
            TogglePAMI.IsChecked = Settings.TogglePAMI;
            ToggleFirmware.IsChecked = Settings.ToggleFirmware;

            Expander_Fake_Robot.IsExpanded = Settings.Fake_Robot_Expander;
            MenuItemFakeRobot2.IsChecked = Settings.MenuItemFakeRobot2;
            MenuItemFakeRobot3.IsChecked = Settings.MenuItemFakeRobot3;

            Expander_PAMI.IsExpanded = Settings.PAMI_Expander;
            Pami_1_Toggle.IsChecked = Settings.Pami_1_Toggle;
            Pami_2_Toggle.IsChecked = Settings.Pami_2_Toggle;
            Pami_3_Toggle.IsChecked = Settings.Pami_3_Toggle;
            Pami_4_Toggle.IsChecked = Settings.Pami_4_Toggle;
        }

        private void MyWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadSettings();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            SaveSettings();
            SocketComPAMI_1.Stop();
            SocketComPAMI_2.Stop();
            SocketComPAMI_3.Stop();
            SocketComPAMI_4.Stop();
            SocketComEsp32Lidar.Stop();
            SocketComEsp32Omni.Stop();
            FwInterface.StopFirmwareRobot();
        }


        ucVertex[] vertexList = new ucVertex[16];
        ucCircle[] circleList = new ucCircle[8];
        ucSegment[] segmentList = new ucSegment[3];
        ucSegment[] adjacencySegmentList = new ucSegment[26];
        List<ucSegment> adjacencySegmentList2 = new List<ucSegment>();
        ucCircle[] obstacleListRobot = new ucCircle[10];
        ucCircle[] obstacleListLidar = new ucCircle[10];

        private void MenuItemVisibilityGraph_Checked(object sender, RoutedEventArgs e)
        {
            /*
            if (!FwInterface.threadIsRunning)
            {
                FirmwareRobot.InitMap();
            }
            */
            int i = 0;
            foreach (var vertex in vertexList)
            {
                //FirmwareRobot.t_vertex vertexR = FirmwareRobot.GetVertex(i);
                //vertex.Xmm = vertexR.point.x;
                //vertex.Ymm = vertexR.point.y;
                //vertex.UpdateAdjacency(vertexR.adjacency);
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
                //FirmwareRobot.t_circle circleR = FirmwareRobot.GetCircle(i);
                //circle.Radius = circleR.r;
                //circle.Xmm = circleR.p.x;
                //circle.Ymm = circleR.p.y;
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
            i = 0;
            foreach (var segment in segmentList)
            {
                //segment.X1mm = FirmwareRobot.GetSegment(i).p1.x;
                //segment.Y1mm = FirmwareRobot.GetSegment(i).p1.y;
                //segment.X2mm = FirmwareRobot.GetSegment(i).p2.x;
                //segment.Y2mm = FirmwareRobot.GetSegment(i).p2.y;
                i++;
                if (segment.X1mm >= 0 && segment.Y1mm >= 0 && segment.X2mm >= 0 && segment.Y2mm >= 0)
                {
                    segment.Visibility = Visibility.Visible;
                }
                else
                {
                    segment.Visibility = Visibility.Collapsed;
                }
            }
            i = 0;
            foreach (var segment in adjacencySegmentList)
            {
                i++;
                if (segment.X1mm >= 0 && segment.Y1mm >= 0 && segment.X2mm >= 0 && segment.Y2mm >= 0)
                {
                    segment.Visibility = Visibility.Visible;
                }
                else
                {
                    segment.Visibility = Visibility.Collapsed;
                }
            }
            i = 0;
            foreach (var circle in obstacleListRobot)
            {
                //FirmwareRobot.t_circle circleR = FirmwareRobot.GetCircle(i);
                //circle.Radius = circleR.r;
                //circle.Xmm = circleR.p.x;
                //circle.Ymm = circleR.p.y;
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
            i = 0;
            foreach (var circle in obstacleListLidar)
            {
                //FirmwareRobot.t_circle circleR = FirmwareRobot.GetCircle(i);
                //circle.Radius = circleR.r;
                //circle.Xmm = circleR.p.x;
                //circle.Ymm = circleR.p.y;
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

        private void MenuItemVisibilityGraph_Unchecked(object sender, RoutedEventArgs e)
        {
            foreach (var vertex in vertexList)
            {
                vertex.Visibility = Visibility.Collapsed;
            }
            foreach (var circle in circleList)
            {
                circle.Visibility = Visibility.Collapsed;
            }
            foreach (var segment in segmentList)
            {
                segment.Visibility = Visibility.Collapsed;
            }
            foreach (var adjacency in adjacencySegmentList)
            {
                adjacency.Visibility = Visibility.Collapsed;
            }
            foreach (var obstacle in obstacleListRobot)
            {
                obstacle.Visibility = Visibility.Collapsed;
            }
        }

        private void SensorsForcing_Checked(object sender, RoutedEventArgs e)
        {
            spSensorsForcing.IsEnabled = true;
        }
        private void SensorsForcing_Unchecked(object sender, RoutedEventArgs e)
        {
            spSensorsForcing.IsEnabled = false;
        }

        private void MapObjectMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender.GetType() == typeof(ucVertex))
            {
                if (ucVertex.IDhover == 255)
                {
                    for (int i = 0; i < vertexList.Length; i++)
                    {
                        for (int j = i + 1; j < vertexList.Length; j++)
                        {
                            if (vertexList[j].IsAdjacentTo(i))
                            {
                                ucSegment segment = new ucSegment();
                                segment.ID = i+j+i*j;
                                segment.Color = Brushes.Green;
                                segment.Name = "Segment" + i + "x" + j;
                                Map.Children.Add(segment);
                                segment.Height = Map.Height;
                                segment.Width = Map.Width;
                                segment.X1mm = vertexList[i].Xmm;
                                segment.Y1mm = vertexList[i].Ymm;
                                segment.X2mm = vertexList[j].Xmm;
                                segment.Y2mm = vertexList[j].Ymm;
                                segment.Visibility = Visibility.Visible;
                                adjacencySegmentList2.Add(segment);
                            }
                        }
                    }
                }
                else
                {
                    foreach (var segment in adjacencySegmentList2)
                    {
                        Map.Children.Remove(segment);
                    }
                    adjacencySegmentList2.Clear();
                }
            }
        }

        private void MapObjectMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender.GetType() == typeof(ucVertex))
            {
                ucVertex vertex = (ucVertex)sender;
                if (vertex != null)
                {
                    lblVertex.Content = "Vertex : " + vertex.ID.ToString()
                        + " X=" + (int)vertex.Xmm
                        + " Y=" + (int)vertex.Ymm;
                        //+ " Adj=" + vertex.GetAdjacency();
                    int i = 0;
                    foreach (var segment in adjacencySegmentList)
                    {
                        if (ucVertex.IDhover != -1)
                        {
                            if (vertex.IsAdjacentTo(i))
                            {
                                segment.X1mm = vertex.Xmm;
                                segment.Y1mm = vertex.Ymm;
                                segment.X2mm = vertexList[i].Xmm;
                                segment.Y2mm = vertexList[i].Ymm;
                                segment.Visibility = Visibility.Visible;
                            }
                            else
                            {
                                segment.Visibility = Visibility.Collapsed;
                            }
                            i++;
                        }
                        else
                            segment.Visibility = Visibility.Collapsed;
                    }
                }
            }
            if (sender.GetType() == typeof(ucCircle))
            {
                ucCircle circle = (ucCircle)sender;
                if (circle != null) {
                    lblVertex.Content = "Circle : " + circle.ID.ToString()
                        + " X=" + (int)circle.Xmm
                        + " Y=" + (int)circle.Ymm
                        + " R=" + (int)circle.Radius;
                }
            }
            if (sender.GetType() == typeof(ucSegment))
            {
                ucSegment segment = (ucSegment)sender;
                if (segment != null) { lblVertex.Content = "Segment : " + segment.ID.ToString(); }
            }
        }

        #region ToolBar
        private void btOpenLog_Click(object sender, RoutedEventArgs e)
        {
            // Create an instance of the open file dialog box.
            OpenFileDialog openFileDialog1 = new OpenFileDialog();

            openFileDialog1.InitialDirectory = System.AppDomain.CurrentDomain.BaseDirectory;
            openFileDialog1.Title = "Browse Log Files";

            openFileDialog1.CheckFileExists = true;
            openFileDialog1.CheckPathExists = true;

            openFileDialog1.DefaultExt = "log";

            // Set filter options and filter index.
            openFileDialog1.Filter = "Log Files (log*.txt)|log*.txt";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            openFileDialog1.ReadOnlyChecked = false;
            openFileDialog1.ShowReadOnly = false;

            openFileDialog1.Multiselect = false;

            // Call the ShowDialog method to show the dialog box.
            bool? userClicked = openFileDialog1.ShowDialog();

            // Process input if the user clicked OK.
            if (userClicked == true)
            {
                LogRecorder.SetFileToRead = openFileDialog1.FileName;
                LogRecorder.Read();
                update_trackbar();
                btStartLog.IsEnabled = true;
                sliderLog.IsEnabled = true;

                textLogStart.Content = "Start : " + LogRecorder.GetTime(0);
                textLogStop.Content = "Stop : " + (int)sliderLog.Maximum + " = " + LogRecorder.GetTime((int)sliderLog.Maximum);
            }
        }

        private void btDeleteLog_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult userClicked = MessageBox.Show("Delete ALL Log Files ?", "Delete Log Files", MessageBoxButton.YesNo);
            if (userClicked == MessageBoxResult.Yes)
            {
                LogRecorder.DeleteLogFiles();
                btStartLog.IsEnabled = false;
                btStopLog.IsEnabled = false;
            }
        }

        private void btRecordLog_Click(object sender, RoutedEventArgs e)
        {
            if (!LogRecorder.Record)
            {
                btStartLog.IsEnabled = false;
                btStopLog.IsEnabled = false;
                btOpenLog.IsEnabled = false;
                btDeleteLog.IsEnabled = false;
                LogRecorder.StartLog();
                lblRecordLog.Content = "Stop Recording";
            }
            else
            {
                LogRecorder.StopLog();
                lblRecordLog.Content = "Record";
                btStartLog.IsEnabled = true;
                btStopLog.IsEnabled = false;
                btOpenLog.IsEnabled = true;
                btDeleteLog.IsEnabled = true;
                update_trackbar();
            }
        }

        private void btStartLog_Click(object sender, RoutedEventArgs e)
        {
            if (LogRecorder.Read())
            {
                btRecordLog.IsEnabled = false;
                btStartLog.IsEnabled = false;
                btStopLog.IsEnabled = true;
                btOpenLog.IsEnabled = false;
                btDeleteLog.IsEnabled = false;
                sliderLog.IsEnabled = false;
                update_trackbar();
                LogRecorder.StartSimul();
                timerLogRecorder.Interval = TimeSpan.FromMilliseconds(50);
                timerLogRecorder.Start();
            }
        }

        private void btStopLog_Click(object sender, RoutedEventArgs e)
        {
            LogRecorder.StopSimul();
            btRecordLog.IsEnabled = true;
            btStartLog.IsEnabled = true;
            btStopLog.IsEnabled = false;
            btOpenLog.IsEnabled = true;
            btDeleteLog.IsEnabled = true;
            sliderLog.IsEnabled = true;
            timerLogRecorder.Stop();
        }

        private void update_trackbar()
        {
            sliderLog.Maximum = LogRecorder.Count - 1;
            sliderLog.Minimum = 0;
            sliderLog.Value = 0;
        }
        #endregion

        private void sliderLog_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            textLog.Content = "Log N°" + ((int)sliderLog.Value).ToString() + " : " + (LogRecorder.GetTimeDT((int)sliderLog.Value) - LogRecorder.Start).TotalSeconds.ToString() + "s => " + LogRecorder.GetData((int)sliderLog.Value).Replace('\n', ' ');

            FormatDataReceivedRobot(LogRecorder.GetData((int)sliderLog.Value));

            if (LogRecorder.Simulation)
            {
                int time_start, time_start2, time_start3, time_end, time_end2, time_end3;
                char[] separator = new char[] { '\'', ':' };
                string[] time_str = LogRecorder.GetTime((int)sliderLog.Value).Split(separator);
                if (time_str[0] != "")
                {
                    if (time_str[2] != "" && time_str[3] != "")
                    {
                        if (!Int32.TryParse(time_str[2], out time_start2))
                            time_start2 = 0;
                        if (!Int32.TryParse(time_str[3], out time_start3))
                            time_start3 = 0;

                        time_str = LogRecorder.GetTime((int)sliderLog.Value + 1).Split(separator);
                        if (time_str[0] != "")
                        {
                            if (time_str[2] != "" && time_str[3] != "")
                            {
                                if (!Int32.TryParse(time_str[2], out time_end2))
                                    time_end2 = 0;
                                if (!Int32.TryParse(time_str[3], out time_end3))
                                    time_end3 = 0;

                                time_start = time_start2 * 1000 + time_start3;
                                time_end = time_end2 * 1000 + time_end3;

                                if (time_start > time_end)
                                    time_start = time_start - 60000;

                                timerLogRecorder.Interval = TimeSpan.FromMilliseconds(time_end - time_start);
                            }
                        }
                    }
                }
                if (sliderLog.Value >= sliderLog.Maximum)
                    btStopLog_Click(null, null);
            }
        }

        private Stopwatch watch1;
        private void TimerLogRecorder_Tick(object sender, EventArgs e)
        {
            if (LogRecorder.Simulation)
            {
                this.Dispatcher.Invoke(DispatcherPriority.Normal, (Action)(() =>
                {
                    if (watch1 == null)
                        watch1 = Stopwatch.StartNew();
                    watch1.Stop();
                    var elapsedms = watch1.ElapsedMilliseconds;

                    if (sliderLog.Value < sliderLog.Maximum)
                        sliderLog.Value++;
                    watch1 = Stopwatch.StartNew();
                }));
            }
        }

        string lastSend = "";
        private void Robot_MoveEvent(object sender, MouseEventArgs e)
        {
            /*if (Robot != null && Robot_2 != null)
            {
                double dist = Math.Sqrt((Robot_2.Xmm - Robot.Xmm) * (Robot_2.Xmm - Robot.Xmm) + (Robot_2.Ymm - Robot.Ymm) * (Robot_2.Ymm - Robot.Ymm));

                double angle;
                angle = Math.Atan2(Robot_2.Ymm - Robot.Ymm, Robot_2.Xmm - Robot.Xmm) * 180 / Math.PI;
                angle -= Robot.Angle;

                while (angle > 180) angle -= 360;
                while (angle < -180) angle += 360;
            }*/

            if (vertexList != null && vertexList[0] != null)
            {
                vertexList[0].Xmm = Robot.Xmm;
                vertexList[0].Ymm = Robot.Ymm;
            }
            int i = 0;
            if (adjacencySegmentList != null && vertexList != null && vertexList[0] != null && ucVertex.IDhover == 0)
            {    foreach (var segment in adjacencySegmentList)
                {
                    if (vertexList[0].IsAdjacentTo(i))
                    {
                        segment.X1mm = vertexList[0].Xmm;
                        segment.Y1mm = vertexList[0].Ymm;
                        segment.X2mm = vertexList[i].Xmm;
                        segment.Y2mm = vertexList[i].Ymm;
                        segment.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        segment.Visibility = Visibility.Collapsed;
                    }
                    i++;
                } }
            /*
            if(Robot != null)
            {
                if(SocketComEsp32Lidar.Connected())
                {
                    //RobotXYA:1500:1000:900
                    string toSend = "RobotXYA:";
                    toSend += ((int)(Robot.Xmm)).ToString();
                    toSend += ':';
                    toSend += ((int)(Robot.Ymm)).ToString();
                    toSend += ':';
                    toSend += ((int)(Robot.Angle*100)).ToString();
                    toSend += '\n';
                    if (lastSend != toSend)
                    {
                        SocketComEsp32Lidar.Send(toSend);
                        lastSend = toSend;
                    }
                }
            }*/
        }

        private void Robot_2_MoveEvent(object sender, MouseEventArgs e)
        {
            byte[] toSend = new byte[7];

            if ((bool)MenuItemFakeRobot2.IsChecked)
            {
                /*
                double dist = Math.Sqrt((Robot_2.Xmm - Robot.Xmm) * (Robot_2.Xmm - Robot.Xmm) + (Robot_2.Ymm - Robot.Ymm) * (Robot_2.Ymm - Robot.Ymm));

                double angle;
                angle = Math.Atan2(Robot_2.Ymm - Robot.Ymm, Robot_2.Xmm - Robot.Xmm) * 180 / Math.PI;
                angle -= Robot.Angle;

                while (angle > 180) angle -= 360;
                while (angle < -180) angle += 360;
                */
                
                if (FwInterface != null && FwInterface.threadIsRunning)
                {
                    toSend[0] = 0x21;
                    toSend[1] = 0x01;
                    toSend[2] = (byte)((int)Robot_2.Xmm % 256);
                    toSend[3] = (byte)((int)Robot_2.Xmm >> 8);
                    toSend[4] = (byte)((int)Robot_2.Ymm % 256);
                    toSend[5] = (byte)((int)Robot_2.Ymm >> 8);
                    toSend[6] = 0x0A;
                    foreach (var b in toSend)
                    {
                        FirmwareRobot.SendUART2_byte(b);
                    }
                }
                string messagetoSend = "AddObs:2" + ":" + ((int)Robot_2.Xmm).ToString() + ":" + ((int)Robot_2.Ymm).ToString() + '\n';
                //SocketComEsp32Omni.Send(messagetoSend);
            }
            else
            {
                
                if (FwInterface!= null && FwInterface.threadIsRunning)
                {
                    toSend[0] = 0x21;
                    toSend[1] = 0x01;
                    toSend[2] = 0;
                    toSend[3] = 0;
                    toSend[4] = 0;
                    toSend[5] = 0;
                    toSend[6] = 0x0A;
                    foreach (var b in toSend)
                    {
                        FirmwareRobot.SendUART2_byte(b);
                    }
                }
                string messagetoSend = "AddObs:2;0;0"+'\n';
                //SocketComEsp32Omni.Send(messagetoSend);
            }
        }

        private void Robot_3_MoveEvent(object sender, MouseEventArgs e)
        {
            byte[] toSend = new byte[7];

            if ((bool)MenuItemFakeRobot3.IsChecked)
            {
                /*
                double dist = Math.Sqrt((Robot_3.Xmm - Robot.Xmm) * (Robot_3.Xmm - Robot.Xmm) + (Robot_3.Ymm - Robot.Ymm) * (Robot_3.Ymm - Robot.Ymm));

                double angle;
                angle = Math.Atan2(Robot_3.Ymm - Robot.Ymm, Robot_3.Xmm - Robot.Xmm) * 180 / Math.PI;
                angle -= Robot.Angle;

                while (angle > 180) angle -= 360;
                while (angle < -180) angle += 360;
                */
                toSend[0] = 0x21;
                toSend[1] = 0x02;
                toSend[2] = (byte)((int)Robot_3.Xmm % 256);
                toSend[3] = (byte)((int)Robot_3.Xmm >> 8);
                toSend[4] = (byte)((int)Robot_3.Ymm % 256);
                toSend[5] = (byte)((int)Robot_3.Ymm >> 8);
                toSend[6] = 0x0A;
                string messagetoSend = "02" + ":" + ((int)Robot_3.Xmm).ToString() + ":" + ((int)Robot_3.Ymm).ToString() + '\n';

                if (FwInterface != null && FwInterface.threadIsRunning)
                {
                    foreach (var b in toSend)
                    {
                        FirmwareRobot.SendUART2_byte(b);
                    }
                }
            }
            else
            {
                toSend[0] = 0x21;
                toSend[1] = 0x02;
                toSend[2] = 0;
                toSend[3] = 0;
                toSend[4] = 0;
                toSend[5] = 0;
                toSend[6] = 0x0A;
                //string messagetoSend = "01" + ":" + ((int)Robot_2.Xmm).ToString() + ":" + ((int)Robot_2.Ymm).ToString() + '\n';

                if (FwInterface != null && FwInterface.threadIsRunning)
                {
                    foreach (var b in toSend)
                    {
                        FirmwareRobot.SendUART2_byte(b);
                    }
                }
            }
        }

        ucPlots mecaPlot = new ucPlots();
        private void btGraph_Click(object sender, RoutedEventArgs e)
        {
            Window ownedWindow = new Window();
            ownedWindow.Owner = this;
            ownedWindow.Content = mecaPlot;
            ownedWindow.Show();
        }

        private void OpenStrategyEditor_Click(object sender, RoutedEventArgs e)
        {
            new StrategyEditorWindow { Owner = this }.Show();
        }

        private void MenuItemRobotGoto_Click(object sender, RoutedEventArgs e)
        {
            Expander_RobotGoTo.IsExpanded = true;
            RobotGoTo.Xmm = mouseMap.X;
            RobotGoTo.Ymm = mouseMap.Y;
        }

        private void btRobotGoTo_Click(object sender, RoutedEventArgs e)
        {
            // Send to robot coordinates
            SocketComEsp32Omni.Send("GoToPose:" + (int)RobotGoTo.Xmm + ":" + (int)RobotGoTo.Ymm + ":" + (int)RobotGoTo.Angle);
        }

        private void Esp32OmniSimulator_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                Task.Run(() => {
                    try
                    {
                        TcpClient client = new TcpClient("127.0.0.1", 4000);
                        if (client != null)
                        {
                            Debug.WriteLine("TcpClient created");
                            if(client.Client.Connected)
                                Debug.WriteLine("TcpClient Connected");
                            SocketComEsp32Omni.Stop();
                            SocketComEsp32Omni.NewClient(client);

                            // Send initial request to populate command dropdownbox
                            SocketComEsp32Omni.Send("Help");

                            // Send initial request to populate map
                            SocketComEsp32Omni.Send("MappingList");
                            SocketComEsp32Omni.Send("ObstacleList");
                        }
                    }
                    catch (Exception ex)
                    {
                        Application.Current?.Dispatcher.Invoke(new Action(() => { Esp32OmniSimulator.IsChecked = false; }));
                        Debug.WriteLine(ex.Message);
                    }
                });
            }
            catch (Exception ex)
            {
                Application.Current?.Dispatcher.Invoke(new Action(() => { Esp32OmniSimulator.IsChecked = false; }));
                Debug.WriteLine(ex.Message);
            }
        }

        private void Esp32OmniSimulator_Unchecked(object sender, RoutedEventArgs e)
        {
            SocketComEsp32Omni.Stop();
        }

        private void Esp32PamiSimulator_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                Task.Run(() => {
                    try
                    {
                        TcpClient client = new TcpClient("127.0.0.1", 4000);
                        if (client != null)
                        {
                            Debug.WriteLine("TcpClient created");
                            if (client.Client.Connected)
                                Debug.WriteLine("TcpClient Connected");
                            SocketComPAMI_1.Stop();
                            SocketComPAMI_1.NewClient(client);

                            // Send initial request
                            SocketComPAMI_1.Send("PrintTeleplot:1");
                        }
                    }
                    catch (Exception ex)
                    {
                        Application.Current?.Dispatcher.Invoke(new Action(() => { Esp32PamiSimulator.IsChecked = false; }));
                        Debug.WriteLine(ex.Message);
                    }
                });
            }
            catch (Exception ex)
            {
                Application.Current?.Dispatcher.Invoke(new Action(() => { Esp32PamiSimulator.IsChecked = false; }));
                Debug.WriteLine(ex.Message);
            }
        }

        private void Esp32PamiSimulator_Unchecked(object sender, RoutedEventArgs e)
        {
            SocketComPAMI_1.Stop();
        }

        Point lastPosRobot_2, lastPosRobot_3;
        private void FakeRobotTimer_Tick(object sender, EventArgs e)
        {
            if ((bool)MenuItemFakeRobot2.IsChecked)
            {
                if ((int)lastPosRobot_2.X != (int)Robot_2.Xmm || (int)lastPosRobot_2.Y != (int)Robot_2.Ymm)
                {
                    string messagetoSend = "AddObs:8" + ":" + ((int)Robot_2.Xmm).ToString() + ":" + ((int)Robot_2.Ymm).ToString() + '\n';
                    SocketComEsp32Omni.Send(messagetoSend);
                    lastPosRobot_2.X = (int)Robot_2.Xmm;
                    lastPosRobot_2.Y = (int)Robot_2.Ymm;
                }
            }
            else
            {
                if ((int)lastPosRobot_2.X != 0 || (int)lastPosRobot_2.Y != 0)
                {
                    string messagetoSend = "AddObs:8" + ":" + (0).ToString() + ":" + (0).ToString() + '\n';
                    SocketComEsp32Omni.Send(messagetoSend);
                    lastPosRobot_2.X = 0;
                    lastPosRobot_2.Y = 0;
                }
            }
            if ((bool)MenuItemFakeRobot3.IsChecked)
            {
                if ((int)lastPosRobot_3.X != (int)Robot_3.Xmm || (int)lastPosRobot_3.Y != (int)Robot_3.Ymm)
                {
                    string messagetoSend = "AddObs:9" + ":" + ((int)Robot_3.Xmm).ToString() + ":" + ((int)Robot_3.Ymm).ToString() + '\n';
                    SocketComEsp32Omni.Send(messagetoSend);
                    lastPosRobot_3.X = (int)Robot_3.Xmm;
                    lastPosRobot_3.Y = (int)Robot_3.Ymm;
                }
            }
            else
            {
                if ((int)lastPosRobot_3.X != 0 || (int)lastPosRobot_3.Y != 0)
                {
                    string messagetoSend = "AddObs:9" + ":" + (0).ToString() + ":" + (0).ToString() + '\n';
                    SocketComEsp32Omni.Send(messagetoSend);
                    lastPosRobot_3.X = 0;
                    lastPosRobot_3.Y = 0;
                }
            }
        }

        private void Fake_Robot_Checked(object sender, RoutedEventArgs e)
        {
            FakeRobotTimer.Start();
        }
        private void Fake_Robot_Unchecked(object sender, RoutedEventArgs e)
        {
            if (!(bool)MenuItemFakeRobot2.IsChecked && !(bool)MenuItemFakeRobot3.IsChecked)
            {
                FakeRobotTimer.Stop();
            }
            if ((bool)!MenuItemFakeRobot2.IsChecked)
            {
                string messagetoSend = "AddObs:8" + ":" + 0 + ":" + 0 + '\n';
                SocketComEsp32Omni.Send(messagetoSend);
            }
            if ((bool)!MenuItemFakeRobot3.IsChecked)
            {
                string messagetoSend = "AddObs:9" + ":" + 0 + ":" + 0 + '\n';
                SocketComEsp32Omni.Send(messagetoSend);
            }
        }

        private void btReset_Click(object sender, RoutedEventArgs e)
        {
            SocketComEsp32Omni.Send("Restart");
        }

        private void btStep_Click(object sender, RoutedEventArgs e)
        {
            SocketComEsp32Omni.Send("DebugAddSteps:1");
        }

        private void btPause_Click(object sender, RoutedEventArgs e)
        {
            SocketComEsp32Omni.Send("DebugEnable:1");
        }

        private void btStart_Click(object sender, RoutedEventArgs e)
        {
            SocketComEsp32Omni.Send("DebugEnable:0");
        }
    }
}
