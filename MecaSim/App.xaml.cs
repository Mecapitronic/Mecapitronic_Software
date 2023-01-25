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

        private static double MapHeight = 900;
        private static double MapWidth = 600;

        public static double PixelToMM() { return 3000/ MapHeight ; }
        public static double MMToPixel() { return MapHeight / 3000 ; }
        public static void MapSize(double Height, double Width) { MapHeight = Height; MapWidth = Width; }
        #endregion
    }
}
