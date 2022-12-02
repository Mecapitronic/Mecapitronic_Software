using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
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

namespace MecaSim.UserControls
{
    /// <summary>
    /// Logique d'interaction pour ucRobot.xaml
    /// </summary>
    public partial class ucRobot : UserControl
    {
        public ucRobot()
        {
            InitializeComponent();
            //Déclaration du DataContext
            myRobot.DataContext = this;
        }

        public double X
        {
            get { return Canvas.GetLeft(this) + this.Width / 2; }
            set { Canvas.SetLeft(this,value - this.Width / 2); }
        }
        public double Y
        {
            get { return Canvas.GetBottom(this) + this.Height / 2; }
            set { Canvas.SetBottom(this,value - this.Height / 2); }
        }
    }
}
