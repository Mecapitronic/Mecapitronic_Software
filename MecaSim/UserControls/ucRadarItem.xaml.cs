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

        public static readonly DependencyProperty DistanceProperty =
            DependencyProperty.Register("Distance", typeof(double), typeof(ucRadarItem));
        public double Distance
        {
            get { return (double)GetValue(DistanceProperty); }
            set { SetValue(DistanceProperty, value); }
        }

        public static readonly DependencyProperty AngleProperty =
            DependencyProperty.Register("Angle", typeof(double), typeof(ucRadarItem));
        public double Angle
        {
            get { return (double)GetValue(AngleProperty); }
            set { SetValue(AngleProperty, value); }
        }
        public double SweepAngle
        {
            get { return arcII.SweepAngle; }
            set
            {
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
