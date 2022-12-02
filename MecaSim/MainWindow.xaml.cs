using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using log4net;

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
            this.DataContext = this;
        }

        private bool drag = false;
        private Point startPt= new Point(0, 0);
        private void Map_MouseMove(object sender, MouseEventArgs e)
        {
            if (drag)
            {
                var mp = e.GetPosition(Map);
                double deltaX = mp.X - startPt.X;
                double deltaY = mp.Y - startPt.Y;

                var newX = deltaX + Canvas.GetLeft(Robot);
                var newY = deltaY + Canvas.GetTop(Robot);

                if (newX < 0)
                    newX = 0;
                else if (newX + Robot.ActualWidth > Map.ActualWidth)
                    newX = Map.ActualWidth - Robot.ActualWidth;

                if (newY < 0)
                    newY = 0;
                else if (newY + Robot.ActualHeight > Map.ActualHeight)
                    newY = Map.ActualHeight - Robot.ActualHeight;

                Canvas.SetLeft(Robot, newX);
                Canvas.SetTop(Robot, newY);

                startPt = mp;
            }

        }

        private void Map_MouseUp(object sender, MouseButtonEventArgs e)
        {
            drag = false;
            Cursor = Cursors.Hand;
            Mouse.Capture(null);
        }

        private void Map_MouseDown(object sender, MouseButtonEventArgs e)
        {
            drag = true;
            Cursor = Cursors.Hand;
            startPt = e.GetPosition(this);
            Mouse.Capture(this);

        }
    }
}
