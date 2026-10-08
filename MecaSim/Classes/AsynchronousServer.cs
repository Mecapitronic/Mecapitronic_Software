using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using ScottPlot.Renderable;
using System.Windows;

namespace MecaSim.Classes
{
    public class AsynchronousServer
    {
        #region Event Handler
        public delegate void MySocketEventHandler(object sender, MySocketEventArgs e);
        public event MySocketEventHandler MySocketEvent;
        #endregion

        #region Public Fields
        //public bool Connecting = false;
        //public bool TimedOut = false;
        public bool IsConnected { get { return server.Server.Connected; } }
        #endregion

        #region Private Fields
        //private static List<byte> dataReceivedByte = new List<byte>();
        private int serverPort = 20240;
        private IPAddress serverIP = IPAddress.Loopback;
        private static TcpListener server;
        //private static List<TcpClient> clients = new List<TcpClient>();
        #endregion

        #region Events
        MySocketEventArgs args = new MySocketEventArgs("SocketClient", null);
        //internal event ResponseReceivedEventHandler ResponseReceived;
        #endregion


        #region Constructors
        public AsynchronousServer(string ip, int port = 20240)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ip) || !IPAddress.TryParse(ip, out serverIP))
                {
                    serverIP = IPAddress.Loopback;
                    //throw new ArgumentNullException("IP");
                }
                if (port < 0 || port > 65535)
                {
                    serverPort = 20240;
                    //throw new ArgumentNullException("port");
                }
                else
                   serverPort = port; 
                if(server != null)
                {
                    server.Stop();
                }
                server = new TcpListener(serverIP, serverPort);
                server.Start();

                server.BeginAcceptTcpClient(new AsyncCallback(AcceptTcpClientCallback), server);
            }
            catch (Exception ex)
            {
                server.Stop();
                Debug.WriteLine(ex.ToString());
            }
        }
        #endregion Constructors

        #region Public Methods
        public string GetIpAddress()
        {
            return serverIP.ToString();
        }
        public int GetPort()
        {
            return serverPort;
        }

        /*
        public byte[] Send(int numClient, byte[] buffer)
        {
            int send = 0;
            int receive = 0;
            try
            {
                if (numClient > 0 && clients.Count > numClient)
                {
                    send = clients[numClient].Client.Send(buffer);
                    receive = clients[numClient].Client.Receive(buffer);
                    Debug.WriteLine("0x" + BitConverter.ToString(buffer).Replace("-", " 0x"));
                    return buffer;
                }
            }
            catch (Exception)
            {
                clients.Remove(clients[0]);
            }
            return null;
        }
        */

        #endregion


        #region private Methods
        void AcceptTcpClientCallback(IAsyncResult ar)
        {
            TcpListener listener = (TcpListener)ar.AsyncState;
            try
            {
                TcpClient client = listener.EndAcceptTcpClient(ar);
                client.ReceiveTimeout = 10000;
                //clients.Add(client);
                Debug.WriteLine("Client {0} connected to {1}", client.Client.RemoteEndPoint, client.Client.LocalEndPoint);
                //Debug.WriteLine("There are {0} clients connected to the server", clients.Count);

                // Update the event args
                args.Name = client.Client.RemoteEndPoint.ToString();
                args.Client = client;

                // raise the event with the arguments
                MySocketEvent(this, args);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
            }
            server.BeginAcceptTcpClient(new AsyncCallback(AcceptTcpClientCallback), server);
        }
        #endregion
    }
}
