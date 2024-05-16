using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO.Ports;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using MecaSim.Classes;

namespace MecaSim.UserControls
{
    /// <summary>
    /// Logique d'interaction pour ucSocketCom.xaml
    /// </summary>
    public partial class ucSocketCom : UserControl, INotifyPropertyChanged
    {
        #region INotifyPropertyChanged members
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

        #region Event Handler
        public delegate void MyEventHandler(object sender, MyEventArgs e);
        public event MyEventHandler MyEvent;
        #endregion

        private TcpClient client;
        public ucSocketCom()
        {
            DataContext = this;
            InitializeComponent();
        }

        private string title = "Title";
        public string Title
        {
            get { return title; }
            set
            {
                title = value;
                OnPropertyChanged("Title");
            }
        }

        private Thread thread;
        private bool threadrun=false;
        public void newClient(TcpClient newClient)
        {
            if (client != null || thread != null)
            {
                stop();
            }
            this.client = newClient;
            dataReceivedByte.Clear();
            thread = new Thread(new ThreadStart(SocketDataReceived));
            thread.Name = title;
            thread.Start();
            Application.Current.Dispatcher.Invoke(new Action(() => { btSocketClose.IsEnabled = true; }));
        }

        public void stop()
        {
            threadrun = false;
            if (thread != null)
            {
                thread.Join();
                thread = null;
            }
            if (client != null)
            {
                client.Close();
                client = null;
            }
            Application.Current.Dispatcher.Invoke(new Action(() => { btSocketClose.IsEnabled = false; tbRX.Clear(); }));
        }

        public bool Connected()
        {
            if (client != null)
            {
                return client.Connected;
            }
            return false;
        }

        public int Send(string toSend)
        {
            if (client != null && client.Connected)
            {
                toSend = toSend.Replace("\r", "");
                if (!toSend.EndsWith('\n'))
                {
                    toSend += '\n';
                }
                byte[] bytes = Encoding.UTF8.GetBytes(toSend);
                return client.Client.Send(bytes);
            }
            return 0;
        }

        MyEventArgs args = new MyEventArgs("SocketPAMI", "");
        private List<byte> dataReceivedByte = new List<byte>();
        private void SocketDataReceived()
        {
            threadrun = true;
            while(threadrun)
            {
                try
                {
                    if (client != null && client.Connected)
                    {
                        if (client.Available > 0)
                        {
                            byte[] bufferReceived = new byte[client.Available];
                            client.Client.Receive(bufferReceived);
                            dataReceivedByte.AddRange(bufferReceived);
                            string messageReceived = Encoding.UTF8.GetString(bufferReceived);

                            while (dataReceivedByte.Contains((byte)'\n'))
                            {
                                byte[] byteReceived = dataReceivedByte.GetRange(0, dataReceivedByte.IndexOf((byte)'\n') + 1).ToArray();
                                try
                                {
                                    dataReceivedByte.RemoveRange(0, dataReceivedByte.IndexOf((byte)'\n') + 1);
                                }
                                catch
                                {
                                    dataReceivedByte.Clear();
                                }

                                string message = Encoding.UTF8.GetString(byteReceived);
                                
                                args.Data = message;

                                // raise the event with the arguments
                                MyEvent(this, args);

                                Application.Current.Dispatcher.Invoke(new Action(() =>
                                {
                                    //tbRX.Clear();
                                    tbRX.AppendText(message);
                                    tbRX.ScrollToEnd();
                                }));

                                if (message.StartsWith(">Pos:"))
                                {
                                    message = message.Replace(">Pos:", "");
                                    message = message.Replace("|xy", "");
                                    message = message.Replace("\r", "");
                                    // Update the event args
                                    args.Data = message;

                                    // raise the event with the arguments
                                    MyEvent(this, args);
                                }                                
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex);
                }
                Thread.Sleep(10);
            }
        }

        private void btSocketClose_Click(object sender, RoutedEventArgs e)
        {
            stop();
        }

        private void btTxUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (client != null && client.Connected)
            {
                string toSend = tbTX.Text;
                if (!toSend.EndsWith('\n'))
                {
                    toSend += '\n';
                }
                toSend = toSend.Replace("\r", "");
                byte[] bytes = Encoding.UTF8.GetBytes(toSend);
                int numBytes = client.Client.Send(bytes);
            }
        }

        private void btTxClear_Click(object sender, RoutedEventArgs e)
        {
            tbTX.Clear();
        }

        private void btRxUpdate_Click(object sender, RoutedEventArgs e)
        {
            string toSend = tbRX.Text;
            if (!toSend.EndsWith('\n'))
            {
                toSend += '\n';
            }
            toSend = toSend.Replace("\r", "");

            // Update the event args
            args.Data = toSend;

            // raise the event with the arguments
            MyEvent(this, args);
        }

        private void btRxClear_Click(object sender, RoutedEventArgs e)
        {
            tbRX.Clear();
        }
    }
}
