using MecaSim.Classes;
using MecaSim.UserControls;
using Microsoft.Win32;
using ScottPlot;
using ScottPlot.Renderable;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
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

        public MainWindow()
        {
            InitializeComponent();
            FwInterface.DataContext = this;
            Map.DataContext = this;
            Robot.DataContext = this;
            SerialCom.DataContext = this;
            DataContext = this;
            InitGraph();

            LogRecorder.Initialisation();
            timerLogRecorder = new DispatcherTimer();
            timerLogRecorder.Interval = TimeSpan.FromMilliseconds(50); //40ms = 25fps
            timerLogRecorder.Tick += TimerLogRecorder_Tick;

            for (int i = 0; i < vertexList.Length; i++)
            {
                vertexList[i] = new ucVertex();
                vertexList[i].ID = i;
                Map.Children.Add(vertexList[i]);
                vertexList[i].MapPixelHeight = (int)Map.Height;
                vertexList[i].Visibility = Visibility.Collapsed;
                vertexList[i].MouseLeftButtonDown += new MouseButtonEventHandler(OnMouseEnterMapObject);
                vertexList[i].MouseRightButtonDown += new MouseButtonEventHandler(OnMouseLeaveMapObject);
            }
            for (int i = 0; i < circleList.Length; i++)
            {
                circleList[i] = new ucCircle();
                circleList[i].ID = i;
                Map.Children.Add(circleList[i]);
                circleList[i].MapPixelHeight = (int)Map.Height;
                circleList[i].Visibility = Visibility.Collapsed;
                circleList[i].MouseLeftButtonDown += new MouseButtonEventHandler(OnMouseEnterMapObject);
                circleList[i].MouseRightButtonDown += new MouseButtonEventHandler(OnMouseLeaveMapObject);
            }
            for (int i = 0; i < segmentList.Length; i++)
            {
                segmentList[i] = new ucSegment();
                segmentList[i].ID = i;
                Map.Children.Add(segmentList[i]);
                segmentList[i].MapPixelHeight = (int)Map.Height;
                segmentList[i].MapPixelWidth = (int)Map.Width;
                segmentList[i].X1mm = segmentList[i].Y1mm = segmentList[i].X2mm = segmentList[i].Y2mm = 0;
                segmentList[i].Visibility = Visibility.Collapsed;
                segmentList[i].MouseLeftButtonDown += new MouseButtonEventHandler(OnMouseEnterMapObject);
                segmentList[i].MouseRightButtonDown += new MouseButtonEventHandler(OnMouseLeaveMapObject);
            }
            for (int i = 0; i < adjacencySegmentList.Length; i++)
            {
                adjacencySegmentList[i] = new ucSegment();
                adjacencySegmentList[i].ID = i;
                adjacencySegmentList[i].Color = Brushes.Gray;
                Map.Children.Add(adjacencySegmentList[i]);
                adjacencySegmentList[i].MapPixelHeight = (int)Map.Height;
                adjacencySegmentList[i].MapPixelWidth = (int)Map.Width;
                adjacencySegmentList[i].X1mm = adjacencySegmentList[i].Y1mm = adjacencySegmentList[i].X2mm = adjacencySegmentList[i].Y2mm = 0;
                adjacencySegmentList[i].Visibility = Visibility.Collapsed;
            }
            for (int i = 0; i < obstacleList.Length; i++)
            {
                obstacleList[i] = new ucCircle();
                obstacleList[i].ID = i;
                Map.Children.Add(obstacleList[i]);
                obstacleList[i].MapPixelHeight = (int)Map.Height;
                obstacleList[i].Visibility = Visibility.Collapsed;
            }
        }

        private void Map_MouseMove(object sender, MouseEventArgs e)
        {
            textBox_Mouse.Text = String.Format("Map Mouse" + System.Environment.NewLine + "X: {0}" + System.Environment.NewLine + "Y: {1}", pixel2mm((int)e.GetPosition(Map).X), pixel2mm((int)(Map.Height - e.GetPosition(Map).Y)));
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

        private void SerialCom_MyEvent(object sender, MyEventArgs e)
        {
            FormatDataReceived(e.Data);
        }

        private void FwInterface_UARTEvent(object sender, MyEventArgs e)
        {
            FormatDataReceived(e.Data);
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
            foreach (var obstacle in obstacleList)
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
                if (Robot_2 != null & (bool)Fake_Robot_2.IsChecked)
                {
                    double dist = Math.Sqrt((Robot_2.Xmm - Robot.Xmm) * (Robot_2.Xmm - Robot.Xmm) + (Robot_2.Ymm - Robot.Ymm) * (Robot_2.Ymm - Robot.Ymm));

                    double angle;
                    angle = Math.Atan2(Robot_2.Ymm - Robot.Ymm, Robot_2.Xmm - Robot.Xmm) * 180 / Math.PI;
                    angle -= Robot.Angle;

                    while (angle > 180) angle -= 360;
                    while (angle < -180) angle += 360;
                    toSend += "00" + ";" + ((int)Robot_2.Xmm).ToString() + ";" + ((int)Robot_2.Ymm).ToString() + '\n';
                }
                if (Robot_3 != null & (bool)Fake_Robot_3.IsChecked)
                {
                    double dist = Math.Sqrt((Robot_3.Xmm - Robot.Xmm) * (Robot_3.Xmm - Robot.Xmm) + (Robot_3.Ymm - Robot.Ymm) * (Robot_3.Ymm - Robot.Ymm));

                    double angle;
                    angle = Math.Atan2(Robot_3.Ymm - Robot.Ymm, Robot_3.Xmm - Robot.Xmm) * 180 / Math.PI;
                    angle -= Robot.Angle;

                    while (angle > 180) angle -= 360;
                    while (angle < -180) angle += 360;
                    toSend += "01" + ";" + ((int)Robot_3.Xmm).ToString() + ";" + ((int)Robot_3.Ymm).ToString() + '\n';
                }

                if (FwInterface.threadIsRunning && toSend != "")
                {
                    StringBuilder txMessage = new StringBuilder(toSend);
                    FirmwareRobot.SendUART2(txMessage);
                }
            }
        }

        private char separator_line = '\n';
        private char separator_data = ';';
        public void FormatDataReceived(string buffer)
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
                                Application.Current.Dispatcher.Invoke(new Action(() => { FwInterface.lblCmdUart.Content = "Current UART CMD : " + dataSplited[1]; }));
                                break;
                                //}
                            }

                            int var_out;
                            if (int.TryParse(dataSplited[0], out var_out))
                            {
                                Application.Current.Dispatcher.Invoke(new Action(() => { Robot.Xmm = var_out; }));
                            }
                        }
                        if (dataSplited.Length > 1 && dataSplited[1] != "")
                        {
                            int var_out;
                            if (int.TryParse(dataSplited[1], out var_out))
                            {
                                Application.Current.Dispatcher.Invoke(new Action(() => { Robot.Ymm = var_out; }));
                            }
                        }
                        if (dataSplited.Length > 2 && dataSplited[2] != "")
                        {
                            double var_out;
                            if (double.TryParse(dataSplited[2], out var_out))
                            {
                                Application.Current.Dispatcher.Invoke(new Action(() => { Robot.Angle = var_out; }));
                            }
                        }/*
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

                                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                                    {
                                                        obstacleList[j / 3].Radius = var_out3;

                                                        obstacleList[j / 3].Xmm = (int)var_out1;
                                                        obstacleList[j / 3].Ymm = (int)var_out2;
                                                        obstacleList[j / 3].Radius = var_out3;
                                                        obstacleList[j / 3].Visibility = Visibility.Visible;
                                                    }));
                                                    addPoint(var_out1, var_out2);
                                                }
                                            }
                                        }
                                        else if (obstacleList[j / 3].Visibility == Visibility.Visible)
                                        {
                                            Application.Current.Dispatcher.Invoke(new Action(() =>
                                            {
                                                obstacleList[j / 3].Visibility = Visibility.Collapsed;
                                            }));
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                foreach (var item in obstacleList)
                                {

                                    item.Visibility = Visibility.Collapsed;
                                }
                            }));
                        }*/
                        if (dataSplited.Length > 3 && dataSplited[3] != "")
                        {
                            double var_out1;
                            if (double.TryParse(dataSplited[3], out var_out1))
                            {
                                addPoint("Position1", var_out1);
                            }
                        }
                        if (dataSplited.Length > 4 && dataSplited[4] != "")
                        {
                            double var_out1;
                            if (double.TryParse(dataSplited[4], out var_out1))
                            {
                                addPoint("Vitesse1", var_out1);
                            }
                        }
                        if (dataSplited.Length > 5 && dataSplited[5] != "")
                        {
                            double var_out1;
                            if (double.TryParse(dataSplited[5], out var_out1))
                            {
                                addPoint("Acceleration1", var_out1);
                            }
                        }
                        if (dataSplited.Length > 6 && dataSplited[6] != "")
                        {
                            double var_out1;
                            if (double.TryParse(dataSplited[6], out var_out1))
                            {
                                addPoint("Position2", var_out1);
                            }

                        }
                        if (dataSplited.Length > 7 && dataSplited[7] != "")
                        {
                            double var_out1; if (double.TryParse(dataSplited[7], out var_out1))
                            { addPoint("Vitesse2", var_out1); }
                        }
                        if (dataSplited.Length > 8 && dataSplited[8] != "")
                        {
                            double var_out1;

                            if (double.TryParse(dataSplited[8], out var_out1))
                            {
                                addPoint("Acceleration2", var_out1);
                            }

                        }
                        plotX++;
                    }
                }
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            FwInterface.StopFirmwareRobot();
        }


        ucVertex[] vertexList = new ucVertex[32];
        ucCircle[] circleList = new ucCircle[24];
        ucSegment[] segmentList = new ucSegment[4];
        ucSegment[] adjacencySegmentList = new ucSegment[32];
        ucCircle[] obstacleList = new ucCircle[10];

        private void VisiGraph_Checked(object sender, RoutedEventArgs e)
        {
            if (!FwInterface.threadIsRunning)
            {
                FirmwareRobot.InitMap();
            }

            int i = 0;
            foreach (var vertex in vertexList)
            {
                FirmwareRobot.t_vertex vertexR = FirmwareRobot.GetVertex(i);
                vertex.Xmm = vertexR.point.x;
                vertex.Ymm = vertexR.point.y;
                vertex.UpdateAdjacency(vertexR.adjacency);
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
                FirmwareRobot.t_circle circleR = FirmwareRobot.GetCircle(i);
                circle.Radius = circleR.r;
                circle.Xmm = circleR.p.x;
                circle.Ymm = circleR.p.y;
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
                segment.X1mm = FirmwareRobot.GetSegment(i).p1.x;
                segment.Y1mm = FirmwareRobot.GetSegment(i).p1.y;
                segment.X2mm = FirmwareRobot.GetSegment(i).p2.x;
                segment.Y2mm = FirmwareRobot.GetSegment(i).p2.y;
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
            foreach (var segment in segmentList)
            {
                segment.Visibility = Visibility.Collapsed;
            }
            foreach (var adjacency in adjacencySegmentList)
            {
                adjacency.Visibility = Visibility.Collapsed;
            }
            foreach (var obstacle in obstacleList)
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

        private void OnMouseEnterMapObject(object sender, MouseButtonEventArgs e)
        {
            if (sender.GetType() == typeof(ucVertex))
            {
                ucVertex vertex = (ucVertex)sender;
                if (vertex != null)
                {
                    test.Content = "Vertex : " + vertex.ID.ToString();
                    int i = 0;
                    foreach (var segment in adjacencySegmentList)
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
                }
            }
            if (sender.GetType() == typeof(ucCircle))
            {
                ucCircle circle = (ucCircle)sender;
                if (circle != null) { test.Content = "Circle : " + circle.ID.ToString(); }
            }
            if (sender.GetType() == typeof(ucSegment))
            {
                ucSegment segment = (ucSegment)sender;
                if (segment != null) { test.Content = "Segment : " + segment.ID.ToString(); }
            }
        }

        private void OnMouseLeaveMapObject(object sender, MouseButtonEventArgs e)
        {
            if (sender.GetType() == typeof(ucVertex))
            {
                ucVertex vertex = (ucVertex)sender;
                if (vertex != null)
                {
                    test.Content = "Map";// "Vertex : " + vertex.ID.ToString();
                    foreach (var segment in adjacencySegmentList)
                    {
                        segment.Visibility = Visibility.Collapsed;
                    }
                }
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

            FormatDataReceived(LogRecorder.GetData((int)sliderLog.Value));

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
        }

        //Dictionary<String, ScottPlot.Plot> pltList;
        //ScottPlot.WpfPlotViewer pltViewer;
        ucPlots mecaPlot = new ucPlots();
        private void btGraph_Click(object sender, RoutedEventArgs e)
        {
            Window ownedWindow = new Window();
            ownedWindow.Owner = this;
            ownedWindow.Content = mecaPlot;
            ownedWindow.Show();

            /*
            //var plt = new ScottPlot.Plot(600, 400);

            // create data with polar coordinates
            int count = 400;
            double step = 0.01;

            double[] rs = new double[count];
            double[] thetas = new double[count];

            for (int i = 0; i < rs.Length; i++)
            {
                rs[i] = 1 + i * step;
                thetas[i] = i * 2 * Math.PI * step;
            }

            // convert polar data to Cartesian data
            (double[] xs, double[] ys) = ScottPlot.Tools.ConvertPolarCoordinates(rs, thetas);

            // plot the Cartesian data
            //plt.AddScatter(xs, ys);

            // decorate the plot
            plt.Title("Plot of Data");
            //plt.AxisScaleLock(true);
            */
            //mecaPlot = new myPlots();
            //mecaPlot.Owner = this;
            //mecaPlot.Show();

            //pltViewer.Show();
        }
        private int plotX;
        private void InitGraph()
        {
            //pltList = new Dictionary<String, ScottPlot.Plot>();
            plotX = 0;
            /*
            pltList.Clear();
            pltList.Add("Name", new ScottPlot.Plot(2000, 3000));
            pltViewer = new ScottPlot.WpfPlotViewer(pltList["Name"]);
            pltList["Name"].AxisAuto();*/
            foreach (var plot in mecaPlot.wpfPlotList)
            {
                plot.Value.Plot.Clear();
                plot.Value.Plot.AxisAuto();
            }
        }
        /*
        private void addPoints(string plotName, double x, double y)
        {
            if (!pltList.ContainsKey(plotName))
            {
                pltList.Add(plotName, new ScottPlot.Plot(2000, 3000));
                pltViewer.wpfPlot1.ad
            }
            pltList[plotName].AddPoint(x, y);
            //if (plt.GetPlottables().Length > 250)
            //    plt.RemoveAt(0);
            pltViewer.wpfPlot1.Refresh();
        }
        */
        private void addPoint(string plotName, double p)
        {
            /*if (!mecaPlot.wpfPlotList.ContainsKey(plotName))
            {
                pltList.Add(plotName, new ScottPlot.Plot(2000, 3000));
                var sigSmall = pltList[plotName].AddPoint(plotX, p);
                var yAxis3 = pltList[plotName].AddAxis(ScottPlot.Renderable.Edge.Left);
                sigSmall.YAxisIndex = yAxis3.AxisIndex;
                yAxis3.Label("Additional Axis");
            }*/
            //else
            mecaPlot.wpfPlotList[plotName].Plot.AddPoint(plotX, p);
            if (mecaPlot.wpfPlotList[plotName].Plot.GetPlottables().Length > 250)
                mecaPlot.wpfPlotList[plotName].Plot.RemoveAt(0);
            mecaPlot.wpfPlotList[plotName].Refresh();

            mecaPlot.wpfPlotList[plotName].Plot.AxisAuto();
        }
    }
}
