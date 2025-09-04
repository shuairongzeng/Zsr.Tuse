using System;
using System.Globalization;
using System.Windows.Data;

namespace Zsr.Tuse.UI.Converters
{
    /// <summary>
    /// 将数值转换为一半的转换器
    /// </summary>
    public class HalfConverter : IValueConverter
    {
        public static readonly HalfConverter Instance = new HalfConverter();
        
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double doubleValue)
                return doubleValue / 2.0;
            
            if (value is float floatValue)
                return floatValue / 2.0f;
            
            if (value is int intValue)
                return intValue / 2;
            
            return 0;
        }
        
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}