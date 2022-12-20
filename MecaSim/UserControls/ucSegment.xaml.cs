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
            set { SetValue(MapPixelHeightProperty, value); }
        }
        public static readonly DependencyProperty MapPixelHeightProperty =
            DependencyProperty.Register("MapPixelHeight", typeof(int), typeof(ucSegment));

        private int id = 0;
        public int ID
        {
            get { return id; }
            set { id = value; text.Text = value.ToString(); OnPropertyChanged("ID"); }
        }

        public double X1
        {
            get { return segment.X1 * 3000 / MapPixelHeight; }
            set
            {
                segment.X1 = value * MapPixelHeight / 3000;
                OnPropertyChanged("X1");
            }
        }
        public double Y1
        {
            get { return segment.Y1 * 3000 / MapPixelHeight; }
            set
            {
                segment.Y1 = value * MapPixelHeight / 3000;
                OnPropertyChanged("Y1");
            }
        }
        public double X2
        {
            get { return segment.X2 * 3000 / MapPixelHeight; }
            set
            {
                segment.X2 = value * MapPixelHeight / 3000;
                OnPropertyChanged("X2");
            }
        }
        public double Y2
        {
            get { return (MapPixelHeight - segment.Y2) * 3000 / MapPixelHeight; }
            set
            {
                segment.Y2 = MapPixelHeight - value * MapPixelHeight / 3000;
                OnPropertyChanged("Y2");
            }
        }

        private void mySegment_MouseEnter(object sender, MouseEventArgs e)
        {
            IDhover = id;
        }

        private void mySegment_MouseLeave(object sender, MouseEventArgs e)
        {
            IDhover = -1;
        }
    }
}
