using Space_Name_Mecapitronic.Properties;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Space_Name_Mecapitronic
{
    public partial class Form_Mecapi : Form
    {

        //----------------------------------------- Attributs -----------------------------------------
        private SerialPort _portSerie;
        private string data_receive = "";
        private Form_Config_COM _config_COM;
        private Form_Graph _graph;
        private Boolean[] _list_affichage;
        private Log _log;
        private Stopwatch watch_update_robot;
        private Stopwatch watch1;
        private System.Threading.Timer timer_log;
        Vertex[] vertexList = new Vertex[Vertex.MAX_VERTEX];
        Vertex[] circleList = new Vertex[Vertex.MAX_CIRCLE];
        Vertex[] segmentList = new Vertex[Vertex.MAX_SEGMENT];
        Vertex[] obstacleList = new Vertex[Vertex.MAX_OBSTACLE];
        Vertex[] falseObstacleList = new Vertex[Vertex.MAX_OBSTACLE];
        //FirmwareRobot.t_robot robotF;

        //----------------------------------------- M�thodes ------------------------------------------
        //Constructeur
        public Form_Mecapi()
        {

            string str = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

            InitializeComponent();

            //Map.MapInit();

            _portSerie = new SerialPort();
            _config_COM = new Form_Config_COM();
            _graph = new Form_Graph();
            _log = new Log();
            _log.Read();
            update_trackbar();

            _list_affichage = Settings.Default.List_Affichage;

            menuItem_COM.Checked = _list_affichage[0];
            menuItem_MAP_Param.Checked = _list_affichage[1];
            menuItem_MAP.Checked = _list_affichage[2];
            menuItem_Virtual.Checked = _list_affichage[3];

            comboBox_Map.SelectedIndex = Settings.Default.IndexMap;

            Resize_Form_Main();

            timer_log = new System.Threading.Timer(timer_update, null, Timeout.Infinite, 50);
        }


        private void button_clear_RX_Click(object sender, EventArgs e)
        {
            textBox_RX.Clear();
            this.data_receive = "";
        }

        private void button_clear_TX_Click(object sender, EventArgs e)
        {
            textBox_TX.Clear();
        }

        private void button_Update_TX_Click(object sender, EventArgs e)
        {
            this.PortSerie_DataTransmit(textBox_TX.Text + '\r' + '\n');
        }


        #region Communication_S�rie

        private void button_open_uart_Click(object sender, EventArgs e)
        {
            if (Open_Uart(comboBox_Port_Serie.SelectedItem.ToString(), comboBox_bps.Text, checkBox_Parity.Checked))
            {
                comboBox_Port_Serie.Enabled = false;
                comboBox_bps.Enabled = false;
                button_open_uart.Enabled = false;
                button_close_uart.Enabled = true;
                button_Update_TX.Enabled = true;
                Robot_1.IsMovable = false;
                timer_transmit_uart.Enabled = true;
            }
        }

        private void button_close_uart_Click(object sender, EventArgs e)
        {
            Robot_1.IsMovable = true;
            comboBox_Port_Serie.Enabled = true;
            comboBox_bps.Enabled = true;
            _portSerie.Close();
            button_close_uart.Enabled = false;
            button_Update_TX.Enabled = false;
            button_open_uart.Enabled = true;
            timer_transmit_uart.Enabled = false;
        }

        private bool Open_Uart(string port_com, string bps, Boolean parity)
        {
            Boolean _return = false;
            try
            {
                _portSerie.PortName = port_com;
                _portSerie.BaudRate = Convert.ToInt32(bps);
                if (parity)
                    _portSerie.Parity = Parity.Odd;
                else
                    _portSerie.Parity = Parity.None;
                _portSerie.DataBits = 8;
                _portSerie.StopBits = StopBits.One;
                _portSerie.Handshake = Handshake.None;
                _portSerie.Close();
                _portSerie.Open();
                this._portSerie.DataReceived += new SerialDataReceivedEventHandler(PortSerie_DataReceived);
                _return = true;
            }
            catch (UnauthorizedAccessException e)
            {
                MessageBox.Show("1 : " + e.Message);
                _return = false;
            }
            catch (System.IO.IOException e)
            {
                MessageBox.Show("2 : " + e.Message);
                _return = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("3 : " + ex.Message);
                _return = false;
                throw ex;
            }
            return _return;
        }

        private void PortSerie_DataTransmit(string data)
        {
            // If the com port has been closed, do nothing
            if (this._portSerie.IsOpen)
            {
                this._portSerie.Write(data);
            }
        }

        private bool first = false;
        // This method will be called when there is data waiting in the port's buffer
        private void PortSerie_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            // If the com port has been closed, do nothing
            if (this._portSerie.IsOpen)
            {
                // Delegate the update
                MethodInvoker action_byte_to_read = delegate
                {
                    // Read all the data waiting in the buffer
                    label_byte_to_read.Text = "Byte to read : \n" + this._portSerie.BytesToRead.ToString();
                };
                //Call the update
                label_byte_to_read.BeginInvoke(action_byte_to_read);


                string buffer = this._portSerie.ReadExisting();
                if (!first)
                {
                    if (!buffer.Contains("\n"))
                    {
                        buffer = "";
                    }
                    else
                    {
                        buffer = "";
                        first = true;
                    }
                }
                // Add the buffer to the existant received data
                this.data_receive += buffer;

                // Delegate the update of textbox_RX
                MethodInvoker action_RX = delegate { textBox_RX.AppendText(buffer); };
                textBox_RX.BeginInvoke(action_RX);
                if (this.data_receive.Contains("\n"))
                {
                    // Anlyse the received data
                    MethodInvoker action_Analyse = delegate { Analyse_SerialData(); };
                    this.BeginInvoke(action_Analyse);
                }
            }
            else
            {
                first = false;
            }
        }

        // Parsing des donn�es
        private int _erreur_count = 0;
        private char[] separator_line = new char[] { '\n', '?' };
        private char separator_data = ';';
        private void Analyse_SerialData()
        {
            //[sync byte][data length byte][data bytes][checksum byte]
            //[data bytes] = data;data;data;data;...\n

            if (data_receive != String.Empty)
            {
                List<SerialData> serialdatatmp = new List<SerialData>();
                if (data_receive.Contains(separator_line[0].ToString()) || data_receive.Contains(separator_line[1].ToString()))
                {
                    String[] lineSplited = data_receive.Split(separator_line);
                    String[] dataSplited = lineSplited[0].Split(separator_data);

                    data_receive = data_receive.Substring(lineSplited[0].Length + 1);

                    if (_log.Record)
                        _log.Write(lineSplited[0]);

                    foreach (var item in _config_COM.SerialDataList)
                    {
                        if (item.ValidData)
                            serialdatatmp.Add(item);
                    }
                    if (!dataSplited[0].Contains("START") && !dataSplited[0].Contains("STOP"))
                    {
                        if (serialdatatmp.Count == dataSplited.Length)
                        {

                            for (int i = 0; i < dataSplited.Length; i++)
                            {
                                switch (serialdatatmp[i].SelectedIndex)
                                {
                                    case 0: // Coord X (mm)
                                        MAJ_Robot_X(dataSplited[i]);
                                        break;
                                    case 1: // Coord Y (mm)
                                        MAJ_Robot_Y(dataSplited[i]);
                                        break;
                                    case 2: // Angle (degr�)
                                        MAJ_Robot_A(dataSplited[i]);
                                        break;
                                    case 3: // Objectif X,Y (mm)
                                        MAJ_Objectif_Start(dataSplited[i]);
                                        break;
                                    case 4: // Objectif X,Y (mm)
                                        MAJ_Objectif_End(dataSplited[i]);
                                        break;
                                    case 5: // Sharp Gauche (mm)
                                        if (!sharp_out)
                                            MAJ_Robot_Sharp(dataSplited[i], -45, -45);
                                        break;
                                    case 6: // Sharp Avant (mm)
                                        if (!sharp_out)
                                            MAJ_Robot_Sharp(dataSplited[i], 0, 0);
                                        break;
                                    case 7: // Sharp Droit (mm)
                                        if (!sharp_out)
                                            MAJ_Robot_Sharp(dataSplited[i], 45, 45);
                                        break;
                                    case 8: // Path : multiple point X,Y,X,Y,X,Y... (mm)
                                        MAJ_PathPoint(dataSplited[i]);
                                        break;
                                    case 9: // Path : multiple ID 1,2,3,4,5...
                                        MAJ_PathID(dataSplited[i]);
                                        break;

                                    default:
                                        break;
                                }
                            }
                        }
                        else
                        {
                            _erreur_count++;
                            //Erreur du nombre de donn�es re�ues 
                            // avec nombre de donn�es parametr� dans config_com
                            label_erreurData.Visible = true;
                            label_erreurData.Text = _erreur_count + " Erreur de data : " + lineSplited[0] + '\n'
                                + dataSplited.Length + " data re�ues au lieu de " + serialdatatmp.Count;
                        }
                    }
                }
                else
                {
                    _erreur_count++;
                    label_erreurData.Visible = true;
                    label_erreurData.Text = _erreur_count + " Erreur de feed line : '/n' manquant";
                }
            }
        }

        #endregion

        private void textBox_X_Robot_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                MAJ_Robot_X(textBox_X_Robot.Text);
            }
        }

        private void textBox_Y_Robot_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                MAJ_Robot_Y(textBox_Y_Robot.Text);
            }
        }

        private void textBox_A_Robot_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                MAJ_Robot_A(textBox_A_Robot.Text);
            }
        }

        private void textBox_diametre_robot_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                int var_out;
                if (int.TryParse(textBox_diametre_robot.Text, out var_out))
                {
                    int oldPosR1X = pixel2mm(Robot_1.Left + Robot_1.Width / 2);
                    int oldPosR1Y = pixel2mm(Robot_1.Top + Robot_1.Height / 2);
                    int oldPosR2X = pixel2mm(Robot_2.Left + Robot_2.Width / 2);
                    int oldPosR2Y = pixel2mm(Robot_2.Top + Robot_2.Height / 2);

                    int size = mm2pixel(var_out);
                    this.Robot_1.Size = new System.Drawing.Size(size, size);
                    this.Robot_2.Size = new System.Drawing.Size(size, size);

                    Robot_1.Left = mm2pixel(oldPosR1X) - Robot_1.Width / 2;
                    Robot_1.Top = mm2pixel(oldPosR1Y) - Robot_1.Height / 2;
                    Robot_2.Left = mm2pixel(oldPosR2X) - Robot_2.Width / 2;
                    Robot_2.Top = mm2pixel(oldPosR2Y) - Robot_2.Height / 2;
                }
            }
        }
        private void textBox_marge_robot_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                int var_out;
                if (int.TryParse(textBox_marge_robot.Text, out var_out))
                {
                    this.Robot_1.Tolerance = var_out;
                }
            }
        }
        private void MAJ_Robot_X(string var_s)
        {
            double var_out;
            if (double.TryParse(var_s, out var_out))
            {
                double tmp = mm2pixel((int)var_out);// - Robot_1.Width / 2;
                Robot_1.X = (int)tmp;
            }
        }
        private void MAJ_Robot_Y(string var_s)
        {
            double var_out;
            if (double.TryParse(var_s, out var_out))
            {
                double tmp = mm2pixel((int)var_out);// - Robot_1.Height / 2;
                Robot_1.Y = (int)tmp;
            }
        }
        private void MAJ_Robot_A(string var_s)
        {
            double var_out;
            if (double.TryParse(var_s, out var_out))
            {
                Robot_1.Angle = (float)var_out;
                Robot_1.radar.Angle = Robot_1.Angle;
            }
        }
        private void MAJ_Robot_Sharp(string var_s, int orient, int ID)
        {
            double var_out;
            if (!Robot_1.radar.ID_Exist(ID))
            {
                Robot_1.radar.AddItem(new RadarItem(ID, 2, Robot_1.radar.Size, orient, mm2pixel(0), Robot_1.radar.Size, Robot_1.Parent, Robot_1.radar.CustomItemColor));
                //Robot_1.radar.AddItem(new RadarItem(ID, 1, Robot_1.radar.Size, orient, mm2pixel(0), Robot_1.radar.Size, Robot_1.Parent, Robot_1.radar.CustomItemColor));
            }
            if (double.TryParse(var_s, out var_out))
            {
                Robot_1.radar.GetRadarItemByID(ID).Elevation = mm2pixel((int)var_out);
            }
        }
        char[] separator = new char[] { ',' };
        private void MAJ_Objectif_Start(string var_s)
        {
            if (var_s.Contains(separator[0].ToString()))
            {
                string[] str_tmp = var_s.Split(separator);
                double var_out1, var_out2;
                if (double.TryParse(str_tmp[0], out var_out1))
                {
                    if (double.TryParse(str_tmp[1], out var_out2))
                    {
                        double tmp1 = mm2pixel((int)var_out1);
                        Pf_Start.X = (int)tmp1;

                        double tmp2 = mm2pixel((int)var_out2);
                        Pf_Start.Y = (int)tmp2;
                    }
                }
            }
        }
        private void MAJ_Objectif_End(string var_s)
        {
            if (var_s.Contains(separator[0].ToString()))
            {
                string[] str_tmp = var_s.Split(separator);
                double var_out1, var_out2;
                if (double.TryParse(str_tmp[0], out var_out1))
                {
                    if (double.TryParse(str_tmp[1], out var_out2))
                    {
                        double tmp1 = mm2pixel((int)var_out1);
                        Pf_End.X = (int)tmp1;

                        double tmp2 = mm2pixel((int)var_out2);
                        Pf_End.Y = (int)tmp2;
                    }
                }
            }
        }
        private void MAJ_PathPoint(string var_s)
        {
            path.Clear();
            if (Pf_Start != null)
                path.Add(new Point(Pf_Start.X, pictureBox_Map.Height - Pf_Start.Y));
            if (var_s.Contains(separator[0].ToString()))
            {
                string[] str_tmp = var_s.Split(separator);
                int reste = 0;
                Math.DivRem(str_tmp.Length, 2, out reste);
                if (reste == 0)
                {
                    double var_out1, var_out2;
                    for (int i = 0; i < str_tmp.Length; i = i + 2)
                    {
                        if (double.TryParse(str_tmp[i], out var_out1))
                        {
                            if (double.TryParse(str_tmp[i + 1], out var_out2))
                            {
                                path.Add(new Point(mm2pixel((int)var_out1), pictureBox_Map.Height - mm2pixel((int)var_out2)));
                            }
                        }
                    }
                }
            }
        }
        private void MAJ_PathID(string var_s)
        {
            path.Clear();
            if (var_s.Contains(separator[0].ToString()))
            {
                string[] str_tmp = var_s.Split(separator);
                int var_out;
                for (int i = 0; i < str_tmp.Length; i++)
                {
                    if (int.TryParse(str_tmp[i], out var_out))
                    {
                        FirmwareRobot.t_vertex t = FirmwareRobot.GetVertex(var_out);
                        path.Add(new Point(mm2pixel((int)FirmwareRobot.GetVertex(var_out).point.x), pictureBox_Map.Height - mm2pixel((int)FirmwareRobot.GetVertex(var_out).point.y)));
                    }
                }
            }
        }
        
        private void timer_update(object state)
        {
            if (_log.Simulation)
            {
                MethodInvoker action_track = delegate
                {
                    if (watch1 == null)
                        watch1 = Stopwatch.StartNew();
                    watch1.Stop();
                    var elapsedms = watch1.ElapsedMilliseconds;
                    if (_graph.Enable)
                        _graph.add_Point((int)elapsedms, "Timer track", "trackbar_update");

                    if (trackBar_log.Value < trackBar_log.Maximum)
                        trackBar_log.Value++;
                    watch1 = Stopwatch.StartNew();
                };
                trackBar_log.BeginInvoke(action_track);
            }
        }

        List<Point> path = new List<Point>();
        private Stopwatch watch_update_robot_2;
        private void timer_update_robot_Tick(object sender, EventArgs e)
        {
            if (watch_update_robot == null)
                watch_update_robot = Stopwatch.StartNew();
            if (watch_update_robot_2 == null)
                watch_update_robot_2 = Stopwatch.StartNew();
            watch_update_robot_2 = Stopwatch.StartNew();

            watch_update_robot.Stop();
            var elapsedms = watch_update_robot.ElapsedMilliseconds;
            if (_graph.Enable)
                _graph.add_Point((int)elapsedms, "Timer", "between 2 ticks");

            
            if (visiGraphEnable && MAJvisiGraphEnable)
                MAJ_VisiGraph();
            
            if (robot_Interface.Running)
            {
                Robot_1.IsMovable = false;
                while (indexLecture != FirmwareRobot.IndexUart())
                {
                    StringBuilder message = new StringBuilder(128);
                    FirmwareRobot.MessageUart(indexLecture++, message);
                    data_receive += message.ToString();
                    if (indexLecture >= 100)
                        indexLecture = 0;
                    // Anlyse the received data
                    MethodInvoker action_Analyse = delegate { Analyse_SerialData(); };
                    this.BeginInvoke(action_Analyse);
                };
            }
            else
            {
                Robot_1.IsMovable = true;
                indexLecture = 0;
                Pf_Start.X = 0;
                Pf_Start.Y = 0;
                Pf_End.X = 0;
                Pf_End.Y = 0;
            }

            textBox_X_Robot.Text = (pixel2mm(Robot_1.X)).ToString();
            textBox_Y_Robot.Text = (pixel2mm(Robot_1.Y)).ToString();
            textBox_A_Robot.Text = Robot_1.Angle.ToString();

            double dist = Math.Sqrt((Robot_2.X - Robot_1.X) * (Robot_2.X - Robot_1.X) + (Robot_2.Y - Robot_1.Y) * (Robot_2.Y - Robot_1.Y));
            label_dist.Text = pixel2mm((int)dist).ToString();

            double angl;
            angl = Math.Atan2(Robot_2.Y - Robot_1.Y, Robot_2.X - Robot_1.X) * 180 / Math.PI - Robot_1.Angle;

            if (angl < -180)
                angl += 360;
            else if (angl > 180)
                angl -= 360;

            label_angl.Text = angl.ToString();

            //double delta_angle = Math.Atan2(Robot_2.Height / 2, dist) * 180 / Math.PI;
            double delta_angle = Math.Atan2(mm2pixel(80/2), dist) * 180 / Math.PI; //rayon du mat de balise
            if (sharp_out)
            {
                foreach (var item in Robot_1.radar.ItemList)
                {
                    if ((angl - delta_angle) < item.Azimuth + 10 && (angl + delta_angle) > item.Azimuth - 10)
                    {
                        item.Elevation = (int)dist /*- Robot_2.Height / 2*/;
                    }
                    else
                        item.Elevation = Robot_1.radar.Size;

                    if (robot_Interface.Running)
                    {
                        int index = Robot_1.radar.ItemList.IndexOf(item);
                        float dist_tmp = pixel2mm(item.Elevation);
                        //FirmwareRobot.SetSharp(Robot_1.radar.ItemList.IndexOf(item), pixel2mm(item.Elevation));
                    }
                }
            }

            //pictureBox_Map.Invalidate();
            pictureBox_Map.Refresh();
            //pictureBox_Map.Update();

            var elapsedms_2 = watch_update_robot_2.ElapsedMilliseconds;
            if (_graph.Enable)
                _graph.add_Point((int)elapsedms_2, "Timer_2", "function time");

            watch_update_robot = Stopwatch.StartNew();
        }

        private void Form_Mecapi_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_log.Record)
                _log.StopLog();
            if (File.Exists(FirmwareRobot.DLL))
                FirmwareRobot.AbortFirmware();
            while (robot_Interface.Running) ;
            if (FirmwareRobot.DynamicLibrary())
                FirmwareRobot.UnloadImportedDll();

            Console.WriteLine("Robot thread has terminated.");
            Settings.Default.Save();
        }

        private bool map_double_click = false;
        private void pictureBox_Map_DoubleClick(object sender, EventArgs e)
        {
            map_double_click = !map_double_click;

            int oldPosR1X = pixel2mm(Robot_1.Left + Robot_1.Width / 2);
            int oldPosR1Y = pixel2mm(Robot_1.Top + Robot_1.Height / 2);
            int oldPosR2X = pixel2mm(Robot_2.Left + Robot_2.Width / 2);
            int oldPosR2Y = pixel2mm(Robot_2.Top + Robot_2.Height / 2);
            int oldSizeR1 = pixel2mm(Robot_1.Size.Height);
            int oldSizeR2 = pixel2mm(Robot_2.Size.Height);

            double coefSize = 1;

            if (map_double_click)
            {
                pictureBox_Map.Size = new Size(1200, 800);
                coefSize = 2;
            }
            else
            {
                pictureBox_Map.Size = new Size(600, 400);
                coefSize = 0.5;
            }

            if (e != null)
            {
                {
                    Robot_1.Size = new Size(mm2pixel(oldSizeR1), mm2pixel(oldSizeR1));
                    Robot_2.Size = new Size(mm2pixel(oldSizeR2), mm2pixel(oldSizeR2));
                    textBox_diametre_robot.Text = pixel2mm(Robot_1.Size.Height).ToString();
                }
                Robot_1.radar.Size = (int)(Robot_1.radar.Size * coefSize);
            }

            Robot_1.Left = mm2pixel(oldPosR1X) - Robot_1.Width / 2;
            Robot_1.Top = mm2pixel(oldPosR1Y) - Robot_1.Height / 2;
            Robot_2.Left = mm2pixel(oldPosR2X) - Robot_2.Width / 2;
            Robot_2.Top = mm2pixel(oldPosR2Y) - Robot_2.Height / 2;

            Resize_Form_Main();
        }

        private void pictureBox_Map_MouseMove(object sender, MouseEventArgs e)
        {
            textBox_Mouse.Text = String.Format("Mouse X: {0}; Y: {1}", pixel2mm(e.X), pixel2mm(pictureBox_Map.Height - e.Y));
        }

        public int pixel2mm(int pixel)
        {
            double _tmp = pixel;
            _tmp = _tmp * 3000 / pictureBox_Map.Width;
            return (int)_tmp;
        }

        public int mm2pixel(int mm)
        {
            double _tmp = mm * pictureBox_Map.Width / 3000;
            return (int)_tmp;
        }


        private void MenuItemDatasCOM_Click(object sender, EventArgs e)
        {
            if (!_config_COM.Visible)
            {
                _config_COM.Show();
            }
        }

        private void menuItem_COM_Click(object sender, EventArgs e)
        {
            if (menuItem_COM.Checked)
            {
                menuItem_COM.Checked = false;
                panel_Com.Visible = false;
            }
            else
            {
                menuItem_COM.Checked = true;
                panel_Com.Visible = true;
            }
            Resize_Form_Main();
        }

        private void menuItemSplashScreen_Click(object sender, EventArgs e)
        {
            if (menuItemSplashScreen.Checked)
            {
                menuItemSplashScreen.Checked = false;
                Settings.Default.SplashScreen = false;
            }
            else
            {
                menuItemSplashScreen.Checked = true;
                Settings.Default.SplashScreen = true;
            }
        }

        private void menuItem_MAP_Param_Click(object sender, EventArgs e)
        {
            if (menuItem_MAP_Param.Checked)
            {
                menuItem_MAP_Param.Checked = false;
                panel_Robot.Visible = false;
            }
            else
            {
                menuItem_MAP_Param.Checked = true;
                panel_Robot.Visible = true;
            }
            Resize_Form_Main();
        }

        private void menuItem_MAP_Click(object sender, EventArgs e)
        {
            if (menuItem_MAP.Checked)
            {
                menuItem_MAP.Checked = false;
                pictureBox_Map.Visible = false;
            }
            else
            {
                menuItem_MAP.Checked = true;
                pictureBox_Map.Visible = true;
            }
            Resize_Form_Main();
        }

        private void menuItem_Virtual_Click(object sender, EventArgs e)
        {
            if (menuItem_Virtual.Checked)
            {
                menuItem_Virtual.Checked = false;
                robot_Interface.Visible = false;
            }
            else
            {
                menuItem_Virtual.Checked = true;
                robot_Interface.Visible = true;
            }
            Resize_Form_Main();
        }

        private void Resize_Form_Main()
        {
            int loc2, loc3, loc4, loc5;

            if (menuItem_COM.Checked)
            {
                loc2 = panel_Com.Width;
                panel_Com.Visible = true;
            }
            else
            {
                loc2 = 0;
                panel_Com.Visible = false;
            }

            if (menuItem_MAP_Param.Checked)
            {
                loc3 = loc2 + panel_Robot.Width;
                panel_Robot.Visible = true;
            }
            else
            {
                loc3 = loc2 + 0;
                panel_Robot.Visible = false;
            }

            if (menuItem_MAP.Checked)
            {
                loc4 = loc3 + pictureBox_Map.Width;
                pictureBox_Map.Visible = true;
            }
            else
            {
                loc4 = loc3 + 0;
                pictureBox_Map.Visible = false;
            }

            if (menuItem_Virtual.Checked)
            {
                loc5 = loc4 + robot_Interface.Width;
                robot_Interface.Visible = true;
            }
            else
            {
                loc5 = loc4 + 0;
                robot_Interface.Visible = false;
            }

            panel_Com.Location = new Point(0, 25);
            panel_Robot.Location = new Point(loc2, 25);
            pictureBox_Map.Location = new Point(loc3, 25);
            robot_Interface.Location = new Point(loc4, 25);

            menu_Log.Location = new Point(menu_Principal.Width, 0);
            _list_affichage = new Boolean[4];

            _list_affichage[0] = menuItem_COM.Checked;
            _list_affichage[1] = menuItem_MAP_Param.Checked;
            _list_affichage[2] = menuItem_MAP.Checked;
            _list_affichage[3] = menuItem_Virtual.Checked;

            Settings.Default.List_Affichage = _list_affichage;
            Settings.Default.Save();
        }

        private void menuItem_Save_Click(object sender, EventArgs e)
        {
            Settings.Default.Save();
        }

        private void menuItem_Quit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        private void menuItem_About_Click(object sender, EventArgs e)
        {
            AboutBox AB = new AboutBox();
            AB.Show();
        }

        private void buttonGraph_Click(object sender, EventArgs e)
        {
            if (_graph.Visible)
            {
                _graph.Visible = false;
                _graph.Enable = false;
            }
            else
            {
                _graph.Visible = true;
                _graph.Enable = true;
            }
        }

        private void comboBox_Port_Serie_Click(object sender, EventArgs e)
        {
            this.comboBox_Port_Serie.Items.Clear();
            this.comboBox_Port_Serie.Items.AddRange(SerialPort.GetPortNames());
        }

        private void menuItem_RadarColor_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();
            Robot_1.radar.CustomItemColor = colorDialog1.Color;
            foreach (var item in Robot_1.radar.ItemList)
            {
                item.ColorItem(colorDialog1.Color);
            }
            Bitmap bp = new Bitmap(8, 8);
            Graphics g = Graphics.FromImage(bp);
            g.FillRectangle(new SolidBrush(colorDialog1.Color), 0, 0, 8, 8);
            menuItem_RadarColor.Image = bp;
            Settings.Default.Item_Color = colorDialog1.Color;
        }

        private void menuItem_LineColor_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();
            Robot_1.radar.CustomLineColor = colorDialog1.Color;
            Bitmap bp = new Bitmap(8, 8);
            Graphics g = Graphics.FromImage(bp);
            g.FillRectangle(new SolidBrush(colorDialog1.Color), 0, 0, 8, 8);
            menuItem_LineColor.Image = bp;
            Settings.Default.Line_Color = colorDialog1.Color;
        }

        private void menuItem_Record_Click(object sender, EventArgs e)
        {
            if (!_log.Record)
            {
                menuItem_Start.Enabled = false;
                menuItem_Stop.Enabled = false;
                menuItem_Ouvrir.Enabled = false;
                menuItem_Delete.Enabled = false;
                _log.StartLog();
                menuItem_Record.Text = "Stop Recording";
            }
            else
            {
                _log.StopLog();
                menuItem_Record.Text = "Record";
                menuItem_Start.Enabled = true;
                menuItem_Stop.Enabled = false;
                menuItem_Ouvrir.Enabled = true;
                menuItem_Delete.Enabled = true;
                update_trackbar();
            }
        }

        private void menuItem_Start_Click(object sender, EventArgs e)
        {
            Robot_1.IsMovable = false;
            if (_log.Read())
            {
                label_erreurData.Text = "";
                label_erreurData.Visible = false;
                menuItem_Record.Enabled = false;
                menuItem_Start.Enabled = false;
                menuItem_Stop.Enabled = true;
                menuItem_Ouvrir.Enabled = false;
                trackBar_log.Enabled = false;
                update_trackbar();
                _log.StartSimul();
                timer_log.Change(0, 50);
            }
            else
            {
                label_erreurData.Text = "No File To Read !";
                label_erreurData.Visible = true;
            }
        }

        private void update_trackbar()
        {
            label_trackBar_Start.Text = _log.GetTime(0);
            label_trackBar_End.Text = _log.GetTime(_log.Count - 1);
            label_trackBar_Max.Text = _log.Count.ToString();
            trackBar_log.Maximum = _log.Count - 1;
            trackBar_log.Minimum = 0;
            trackBar_log.Value = 0;
        }

        private void menuItem_Stop_Click(object sender, EventArgs e)
        {
            Robot_1.IsMovable = true;
            _log.StopSimul();
            menuItem_Record.Enabled = true;
            menuItem_Start.Enabled = true;
            menuItem_Stop.Enabled = false;
            menuItem_Ouvrir.Enabled = true;
            trackBar_log.Enabled = true;
        }

        private void menuItem_Delete_Click(object sender, EventArgs e)
        {
            DialogResult userClicked = MessageBox.Show("Delete ALL Log Files ?", "Delete Log Files", MessageBoxButtons.YesNo);
            if (userClicked == System.Windows.Forms.DialogResult.Yes)
            {
                _log.DeleteLogFiles();
                menuItem_Start.Enabled = false;
                menuItem_Stop.Enabled = false;
            }
        }

        private void menuItem_Ouvrir_Click(object sender, EventArgs e)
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
            DialogResult userClicked = openFileDialog1.ShowDialog();

            // Process input if the user clicked OK.
            if (userClicked == DialogResult.OK)
            {
                _log.SetFileToRead = openFileDialog1.FileName;
                _log.Read();
                update_trackbar();
                menuItem_Start.Enabled = true;
                trackBar_log.Enabled = true;
            }
        }

        private void comboBox_Map_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox_Map.SelectedIndex)
            {
                case 0:
                    pictureBox_Map.Image = Resources.terrain;
                    break;
                case 1:
                    pictureBox_Map.Image = Resources.terrain_grid;
                    break;
                case 2:
                    pictureBox_Map.Image = Resources.terrain_cls;
                    break;
                case 3:
                    pictureBox_Map.Image = Resources.terrain_cls_grid;
                    break;
                case 4:
                    pictureBox_Map.Image = Resources.terrain_2015;
                    break;
                case 5:
                    pictureBox_Map.Image = Resources.terrain_2015_grid;
                    break;
                case 6:
                    pictureBox_Map.Image = Resources.terrain_2017;
                    break;
                case 7:
                    pictureBox_Map.Image = Resources.terrain_2017_grid;
                    break;
                case 8:
                    pictureBox_Map.Image = Resources.terrain_2023;
                    break;
                case 9:
                    pictureBox_Map.Image = Resources.terrain_2023_Full;
                    break;
                case 10:
                    pictureBox_Map.Image = Resources.terrain_2023_Img;
                    break;
                case 11:
                    pictureBox_Map.Image = Resources.terrain_2024;
                    break;
                default:
                    break;
            }
            Settings.Default.IndexMap = comboBox_Map.SelectedIndex;
        }

        private void trackBar_log_ValueChanged(object sender, EventArgs e)
        {
            label_trackBar_Value.Text = trackBar_log.Value.ToString() + " = " + _log.GetTime(trackBar_log.Value);
            label_trackBar_Data.Text = _log.GetData(trackBar_log.Value);
            data_receive = _log.GetData(trackBar_log.Value);
            Analyse_SerialData();

            if (_log.Simulation)
            {
                int time_start, time_start2, time_start3, time_end, time_end2, time_end3;
                char[] separator = new char[] { '\'', ':' };
                string[] time_str = _log.GetTime(trackBar_log.Value).Split(separator);
                if (time_str[0] != "")
                {
                    if (time_str[2] != "" && time_str[3] != "")
                    {
                        if (!Int32.TryParse(time_str[2], out time_start2))
                            time_start2 = 0;
                        if (!Int32.TryParse(time_str[3], out time_start3))
                            time_start3 = 0;

                        time_str = _log.GetTime(trackBar_log.Value + 1).Split(separator);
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

                                timer_log.Change(time_end - time_start, 10000);
                            }
                        }
                    }
                }
                if (trackBar_log.Value >= trackBar_log.Maximum)
                    menuItem_Stop_Click(null, null);
            }
        }

        private void button_Manual_Receive_Click(object sender, EventArgs e)
        {
            data_receive = textBox_RX.Text;
            int var_out;
            if (int.TryParse(textBox_Timer_Manual_Receive.Text, out var_out))
                this.timer_manual_receive.Interval = var_out;
            else
            {
                this.timer_manual_receive.Interval = 50;
                textBox_Timer_Manual_Receive.Text = "50";
            }
            this.timer_manual_receive.Enabled = true;
        }

        private Boolean sharp_out = true;
        private void button_sharp_IO_Click(object sender, EventArgs e)
        {
            sharp_out = !sharp_out;
            if (sharp_out)
            {
                button_sharp_IO.Text = "Sharp Exported";
            }
            else
            {
                button_sharp_IO.Text = "Sharp Imported";
            }
        }
        private void button_sharp_enable_Click(object sender, EventArgs e)
        {
            if (Robot_1.radar.Enable)
            {
                button_sharp_enable.Text = "Sharp Disable";
                Robot_1.radar.Size = 10;
            }
            else
            {
                button_sharp_enable.Text = "Sharp Enable";
                Robot_1.radar.Size = mm2pixel(1500);
            }
            int i;
            for (i = -90; i <= 90; i += 20)
            {
                MAJ_Robot_Sharp("1500", i, i);
            }
            Robot_1.radar.Enable = !Robot_1.radar.Enable;
        }

        string[] messageUart = new string[100];
        int indexLecture = 0;
        private void timer_transmit_uart_Tick(object sender, EventArgs e)
        {
            if (sharp_out && Robot_1.radar.Enable)
            {
                string data_tmp = "";
                string data = "";
                StringBuilder strBuild;
                int byte_to_write = 1;
                foreach (var item in Robot_1.radar.ItemList)
                {
                    data_tmp += (pixel2mm(item.Elevation)/10).ToString();
                    data_tmp += ";";
                }
                byte_to_write += data_tmp.Length;
                data = "S" + byte_to_write.ToString() + ";" + data_tmp + '\n';
                if (this._portSerie.IsOpen)
                    this.PortSerie_DataTransmit(data);
                strBuild = new StringBuilder(data);
                
                
                if (robot_Interface.Running)
                    FirmwareRobot.SendUART(strBuild);
                
                textBox_TX.Text = data + '\n';
            }
        }

        private Stopwatch watch_pictureBox_Map_Paint;
        private Stopwatch watch_pictureBox_Map_Paint2;
        private void pictureBox_Map_Paint(object sender, PaintEventArgs e)
        {
            if (watch_pictureBox_Map_Paint2 == null)
                watch_pictureBox_Map_Paint2 = Stopwatch.StartNew();
            if (watch_pictureBox_Map_Paint == null)
                watch_pictureBox_Map_Paint = Stopwatch.StartNew();

            watch_pictureBox_Map_Paint2 = Stopwatch.StartNew();

            watch_pictureBox_Map_Paint.Stop();
            var elapsedms = watch_pictureBox_Map_Paint.ElapsedMilliseconds;
            if (_graph.Enable)
                _graph.add_Point((int)elapsedms, "Timer_3", "between 2 paint");

            base.OnPaint(e);

            Graphics g = e.Graphics;
            /*g.SmoothingMode = SmoothingMode.AntiAlias;
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.InterpolationMode = InterpolationMode.Bicubic;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;*/
            g.SmoothingMode = SmoothingMode.HighSpeed;
            g.CompositingQuality = CompositingQuality.HighSpeed;
            g.InterpolationMode = InterpolationMode.Low;
            g.SmoothingMode = SmoothingMode.HighSpeed;
            g.TextRenderingHint = TextRenderingHint.SystemDefault;
    
            //Dessine la contour de la map
            /*g.CompositingQuality = CompositingQuality.GammaCorrected;
            g.DrawRectangle(Pens.Black, 0, 0, base.Width, base.Height);*/
            
            Pen pen;
            if (path != null && robot_Interface.Running)
            {
                foreach (var point in path)
                    g.DrawRectangle(Pens.Black, point.X - 2.0f, point.Y - 2.0f, 4.0f, 4.0f);
                if (path.Count > 1)
                {
                    pen = new Pen(Color.Blue, 3.0f);
                    g.DrawLines(pen, path.ToArray());
                }
            }

            int x1, x2, y1, y2, r;
            if (robot_Interface.Running)
            {
                /*robotF = FirmwareRobot.GetRobot();
                vertexList[0].X = mm2pixel(robotF.mm.x);
                vertexList[0].Y = mm2pixel(robotF.mm.y);

                Robot_1.X = vertexList[0].X;
                Robot_1.Y = vertexList[0].Y;
                Robot_1.Angle = robotF.deg;*/
            }

            if (visiGraphEnable)
            {
                SolidBrush brushOpacity;
                int radius_robot = Robot_1.Size.Height / 2;
                int margin = mm2pixel(Robot_1.Tolerance);
                pen = new Pen(Color.Green, 2.0f);
                brushOpacity = ColorOpacity(Color.Green, 16);
                for (int i = 0; i < Vertex.MAX_VERTEX; i++)
                {
                    g.DrawRectangle(pen, vertexList[i].X - 5.0f, pictureBox_Map.Height - vertexList[i].Y - 5.0f, 10.0f, 10.0f);
                    //g.FillRectangle(brushOpacity, vertexList[i].X - 5.0f, pictureBox_Map.Height - vertexList[i].Y - 5.0f, 10.0f, 10.0f);
                    //if (i == 0)
                        //g.FillRectangle(ColorOpacity(Color.Green, 100), vertexList[i].X - 5.0f, pictureBox_Map.Height - vertexList[i].Y - 5.0f, 10.0f, 10.0f);

                    if (Vertex.doubleClick)
                    {
                        Boolean alone = true;
                        for (int j = 0; j < Vertex.MAX_VERTEX; j++)
                        {
                            if (vertexList[j].Is_AdjacentTo(i))
                            {
                                alone = false;
                                g.DrawLine(new Pen(Color.LightGray, 1.0f), vertexList[j].X, pictureBox_Map.Height - vertexList[j].Y, vertexList[i].X, pictureBox_Map.Height - vertexList[i].Y);
                            }
                        }
                        if (alone)
                        {
                            g.DrawRectangle(new Pen(Color.Fuchsia, 2.0f), vertexList[i].X - 5.0f, pictureBox_Map.Height - vertexList[i].Y - 5.0f, 10.0f, 10.0f);
                            //g.FillRectangle(ColorOpacity(Color.Fuchsia, 16), vertexList[i].X - 5.0f, pictureBox_Map.Height - vertexList[i].Y - 5.0f, 10.0f, 10.0f);
                        }
                    }
                    if (Vertex.IDclicked != -1)
                    {
                        if (vertexList[Vertex.IDclicked].Is_AdjacentTo(i))
                        {
                            //x1 = pixel2mm(vertexList[Vertex.IDclicked].X);
                            //y1 = pixel2mm(vertexList[Vertex.IDclicked].Y);
                            //x2 = pixel2mm(vertexList[i].X);
                            //y2 = pixel2mm(vertexList[i].Y);
                            g.DrawLine(pen, vertexList[Vertex.IDclicked].X, pictureBox_Map.Height - vertexList[Vertex.IDclicked].Y, vertexList[i].X, pictureBox_Map.Height - vertexList[i].Y);
                        }
                    }
                    if (Vertex.IDhover != -1)
                    {
                        if (vertexList[Vertex.IDhover].Is_AdjacentTo(i))
                        {
                            g.DrawLine(pen, vertexList[Vertex.IDhover].X, pictureBox_Map.Height - vertexList[Vertex.IDhover].Y, vertexList[i].X, pictureBox_Map.Height - vertexList[i].Y);
                        }
                    }
                }
                pen = new Pen(Color.Red, 5.0f);
                for (int i = 0; i < Vertex.MAX_SEGMENT; i++)
                {
                    x1 = mm2pixel(segmentList[i].getSegmentP1.x);
                    y1 = mm2pixel(segmentList[i].getSegmentP1.y);
                    x2 = mm2pixel(segmentList[i].getSegmentP2.x);
                    y2 = mm2pixel(segmentList[i].getSegmentP2.y);
                    g.DrawLine(pen, x1, pictureBox_Map.Height - y1, x2, pictureBox_Map.Height - y2);
                }
                pen = new Pen(Color.Red, 2.0f);
                brushOpacity = ColorOpacity(Color.Red, 16);
                for (int i = 0; i < Vertex.MAX_CIRCLE; i++)
                {
                    //x1 = pixel2mm(circleList[i].X);
                    //y1 = pixel2mm(circleList[i].Y);
                    r = mm2pixel(circleList[i].getRadius) + radius_robot + margin;
                    g.DrawEllipse(pen, circleList[i].X - r, pictureBox_Map.Height - circleList[i].Y - r, r * 2, r * 2);
                    g.FillEllipse(brushOpacity, circleList[i].X - r, pictureBox_Map.Height - circleList[i].Y - r, r * 2, r * 2);
                }
                pen = new Pen(Color.Blue, 2.0f);
                brushOpacity = ColorOpacity(Color.Blue, 16);
                int radius = 0;
                for (int i = 0; i < Vertex.MAX_OBSTACLE; i++)
                {
                    radius = obstacleList[i].getRadius;
                    if (radius != 0)
                    {
                        r = mm2pixel(radius) + radius_robot + margin;
                        g.DrawEllipse(pen, obstacleList[i].X - r, pictureBox_Map.Height - obstacleList[i].Y - r, r * 2, r * 2);
                        g.FillEllipse(brushOpacity, obstacleList[i].X - r, pictureBox_Map.Height - obstacleList[i].Y - r, r * 2, r * 2);
                    }
                }
                pen = new Pen(Color.Violet, 2.0f);
                brushOpacity = ColorOpacity(Color.Violet, 16);
                for (int i = 0; i < Vertex.MAX_FALSE_OBSTACLE; i++)
                {
                    r = mm2pixel(falseObstacleList[i].getRadius) + radius_robot + margin;
                    if (r != 0)
                    {
                        g.DrawEllipse(pen, falseObstacleList[i].X - r, pictureBox_Map.Height - falseObstacleList[i].Y - r, r * 2, r * 2);
                        g.FillEllipse(brushOpacity, falseObstacleList[i].X - r, pictureBox_Map.Height - falseObstacleList[i].Y - r, r * 2, r * 2);
                    }
                }
                pen = new Pen(Color.Red, 2.0f);
                brushOpacity = ColorOpacity(Color.Red, 16);
                g.DrawRectangle(pen, 0, 0, pictureBox_Map.Width, radius_robot);
                g.FillRectangle(brushOpacity, 0, 0, pictureBox_Map.Width, radius_robot);
                g.DrawRectangle(pen, 0, 0, radius_robot, pictureBox_Map.Height);
                g.FillRectangle(brushOpacity, 0, 0, radius_robot, pictureBox_Map.Height);
                g.DrawRectangle(pen, pictureBox_Map.Width - radius_robot, 0, radius_robot, pictureBox_Map.Height);
                g.FillRectangle(brushOpacity, pictureBox_Map.Width - radius_robot, 0, radius_robot, pictureBox_Map.Height);
                g.DrawRectangle(pen, 0, pictureBox_Map.Height - radius_robot, pictureBox_Map.Width, radius_robot);
                g.FillRectangle(brushOpacity, 0, pictureBox_Map.Height - radius_robot, pictureBox_Map.Width, radius_robot);

            }

            var elapsedms_2 = watch_pictureBox_Map_Paint2.ElapsedMilliseconds;
            if (_graph.Enable)
                _graph.add_Point((int)elapsedms_2, "Timer_4", "paint time");

            watch_pictureBox_Map_Paint = Stopwatch.StartNew();
            
        }
        SolidBrush ColorOpacity(Color color, int alpha)
        {
            return new SolidBrush(Color.FromArgb(alpha, color));
        }
        private void label_erreur_data_DoubleClick(object sender, EventArgs e)
        {
            _erreur_count = 0;
            label_erreurData.Visible = false;
            label_erreurData.Text = "Erreur de data : ";
        }

        private void Form_Mecapi_Load(object sender, EventArgs e)
        {
            pictureBox_Map_DoubleClick(null, null);

            Robot_1.Init(pictureBox_Map, Resources.robot_3, null, mm2pixel(940), mm2pixel(250), 45);
            Robot_2.Init(pictureBox_Map, null/*Resources.robot_chris*/, Brushes.Blue, mm2pixel(2100), mm2pixel(200), 0);
            Robot_1.Size = new Size(104, 104);
            Robot_2.Size = new Size(104, 104);

            Robot_1.Tolerance = 30;

            textBox_diametre_robot.Text = pixel2mm(Robot_1.Size.Height).ToString();
            textBox_marge_robot.Text = Robot_1.Tolerance.ToString();

            Robot_1.radar.Size = mm2pixel(1500);

            Pf_Start.Init(pictureBox_Map, null, Brushes.Green, mm2pixel(0), mm2pixel(0), 0);
            Pf_End.Init(pictureBox_Map, null, Brushes.Red, mm2pixel(0), mm2pixel(0), 0);
            Pf_Start.Size = new Size(10, 10);
            Pf_End.Size = new Size(10, 10);

            for (int i = 0; i < vertexList.Length; i++)
            {
                vertexList[i] = new Vertex(2, 10);
                vertexList[i].Init(this.pictureBox_Map, Brushes.Transparent, 0, 0, i);
            }
            for (int i = 0; i < circleList.Length; i++)
            {
                circleList[i] = new Vertex(1, 10);
                circleList[i].Init(this.pictureBox_Map, Brushes.Transparent, 0, 0, i);
            }
            for (int i = 0; i < segmentList.Length; i++)
            {
                segmentList[i] = new Vertex(0, 10);
                segmentList[i].Init(this.pictureBox_Map, Brushes.Transparent, 0, 0, i);
            }
            for (int i = 0; i < obstacleList.Length; i++)
            {
                obstacleList[i] = new Vertex(1, 10);
                obstacleList[i].Init(this.pictureBox_Map, Brushes.Transparent, 0, 0, i);
            }
            for (int i = 0; i < falseObstacleList.Length; i++)
            {
                falseObstacleList[i] = new Vertex(1, 10);
                falseObstacleList[i].Init(this.pictureBox_Map, Brushes.Transparent, 0, 0, i);
            }
            button_sharp_enable_Click(null, null);
            this.DesktopLocation = new Point(0, 0);



            this.timer_update_robot.Enabled = true;

            //CopyDLL();

            Bitmap bp;
            Graphics g;
            bp = new Bitmap(8, 8);
            g = Graphics.FromImage(bp);
            g.FillRectangle(new SolidBrush(Settings.Default.Item_Color), 0, 0, 8, 8);
            menuItem_RadarColor.Image = bp;
            bp = new Bitmap(8, 8);
            g = Graphics.FromImage(bp);
            g.FillRectangle(new SolidBrush(Settings.Default.Line_Color), 0, 0, 8, 8);
            menuItem_LineColor.Image = bp;

            menuItemSplashScreen.Checked = Settings.Default.SplashScreen;
        }


        private void button_ClientSocket_Click(object sender, EventArgs e)
        {
            label_erreurConnexion.Text = "";
            label_erreurConnexion.Visible = true;
            AsynchronousClient client = new AsynchronousClient();
            int result = client.StartClient(textBox_ServerAddress.Text, textBox_ServerPort.Text);
            switch (result)
            {
                case 0:
                    label_erreurConnexion.Text = "Connexion en attente";
                    label_erreurConnexion.ForeColor = Color.DarkGreen;
                    break;
                case 1:
                    label_erreurConnexion.Text = "IP Address not valid";
                    label_erreurConnexion.ForeColor = Color.Red;
                    break;
                case 2:
                    label_erreurConnexion.Text = "Port not valid";
                    label_erreurConnexion.ForeColor = Color.Red;
                    break;
                case 4:
                    label_erreurConnexion.Text = "Ping not reachable";
                    label_erreurConnexion.ForeColor = Color.Red;
                    break;
                case 6:
                    label_erreurConnexion.Text = "Erreur de connexion au server !";
                    label_erreurConnexion.ForeColor = Color.Red;
                    break;
                case 99:
                    label_erreurConnexion.Text = "Exception caych Error";
                    label_erreurConnexion.ForeColor = Color.Red;
                    break;
                default:
                    label_erreurConnexion.Text = "Erreur !";
                    label_erreurConnexion.ForeColor = Color.Red;
                    break;
            }

        }

        private void comboBox_Port_Serie_SelectedIndexChanged(object sender, EventArgs e)
        {
            button_open_uart.Enabled = true;
        }

        private void menu_BuildFirmware_Click(object sender, EventArgs e)
        {
            //STOP THE FIRMWARE BEFORE UNLOAD !!! or app will crash
            if (File.Exists(FirmwareRobot.DLL))
                FirmwareRobot.AbortFirmware();
            while (robot_Interface.Running) ;
            robot_Interface.Enabled = false;

            //Download this before run it !
            //MSBUILD 2013 https://www.microsoft.com/fr-FR/download/details.aspx?id=40760
            //MSBUILD 2015 https://www.microsoft.com/fr-fr/download/details.aspx?id=48159
            //MSBUILD 2019 https://visualstudio.microsoft.com/fr/downloads/?q=build+tools&rr=https%3A%2F%2Fdocs.microsoft.com%2Ffr-fr%2Fvisualstudio%2Fmsbuild%2Fmsbuild%3Fview%3Dvs-2019
            //MSBUILD 2022 https://aka.ms/vs/17/release/vs_BuildTools.exe
            //             https://visualstudio.microsoft.com/downloads/?q=build+tools
            string strCmdText;

            //strCmdText = "/K \"\"C:/Program Files (x86)/MSBuild/14.0/Bin/MSBuild.exe\" \"../Firmware/Firmware.vcxproj\"";
            //strCmdText = "/K \"\"C:/Program Files (x86)/Microsoft Visual Studio/2022/BuildTools/MSBuild/Current/Bin/MSBuild.exe\" \"../Firmware/Firmware.vcxproj\" /p:Outdir=../Debug/";
            strCmdText = "/K \"\"C:/Program Files (x86)/Microsoft Visual Studio/2022/BuildTools/MSBuild/Current/Bin/MSBuild.exe\" \"../Firmware/Firmware.vcxproj\"";
            //Cmd:  "C:/Program Files (x86)/Microsoft Visual Studio/2022/BuildTools/MSBuild/Current/Bin/MSBuild.exe" "../Firmware/Firmware.vcxproj"

            // Start a process and raise an event when done.
            System.Diagnostics.Process myBuildProcess = new Process();
            myBuildProcess.StartInfo.FileName = "CMD.exe";
            myBuildProcess.StartInfo.Verb = "Build";
            myBuildProcess.StartInfo.CreateNoWindow = false;
            //myBuildProcess.EnableRaisingEvents = true;
            //myBuildProcess.Exited += new EventHandler(myBuildProcess_Exited);
            myBuildProcess.StartInfo.Arguments = strCmdText;
            myBuildProcess.StartInfo.UseShellExecute = false;
            myBuildProcess.Start();
            myBuildProcess.WaitForExit();

            if (File.Exists("../Firmware/Debug/Firmware.tlog/unsuccessfulbuild"))
            {
                //if (File.Exists("../Firmware/Debug/Firmware.tlog/Firmware.log"))
                //    Process.Start("../Firmware/Debug/Firmware.tlog/Firmware.log");

                //TODO open the file : Firmware.log
                //myBuildProcess_Exited(null, null);
            }
            else
            {
                if (FirmwareRobot.DynamicLibrary())
                {
                    //CopyDLL();
                }
                else
                {
                    string app = AppDomain.CurrentDomain.FriendlyName.ToString();
                    Process.Start(Application.StartupPath + "\\" + app);
                    this.Close();
                }
            }

        }

        /*
        private void myBuildProcess_Exited(object sender, System.EventArgs e)
        {
            if (FirmwareRobot.DynamicLibrary())
                CopyDLL();
            else
            {

                string app = AppDomain.CurrentDomain.FriendlyName.ToString();
                Process.Start(Application.StartupPath + "\\" + app);
                MethodInvoker closeApp = delegate
                {
                    this.Close();
                };
                this.BeginInvoke(closeApp);
            }
        }*/

        private void CopyDLL()
        {
            int cpt = 0;

            if (FirmwareRobot.DynamicLibrary())
                FirmwareRobot.UnloadImportedDll();

            try
            {

                while (File.Exists(FirmwareRobot.DLL))
                {
                    cpt++;
                    File.Delete(FirmwareRobot.DLL);
                }
            }
            catch (Exception fileEx)
            {
                MessageBox.Show("File exception : " + fileEx.ToString());
            }
            //MessageBox.Show("cpt : " + cpt.ToString());


            string strCmdText;
            string path = AppDomain.CurrentDomain.BaseDirectory;

            // /C close the windows after the copy, use /K to not close the window
            strCmdText = "/C COPY /Y ..\\Firmware\\Debug\\" + FirmwareRobot.DLL + " " + FirmwareRobot.DLL;

            System.Diagnostics.Process myCopyProcess = new Process();
            myCopyProcess.StartInfo.FileName = "CMD.exe";
            myCopyProcess.StartInfo.Verb = "COPY";
            myCopyProcess.StartInfo.CreateNoWindow = true;
            //myCopyProcess.EnableRaisingEvents = true;
            //myCopyProcess.Exited += new EventHandler(myCopyProcess_Exited);
            myCopyProcess.StartInfo.Arguments = strCmdText;
            //myCopyProcess.StartInfo.ErrorDialog = false;
            //myCopyProcess.StartInfo.RedirectStandardError = true;
            myCopyProcess.StartInfo.UseShellExecute = false;
            myCopyProcess.Start();
            myCopyProcess.WaitForExit();

            if (File.Exists(FirmwareRobot.DLL))
            {
                //MessageBox.Show("Copy OK !");
                robot_Interface.Enabled = true;
                if (FirmwareRobot.DynamicLibrary())
                {
                    FirmwareRobot.LoadImportedDll();
                }
            }
            else
            {
                MessageBox.Show("Copy FAILED !");
                robot_Interface.Enabled = false;
            }

            //System.Diagnostics.Process.Start("CMD.exe", "/C COPY /Y ..\\Firmware\\Debug\\pthreadVC2.dll pthreadVC2.dll");
        }
        /*
        private void myCopyProcess_Exited(object sender, System.EventArgs e)
        {
            MethodInvoker interfaceEnable = delegate
            {
                if (File.Exists(FirmwareRobot.DLL))
                {
                    MessageBox.Show("Copy OK !");
                    robot_Interface.Enabled = true;
                    if (FirmwareRobot.DynamicLibrary())
                        FirmwareRobot.LoadImportedDll();
                }
                else
                {
                    MessageBox.Show("Copy FAILED !");
                    robot_Interface.Enabled = false;
                }
            };
            this.BeginInvoke(interfaceEnable);
        }
        */
        private void timer_manual_receive_Tick(object sender, EventArgs e)
        {
            if (data_receive != "")
            {
                Robot_1.IsMovable = false;
                Analyse_SerialData();
            }
            else
            {
                Robot_1.IsMovable = true;
                this.timer_manual_receive.Enabled = false;
            }
        }

        private void textBox_Timer_Manual_Receive_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                int var_out;
                if (int.TryParse(textBox_Timer_Manual_Receive.Text, out var_out))
                    this.timer_manual_receive.Interval = var_out;
                else
                {
                    this.timer_manual_receive.Interval = 50;
                    textBox_Timer_Manual_Receive.Text = "50";
                }
            }
        }

        Boolean visiGraphEnable = false;
        private void button_VisiGraph_Click(object sender, EventArgs e)
        {
            visiGraphEnable = !visiGraphEnable;

            if (visiGraphEnable)
            {
                FirmwareRobot.InitMap();
                MAJ_VisiGraph();
                button_VisiGraph.Text = "Visibility Graph ON";
            }
            else
            {
                button_VisiGraph.Text = "Visibility Graph OFF";
                for (int segmentID = 0; segmentID < segmentList.Length; segmentID++)
                {
                    segmentList[segmentID].X = 0;
                    segmentList[segmentID].Y = 0;
                }
                for (int vertexID = 1; vertexID < vertexList.Length; vertexID++)
                {
                    vertexList[vertexID].X = -100;
                    vertexList[vertexID].Y = -100;
                }

                for (int id = 0; id < circleList.Length; id++)
                {
                    circleList[id].X = -100;
                    circleList[id].Y = -100;
                }

                for (int i = 0; i < obstacleList.Length; i++)
                {
                    obstacleList[i].X = -100;
                    obstacleList[i].Y = -100;
                }

                for (int i = 0; i < falseObstacleList.Length; i++)
                {
                    falseObstacleList[i].X = -100;
                    falseObstacleList[i].Y = -100;
                }
            }
        }

        Boolean MAJvisiGraphEnable = false;
        private void button_MAJVisiGraph_Click(object sender, EventArgs e)
        {
            MAJvisiGraphEnable = !MAJvisiGraphEnable;
            if (MAJvisiGraphEnable)
            {
                button_MAJVisiGraph.Text = "MAJ Visi Graph ON";
            }
            else
            {
                button_MAJVisiGraph.Text = "MAJ Visi Graph OFF";
            }
        }

        void MAJ_VisiGraph()
        {
            for (int id = 0; id < vertexList.Length; id++)
            {
                vertexList[id].SetVertex = FirmwareRobot.GetVertex(id);
                vertexList[id].ID = id;
            }
            
            for (int id = 0; id < circleList.Length; id++)
            {
                circleList[id].SetCircle = FirmwareRobot.GetCircle(id);
                circleList[id].SetMargin = Robot_1.Tolerance + pixel2mm(Robot_1.Height / 2);
                circleList[id].ID = id;
            }
            
            for (int id = 0; id < segmentList.Length; id++)
            {
                segmentList[id].SetSegment = FirmwareRobot.GetSegment(id);
                segmentList[id].ID = id;
            }

            for (int id = 0; id < obstacleList.Length; id++)
            {
                obstacleList[id].SetCircle = FirmwareRobot.GetObstacle(id);
                obstacleList[id].SetMargin = Robot_1.Tolerance + pixel2mm(Robot_1.Height / 2);
                obstacleList[id].ID = id;
            }

            for (int id = 0; id < falseObstacleList.Length; id++)
            {
                falseObstacleList[id].SetCircle = FirmwareRobot.GetFalseObstacle(id);
                falseObstacleList[id].SetMargin = Robot_1.Tolerance + pixel2mm(Robot_1.Height / 2);
                falseObstacleList[id].ID = id;
            }
        }

        private void menuItem_buildCTools_Click(object sender, EventArgs e)
        {
            Process.Start("https://www.dropbox.com/s/xrwbpxk22p0tny2/visualcppbuildtools_full.exe?dl=1");
        }

        private void menuItem_netFramework4Client_Click(object sender, EventArgs e)
        {
            Process.Start("https://www.dropbox.com/s/fug5r96p7ss8j1m/dotNetFx40_Client_setup.exe?dl=1");
        }

        private void menuItem_netFramework451_Click(object sender, EventArgs e)
        {
            Process.Start("https://www.dropbox.com/s/o9vm9inl7adqnqj/NDP451-KB2859818-Web.exe?dl=1");
        }

        private void menuItem_VCRedist2010_Click(object sender, EventArgs e)
        {
            Process.Start("https://www.dropbox.com/s/4cfutpwpz5q5ajv/vcredist_x64.exe?dl=1");
            Process.Start("https://www.dropbox.com/s/jcsd4qw8g53wtvx/vcredist_x86.exe?dl=1");
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            Process.Start("https://www.dropbox.com/s/wu0cyk7ppdfrrdq/vc_redist.x64.exe?dl=1");
            Process.Start("https://www.dropbox.com/s/6d9b66nftx9g84y/vc_redist.x86.exe?dl=1");
        }

    }
}
