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
            for (int i = 0; i < 10; i++)
            {
                Lidar.Add(new PolarPoint(50, i * 20 - 90));
            }
            InitializeComponent();
            //Déclaration du DataContext
            DataContext = this;
        }

        //Déclaration variables pour databinding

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
                if (MoveEvent != null) MoveEvent(this, null);
            }
        }
        public double Xmm
        {
            get
            {
                return (Xpixel + (int)this.Width / 2) * GlobalFunctions.PixelToMM();

            }
            set
            {
                Xpixel = value * GlobalFunctions.MMToPixel() - (int)this.Width / 2;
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
                if (MoveEvent != null) MoveEvent(this, null);
            }
        }
        public double Ymm
        {
            get
            {
                return (((Canvas)this.Parent).Height - Ypixel - (int)this.Width / 2) * GlobalFunctions.PixelToMM();
            }
            set
            {
                Ypixel = ((Canvas)this.Parent).Height - ((value * GlobalFunctions.MMToPixel()) + (int)this.Width / 2);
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
                if (MoveEvent != null) MoveEvent(this, null);
            }
        }

        private double _radius = 0;
        public double RadiusPixel
        {
            get { return _radius; }
            set
            {
                _radius = value;
                OnPropertyChanged("RadiusPixel");
                OnPropertyChanged("Radiusmm");
                if (MoveEvent != null) MoveEvent(this, null);
            }
        }
        public double Radiusmm
        {
            get
            {
                return RadiusPixel * GlobalFunctions.PixelToMM();

            }
            set
            {
                RadiusPixel = value * GlobalFunctions.MMToPixel();
                OnPropertyChanged("Radiusmm");
            }
        }

        #region Lidar Binding
        private Visibility isLidarVisible = Visibility.Visible;
        public Visibility IsLidarVisible
        {
            get { return isLidarVisible; }
            set { isLidarVisible = value; OnPropertyChanged("IsLidarVisible"); }
        }

        private List<PolarPoint> lidarList = new List<PolarPoint>();
        /// <summary>
        /// /!\ ONLY USED FOR XAML UI, USE METHOD TO ACCES IT /!\ 
        /// </summary>
        public List<PolarPoint> Lidar
        {
            // /!\ ONLY USED FOR XAML UI, USE METHOD TO ACCES IT /!\ 
            get { return lidarList; }
            set { lidarList = value; }
        }

        public int LidarLength() { return Lidar.Count; }

        public double GetLidarRadius(int index)
        {
            return Lidar[index].Radius;
        }

        public double GetLidarAngle(int index)
        {
            return Lidar[index].AngleDeg;
        }

        public void SetLidar(int index, double radius)
        {
            Lidar[index].Radius = radius;
            OnPropertyChanged("Lidar");
        }

        private double lidarOpacity = 1;
        public double LidarOpacity
        {
            get { return lidarOpacity; }
            set { lidarOpacity = value; OnPropertyChanged("LidarOpacity"); }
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
