using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Reflection;
using System.Threading;
using Space_Name_Mecapitronic.Properties;

namespace Space_Name_Mecapitronic
{
    static class Program
    {

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Settings.Default.Upgrade();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (Settings.Default.SplashScreen)
            {
                SplashScreen splashScreen = new SplashScreen();
                splashScreen.Show();
            }
            Application.Run(new Form_Mecapi());
        }
    }
}
