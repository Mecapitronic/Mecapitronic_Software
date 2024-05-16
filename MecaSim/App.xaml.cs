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

        // Need the exact size of Map to show element at the correct place in design view
        private static readonly double _MapHeight = 800;
        private static readonly double _MapWidth = 1200;

        public static double MapHeight() { return _MapHeight; }
        public static double MapWidth() { return _MapWidth; }

        public static double PixelToMM() { return 2000/ _MapHeight; }
        public static double MMToPixel() { return _MapHeight / 2000 ; }

        #endregion
    }
}
