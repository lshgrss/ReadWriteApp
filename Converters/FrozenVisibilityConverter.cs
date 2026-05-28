using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using ReadWriteApp.Models;

namespace ReadWriteApp.Converters
{
    /// <summary>
    /// Конвертер: FreezeStatus.Frozen → Visible, иначе Collapsed.
    /// Используется в XAML для отображения бейджа заморозки.
    /// </summary>
    public class FrozenVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType,
                              object parameter, CultureInfo culture) =>
            value is FreezeStatus s && s == FreezeStatus.Frozen
                ? Visibility.Visible : Visibility.Collapsed;

        public object ConvertBack(object value, Type targetType,
                                  object parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }
}
