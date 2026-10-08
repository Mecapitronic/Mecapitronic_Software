using System.IO;
using System.Reflection;
using System.Xml.Serialization;

namespace MecaSim
{
    public class MySettings
    {
        public bool ToggleSerialCom { get; set; }
        public bool ToggleRobotsCoord { get; set; }
        public bool ToggleMap { get; set; }
        public bool TogglePAMI { get; set; }
        public bool ToggleFirmware { get; set; }

        public bool Fake_Robot_Expander { get; set; }
        public bool MenuItemFakeRobot2 { get; set; }
        public bool MenuItemFakeRobot3 { get; set; }

        public bool PAMI_Expander { get; set; }
        public bool Pami_1_Toggle { get; set; }
        public bool Pami_2_Toggle { get; set; }
        public bool Pami_3_Toggle { get; set; }
        public bool Pami_4_Toggle { get; set; }

        // Used to set default Settings
        public MySettings()
        {
            ToggleRobotsCoord = true;
            ToggleMap = true;

            Fake_Robot_Expander = true;
            PAMI_Expander = true;

        }

        public void Save()
        {
            string fileName = GetDirectory() + Path.DirectorySeparatorChar + GetFileName();
            XmlSerializer xmls = new XmlSerializer(typeof(MySettings));
            using (StreamWriter sw = new StreamWriter(fileName))
            {
                xmls.Serialize(sw, this);
            }
        }

        public static MySettings Read()
        {
            string fileName = GetDirectory() + Path.DirectorySeparatorChar + GetFileName();
            if (!File.Exists(fileName))
                return new MySettings();

            XmlSerializer xmls = new XmlSerializer(typeof(MySettings));
            using (StreamReader sw = new StreamReader(fileName))
            {
                return xmls.Deserialize(sw) as MySettings;
            }
        }

        public static string GetDirectory()
        {
            var assembly = Assembly.GetEntryAssembly();
            var location = assembly.Location;
            var path = Path.GetDirectoryName(location);
            return path;
        }

        public static string GetFileName()
        {
            return "settings.xml";
        }
    }
}
