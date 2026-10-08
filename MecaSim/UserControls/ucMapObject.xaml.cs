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
    /// Logique d'interaction pour ucMapObject.xaml
    /// </summary>
    public partial class ucMapObject : UserControl, INotifyPropertyChanged
    {
        #region INotifyPropertyChanged members
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

        public ucMapObject()
        {
            InitializeComponent();
            DataContext = this;
        }

        #region Properties
        private string name = "";
        public string NameText
        {
            get { return name; }
            set { name = value; OnPropertyChanged("NameText"); }
        }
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
        private bool isRotationEnable = false;
        public bool IsRotationEnable
        {
            get { return isRotationEnable; }
            set { isRotationEnable = value; OnPropertyChanged("IsRotationEnable"); }
        }
        #endregion

        #region Size
        private double _height = 0;
        public double HeightPixel
        {
            get { return _height; }
            set
            {
                _height = value;
                OnPropertyChanged("HeightPixel");
                OnPropertyChanged("HeightMM");
                if (MoveEvent != null) MoveEvent(this, null);
            }
        }
        public double HeightMM
        {
            get
            {
                return HeightPixel * GlobalFunctions.PixelToMM();

            }
            set
            {
                HeightPixel = value * GlobalFunctions.MMToPixel();
                OnPropertyChanged("HeightMM");
            }
        }

        private double _width = 0;
        public double WidthPixel
        {
            get { return _width; }
            set
            {
                _width = value;
                OnPropertyChanged("WidthPixel");
                OnPropertyChanged("WidthMM");
                if (MoveEvent != null) MoveEvent(this, null);
            }
        }
        public double WidthMM
        {
            get
            {
                return WidthPixel * GlobalFunctions.PixelToMM();

            }
            set
            {
                WidthPixel = value * GlobalFunctions.MMToPixel();
                OnPropertyChanged("WidthMM");
            }
        }
        #endregion

        #region MapCoordinates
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
            get { return -rotation.Angle; }
            set
            {
                double angle = value;
                while (angle > 180) angle -= 360;
                while (angle < -180) angle += 360;
                rotation.Angle = -angle;
                OnPropertyChanged("Angle");
                if (MoveEvent != null) MoveEvent(this, null);
            }
        }
        #endregion

        #region MouseMove Event
        public event MouseEventHandler MoveEvent;

        private bool isDragging;
        private bool isRotating;
        private Point clickPosition;
        private double originX = 0;
        private double originY = 0;
        private double originA = 0;

        private void myMapObject_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var draggableControl = sender as ucMapObject;
            if (draggableControl != null)
            {
                originX = Xpixel;
                originY = Ypixel;
                originA = Angle;
                if (e.LeftButton == MouseButtonState.Pressed)
                {
                    if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.LeftAlt) || Keyboard.IsKeyDown(Key.LeftShift))
                        isRotating = true;
                    else
                        isDragging = true;
                }
                else if (e.RightButton == MouseButtonState.Pressed && IsRotationEnable)
                {
                    // do nothing, right click is for menu item
                }
                clickPosition = e.GetPosition(this.Parent as UIElement);
                draggableControl.CaptureMouse();
            }
        }

        private void myMapObject_MouseUp(object sender, MouseButtonEventArgs e)
        {
            isDragging = false;
            isRotating = false;
            var draggable = sender as ucMapObject;
            if (draggable != null)
            {
                draggable.ReleaseMouseCapture();
            }
        }

        private void myMapObject_MouseMove(object sender, MouseEventArgs e)
        {
            var draggableControl = sender as ucMapObject;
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

        private void myMapObject_MouseEnter(object sender, MouseEventArgs e)
        {
            idHover = id;
        }

        private void myMapObject_MouseLeave(object sender, MouseEventArgs e)
        {
            idHover = -1;
        }
        #endregion
    }
}
