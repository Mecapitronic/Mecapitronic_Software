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
}
