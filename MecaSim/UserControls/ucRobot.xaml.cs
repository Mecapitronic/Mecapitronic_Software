using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using System.Xml.Linq;

namespace MecaSim.UserControls
{
    /// <summary>
    /// Logique d'interaction pour ucRobot.xaml
    /// </summary>
    public partial class ucRobot : UserControl, INotifyPropertyChanged
    {
        #region INotifyPropertyChanged members
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

        public ucRobot()
        {
            InitializeComponent();
            //Déclaration du DataContext
            myRobot.DataContext = this;
        }

        //Déclaration variables pour databinding
        public int MapPixelHeight
        {
            get { return (int)GetValue(MapPixelHeightProperty); }
            set { SetValue(MapPixelHeightProperty, value); }
        }
        public static readonly DependencyProperty MapPixelHeightProperty =
            DependencyProperty.Register("MapPixelHeight", typeof(int), typeof(ucRobot));

        private int _x = 0;
        public int Xpixel
        {
            get { return _x; }
            set
            {
                _x = value;
                OnPropertyChanged("Xpixel");
                OnPropertyChanged("Xmm");
            }
        }
        public int Xmm
        {
            get { return (Xpixel + (int)this.Width / 2) * 3000 / MapPixelHeight; }
            set
            {
                Xpixel = value * MapPixelHeight / 3000 - (int)this.Width / 2;
                OnPropertyChanged("Xmm");
            }
        }

        private int _y = 0;
        public int Ypixel
        {
            get { return _y; }
            set
            {
                _y = value;
                OnPropertyChanged("Ypixel");
                OnPropertyChanged("Ymm");
            }
        }
        public int Ymm
        {
            get { return (MapPixelHeight - Ypixel - (int)this.Width / 2) * 3000 / MapPixelHeight; }
            set
            {
                Ypixel = MapPixelHeight - ((value * MapPixelHeight / 3000) + (int)this.Width / 2);
                OnPropertyChanged("Ymm");
            }
        }

        public double Angle
        {
            get { return rot.Angle; }
            set
            {
                rot.Angle = value;
                OnPropertyChanged("Angle");
            }
        }

        #region MouseMove Event
        private bool isDragging;
        private bool isRotating;
        private Point clickPosition;
        private double originX = 0;
        private double originY = 0;
        private double originA = 0;

        private void myRobot_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var draggableControl = sender as ucRobot;
            originX = Xpixel;
            originY = Ypixel;
            originA = rot.Angle;
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                isDragging = true;
            }
            else if (e.RightButton == MouseButtonState.Pressed)
            {
                isRotating = true;
            }
            clickPosition = e.GetPosition(this.Parent as UIElement);
            draggableControl.CaptureMouse();
        }

        private void myRobot_MouseUp(object sender, MouseButtonEventArgs e)
        {
            isDragging = false;
            isRotating = false;
            var draggable = sender as ucRobot;
            draggable.ReleaseMouseCapture();
        }

        private void myRobot_MouseMove(object sender, MouseEventArgs e)
        {
            var draggableControl = sender as ucRobot;
            Point currentPosition = e.GetPosition(this.Parent as UIElement);
            if (isDragging && draggableControl != null)
            {
                Xpixel = (int)(originX + (currentPosition.X - clickPosition.X));
                Ypixel = (int)(originY + (currentPosition.Y - clickPosition.Y));
            }
            if (isRotating && draggableControl != null)
            {
                Angle = originA + (currentPosition.X - clickPosition.X);
            }
        }
        #endregion
    }
}
