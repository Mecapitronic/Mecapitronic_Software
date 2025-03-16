using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace MecaSim.UserControls
{
    /// <summary>
    /// Logique d'interaction pour ucSegment.xaml
    /// </summary>
    public partial class ucSegment : UserControl, INotifyPropertyChanged
    {
        public static int IDhover = -1;
        
        #region INotifyPropertyChanged members
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

        public ucSegment()
        {
            InitializeComponent();
            DataContext = this;
        }

        //Déclaration variables pour databinding
        public int MapPixelHeight
        {
            get { return (int)GetValue(MapPixelHeightProperty); }
            set { SetValue(MapPixelHeightProperty, value); Height = value; }
        }
        public static readonly DependencyProperty MapPixelHeightProperty =
            DependencyProperty.Register("MapPixelHeight", typeof(int), typeof(ucSegment));

        public int MapPixelWidth
        {
            get { return (int)GetValue(MapPixelWidthProperty); }
            set { SetValue(MapPixelWidthProperty, value); Width = value; }
        }
        public static readonly DependencyProperty MapPixelWidthProperty =
            DependencyProperty.Register("MapPixelWidth", typeof(int), typeof(ucSegment));

        private int id = 0;
        public int ID
        {
            get { return id; }
            set { id = value; OnPropertyChanged("ID"); }
        }
        private static int idHover = -1;
        public static int IDHover
        {
            get { return idHover; }
        }
        private Brush color = Brushes.Red;
        public Brush Color
        {
            get { return color; }
            set { color = value; OnPropertyChanged("Color"); }
        }
        private double _x1 = 0;
        public double X1pixel
        {
            get { return _x1; }
            set
            {
                _x1 = value;
                segment.X1 = value;
                OnPropertyChanged("X1pixel");
                OnPropertyChanged("X1mm");
            }
        }
        public double X1mm
        {
            get { return (X1pixel) * 2000 / MapPixelHeight; }
            set
            {
                X1pixel = value * MapPixelHeight / 2000;
                OnPropertyChanged("X1mm");
            }
        }
        private double _y1 = 0;
        public double Y1pixel
        {
            get { return _y1; }
            set
            {
                _y1 = value;
                segment.Y1 = value;
                OnPropertyChanged("Y1pixel");
                OnPropertyChanged("Y1mm");
            }
        }
        public double Y1mm
        {
            get { return (MapPixelHeight - Y1pixel) * 2000 / MapPixelHeight; }
            set
            {
                Y1pixel = MapPixelHeight - value * MapPixelHeight / 2000;
                OnPropertyChanged("Y1mm");
            }
        }
        private double _x2 = 0;
        public double X2pixel
        {
            get { return _x2; }
            set
            {
                _x2 = value;
                segment.X2 = value;
                OnPropertyChanged("X2pixel");
                OnPropertyChanged("X2mm");
            }
        }
        public double X2mm
        {
            get { return (X2pixel) * 2000 / MapPixelHeight; }
            set
            {
                X2pixel = value * MapPixelHeight / 2000;
                OnPropertyChanged("X2mm");
            }
        }
        private double _y2 = 0;
        public double Y2pixel
        {
            get { return _y2; }
            set
            {
                _y2 = value;
                segment.Y2 = value;
                OnPropertyChanged("Y2pixel");
                OnPropertyChanged("Y2mm");
            }
        }
        public double Y2mm
        {
            get { return (MapPixelHeight - Y2pixel) * 2000 / MapPixelHeight; }
            set
            {
                Y2pixel = MapPixelHeight - value * MapPixelHeight / 2000;
                OnPropertyChanged("Y2mm");
            }
        }
#endregion

        private void mySegment_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (ucSegment.IDhover == id)
                ucSegment.IDhover = -1;
else
                ucSegment.IDhover = id;
        }
    }
}
