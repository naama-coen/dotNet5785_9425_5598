using BO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace PL.Volunteer
{
    /// <summary>
    /// Interaction logic for VolunteerWindow.xaml
    /// </summary>
    public partial class VolunteerWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        /// <summary>
        /// Represents the volunteer being created or edited in the window.
        /// Bound to the UI for data binding.
        /// </summary>
        public BO.Volunteer? CurrentVolunteer
        {
            get { return (BO.Volunteer?)GetValue(CurrentVolunteerProperty); }
            set { SetValue(CurrentVolunteerProperty, value); }
        }

        public static readonly DependencyProperty CurrentVolunteerProperty =
            DependencyProperty.Register("CurrentVolunteer", typeof(BO.Volunteer), typeof(VolunteerWindow), new PropertyMetadata(null));
        public string ButtonText { get; private set; }
        public Brush FullNameBorderBrush { get; set; } = Brushes.Gray;
        public Brush PhoneBorderBrush { get; set; } = Brushes.Gray;
        public Brush EmailBorderBrush { get; set; } = Brushes.Gray;
        public Brush PasswordBorderBrush { get; set; } = Brushes.Gray;
        public Brush AddressBorderBrush { get; set; } = Brushes.Gray;

        /// <summary>
        /// Initializes the volunteer window for adding or updating a volunteer.
        /// If an ID is provided, loads the volunteer data; otherwise initializes a new volunteer object.
        /// </summary>
        /// <param name="id">Volunteer ID. 0 indicates creation of a new volunteer.</param>
        public VolunteerWindow(int id = 0)
        {
            ButtonText = id == 0 ? "Add" : "Update";
            InitializeComponent();
            try
            {

                CurrentVolunteer = (id != 0) ? s_bl.Volunteer.GetVolunteerDetails(id)! : CurrentVolunteer = new BO.Volunteer()
                {
                    Id = 0,
                    FullName = "",
                    Phone = "",
                    Email = "",
                    Password = "",
                    Address = "",
                    MaxDistance = 0,
                    Position = BO.Position.Volunteer,
                    IsActive = true,
                    DistanceType = BO.DistanceType.None,
                    CallInProgress = null,
                    TotalCallsHandled = 0,
                    TotalCallsCanceled = 0,
                };
            }
            catch(BO.BlDoesNotExistException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            DataContext = this;
        }

        /// <summary>
        /// Handles the click event for adding or updating a volunteer.
        /// Validates input and performs the appropriate create or update operation.
        /// </summary>
        private void sentRequest_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs())
            {
                MessageBox.Show("Please fix the highlighted fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }


            if (ButtonText == "Add")
            {
                try
                {
                    Mouse.OverrideCursor = Cursors.Wait;
                    s_bl.Volunteer.Create(CurrentVolunteer!);
                    MessageBox.Show("Volunteer added successfully", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
                catch (BO.BlCanNotCreateException ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                catch (BO.BlValidationException ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                catch (BO.BLTemporaryNotAvailableException ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                finally
                {
                    Mouse.OverrideCursor = null;
                }
            }
            else
            {
                try
                {
                    Mouse.OverrideCursor = Cursors.Wait;
                    s_bl.Volunteer.Update(CurrentVolunteer!.Id, CurrentVolunteer!);
                    MessageBox.Show("Volunteer updated successfully", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
                catch (BO.BlCanNotUpdateException ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                catch (BO.BlValidationException ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                catch (BO.BLTemporaryNotAvailableException ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                finally
                {
                    Mouse.OverrideCursor = null;
                }
            }
        }

        /// <summary>
        /// Observer method that reloads the volunteer's data when changes occur.
        /// Ensures the data shown in the window is up to date.
        /// </summary>
        private volatile DispatcherOperation? _observerOperation = null; 
        private void volunteerObserver()
        {
            if (_observerOperation is null || _observerOperation.Status == DispatcherOperationStatus.Completed)
                _observerOperation = Dispatcher.BeginInvoke(() =>
                {
                    int id = CurrentVolunteer!.Id;
                    CurrentVolunteer = null;
                    try
                    {
                        Mouse.OverrideCursor = Cursors.Wait;
                        CurrentVolunteer = s_bl.Volunteer.GetVolunteerDetails(id);
                    }
                    catch (BO.BlDoesNotExistException ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    finally
                    {
                        Mouse.OverrideCursor = null;
                    }
                });
        }

        /// <summary>
        /// Subscribes to volunteer data updates when the window loads.
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (CurrentVolunteer!.Id != 0)
                s_bl.Volunteer.AddObserver(CurrentVolunteer!.Id, volunteerObserver);
        }

        /// <summary>
        /// Unsubscribes from volunteer data updates when the window closes.
        /// </summary>
        private void Window_Closed(object sender, EventArgs e)
        {
            if (CurrentVolunteer!.Id != 0)
                s_bl.Volunteer.RemoveObserver(volunteerObserver);

        }

        /// <summary>
        /// Handles the click event to delete the current volunteer.
        /// Asks for confirmation and removes the volunteer if confirmed.
        /// </summary>
        private void DeleteVolunteer_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentVolunteer == null)
                return;

            var result = MessageBox.Show($"Are you sure you want to delete the {CurrentVolunteer.Position} {CurrentVolunteer.FullName}?",
                                         "Confirm",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    Mouse.OverrideCursor = Cursors.Wait;
                    s_bl.Volunteer.Delete(CurrentVolunteer.Id);
                    MessageBox.Show("The volunteer was successfully deleted.", "success", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
                catch (BlInvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (BO.BLTemporaryNotAvailableException ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting volunteer:" + ex.Message, "error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                finally
                {
                    Mouse.OverrideCursor = null;
                }
            }
        }

        /// <summary>
        /// Finds a <see cref="TextBox"/> in the visual tree by its binding path.
        /// Used for highlighting validation errors.
        /// </summary>
        private TextBox? FindTextBoxByBindingPath(DependencyObject parent, string path)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);

                if (child is TextBox textBox)
                {
                    if (BindingOperations.GetBinding(textBox, TextBox.TextProperty) is Binding binding &&
                        binding.Path?.Path == $"Volunteer.{path}")
                    {
                        return textBox;
                    }
                }

                var result = FindTextBoxByBindingPath(child, path);
                if (result != null)
                    return result;
            }

            return null;
        }

        /// <summary>
        /// Highlights the input field corresponding to the given property by coloring its border red.
        /// </summary>
        private void HighlightInvalidField(string propertyName)
        {
            var tb = FindTextBoxByBindingPath(this, propertyName);
            if (tb != null)
                tb.BorderBrush = Brushes.Red;
        }

        /// <summary>
        /// Resets the borders of all <see cref="TextBox"/> elements in the visual tree to their default style.
        /// </summary>
        private void ResetTextBoxBorders()
        {
            foreach (var tb in GetAllChildren<TextBox>(this))
                tb.ClearValue(Border.BorderBrushProperty);
        }

        /// <summary>
        /// Recursively gets all children of type <typeparamref name="T"/> in the visual tree.
        /// </summary>
        private IEnumerable<T> GetAllChildren<T>(DependencyObject parent) where T : DependencyObject
        {
            if (parent == null) yield break;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T tChild)
                    yield return tChild;

                foreach (var descendant in GetAllChildren<T>(child))
                    yield return descendant;
            }
        }

        /// <summary>
        /// Validates the volunteer input fields before saving.
        /// Highlights invalid fields and returns whether the data is valid.
        /// </summary>
        /// <returns>True if all inputs are valid; otherwise, false.</returns>
        private bool ValidateInputs()
        {
            bool isValid = true;
            ResetTextBoxBorders();

            if (string.IsNullOrWhiteSpace(CurrentVolunteer.FullName))
            {
                HighlightInvalidField("FullName");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(CurrentVolunteer.Email) || !CurrentVolunteer.Email.Contains("@"))
            {
                HighlightInvalidField("Email");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(CurrentVolunteer.Phone) || CurrentVolunteer.Phone.Length < 9)
            {
                HighlightInvalidField("Phone");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(CurrentVolunteer.Address))
            {
                HighlightInvalidField("Address");
                isValid = false;
            }

            var anyRedBorder = GetAllChildren<TextBox>(this).Any(tb =>
        tb.BorderBrush == Brushes.Red);

            if (anyRedBorder)
                isValid = false;


            return isValid;
        }
    }
}

