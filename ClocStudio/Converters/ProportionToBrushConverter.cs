using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace ClocStudio.Converters
{
    public class ProportionToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            double proportion = value is null ? 0d : System.Convert.ToDouble(value, culture);
            proportion = Math.Clamp(proportion, 0d, 1d);

            Color[] colorStops =
            [
                Colors.Green,
                Colors.YellowGreen,
                Colors.Goldenrod,
                Colors.OrangeRed,
                Colors.Red,
            ];

            double scaled = proportion * (colorStops.Length - 1);
            int lowerIndex = (int)Math.Floor(scaled);
            int upperIndex = Math.Min(lowerIndex + 1, colorStops.Length - 1);
            double t = scaled - lowerIndex;

            Color start = colorStops[lowerIndex];
            Color end = colorStops[upperIndex];

            return new SolidColorBrush(Color.FromRgb(
                Lerp(start.R, end.R, t),
                Lerp(start.G, end.G, t),
                Lerp(start.B, end.B, t)));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }

        private static byte Lerp(byte start, byte end, double t)
        {
            return (byte)Math.Round(start + ((end - start) * t));
        }
    }
}
