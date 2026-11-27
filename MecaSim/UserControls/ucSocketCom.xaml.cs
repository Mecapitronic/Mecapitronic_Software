using MecaSim.Classes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;

namespace MecaSim.UserControls
{
    /// <summary>
    /// Logique d'interaction pour ucSocketCom.xaml
    /// </summary>
    public partial class ucSocketCom : UserControl, INotifyPropertyChanged
    {
        public static readonly DependencyProperty IsTrRxExpandedProperty =
            DependencyProperty.Register(nameof(IsTrRxExpanded), typeof(bool), typeof(ucSocketCom), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public bool IsTrRxExpanded
        {
            get => (bool)GetValue(IsTrRxExpandedProperty);
            set => SetValue(IsTrRxExpandedProperty, value);
        }

        #region INotifyPropertyChanged members
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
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
            Connected = false;
            timerConnected = new DispatcherTimer();
            timerConnected.Interval = TimeSpan.FromMilliseconds(1000);
            timerConnected.Tick += timerConnected_Tick;
            BindingOperations.EnableCollectionSynchronization(mCommandsList, _lock);
        }

        private static object _lock = new object();
        private ObservableCollection<string> mCommandsList = new ObservableCollection<string>();
        public ObservableCollection<string> CommandsList
        {
            get { return mCommandsList; }
            set
            {
                mCommandsList = value;
                OnPropertyChanged(nameof(CommandsList));
            }
        }

        private string title = "Title";
        public string Title
        {
            get { return title; }
            set
            {
                title = value;
                OnPropertyChanged(nameof(Title));
            }
        }

        private bool scrollToEnd = true;
        public bool ScrollToEnd
        {
            get { return scrollToEnd; }
            set
            {
                scrollToEnd = value;
                OnPropertyChanged(nameof(ScrollToEnd));
            }
        }

        private Thread thread;
        private bool threadrun=false;
        public void NewClient(TcpClient newClient)
        {
            if (client != null || thread != null)
            {
                Stop();
            }
            this.client = newClient;
            dataReceivedByte.Clear();
            thread = new Thread(new ThreadStart(SocketDataReceived));
            thread.Name = title;
            thread.Start();
            //timerConnected.Start();
            Application.Current?.Dispatcher.Invoke(new Action(() => { btSocketClose.IsEnabled = true; }));
        }

        public void Stop()
        {
            threadrun = false;
            if (thread != null && thread.IsAlive)
            {
                //thread.Join();
                thread = null;
            }
            if (client != null)
            {
                client.Close();
                client = null;
            }
            timerConnected.Stop();
            lastHB = DateTime.MinValue;
            Application.Current?.Dispatcher.Invoke(new Action(() => { btSocketClose.IsEnabled = false; tbRX.Clear(); Connected = false;}));
            
        }

        private bool connected = false;
        public bool Connected
        {
            get { return connected; }
            set
            {
                connected = value;
                if (connected)
                    lblTitle.Background = System.Windows.Media.Brushes.Green;
                else
                    lblTitle.Background = System.Windows.Media.Brushes.Red;
                OnPropertyChanged(nameof(Connected));
            }
        }

        public int Send(string toSend)
        {
            if (client != null)
            {
                if (Connected != client.Connected)
                    Application.Current?.Dispatcher.Invoke(new Action(() =>
                    {
                        Connected = client.Connected;
                    }));
                if (client.Connected)
                {
                    toSend = toSend.Replace("\r", "");
                    if (!toSend.EndsWith('\n'))
                    {
                        toSend += '\n';
                    }
                    byte[] bytes = Encoding.UTF8.GetBytes(toSend);
                    try
                    {
                        return client.Client.Send(bytes);
                    }
                    catch (Exception)
                    {
                    }
                }
            }
            return 0;
        }

        DispatcherTimer timerConnected;
        DateTime lastHB;
        private void timerConnected_Tick(object sender, EventArgs e)
        {
            Send("Ping");
            if(lastHB != DateTime.MinValue && (DateTime.Now - lastHB).TotalSeconds>10)
                Stop();
        }

        MyEventArgs args = new MyEventArgs("SocketPAMI", "");
        private List<byte> dataReceivedByte = [];
        private bool helpCommandListSession = false;
        private void SocketDataReceived()
        {
            threadrun = true;
            while(threadrun)
            {
                try
                {
                    if (client != null)
                    {
                        if(Connected != client.Connected)
                            Application.Current?.Dispatcher.Invoke(new Action(() =>
                            {
                                Connected = client.Connected;
                            }));
                        if (client.Connected)
                        {
                            if (client.Available > 0)
                            {
                                byte[] bufferReceived = new byte[client.Available];
                                client.Client.Receive(bufferReceived);
                                dataReceivedByte.AddRange(bufferReceived);
                                string messageReceived = Encoding.UTF8.GetString(bufferReceived);

                                while (dataReceivedByte.Contains((byte)'\n') && threadrun)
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
                                    MyEvent?.Invoke(this, args);
                                    if (message.Contains("Pong"))
                                    {
                                        lastHB = DateTime.Now;
                                    }
                                    else if (message.Contains("Help Commands List Start"))
                                    {
                                        helpCommandListSession = true;
                                        CommandsList.Clear();
                                    }
                                    else if (message.Contains("Help Commands List End"))
                                    {
                                        helpCommandListSession = false;
                                    }
                                    else if (!message.StartsWith('>'))
                                    {
                                        Application.Current?.Dispatcher.BeginInvoke(new Action(() =>
                                        {
                                            //tbRX.Clear();
                                            tbRX.AppendText(message);
                                            if (ScrollToEnd)
                                                tbRX.ScrollToEnd();
                                        }));
                                    }

                                    if (helpCommandListSession)
                                    {
                                        if (message.StartsWith(" > "))
                                        {
                                            CommandsList.Add(message.Remove(0,3).Replace("\r", "").Replace("\n", ""));
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("Client is not connected !");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Client is null !");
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
            Stop();
        }

        private void btTxUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {

            if (client != null)
            {
                Connected = client.Connected;
                if (client.Connected)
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
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
            }
        }

        private void btClear_Click(object sender, RoutedEventArgs e)
        {
            //tbTX.Clear();
            tbRX.Clear();
        }

        private void tbTX_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                btTxUpdate_Click(null, null);
            }
        }

        private void cbCommands_DropDownClosed(object sender, EventArgs e)
        {
            if((string)cbCommands.SelectedItem != null)
                tbTX.Text = (string)cbCommands.SelectedItem;
            tbTX.Focus();
        }

        private void cbCommands_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (CommandsList.Count == 0)
            {
                CommandsList.Add("Help");
            }
        }
    }
}
