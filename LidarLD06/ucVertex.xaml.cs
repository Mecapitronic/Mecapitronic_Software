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

namespace LidarLD06
{
    /// <summary>
    /// Logique d'interaction pour ucVertex.xaml
    /// </summary>
    public partial class ucVertex : UserControl, INotifyPropertyChanged
    {
        public static readonly int MAX_VERTEX = 32;
        public static int IDhover = -1;
        private bool[] adjacency;

        #region INotifyPropertyChanged members
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

        public ucVertex()
        {
            InitializeComponent();
            myVertex.DataContext = this;
            adjacency = new bool[MAX_VERTEX];
            this.Visibility = Visibility.Collapsed;
            this.Xpixel = 0;
            this.Ypixel = 0;
            this.Xrobot = 1000;
            this.Yrobot = 1000;
        }

        //Déclaration variables pour databinding
        public int MapPixelHeight = 3000;
        /*{
            get { return (int)GetValue(MapPixelHeightProperty); }
            set { SetValue(MapPixelHeightProperty, value); }
        }
        public static readonly DependencyProperty MapPixelHeightProperty =
            DependencyProperty.Register("MapPixelHeight", typeof(int), typeof(ucVertex));
        */
        private int id = 0;
        public int ID
        {
            get { return id; }
            set { id = value; OnPropertyChanged("ID"); }
        }

        private double _x = 0;
        public double Xpixel
        {
            get { return _x; }
            set
            {
                _x = value;
                Canvas.SetLeft(this, 500+ (value-this.Xrobot)/4);
                textX.Text = ((int)value).ToString();
                OnPropertyChanged("Xpixel");
                //OnPropertyChanged("Xmm");
            }
        }/*
        public double Xmm
        {
            get { return (Xpixel + (double)this.Width / 2) * 3000 / MapPixelHeight; }
            set
            {
                Xpixel = value * MapPixelHeight / 3000 - (double)this.Width / 2;
                textX.Text = ((int)value).ToString();
                OnPropertyChanged("Xmm");
            }
        }
        */
        private double _y = 0;
        public double Ypixel
        {
            get { return _y; }
            set
            {
                _y = value;
                Canvas.SetTop(this, 500- (value - this.Yrobot) /4);
                textY.Text = ((int)value).ToString();
                OnPropertyChanged("Ypixel");
                //OnPropertyChanged("Ymm");
            }
        }/*
        public double Ymm
        {
            get { return (MapPixelHeight - Ypixel - (double)this.Width / 2) * 3000 / MapPixelHeight; }
            set
            {
                Ypixel = MapPixelHeight - ((value * MapPixelHeight / 3000) + (double)this.Width / 2);
                textY.Text = ((int)value).ToString();
                OnPropertyChanged("Ymm");
            }
        }*/
        private double _xR = 0;
        public double Xrobot
        {
            get { return _xR; }
            set
            {
                _xR = value;
                OnPropertyChanged("Xrobot");
            }
        }
        private double _yR = 0;
        public double Yrobot
        {
            get { return _yR; }
            set
            {
                _yR = value;
                OnPropertyChanged("Yrobot");
            }
        }


        private void myVertex_MouseEnter(object sender, MouseButtonEventArgs e)
        {
            ucVertex.IDhover = id;
        }

        private void myVertex_MouseLeave(object sender, MouseButtonEventArgs e)
        {
            ucVertex.IDhover = -1;
        }

        public void UpdateAdjacency(ulong adjacency)
        {
            for (int i = 0; i < MAX_VERTEX; i++)
            {
                this.adjacency[i] = false;
            }

            char[] ch = Convert.ToString((long)adjacency, 2).ToCharArray();

            for (int i = 0; i < ch.Length; i++)
            {
                this.adjacency[i] = ch[ch.Length - i - 1] == '1';
            }
        }

        public bool IsAdjacentTo(int id)
        {
            return adjacency[id];
        }
    }
}
