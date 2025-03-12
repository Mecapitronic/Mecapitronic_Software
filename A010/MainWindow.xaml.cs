
#define BINNING_SIZE_4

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

using int8_t = System.SByte;
using int16_t = System.Int16;
using int32_t = System.Int32;
using float32_t = System.Single;
using uint8_t = System.Byte;
using uint16_t = System.UInt16;
using uint32_t = System.UInt32;
using boolean = System.Boolean;
using uint64_t = System.UInt64;
using int64_t = System.Int64;
using System.Diagnostics;
using System.Windows.Threading;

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

        private readonly int length = PICTURE_SIZE;

        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;

            Data = Enumerable.Range(0, length).Select(i => new Point3D(i, i, i)).ToArray();
            Values = Enumerable.Range(0, Data.Length).Select(i => (double)(i)/ Data.Length).ToArray();

            UpdateModel();
            cloudFrame = new Point4D[PICTURE_SIZE];
            coefX = new float[PICTURE_SIZE];
            coefY = new float[PICTURE_SIZE];
            coefZ = new float[PICTURE_SIZE];
            a010Packet.frame_head.exposure_time = new uint8_t[4];
            a010Packet.payload = new byte[PICTURE_SIZE];

            // pre-computing of coefficient to convert depth data to cartesian coordinate point
            ComputeCartesianCoefficient(PICTURE_RES, PICTURE_RES, FOV_HOR, FOV_VER, 0, 0);
            //logCartesianCoefficient();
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

        private SerialPort Serial = new SerialPort();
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
            if (!Serial.IsOpen)
            {
                try
                {
                    Serial.PortName = (string)cbSerialPort.SelectedValue;
                    Serial.BaudRate = (int)cbSerialBaudRate.SelectedValue;
                    Serial.Parity = Parity.None;
                    Serial.DataBits = 8;
                    Serial.StopBits = StopBits.One;
                    Serial.Handshake = Handshake.None;
                    Serial.Close();
                    Serial.Open();
                    this.Serial.DataReceived += new SerialDataReceivedEventHandler(SerialDataReceived);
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
            Serial.Close();
            data_received = "";
            btSerialOpen.IsEnabled = true;
            btSerialClose.IsEnabled = false;
        }

        private void btSerialClear_Click(object sender, RoutedEventArgs e)
        {
            lbConsole.Items.Clear();

            for (int i = 0; i < Data.Length; i++)
            {
                Data[i].X =  RandomNumberGenerator.GetInt32(Data.Length);
                Data[i].Y = RandomNumberGenerator.GetInt32(Data.Length);
                Data[i].Z =RandomNumberGenerator.GetInt32(Data.Length);
            }
            Values = Enumerable.Range(0, Data.Length).Select(i => (Data[i].X* Data[i].X + Data[i].Y * Data[i].Y+ Data[i].Z * Data[i].Z)/(3* Data.Length* Data.Length)).ToArray();
            UpdateModel();
        }

        private string data_received = "";
        private char[] delimiters = { ':', '|', ';' };
        int lastnum1 = 0;
        int lastnum2 = 0;
        System.Windows.Media.Brush[] color = new System.Windows.Media.Brush[10];


        const double DEG_TO_RAD = 0.017453292519943295769236907684886;

        const byte A010_FIRST_PACKET_BYTE = 0x00;
        const byte A010_SECOND_PACKET_BYTE = 0xFF;
        const byte A010_END_PACKET_BYTE = 0xDD;

        const int FOV_HOR = 70;
        const int FOV_VER = 60;


        //const int BINNING_SIZE = 4;      // pixel binning : 1=1x1 (100x100), 2=2x2 (50x50), 4=4x4 (25x25)
        const int QUANTIZATION_MM = 5;   // depth data resolution in mm (1 to 9)
        const int FRAME_PER_SECOND = 20;  // Frame per second, FPS from 1 to 20 (30?)
        const int BAUD_RATE_STATE = 5;   // 0=9.600 1=57.600 2=115.200 3=230.400  4=460.800 5=921.600 6=1.000.000 7=2.000.000 8=3.000.000


#if BINNING_SIZE_4
        const uint16_t PICTURE_SIZE = 625;
        const uint16_t PICTURE_RES = 25;
#elif BINNING_SIZE_2
        const uint16_t PICTURE_SIZE = 2500;
        const uint16_t PICTURE_RES = 50;
#elif BINNING_SIZE_1
        const uint16_t PICTURE_SIZE = 10000;
        const uint16_t PICTURE_RES = 100;
#else
#error Incorrect binning value !
#endif

        uint16_t cursorTmp = 0;  // 16 bits => frame limited to 65535 bytes
        uint16_t indexTmp = 0;
        uint16_t packetSize = 0;
        uint8_t checksum = 0;

        struct a010_frame_head_t
        {
            public uint16_t frame_begin_flag;
            public uint16_t frame_data_len;
            public uint8_t reserved1;    // fixed to 0xff
            public uint8_t output_mode;  // 0:depth only, 1:depth+ir
            public uint8_t senser_temp;
            public uint8_t driver_temp;
            public uint8_t[] exposure_time;
            public uint8_t error_code;
            public uint8_t reserved2;  // fixed to 0x00
            public uint8_t resolution_rows;
            public uint8_t resolution_cols;
            public uint16_t frame_id;  // 12-bit, 0~4095
            public uint8_t isp_version;
            public uint8_t reserved3;  // fixed to 0xff
        };

        struct a010_frame_tail_t
        {
            public uint8_t checksum;
            public uint8_t frame_end_flag;  // fixed to 0xdd
        };

        struct a010_frame_t
        {
            public a010_frame_head_t frame_head;
            public a010_frame_tail_t frame_tail;
            public uint8_t[] payload;
        };
        struct Point4D
        {
            public int16_t x;
            public int16_t y;
            public int16_t z;
            public int16_t w;
            /**
             * @brief Construct a new Point4D object
             *
             * @param _x int16_t
             * @param _y int16_t
             * @param _z int16_t
             * @param _w int16_t
             */
            public Point4D(int16_t _x, int16_t _y, int16_t _z, int16_t _w)
            {
                x = _x;
                y = _y;
                z = _z;
                w = _w;
            } /**
       * @brief Construct a new Point4D object
       */
            public Point4D()
            {
                x = 0;
                y = 0;
                z = 0;
                w = 0;
            }
        };

        a010_frame_t a010Packet;
        a010_frame_head_t a010LastPacketHeader;

        Point4D[] cloudFrame;

        float[] coefX;
        float[] coefY;
        float[] coefZ;

        void InitTmpVariables()
        {
            cursorTmp = 0;
            indexTmp = 0;
            packetSize = 0;
            checksum = 0;
        }


        bool waitEndOfPacket = false;
        private void SerialDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (Serial.IsOpen)
            {
                while(Serial.BytesToRead>0)
                {
                    byte[] buffer = { 0 };
                    int read = Serial.Read(buffer, 0, 1);
                    byte tmpInt = buffer[0];
                    checksum += tmpInt;  // checksum calculation
                    this.Dispatcher.Invoke((Action)(() => bytesToRead.Content = "Bytes : "+ Serial.BytesToRead));

                    if (waitEndOfPacket)
                    {
                        if (tmpInt == A010_END_PACKET_BYTE)
                        {
                            waitEndOfPacket = false;
                        }
                        InitTmpVariables();
                        //return;
                    }

                    if (cursorTmp >= 20 && packetSize > 0)
                    {
                        if (cursorTmp < packetSize + 4)
                        {
                            if (indexTmp >= 0 && indexTmp < PICTURE_SIZE)
                            {
                                uint16_t col = (uint16_t)(indexTmp % PICTURE_RES);  // plan horizontal => curseur
                                uint16_t row = (uint16_t)(indexTmp / PICTURE_RES);  // plan vertical => numéro de ligne
                                a010Packet.payload[indexTmp] = tmpInt;

                                if (col >= 0 && col < PICTURE_RES && row >= 0 && row < PICTURE_RES)
                                {
                                    float tmpF = tmpInt;
                                    cloudFrame[indexTmp].x = (int16_t)(tmpF * coefX[col]);
                                    cloudFrame[indexTmp].y = (int16_t)(tmpF * coefY[col]);
                                    cloudFrame[indexTmp].z = (int16_t)(tmpF * coefZ[row]);
                                    cloudFrame[indexTmp].w = tmpInt;
                                    this.Dispatcher.Invoke((Action)(() =>
                                    {
                                        Data[indexTmp].X = cloudFrame[indexTmp].x;
                                        Data[indexTmp].Y = cloudFrame[indexTmp].y;
                                        Data[indexTmp].Z = cloudFrame[indexTmp].z;
                                    }));
                                }
                            }
                            cursorTmp++;
                            indexTmp++;
                        }
                        else if (cursorTmp == packetSize + 4)
                        {
                            a010Packet.frame_tail.checksum = tmpInt;
                            cursorTmp++;
                            checksum -= tmpInt;
                            if (checksum == a010Packet.frame_tail.checksum)
                            {
                                // Serial.println("Checksum OK !");
                            }
                            else
                            {
                                // Serial.println();
                                // Serial.print("Checksum ");
                                // Serial.print(a010Packet.frame_tail.checksum);
                                // Serial.print(" - Calculated ");
                                // Serial.print(checksum);
                                // Serial.println();
                                // Serial.printf("'%X\n", checksum);
                                // Serial.println(SERIAL_A010.available());
                                waitEndOfPacket = true;
                                InitTmpVariables();
                            }
                        }
                        else if (cursorTmp == packetSize + 4 + 1)  // length count from Byte4 to the Byte before Checksum
                        {
                            if (tmpInt == A010_END_PACKET_BYTE)
                            {
                                a010Packet.frame_tail.frame_end_flag = tmpInt;
                                InitTmpVariables();
                                this.Dispatcher.Invoke((Action)(() => Values = Enumerable.Range(0, Data.Length).Select(i => (Data[i].X * Data[i].X + Data[i].Y * Data[i].Y + Data[i].Z * Data[i].Z) / (3 * Data.Length * Data.Length)).ToArray()));
                                this.Dispatcher.Invoke((Action)(() => UpdateModel()));

                                return;
                            }
                            else
                            {
                                waitEndOfPacket = true;
                                // Not the end of the frame
                                InitTmpVariables();
                            }
                        }
                        else
                        {
                            // we should never come here !
                            InitTmpVariables();
                            //print("cursorTmp > packetSize + 4 + 2", LEVEL_WARN);
                            //print("cursorTmp : ", cursorTmp, "", LEVEL_WARN);
                            //println("packetSize : ", packetSize, "", LEVEL_WARN);
                        }
                    }
                    else if (cursorTmp == 0)  // First byte of packet
                    {
                        if (tmpInt == A010_FIRST_PACKET_BYTE)
                        {
                            a010Packet.frame_head.frame_begin_flag = tmpInt;
                            cursorTmp++;
                        }
                        else
                        {
                            // Not the start of the frame
                            InitTmpVariables();
                        }
                    }
                    else if (cursorTmp == 1)
                    {
                        if (tmpInt == A010_SECOND_PACKET_BYTE)
                        {
                            a010Packet.frame_head.frame_begin_flag |= (uint16_t)(tmpInt << 8);
                            cursorTmp++;
                        }
                        else
                        {
                            // Not the start of the frame
                            InitTmpVariables();
                        }
                    }
                    else if (cursorTmp == 2)
                    {
                        packetSize = tmpInt;
                        a010Packet.frame_head.frame_data_len = tmpInt;
                        cursorTmp++;
                    }
                    else if (cursorTmp == 3)
                    {
                        packetSize |= (uint16_t)(tmpInt << 8);
                        a010Packet.frame_head.frame_data_len |= (uint16_t)(tmpInt << 8);
                        // Serial.printf("|%i|", packetSize);
                        cursorTmp++;
                    }
                    else if (cursorTmp == 4)
                    {
                        a010Packet.frame_head.reserved1 = tmpInt;
                        cursorTmp++;
                    }
                    else if (cursorTmp == 5)
                    {
                        a010Packet.frame_head.output_mode = tmpInt;
                        cursorTmp++;
                    }
                    else if (cursorTmp == 6)
                    {
                        a010Packet.frame_head.senser_temp = tmpInt;
                        cursorTmp++;
                    }
                    else if (cursorTmp == 7)
                    {
                        a010Packet.frame_head.driver_temp = tmpInt;
                        cursorTmp++;
                    }
                    else if (cursorTmp == 8)
                    {
                        a010Packet.frame_head.exposure_time[0] = tmpInt;
                        cursorTmp++;
                    }
                    else if (cursorTmp == 9)
                    {
                        a010Packet.frame_head.exposure_time[1] = tmpInt;
                        cursorTmp++;
                    }
                    else if (cursorTmp == 10)
                    {
                        a010Packet.frame_head.exposure_time[2] = tmpInt;
                        cursorTmp++;
                    }
                    else if (cursorTmp == 11)
                    {
                        a010Packet.frame_head.exposure_time[3] = tmpInt;
                        cursorTmp++;
                    }
                    else if (cursorTmp == 12)
                    {
                        a010Packet.frame_head.error_code = tmpInt;
                        cursorTmp++;
                    }
                    else if (cursorTmp == 13)
                    {
                        a010Packet.frame_head.reserved2 = tmpInt;
                        cursorTmp++;
                    }
                    else if (cursorTmp == 14)
                    {
                        a010Packet.frame_head.resolution_rows = tmpInt;
                        cursorTmp++;
                    }
                    else if (cursorTmp == 15)
                    {
                        a010Packet.frame_head.resolution_cols = tmpInt;
                        cursorTmp++;
                    }
                    else if (cursorTmp == 16)
                    {
                        a010Packet.frame_head.frame_id = tmpInt;
                        cursorTmp++;
                    }
                    else if (cursorTmp == 17)
                    {
                        a010Packet.frame_head.frame_id |= (uint16_t)(tmpInt << 8);
                        cursorTmp++;
                    }
                    else if (cursorTmp == 18)
                    {
                        a010Packet.frame_head.isp_version = tmpInt;
                        cursorTmp++;
                    }
                    else if (cursorTmp == 19)
                    {
                        a010Packet.frame_head.reserved3 = tmpInt;
                        cursorTmp++;
                        indexTmp = 0;
                        //logHeader();
                    }
                    else
                    {
                        // we should never come here !
                        InitTmpVariables();
                        //print("cursorTmp < 0", LEVEL_WARN);
                        //print("cursorTmp : ", cursorTmp, "", LEVEL_WARN);
                        //println("packetSize : ", packetSize, "", LEVEL_WARN);
                    }


                }
                

                /* Read String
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
                                    int r = 0;
                                    double angle, distance = 0;
                                    for (int i = 1; i < data.Length - 1; i += 2)
                                    {
                                        double.TryParse(data[i], out angle);
                                        double.TryParse(data[i + 1], out distance);
                                    }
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
           
                */
            }
        }


        void logHeader()
        {
            Debug.WriteLine("frame_data_len "+ a010Packet.frame_head.frame_data_len);
            Debug.WriteLine("output_mode "+ a010Packet.frame_head.output_mode);
            Debug.WriteLine("senser_temp "+ a010Packet.frame_head.senser_temp);
            Debug.WriteLine("driver_temp "+ a010Packet.frame_head.driver_temp);
            Debug.WriteLine("exposure_time[0] "+ a010Packet.frame_head.exposure_time[0]);
            Debug.WriteLine("exposure_time[1] "+ a010Packet.frame_head.exposure_time[1]);
            Debug.WriteLine("exposure_time[2] "+ a010Packet.frame_head.exposure_time[2]);
            Debug.WriteLine("exposure_time[3] "+ a010Packet.frame_head.exposure_time[3]);
            Debug.WriteLine("error_code "+ a010Packet.frame_head.error_code);
            Debug.WriteLine("resolution_rows "+ a010Packet.frame_head.resolution_rows);
            Debug.WriteLine("resolution_cols "+ a010Packet.frame_head.resolution_cols);
            Debug.WriteLine("frame_id "+ a010Packet.frame_head.frame_id);
            Debug.WriteLine("isp_version "+ a010Packet.frame_head.isp_version);
        }

        // camera parameter : horizontal and vertical resolution, horizontal and vertical field of view in degree,  horizontal and vertical offset angle setup
        void ComputeCartesianCoefficient(uint16_t horRes, uint16_t verRes, float horFOVdeg, float verFOVdeg, float horOFFSETdeg, float verOFFSETdeg)
        {
            uint16_t i = 0;
            float angle;
            // radians !
            float horAngRes = (float)(horFOVdeg * DEG_TO_RAD) / (float)horRes;
            float verAngRes = (float)(verFOVdeg * DEG_TO_RAD) / (float)verRes;
            float horAngZero = ((horFOVdeg / 2) + horOFFSETdeg) * (float)DEG_TO_RAD;
            float verAngZero = ((verFOVdeg / 2) + verOFFSETdeg) * (float)DEG_TO_RAD;

            // compute Horizontal => X and Y
            for (i = 0; i < horRes; i++)
            {
                angle = (horAngRes * i) - horAngZero;
                coefX[i] = (float)(QUANTIZATION_MM * Math.Sin(angle));
                coefY[i] = (float)(QUANTIZATION_MM * Math.Cos(angle));
            }
            // compute Vertical => Z
            for (i = 0; i < verRes; i++)
            {
                angle = verAngZero - (verAngRes * i);
                coefZ[i] = (float)(QUANTIZATION_MM * Math.Sin(angle));
            }
        }

        void logCartesianCoefficient()
        {
            Debug.WriteLine("***");
            for (int16_t i = 0; i < PICTURE_SIZE; i++)
            {
                int row = i % PICTURE_RES;
                int col = i / PICTURE_RES;
                String color = "65520";
                String data = (coefX[row]) + " " + (coefY[row]) + " " + (coefZ[col]) + " " + color;
                Debug.WriteLine(data);
            }
            Debug.WriteLine("---");
        }
    }
}