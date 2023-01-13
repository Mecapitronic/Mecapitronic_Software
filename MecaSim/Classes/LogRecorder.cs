using System;
using System.IO;

namespace MecaSim.Classes
{
    public static class LogRecorder
    {
        #region----------------------------------------- Attributs
        private static string _fileToWrite;
        private static string _fileToRead;
        private static Boolean _enable;
        private static Boolean _simulation;
        private static string[][] _lines;
        private static DateTime _start;
        #endregion

        #region ----------------------------------------- Accesseurs
        public static Boolean Record
        {
            get { return _enable; }
            private set { }
        }

        public static Boolean Simulation
        {
            get { return _simulation; }
            private set { }
        }

        public static int Count
        {
            get { if (_lines != null) return _lines.Length; else return 0; }
        }

        public static string SetFileToRead
        {
            set { _fileToRead = value; }
        }

        public static DateTime Start
        { get { return _start; } }
        #endregion


        #region ----------------------------------------- Private Méthodes
        private static void CheckFile(Boolean forced)
        {
            try
            {
                StreamWriter _streamWriter = new StreamWriter(_fileToWrite, true);
                _streamWriter.Close();
                string[] dir = Directory.GetFiles(@".\", "log*.txt");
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
        public static void Initialisation()
        {
            _enable = false;
            _simulation = false;
            _fileToWrite = "log.txt";
            _fileToRead = "log.txt";
            _start = new DateTime();
            CheckFile(false);
        }

        public static void StartLog()
        {
            CheckFile(true);
            Write("START LOG;");
            _enable = true;
        }

        public static void StopLog()
        {
            _enable = false;
            Write("STOP LOG;");
            _fileToRead = _fileToWrite;
        }

        public static void StartSimul()
        {
            _simulation = true;
        }

        public static void StopSimul()
        {
            _simulation = false;
        }

        public static string GetTime(int index)
        {
            if (_lines != null && index < _lines.Length)
                return _lines[index][1];
            else
                return "";
        }

        public static DateTime GetTimeDT(int index)
        {
            DateTime dt = new DateTime();
            if (_lines != null && index < _lines.Length)
            {
                string[] date = _lines[index][0].Split('/');
                dt = dt.AddYears(Int32.Parse(date[0]));
                dt = dt.AddMonths(Int32.Parse(date[1]));
                dt = dt.AddDays(Int32.Parse(date[2]));
                dt = dt.AddHours(Int32.Parse(_lines[index][1].Substring(0, 2)));
                dt = dt.AddMinutes(Int32.Parse(_lines[index][1].Substring(3, 2)));
                dt = dt.AddSeconds(Int32.Parse(_lines[index][1].Substring(6, 2)));
                dt = dt.AddMilliseconds(Int32.Parse(_lines[index][1].Substring(9, 3)));
            }
            return dt;
        }

        public static string GetData(int index)
        {
            if (_lines != null)
                return _lines[index][2].Replace('\r', '\n');
            else
                return "";
        }

        public static void Write(string logMessage)
        {
            long milliseconds = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;
            logMessage = DateTime.Now.ToString("yyyy/MM/dd") + "|"
                + DateTime.Now.ToLongTimeString() + "'"
                + DateTime.Now.Millisecond.ToString("D3") + "|"
                + logMessage;
            StreamWriter _streamWriter = new StreamWriter(_fileToWrite, true);
            _streamWriter.WriteLine(logMessage);
            _streamWriter.Close();
            CheckFile(false);
        }

        private static char[] separator_lines = new char[] { '\n' };
        private static char[] separator_line = new char[] { '|' };

        public static Boolean Read()
        {
            if (File.Exists(_fileToRead))
            {
                StreamReader _streamReader = new StreamReader(_fileToRead);
                string _data = _streamReader.ReadToEnd();
                _streamReader.Close();
                string[] tmp;

                if (_data.Contains("START") /*&& _data.Contains("STOP")*/)
                {
                    tmp = _data.Split(separator_lines, StringSplitOptions.RemoveEmptyEntries);
                    _lines = new string[tmp.Length][];
                    for (int i = 0; i < tmp.Length; i++)
                    {
                        _lines[i] = tmp[i].Split(separator_line);
                    }
                    string[] date = _lines[0][0].Split('/');
                    _start = new DateTime();
                    _start = _start.AddYears(Int32.Parse(date[0]));
                    _start = _start.AddMonths(Int32.Parse(date[1]));
                    _start = _start.AddDays(Int32.Parse(date[2]));
                    _start = _start.AddHours(Int32.Parse(_lines[0][1].Substring(0, 2)));
                    _start = _start.AddMinutes(Int32.Parse(_lines[0][1].Substring(3, 2)));
                    _start = _start.AddSeconds(Int32.Parse(_lines[0][1].Substring(6, 2)));
                    _start = _start.AddMilliseconds(Int32.Parse(_lines[0][1].Substring(9, 3)));
                    return true;
                }
                else
                    return false;
            }
            else
                return false;
        }

        public static void DeleteLogFiles()
        {
            string[] dir = Directory.GetFiles(@".\", "log*.txt");
            foreach (var item in dir)
            {
                try
                {
                    File.Delete(item);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.ToString());
                }
            }
        }
        #endregion
    }
}


