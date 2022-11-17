using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
//using System.Threading;

namespace Space_Name_Mecapitronic
{
    class Log
    {
        #region----------------------------------------- Attributs
        private string _fileToWrite;
        private string _fileToRead;
        private Boolean _enable;
        private Boolean _simulation;
        private string[][] _lines;
        #endregion

        #region ----------------------------------------- Constructeur
        public Log()
        {
            _enable = false;
            _simulation = false;
            _fileToWrite = "log.txt";
            _fileToRead = "log.txt";
            CheckFile(false);
        }
        #endregion

        #region ----------------------------------------- Accesseurs
        public Boolean Record
        {
            get { return _enable; }
            private set { }
        }

        public Boolean Simulation
        {
            get { return _simulation; }
            private set { }
        }

        public int Count
        {
            get { if (_lines != null) return _lines.Length; else return 0; }
        }

        public string SetFileToRead
        {
            set { _fileToRead = value; }
        }
        #endregion


        #region ----------------------------------------- Private Méthodes
        private void CheckFile(Boolean forced)
        {
            try
            {
                StreamWriter _streamWriter = new StreamWriter(_fileToWrite, true);
                _streamWriter.Close();
                string[] dir = Directory.GetFiles(@".\", "log*");
                FileInfo fInfo = new FileInfo(_fileToWrite);
                if ((fInfo.Length > 1048576) || (forced))           //1Mo = 1048576 octets
                    File.Move(_fileToWrite, "log_" + dir.Length + ".txt");
                _streamWriter.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                throw;
            }
        }
        #endregion

            #region ----------------------------------------- Public Méthodes
        public void StartLog()
        {
            CheckFile(true);
            Write("START LOG;");
            _enable = true;
        }

        public void StopLog()
        {
            _enable = false;
            Write("STOP LOG;");
            _fileToRead = _fileToWrite;
            Read();
        }

        public void StartSimul()
        {
            _simulation = true;
        }

        public void StopSimul()
        {
            _simulation = false;
        }

        public string GetTime(int index)
        {
            if (_lines != null && index< _lines.Length)
                return _lines[index][1];
            else
                return "";
        }

        public string GetData(int index)
        {
            if (_lines != null)
                return _lines[index][2].Replace('\r','\n');
            else
                return "";
        }

        public void Write(string logMessage)
        {
            long milliseconds = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;
            logMessage = DateTime.Now.ToLongDateString() + "|"
                + DateTime.Now.ToLongTimeString() + "'"
                + DateTime.Now.Millisecond.ToString("D3") + "|"
                + logMessage;
            StreamWriter _streamWriter = new StreamWriter(_fileToWrite, true);
            _streamWriter.WriteLine(logMessage);
            _streamWriter.Close();
            CheckFile(false);
        }

        private char[] separator_lines = new char[] { '\n' };
        private char[] separator_line = new char[] { '|' };

        public Boolean Read()
        {
            if (File.Exists(_fileToRead))
            {
                StreamReader _streamReader = new StreamReader(_fileToRead);
                string _data = _streamReader.ReadToEnd();
                string[] tmp;

                if (_data.Contains("START") /*&& _data.Contains("STOP")*/)
                {
                    tmp = _data.Split(separator_lines, StringSplitOptions.RemoveEmptyEntries);
                    _lines = new string[tmp.Length][];
                    for (int i = 0; i < tmp.Length; i++)
                    {
                        _lines[i] = tmp[i].Split(separator_line);
                    }
                    return true;
                }
                else
                    return false;
            }
            else
                return false;
        }

        public void DeleteLogFiles()
        {
            string[] dir = Directory.GetFiles(@".\", "log*");
            foreach (var item in dir)
            {
                File.Delete(item);
            }
        }
        #endregion
    }
}
