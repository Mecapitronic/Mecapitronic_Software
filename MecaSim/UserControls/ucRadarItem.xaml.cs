using System;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace MecaSim.UserControls
{
    /// <summary>
    /// Logique d'interaction pour Radar.xaml
    /// </summary>
    public partial class ucRadarItem : UserControl, INotifyPropertyChanged
    {
        #region INotifyPropertyChanged members
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion
    
        public ucRadarItem()
        {
            InitializeComponent();
            myRadarItem.DataContext= this;
        }


        //private int dist = 0;
        public int Distance
        {
            get { return (int)polygon.Width-50; }
            set
            {
                polygon.Width = value+50;
                polygon.Margin = new Thickness(50, 0, -value+50, 0);
                OnPropertyChanged("Distance");
            }
        }

        public double Angle
        {
            get { return -rot.Angle; }
            set
            {
                double angle = value;
                while (angle > 180) angle -= 360;
                while (angle < -180) angle += 360;
                rot.Angle = -angle;
                OnPropertyChanged("Angle");
            }
        }

        public Brush Color
        {
            get { return polygon.Fill; }
            set
            {
                polygon.Fill = value;
                OnPropertyChanged("Color");
            }
        }
    }
}
