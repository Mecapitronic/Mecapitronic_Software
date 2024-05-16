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
    /// Logique d'interaction pour ucCircle.xaml
    /// </summary>
    public partial class ucCircle : UserControl, INotifyPropertyChanged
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

        public ucCircle()
        {
            InitializeComponent();
            myCircle.DataContext = this;
        }

        //Déclaration variables pour databinding
        public int MapPixelHeight
        {
            get { return (int)GetValue(MapPixelHeightProperty); }
            set { SetValue(MapPixelHeightProperty, value); }
        }
        public static readonly DependencyProperty MapPixelHeightProperty =
            DependencyProperty.Register("MapPixelHeight", typeof(int), typeof(ucCircle));

        private int id = 0;
        public int ID
        {
            get { return id; }
            set { id = value; text.Text = value.ToString(); OnPropertyChanged("ID"); }
        }

        private double _x = 0;
        public double Xpixel
        {
            get { return _x; }
            set
            {
                _x = value;
                Canvas.SetLeft(this, Xpixel);
                OnPropertyChanged("Xpixel");
                OnPropertyChanged("Xmm");
            }
        }
        public double Xmm
        {
            get { return (Xpixel + (double)this.Width / 2) * 2000 / MapPixelHeight; }
            set
            {
                Xpixel = value * MapPixelHeight / 2000 - (double)this.Width / 2;
                OnPropertyChanged("Xmm");
            }
        }

        private double _y = 0;
        public double Ypixel
        {
            get { return _y; }
            set
            {
                _y = value;
                Canvas.SetTop(this, Ypixel);
                OnPropertyChanged("Ypixel");
                OnPropertyChanged("Ymm");
            }
        }
        public double Ymm
        {
            get { return (MapPixelHeight - Ypixel - (double)this.Width / 2) * 2000 / MapPixelHeight; }
            set
            {
                Ypixel = MapPixelHeight - ((value * MapPixelHeight / 2000) + (double)this.Width / 2);
                OnPropertyChanged("Ymm");
            }
        }
        public double Radius
        {
            get { return Height; }
            set
            {
                Height = value;
                Width = value;
                OnPropertyChanged("Radius");
            }
        }

        private Brush color = Brushes.Red;
        public Brush BackGround
        {
            get { return color; }
            set
            {
                color = value;
                OnPropertyChanged("BackGround");
            }
        }

        private void myCircle_MouseEnter(object sender, MouseButtonEventArgs e)
        {
            ucCircle.IDhover = id;
        }

        private void myCircle_MouseLeave(object sender, MouseButtonEventArgs e)
        {
            ucCircle.IDhover = -1;
        }
    }
}
