using System.Windows;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Shapes;
using System.ComponentModel;
using System;

namespace MecaSim.UserControls
{
    class ArcII : FrameworkElement
    {
        /// <summary>
        /// Center X of Arc.
        /// </summary>
        [Category("Arc")]
        public Double CenterX
        {
            get { return (Double)GetValue(CenterXProperty); }
            set { SetValue(CenterXProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Center X.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty CenterXProperty =
            DependencyProperty.Register("CenterX", typeof(Double), typeof(ArcII), new FrameworkPropertyMetadata(new Double(), FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// Center Y of Arc.
        /// </summary>
        [Category("Arc")]
        public Double CenterY
        {
            get { return (Double)GetValue(CenterYProperty); }
            set { SetValue(CenterYProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Center Y.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty CenterYProperty =
            DependencyProperty.Register("CenterY", typeof(Double), typeof(ArcII), new FrameworkPropertyMetadata(new Double(), FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// Start angle of arc, using standard coordinates. (Zero is right, CCW positive direction)
        /// </summary>
        [Category("Arc")]
        public double StartAngle
        {
            get { return (double)GetValue(StartAngleProperty); }
            set { SetValue(StartAngleProperty, value); }
        }

        // Using a DependencyProperty as the backing store for StartAngle.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StartAngleProperty =
            DependencyProperty.Register("StartAngle", typeof(double), typeof(ArcII), new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// Length of Arc in degrees.
        /// </summary>
        [Category("Arc")]
        public double SweepAngle
        {
            get { return (double)GetValue(SweepAngleProperty); }
            set { SetValue(SweepAngleProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SweepAngle.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SweepAngleProperty =
            DependencyProperty.Register("SweepAngle", typeof(double), typeof(ArcII), new FrameworkPropertyMetadata((double)180, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// Size of Arc.
        /// </summary>
        [Category("Arc")]
        public double Radius
        {
            get { return (double)GetValue(RadiusProperty); }
            set { SetValue(RadiusProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Radius.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty RadiusProperty =
            DependencyProperty.Register("Radius", typeof(double), typeof(ArcII), new FrameworkPropertyMetadata(10.0, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// Color of Arc.
        /// </summary>
        [Category("Arc")]
        public Brush Stroke
        {
            get { return (Brush)GetValue(StrokeProperty); }
            set { SetValue(StrokeProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Stroke.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StrokeProperty =
            DependencyProperty.Register("Stroke", typeof(Brush), typeof(ArcII), new FrameworkPropertyMetadata((Brush)Brushes.Black, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// Thickness of Arc.
        /// </summary>
        [Category("Arc")]
        public double StrokeThickness
        {
            get { return (double)GetValue(StrokeThicknessProperty); }
            set { SetValue(StrokeThicknessProperty, value); }
        }

        // Using a DependencyProperty as the backing store for StrokeThickness.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StrokeThicknessProperty =
            DependencyProperty.Register("StrokeThickness", typeof(double), typeof(ArcII), new FrameworkPropertyMetadata((double)1, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// Type of Arc drew is binary combinaison:
        /// 0 = Nothing
        /// 1 = Arc
        /// 2 = Middle segment
        /// 3 = Arc + Middle Segment
        /// 4 = Sides Segments
        /// 5 = Arc + Sides Segments
        /// 6 = Middle Segment + Sides segments
        /// 7 = Arc + Middle Segment + Sides segments
        /// </summary>
        [Category("Arc")]
        public double DrawType
        {
            get { return (double)GetValue(DrawTypeProperty); }
            set { SetValue(DrawTypeProperty, value); }
        }

        // Using a DependencyProperty as the backing store for DrawType.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty DrawTypeProperty =
            DependencyProperty.Register("DrawType", typeof(double), typeof(ArcII), new FrameworkPropertyMetadata(10.0, FrameworkPropertyMetadataOptions.AffectsRender));

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            Draw(dc);
        }

        private void Draw(DrawingContext dc)
        {
            Point center = new Point(CenterX, CenterY);

            Point startPoint = Polar.PolarToCartesian(StartAngle, Radius, center);
            Point midPoint = Polar.PolarToCartesian(StartAngle + SweepAngle / 2, Radius, center);
            Point endPoint = Polar.PolarToCartesian(StartAngle + SweepAngle, Radius, center);
            Size size = new Size(Radius, Radius);

            bool isLarge = (StartAngle + SweepAngle) - StartAngle > 180;
            List<PathFigure> figures = new List<PathFigure>();
            
            if (DrawType == 1 || DrawType == 3 || DrawType == 5 || DrawType == 7)
            {
                List<PathSegment> segments = new List<PathSegment>()
                {
                    new ArcSegment(endPoint, new Size(Radius, Radius), 0.0, isLarge, SweepDirection.Clockwise, true)
                };
                figures.Add(new PathFigure(startPoint, segments, false));
            }

            if (DrawType == 2 || DrawType == 3 || DrawType == 6 || DrawType == 7)
            {
                List<PathSegment> segments = new List<PathSegment>()
                {
                    new LineSegment(midPoint, true)//,new LineSegment(midPoint, false)
                };
                figures.Add(new PathFigure(center, segments, false));
            }

            if (DrawType == 4 || DrawType == 5 || DrawType == 6 || DrawType == 7)
            {
                List<PathSegment> segments = new List<PathSegment>()
                {
                    new LineSegment(center, true),new LineSegment(endPoint, true)
                };
                figures.Add(new PathFigure(startPoint, segments, false));
            }

            Geometry g = new PathGeometry(figures, FillRule.EvenOdd, null);

            dc.DrawGeometry(null, new Pen(Stroke, StrokeThickness), g);
        }
    }
    public static class Polar
    {
        /// <summary>
        /// Given the center of a circle and its radius, along with the angle 
        /// corresponding to the point, find the coordinates.  In other words, 
        /// convert from polar to rectangular coordinates.
        /// </summary>
        /// <param name="angle"></param>
        /// <param name="radius"></param>
        /// <param name="center"></param>
        /// <returns></returns>
        public static Point PolarToCartesian(double angle, double radius, Point center)
        {
            return new Point((center.X + (radius * Math.Cos(DegreesToRadian(angle)))), (center.Y + (radius * Math.Sin(DegreesToRadian(angle)))));
        }


        /// <summary>
        /// Given a center point and radius, find the top left point for a rectangle and its size.
        /// </summary>
        /// <param name="centerPoint"></param>
        /// <param name="radius"></param>
        /// <returns></returns>
        public static Rect RectFromCenterPoint(Point centerPoint, int radius)
        {
            Point p = new Point(centerPoint.X - radius, centerPoint.Y - radius);
            return new Rect(p, new Size(radius * 2, radius * 2));
        }

        /// <summary>
        /// Finds the center point of a Rect
        /// </summary>
        /// <param name="rect"></param>
        /// <returns></returns>
        public static Point CenterPoint(Rect rect)
        {
            return new Point(rect.Width / 2, rect.Height / 2);
        }

        /// <summary>
        /// Returns a radius value equal to the smallest side.
        /// </summary>
        /// <param name="rect"></param>
        /// <returns></returns>
        public static double Radius(Rect rect)
        {
            double dbl = Math.Min(rect.Width, rect.Height);
            return dbl / 2;
        }


        /// <summary>
        /// Since Windows Forms consider an Angle of Zero to be at the 3:00 position and an Angle of 90
        /// to be at the 12:00 position, it is sometimes difficult to visualize where 
        /// 
        /// </summary>
        /// <param name="Angle"></param>
        /// <param name="Offset"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public static float ReversePolarDirection(float Angle, int Offset)
        {
            return ((360 - Angle) + Offset) % 360;
        }

        /// <summary>
        /// Circumference: C = 2*Pi*r = Pi*d; r=Radius, d=Diameter
        /// </summary>
        /// <param name="Diameter"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public static double CircumferenceD(double Diameter)
        {
            return Diameter * Math.PI;
        }
        /// <summary>
        /// Circumference: C = 2*Pi*r = Pi*d; r=Radius, d=Diameter
        /// </summary>
        /// <param name="Radius"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public static double CircumferenceR(double Radius)
        {
            return Radius * Math.PI;
        }
        public static double ScaleWithParam(double Input, double InputMin, double InputMax, double ScaledMin, double ScaledMax)
        {
            //Out = (((ScMax-ScMin)/(InMax-InMin))*Input)+(ScMin-(InMin*((ScMax-ScMin)/(InMax-InMin))
            return (((ScaledMax - ScaledMin) / (InputMax - InputMin)) * Input) + (ScaledMin - (InputMin * ((ScaledMax - ScaledMin) / (InputMax - InputMin))));

        }
        public static double DegreesToRadian(double degrees)
        {
            //Return 2 * Math.PI * degrees / 360.0
            return degrees * (Math.PI / 180);
        }
        private static double RadianToDegrees(double radian)
        {
            return radian * 180 / Math.PI;
        }

        public static double ArcLength(double radius, double radian)
        {
            return radius * radian;
        }
    }
}
