using BO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PL
{
    /// <summary>
    /// Converts a value to true if it equals "Add".
    /// Used for enabling controls when in 'Add' mode.
    /// </summary>
    public class ConvertUpdateToTrue : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value?.ToString() == "Add";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    /// <summary>
    /// Converts a value to true unless it equals "Update".
    /// Used for enabling controls when not in 'Update' mode.
    /// </summary>
    public class ConvertUpdateToFalse : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string s)
            {
                return s != "Update";  
            }
            return true;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Returns Visibility.Visible if value is not "Add", otherwise Collapsed.
    /// Useful for showing elements only in 'Update' mode.
    /// </summary>
    public class ConvertUpdateToVisible : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value != null && value.ToString() != "Add"
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    /// <summary>
    /// Inverts a boolean value.
    /// </summary>
    public class InverseBooleanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
                return !boolValue;
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
                return !boolValue;
            return false;
        }
    }

    /// <summary>
    /// Converts a null value to a boolean.
    /// Optionally inverts the result using the <see cref="Invert"/> property.
    /// </summary>
    public class NullToBoolConverter : IValueConverter
    {
        public bool Invert { get; set; } = false;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isNull = value == null;
            return Invert ? !isNull : isNull;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    /// <summary>
    /// Converts "Add" to Visibility.Visible, and all else to Collapsed.
    /// Used to show UI only during creation.
    /// </summary>
    public class ConvertAddToVisible : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value?.ToString() == "Add" ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    /// <summary>
    /// Converts a boolean to Visibility.Visible or Collapsed/Hidden.
    /// </summary>
    public class BoolToVisibilityConverter : IValueConverter
    {
        public bool CollapseWhenFalse { get; set; } = true;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool b)
                return b ? Visibility.Visible : (CollapseWhenFalse ? Visibility.Collapsed : Visibility.Hidden);

            return CollapseWhenFalse ? Visibility.Collapsed : Visibility.Hidden;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Visibility visibility)
                return visibility == Visibility.Visible;
            return false;
        }
    }

    /// <summary>
    /// Converts a non-empty string to Visibility.Visible, otherwise Collapsed.
    /// </summary>
    public class StringToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string str = value as string;
            return string.IsNullOrWhiteSpace(str) ? Visibility.Collapsed : Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converts a status to Visibility.Visible if it is InTreatment, otherwise Collapsed.
    /// </summary>
    public class StatusToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Status status && status == Status.InTreatment)
                return Visibility.Visible;
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    /// <summary>
    /// Shows delete button only if call is open and has no assignments.
    /// Requires two bindings: Status and Assignments.
    /// </summary>
    public class CallDeleteVisibilityConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {

            if (values[0] is BO.Status status && values[1] is IEnumerable assignments)
            {
                bool hasAssignments = assignments.Cast<object>().Any();
                return (status == BO.Status.Open && !hasAssignments) ? Visibility.Visible : Visibility.Collapsed;
            }

            return Visibility.Collapsed;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    /// <summary>
    /// Enables or disables editing of fields based on call status.
    /// For 'InTreatment' states, only specific fields are editable (e.g., MaxTimeFinishCall).
    /// </summary>
    public class FieldEditPermissionConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 2 || values[0] is not BO.Status status || parameter is not string fieldName)
                return false;

            return status switch
            {
                BO.Status.Open or BO.Status.OpenAtRisk => true,
                BO.Status.InTreatment or BO.Status.InTreatmentOfRisk =>
                    fieldName == "MaxTimeFinishCall",
                _ => false
            };
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    /// <summary>
    /// Converts a boolean representing simulator state to a button label.
    /// "עצור סימולטור" if true, otherwise "הפעל סימולטור".
    /// </summary>
    public class SimulatorButtonContentConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (bool)value ? "עצור סימולטור" : "הפעל סימולטור";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }

    /// <summary>
    /// Converts a CallType enum to a corresponding image filename.
    /// Used to display a relevant image in the UI.
    /// </summary>
    public class CallTypeToImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is CallType callType)
            {
                string imageName = callType switch
                {
                    CallType.InjuredAnimal => "injured_animal.png",
                    CallType.AbandonedAnimal => "abandoned_animal.png",
                    CallType.AnimalInDistress => "distress_animal.png",
                    CallType.WildlifeAssistance => "wildlife.png",
                    CallType.FarmAnimalAssistance => "farm_animal.png",
                    CallType.InjuredPredator => "predator.png",
                    CallType.AnimalFood => "animal_food.png",
                    _ => "default.png"
                };
            }

            return null!;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }
}