using System;
using System.Collections.Generic;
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
    public partial class ucRobot : UserControl
    {
        public ucRobot()
        {
            InitializeComponent();
            //Déclaration du DataContext
            myRobot.DataContext = this;
        }
        private int _x;
        public int X
        {
            //get { return _x; }
            set { _x = value; }
            get { return (int)(Canvas.GetLeft(this) + this.Width / 2); }
            //set { Canvas.SetLeft(this, value - this.Width / 2); }
        }

        private int _y;
        public int Y
        {
            //get { return _y; }
            set { _y = value; }
            get { return (int)(Canvas.GetTop(this) + this.Height / 2); }
            //set { Canvas.SetTop(this, value - this.Height / 2); }
        }

        protected bool isDragging;
        protected bool isRotating;
        private Point clickPosition;
        private double originX = 0;
        private double originY = 0;
        private double originA = 0;

        private void myRobot_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var draggableControl = sender as ucRobot;
            originX = Canvas.GetLeft(this);
            originY = Canvas.GetTop(this);
            RotateTransform rotation = this.RenderTransform as RotateTransform;
            if (rotation == null)
            {
                draggableControl.RenderTransform = new RotateTransform(0, this.Width / 2, this.Height / 2);
            }
            else
            {
                originA = rotation.Angle;
            }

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
                Canvas.SetLeft(this, originX + (currentPosition.X - clickPosition.X));
                Canvas.SetTop(this, originY + (currentPosition.Y - clickPosition.Y));
            }
            if (isRotating && draggableControl != null)
            {
               ((RotateTransform)draggableControl.RenderTransform).Angle =originA + (currentPosition.X - clickPosition.X);
            }
        }
    }
}
