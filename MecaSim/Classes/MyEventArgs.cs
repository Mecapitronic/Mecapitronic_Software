using System;
using System.Net.Sockets;

namespace MecaSim.Classes
{
    public class MyEventArgs : EventArgs
    {
        private string mName;
        private string mData;

        public MyEventArgs(string name, string data)
        {
            mName = name;
            mData = data;
        }

        public string Name
        {
            get { return mName; }
            set { mName = value; }
        }

        public string Data
        {
            get { return mData; }
            set { mData = value; }
        }

    }

    public class MySocketEventArgs : EventArgs
    {
        private string mName;
        private TcpClient mClient;

        public MySocketEventArgs(string name, TcpClient client)
        {
            mName = name;
            mClient = client;
        }

        public string Name
        {
            get { return mName; }
            set { mName = value; }
        }

        public TcpClient Client
        {
            get { return mClient; }
            set { mClient = value; }
        }

    }
}
