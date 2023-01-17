using System;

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
}
