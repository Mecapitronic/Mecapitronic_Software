using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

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
            DataContext = this;
        }

        /*public double Distance
        {
            get { return arcII.Radius; }
            set
            {
                //polygon.Width = value + 50;
                //polygon.Margin = new Thickness(50, 0, -value + 50, 0);
                arcII.Radius = value;
                OnPropertyChanged("Distance");
            }
        }*/

        public static readonly DependencyProperty DistanceProperty =
            DependencyProperty.Register("Distance", typeof(double), typeof(ucRadarItem));
        public double Distance
        {
            get { return (double)GetValue(DistanceProperty); }
            set { SetValue(DistanceProperty, value); }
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

        public double SweepAngle
        {
            get { return arcII.SweepAngle; }
            set
            {
                arcII.SweepAngle = value;
                arcII.StartAngle = -value / 2;
                OnPropertyChanged("SweepAngle");
            }
        }

        public Brush Color
        {
            get { return arcII.Stroke; }
            set
            {
                arcII.Stroke = value;
                //polygon.Fill = value;
                OnPropertyChanged("Color");
            }
        }
    }
}
