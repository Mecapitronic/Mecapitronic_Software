using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace MecaSim
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
    }

    /// <summary>
    /// Contient les fonctions commune à l'application
    /// </summary>
    public static class GlobalFunctions
    {
        #region Constantes
        public static string PATHLOG = @"Log\";
        public static string LOG = @"Log.xml";

        #endregion
    }
}
