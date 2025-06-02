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
            //Canvas.SetLeft(this, 0);
            //Canvas.SetTop(this, 0);
        }

        private int id = 0;
        public int ID
        {
            get { return id; }
            set { id = value; OnPropertyChanged("ID"); }
        }

        private Brush color = Brushes.Red;
        public Brush Color
        {
            get { return color; }
            set { color = value; OnPropertyChanged("Color"); }
        }

        #region MapCoordinates
        private double _x1 = 0;
        public double X1pixel
        {
            get { return _x1; }
            set
            {
                _x1 = value;
                segment.X1 = _x1;
                OnPropertyChanged("X1pixel");
                OnPropertyChanged("X1mm");
            }
        }
        public double X1mm
        {
            get
            {
                return (X1pixel ) * GlobalFunctions.PixelToMM();
            }
            set
            {
                X1pixel = value * GlobalFunctions.MMToPixel();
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
                segment.Y1 = _y1;
                OnPropertyChanged("Y1pixel");
                OnPropertyChanged("Y1mm");
            }
        }
        public double Y1mm
        {
            get
            {
                return (((Canvas)this.Parent).Height - Y1pixel) * GlobalFunctions.PixelToMM();
            }
            set
            {
                Y1pixel = ((Canvas)this.Parent).Height - value * GlobalFunctions.MMToPixel();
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
                segment.X2 = _x2;
                OnPropertyChanged("X2pixel");
                OnPropertyChanged("X2mm");
            }
        }
        public double X2mm
        {
            get
            {
                return (X2pixel + (int)this.Width / 2) * GlobalFunctions.PixelToMM();
            }
            set
            {
                X2pixel = value * GlobalFunctions.MMToPixel();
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
                segment.Y2 = _y2;
                OnPropertyChanged("Y2pixel");
                OnPropertyChanged("Y2mm");
            }
        }
        public double Y2mm
        {
            get
            {
                return (((Canvas)this.Parent).Height - Y2pixel) * GlobalFunctions.PixelToMM();
            }
            set
            {
                Y2pixel = ((Canvas)this.Parent).Height - value * GlobalFunctions.MMToPixel();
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
