using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;

namespace MecaSim.Classes
{
    /// <summary>
    /// Convertisseur boolean vers Orientation
    /// </summary>
    public class BoolToOrientationConverter : IValueConverter
    {

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value != null)
            {
                if ((bool)value == true)
                    return Orientation.Vertical;
            }
            return Orientation.Horizontal;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class DivideBy2 : IValueConverter
    {

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value != null)
            {
                return ((double)value / 2);
            }
            return 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value != null)
            {
                return ((double)value * 2);
            }
            return 0;
        }
    }

    public class MultiplyBy2 : IValueConverter
    {

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value != null)
            {
                return ((double)value * 2);
            }
            return 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value != null)
            {
                return ((double)value / 2);
            }
            return 0;
        }
    }

    public class PixelToMM : IValueConverter
    {

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            double param;
            if (parameter == null || !double.TryParse(parameter.ToString(), out param))
                param = 800;
            if (value != null)
            {
                return ((double)value * (double)param / 2000);
            }
            return 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            double param;
            if (parameter == null || !double.TryParse(parameter.ToString(), out param))
                param = 800;
            if (value != null)
            {
                return ((double)value * 2000 / (double)param);
            }
            return 0;
        }
    }

    public class MapSize
    {
        public static double MapHeight { get { return GlobalFunctions.MapHeight(); } }
        public static double MapWidth { get { return GlobalFunctions.MapWidth(); } }
    }

    public static class MathExt
    {
        public static double ToRadians(this double val)
        {
            return (Math.PI / 180) * val;
        }
    }

    public class PolarPoint
    {
        // Angle expressed in degrees
        public PolarPoint(double radius, double angleDeg)
        {
            if (radius < 0.0)
                throw new ArgumentException("Radius must be non-negative");
            if ((angleDeg <= -360) || (angleDeg >= 360.0))
                throw new ArgumentException("Angle must be in range (-360,360)");

            Radius = radius;
            AngleDeg = angleDeg;
        }

        // Polar coordinates
        public double Radius { get; set; }
        public double AngleDeg { get; set; }

        // Cartesian coordinates
        public double X
        {
            get { return Radius * Math.Cos(AngleDeg * Math.PI / 180.0); }
        }

        public double Y
        {
            get { return Radius * Math.Sin(AngleDeg * Math.PI / 180.0); }
        }

        public override string ToString()
        {
            return string.Format("({0},{1})", X, Y);
        }
    }
}
