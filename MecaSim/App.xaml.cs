using System.Diagnostics;
using System.Windows;

namespace MecaSim
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            this.Startup += App_Startup;
        }

        private void App_Startup(object sender, StartupEventArgs e)
        {
            // Vérifier s'il existe déjà une instance de l'application en cours d'exécution
            string currentProcessName = Process.GetCurrentProcess().ProcessName;
            Process[] processes = Process.GetProcessesByName(currentProcessName);

            if (processes.Length > 1)
            {
                // Il y a plus d'une instance (la courante + au moins une autre)
                foreach (Process process in processes)
                {
                    // Ne pas tuer le processus courant
                    if (process.Id != Process.GetCurrentProcess().Id)
                    {
                        try
                        {
                            process.Kill();
                            MessageBox.Show(
                                $"Une instance précédente de l'application a été fermée (PID: {process.Id})",
                                "Nettoyage",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information
                            );
                        }
                        catch (System.Exception ex)
                        {
                            MessageBox.Show(
                                $"Erreur lors de la fermeture de l'instance précédente : {ex.Message}",
                                "Erreur",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error
                            );
                        }
                    }
                }
            }
        }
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
        public static double _MapHeight = 600;
        public static double _MapWidth = 900;

        public static double MapHeight() { return _MapHeight; }
        public static double MapWidth() { return _MapWidth; }

        public static double PixelToMM() { return 2000/ _MapHeight; }
        public static double MMToPixel() { return _MapHeight / 2000 ; }

        public static void ChangeMapSize(double mapHeight, double mapWidth)
        {
            _MapHeight = mapHeight;
            _MapWidth = mapWidth;
        }

        #endregion
    }
}
