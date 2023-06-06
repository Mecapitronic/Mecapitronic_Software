using SensorToFile;
using System.IO.Ports;
namespace SensorToFile
{
    class Program
    {
        public static void Main(string[] args)
        {
            SerialPort serialPort;
            string port = "COM21";//"/dev/ttyUSB0";
            int baudRate = 115200;

            int READ_BUFFER_SIZE = 64;

            int frameCounter = 0;

            int dataLength = 0;
            List<byte> packetRaw = new List<byte>();

            List<string> packetToFile = new List<string>();

            // Create a new SerialPort object with default settings.
            serialPort = new SerialPort();

            //set default settings
            serialPort.Parity = Parity.None;
            serialPort.DataBits = 8;
            serialPort.StopBits = StopBits.One;
            serialPort.Handshake = Handshake.None;
            serialPort.ReadTimeout = 5000;
            serialPort.WriteTimeout = 5000;


            serialPort.PortName = port;
            serialPort.BaudRate = baudRate;
            serialPort.ReadBufferSize = READ_BUFFER_SIZE;



            Console.WriteLine("Open Sensor on Serial port# " + serialPort.PortName + ", BaudRate: " + serialPort.BaudRate);

            serialPort.Open();


            LidarPacket lidarPacket = new LidarPacket();

            byte[] readBuffer = new byte[READ_BUFFER_SIZE];             //read buffer
            Queue<byte> readQueue = new Queue<byte>();      //read queue (used to pull one byte at a time)
            LidarPacket lastLidarPacket = new LidarPacket { header = 0x54 };

            while (true)
            {
                try
                {
                    //Read serial only if there's more than 5000 bytes
                    if (serialPort.BytesToRead < READ_BUFFER_SIZE) continue;

                    int bytesCount = serialPort.Read(readBuffer, 0, READ_BUFFER_SIZE);

                    foreach (byte readByte in readBuffer) readQueue.Enqueue(readByte);
                    //foreach (byte readByte in LD06Driver.Test) readQueue.Enqueue(readByte);

                    while (readQueue.Count > 100)
                    {

                        //Fetch single byte from a buffer
                        byte dataByte = readQueue.Dequeue();

                        /*
                         * starting character：Length 1 Byte, fixed value 0x00 means the beginning of data packet;
                         */
                        if (dataByte == 0x00 && frameCounter == 0)
                        {
                            //Console.WriteLine("\n\nstart byte received");
                            frameCounter = 1;                                               //go to data length                            

                            lidarPacket = new LidarPacket { header = 0x00 };
                            lidarPacket.packetRaw.Add(0x00);
                        }

                        /*
                         * Data Length: Length 1 Byte, the first three digits reserved, the last five digits represent the number of measured points in a packet, currently fixed value 12;
                         */
                        //data length
                        else if (frameCounter == 1)
                        {
                            if (dataByte == 0xFF)
                            {                                
                                lidarPacket.packetRaw.Add(dataByte);
                                frameCounter++;
                            }
                            else
                            {
                                frameCounter = 0;
                            }
                        }

                        /*
                         * Radar speed：Length 2 Byte, in degrees per second;
                         */
                        //Radar Speed /LSB
                        else if (frameCounter == 2)
                        {
                            lidarPacket.dataLength |= dataByte;
                            lidarPacket.packetRaw.Add(dataByte);
                            frameCounter++;
                        }

                        //Radar Speed /MSB
                        else if (frameCounter == 3)
                        {
                            lidarPacket.dataLength |= dataByte << 8;
                            lidarPacket.packetRaw.Add(dataByte);
                            frameCounter++;
                        }

                        /*
                         * Start angle: Length: 2 Byte; unit: 0.01 degree;
                         */
                        //Start angle /LSB
                        else if (frameCounter > 3)
                        {
                            lidarPacket.packetRaw.Add(dataByte);
                            frameCounter++;

                            if (frameCounter == lidarPacket.dataLength + 4 + 2) // length count from Byte4 to the Byte before Checksum
                            {
                                packetToFile.Add(Program.ToHex(lidarPacket.packetRaw.ToArray()));
                                frameCounter = 0;
                            }
                            if (packetToFile.Count > 1000)
                            {
                                try
                                {
                                    // Folder, where a file is created.
                                    // Make sure to change this folder to your own folder
                                    string folder = @"D:\";
                                    // Filename
                                    string fileName = "a010_.txt";
                                    // Fullpath. You can direct hardcode it if you like.
                                    string fullPath = folder + fileName;
                                    // If the file does not exists, it will create a new file.
                                    // This method automatically opens the file, writes to it, and closes file
                                    foreach (var line in packetToFile)
                                    {
                                        File.AppendAllText(fullPath, line);
                                    }
                                }
                                catch (Exception ex)
                                {

                                }
                                int i = 0;
                            }


                            lastLidarPacket = lidarPacket;
                        }
                    }

                }
                catch (TimeoutException) { }
            }
        }

        private static string ToHex(byte[] bytes)
        {
            char[] c = new char[bytes.Length * 3];

            byte b;

            for (int bx = 0, cx = 0; bx < bytes.Length; ++bx, ++cx)
            {
                if (bx > 0)
                    c[cx++] = ' ';
                b = ((byte)(bytes[bx] >> 4));
                c[cx] = (char)(b > 9 ? b - 10 + 'A' : b + '0');
                b = ((byte)(bytes[bx] & 0x0F));
                c[++cx] = (char)(b > 9 ? b - 10 + 'A' : b + '0');

            }
            c[bytes.Length * 3 - 1] = '\n';

            return new string(c);
        }
    }
}