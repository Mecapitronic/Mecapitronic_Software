using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Net.NetworkInformation;
using System.Diagnostics;

namespace Space_Name_Mecapitronic
{
    // State object for receiving data from remote device.
    public class StateObject
    {
        // Client socket.
        public Socket workSocket = null;
        // Size of receive buffer.
        public const int BufferSize = 256;
        // Receive buffer.
        public byte[] buffer = new byte[BufferSize];
        // Received data string.
        public StringBuilder sb = new StringBuilder();
    }

    public class AsynchronousClient
    {
        public int port = 9000;
        public IPAddress ipAddress = IPAddress.Parse("192.168.1.39");
        private Socket client = null;
        private String response = String.Empty;
        private bool errorOnConnexion = false;
        // ManualResetEvent instances signal completion.
        private ManualResetEvent connectDone =
            new ManualResetEvent(false);
        private ManualResetEvent sendDone =
            new ManualResetEvent(false);
        private ManualResetEvent receiveDone =
            new ManualResetEvent(false);

        
        public int StartClient(string ipAddress, string port)
        {
            if (IPAddress.TryParse(ipAddress, out this.ipAddress))
                if (Int32.TryParse(port, out this.port))
                    return StartClient();
                else
                    return 2;
            else
                return 1;
        }

        public int StartClient()
        {
            if (client != null)
            {
                StopClient();
            }

            //First test the ping of server
            Ping pg = new Ping();
            PingReply pr = pg.Send(ipAddress);
            //PingReply pr = pg.Send(IPAddress.Parse("192.168.1.13"));
            if (pr.Status == IPStatus.Success)
            {
                // Connect to a remote device.
                try
                {
                    // Establish the remote endpoint for the socket.
                    IPEndPoint remoteEP = new IPEndPoint(ipAddress, port);

                    // Create a TCP/IP socket.
                    client = new Socket(AddressFamily.InterNetwork,
                        SocketType.Stream, ProtocolType.Tcp);

                    errorOnConnexion = false;
                    // Connect to the remote endpoint.
                    client.BeginConnect(remoteEP,
                        new AsyncCallback(ConnectCallback), client);
                    bool signaled = connectDone.WaitOne(-1, true);
                    if (errorOnConnexion)
                    {
                        return 6;
                    }
                    Receive(client);
                    receiveDone.WaitOne();
                    receiveDone.Reset();
                    Console.WriteLine("Response received : {0}", response);

                    var watch = Stopwatch.StartNew();

                    // Send test data to the remote device.
                    Send("PF");
                    sendDone.WaitOne();

                    // Receive the response from the remote device.
                    Receive(client);
                    receiveDone.WaitOne();

                    watch.Stop();
                    var elapsedms = watch.ElapsedMilliseconds;

                    // Write the response to the console.
                    Console.WriteLine("Response received : {0}", response);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.ToString());
                    return 99;
                }
            }
            else
                return 3;
            return 0;
        }

        private void StopClient()
        {
            try
            {
                // Release the socket.
                client.Shutdown(SocketShutdown.Both);
                client.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
        }

        private void ConnectCallback(IAsyncResult ar)
        {
            try
            {
                // Retrieve the socket from the state object.
                Socket client = (Socket)ar.AsyncState;

                // Complete the connection.
                client.EndConnect(ar);

                Console.WriteLine("Socket connected to {0}", client.RemoteEndPoint.ToString());

                // Signal that the connection has been made.
                connectDone.Set();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                errorOnConnexion = true;
                connectDone.Set();
            }
        }

        private void Receive(Socket client)
        {
            try
            {
                // Create the state object.
                StateObject state = new StateObject();
                state.workSocket = client;

                // Begin receiving the data from the remote device.
                client.BeginReceive(state.buffer, 0, StateObject.BufferSize, 0,
                    new AsyncCallback(ReceiveCallback), state);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
        }

        private void ReceiveCallback(IAsyncResult ar)
        {
            try
            {
                // Retrieve the state object and the client socket 
                // from the asynchronous state object.
                StateObject state = (StateObject)ar.AsyncState;
                Socket client = state.workSocket;

                // Read data from the remote device.
                int bytesRead = client.EndReceive(ar);

                //if (bytesRead > 0)
                //{
                //    // There might be more data, so store the data received so far.
                    state.sb.Append(Encoding.ASCII.GetString(state.buffer, 0, bytesRead));

                //    // Get the rest of the data.
                //    client.BeginReceive(state.buffer, 0, StateObject.BufferSize, 0,
                //        new AsyncCallback(ReceiveCallback), state);
                //}
                //else
                {
                    // All the data has arrived; put it in response.
                    //if (state.sb.Length > 1)
                    {
                        response = state.sb.ToString();
                    }
                    // Signal that all bytes have been received.
                    receiveDone.Set();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
        }

        private void Send(String data)
        {
            // Convert the string data to byte data using ASCII encoding.
            byte[] byteData = Encoding.ASCII.GetBytes(data);

            // Begin sending the data to the remote device.
            client.BeginSend(byteData, 0, byteData.Length, 0,
                new AsyncCallback(SendCallback), client);
        }

        private void SendCallback(IAsyncResult ar)
        {
            try
            {
                // Retrieve the socket from the state object.
                Socket client = (Socket)ar.AsyncState;

                // Complete sending the data to the remote device.
                int bytesSent = client.EndSend(ar);
                Console.WriteLine("Sent {0} bytes to server.", bytesSent);

                // Signal that all bytes have been sent.
                sendDone.Set();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
        }


    }
}
