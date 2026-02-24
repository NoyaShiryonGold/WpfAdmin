using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace WpfAdmin
{
    internal class RatingToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double rating || (value != null && double.TryParse(value.ToString(), out rating)))
            {
                if (rating >= 4.5)
                    return Application.Current.Resources["App.Brush.Button.Primary.Fill"]; 

                if (rating >= 3.5)
                    return Application.Current.Resources["App.Brush.PanelLeft"]; 

                if (rating > 0)
                    return Application.Current.Resources["App.Brush.Text.Muted"]; 
            }
            return Application.Current.Resources["App.Brush.Background"];
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}