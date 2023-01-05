using MecaSim.Classes;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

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
            Lidar = new List<PolarPoint>();
            for (int i = 0; i < 8; i++)
            {
                Lidar.Add(new PolarPoint(50, i * 45));
            }
            InitializeComponent();
            //Déclaration du DataContext
            DataContext = this;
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
                Canvas.SetLeft(this, Xpixel);
                OnPropertyChanged("Xpixel");
                OnPropertyChanged("Xmm");
                MoveEvent(this, null);
            }
        }
        public int Xmm
        {
            get
            {
                if (MapPixelHeight != 0)
                {
                    return (Xpixel + (int)this.Width / 2) * 3000 / MapPixelHeight;
                }
                else
                {
                    return 0;
                }
            }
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
                Canvas.SetTop(this, Ypixel);
                OnPropertyChanged("Ypixel");
                OnPropertyChanged("Ymm");
                MoveEvent(this, null);
            }
        }
        public int Ymm
        {
            get
            {
                if (MapPixelHeight != 0)
                {
                    return (MapPixelHeight - Ypixel - (int)this.Width / 2) * 3000 / MapPixelHeight;
                }
                else
                {
                    return 0;
                }
            }
            set
            {
                Ypixel = MapPixelHeight - ((value * MapPixelHeight / 3000) + (int)this.Width / 2);
                OnPropertyChanged("Ymm");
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
                MoveEvent(this, null);
            }
        }

        private Visibility isLidarVisible = Visibility.Visible;
        public Visibility IsLidarVisible
        {
            get { return isLidarVisible; }
            set { isLidarVisible = value; OnPropertyChanged("IsLidarVisible"); }
        }

        public List<PolarPoint> Lidar
        {
            get;
            set;
        }

        #region Lidar Binding
        public double Lidar0
        {
            get { return Lidar[0].Radius; }
            set
            {
                Lidar[0].Radius = value;
                OnPropertyChanged("Lidar");
                OnPropertyChanged("Lidar0");
            }
        }
        public double Lidar1
        {
            get { return Lidar[1].Radius; }
            set
            {
                Lidar[1].Radius = value;
                OnPropertyChanged("Lidar");
                OnPropertyChanged("Lidar1");
            }
        }
        public double Lidar2
        {
            get { return Lidar[2].Radius; }
            set
            {
                Lidar[2].Radius = value;
                OnPropertyChanged("Lidar");
                OnPropertyChanged("Lidar2");
            }
        }
        public double Lidar3
        {
            get { return Lidar[3].Radius; }
            set
            {
                Lidar[3].Radius = value;
                OnPropertyChanged("Lidar");
                OnPropertyChanged("Lidar3");
            }
        }
        public double Lidar4
        {
            get { return Lidar[4].Radius; }
            set
            {
                Lidar[4].Radius = value;
                OnPropertyChanged("Lidar");
                OnPropertyChanged("Lidar4");
            }
        }
        public double Lidar5
        {
            get { return Lidar[5].Radius; }
            set
            {
                Lidar[5].Radius = value;
                OnPropertyChanged("Lidar");
                OnPropertyChanged("Lidar5");
            }
        }
        public double Lidar6
        {
            get { return Lidar[6].Radius; }
            set
            {
                Lidar[6].Radius = value;
                OnPropertyChanged("Lidar");
                OnPropertyChanged("Lidar6");
            }
        }
        public double Lidar7
        {
            get { return Lidar[7].Radius; }
            set
            {
                Lidar[7].Radius = value;
                OnPropertyChanged("Lidar");
                OnPropertyChanged("Lidar7");
            }
        }
        #endregion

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
            if (draggableControl != null)
            {
                originX = Xpixel;
                originY = Ypixel;
                originA = Angle;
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
        }

        private void myRobot_MouseUp(object sender, MouseButtonEventArgs e)
        {
            isDragging = false;
            isRotating = false;
            var draggable = sender as ucRobot;
            if (draggable != null)
            {
                draggable.ReleaseMouseCapture();
            }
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
                Angle = originA + clickPosition.X - currentPosition.X + clickPosition.Y - currentPosition.Y;
            }
            if (MoveEvent != null)
            {
                MoveEvent(this, null);
            }
        }
        public event MouseEventHandler MoveEvent;

        #endregion
    }
}
