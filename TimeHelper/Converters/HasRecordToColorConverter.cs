using System.Globalization;
using Microsoft.Maui.Graphics;

namespace TimeAssistant.Converters
{
    public class HasRecordToColorConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool hasRecord && hasRecord)
            {
                return Color.FromArgb("#E8F5E9"); // 浅绿色背景
            }
            return Colors.Transparent;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}