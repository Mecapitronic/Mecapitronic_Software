using System;
using System.Windows;
using System.Windows.Input;

namespace MecaSim
{
    /// <summary>
    /// Logique d'interaction pour MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        /// <summary>
        /// Déclaration du LogManager
        /// </summary>
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public MainWindow()
        {
            log.Info("Info : Lancement de MecaSim");
            log.Debug("Debug : Lancement de MecaSim");
            log.Warn("Warn : Lancement de MecaSim");
            log.Error("Error : Lancement de MecaSim");
            InitializeComponent();
            //this.DataContext = this;
            Map.DataContext = this;
            Robot.DataContext = this;
            SerialCom.DataContext = this;
            Config.IsSelected = true;
        }

        private void Map_MouseMove(object sender, MouseEventArgs e)
        {
            textBox_Mouse.Text = String.Format("X: {0}" + System.Environment.NewLine + "Y: {1}", pixel2mm((int)e.GetPosition(Map).X), pixel2mm((int)(Map.Height - e.GetPosition(Map).Y)));
        }

        public int pixel2mm(int pixel)
        {
            double _tmp = pixel;
            _tmp = _tmp * 3000 / Map.Height;
            return (int)_tmp;
        }

        public int mm2pixel(int mm)
        {
            double _tmp = mm * Map.Height / 3000;
            return (int)_tmp;
        }
    }
}
