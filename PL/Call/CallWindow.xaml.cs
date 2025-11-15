using BO;
using PL.Volunteer;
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

namespace PL.Call
{
    /// <summary>
    /// Interaction logic for CallWindow.xaml
    /// </summary>
    public partial class CallWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        /// <summary>
        /// The current call being viewed or edited in the window.
        /// Bound to the UI for two-way data binding.
        /// </summary>
        public BO.Call? CurrentCall
        {
            get { return (BO.Call?)GetValue(CurrentCallProperty); }
            set { SetValue(CurrentCallProperty, value); }
        }

        public static readonly DependencyProperty CurrentCallProperty =
            DependencyProperty.Register("CurrentCall", typeof(BO.Call), typeof(CallWindow), new PropertyMetadata(null));
        public string ButtonText { get; private set; }
        public List<CallType> CallTypes { get; }
        public List<Status> Statuses { get; }
        public DateTime timeNow = s_bl.Admin.GetClock();
        private int _Id;

        /// <summary>
        /// Initializes a new instance of the <see cref="CallWindow"/> class.
        /// Loads call types and statuses, sets the call for editing or creates a new one,
        /// and sets the DataContext for binding.
        /// </summary>
        /// <param name="Id">The ID of the user (e.g., volunteer or manager).</param>
        /// <param name="id">The ID of the call to update. If 0, a new call will be created.</param>
        public CallWindow(int Id, int id = 0)
        {

            CallTypes = new List<CallType>((CallType[])Enum.GetValues(typeof(CallType)));
            Statuses = new List<Status>((Status[])Enum.GetValues(typeof(Status)));

            ButtonText = id == 0 ? "Add" : "Update";
            InitializeComponent();
            CurrentCall = (id != 0) ? s_bl.Call.GetCallDetails(id)! : new BO.Call() { CallType = BO.CallType.None, OpenTime = s_bl.Admin.GetClock(), Status = BO.Status.Open };
            _Id = Id;
            DataContext = this;
        }

        /// <summary>
        /// Handles the click event for the Add/Update button.
        /// Validates input, and either creates or updates the call in the system.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event arguments.</param>
        private void ButtonAddUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs())
            {
                MessageBox.Show("Please fix the highlighted fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                if (ButtonText == "Add")
                {
                    Mouse.OverrideCursor = Cursors.Wait;
                    s_bl.Call.Create(CurrentCall!);
                    MessageBox.Show("Call added successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                }
                else
                {
                    s_bl.Call.Update(CurrentCall!.Id, CurrentCall!);
                    MessageBox.Show("Call updated successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                Close();
            }
            catch (BO.BLTemporaryNotAvailableException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }

        /// <summary>
        /// Callback method used to observe changes to the current call.
        /// Refreshes the data shown in the window from the business layer.
        /// </summary>
        private volatile DispatcherOperation? _observerOperation = null; 
        private void CallObserver()
        {
            if (_observerOperation is null || _observerOperation.Status == DispatcherOperationStatus.Completed)
                _observerOperation = Dispatcher.BeginInvoke(() =>
                {
                    int id = CurrentCall!.Id;
                    CurrentCall = null;
                    try
                    {
                        Mouse.OverrideCursor = Cursors.Wait;
                        CurrentCall = s_bl.Call.GetCallDetails(id);
                    }
                    catch (BO.BlDoesNotExistException ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    finally
                    {
                        Mouse.OverrideCursor = null;
                    }
                });
        }

        /// <summary>
        /// Handles the window's Loaded event.  
        /// Registers the observer for the current call if it exists.
        /// </summary>
        /// <param name="sender">The window object.</param>
        /// <param name="e">Event arguments.</param>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (CurrentCall!.Id != 0)
                s_bl.Call.AddObserver(CurrentCall.Id, CallObserver);
        }

        /// <summary>
        /// Handles the window's Closed event.  
        /// Removes the observer for the current call to avoid memory leaks.
        /// </summary>
        /// <param name="sender">The window object.</param>
        /// <param name="e">Event arguments.</param>
        private void Window_Closed(object sender, EventArgs e)
        {
            if (CurrentCall!.Id != 0)
                s_bl.Call.RemoveObserver(CallObserver);
        }

        /// <summary>
        /// Handles the delete button click event.
        /// Prompts the user for confirmation and deletes the current call if confirmed.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event arguments.</param>
        private void ButtonDelete_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentCall == null)
                return;
            var result = MessageBox.Show($"Are you sure you want to delete the call? {CurrentCall.Id}?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    Mouse.OverrideCursor = Cursors.Wait;
                    s_bl.Call.Delete(CurrentCall.Id);
                    MessageBox.Show("The volunteer was successfully deleted.", "success", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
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
        /// Handles the cancel assignment button click event.
        /// Prompts for confirmation and cancels the volunteer's assignment to the current call if confirmed.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event arguments.</param>
        private void ButtonCancelAssign_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentCall == null)
                return;
            var result = MessageBox.Show($"Are you sure you want to cancel the assignment to this call? {CurrentCall.Id}?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    Mouse.OverrideCursor = Cursors.Wait;
                    s_bl.Call.CancelOfTreatment(_Id, CurrentCall.Id);
                    MessageBox.Show("The assignment was successfully deleted.", "success", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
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
        /// Recursively searches for a <see cref="TextBox"/> bound to a specific property path within the visual tree.
        /// </summary>
        /// <param name="parent">The root element to start searching from.</param>
        /// <param name="path">The binding path to match.</param>
        /// <returns>The matching <see cref="TextBox"/>, or <c>null</c> if not found.</returns>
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
        /// Highlights a specific field in the UI by setting its border to red.
        /// Used during validation to indicate invalid input.
        /// </summary>
        /// <param name="propertyName">The name of the bound property to highlight.</param>
        private void HighlightInvalidField(string propertyName)
        {
            var tb = FindTextBoxByBindingPath(this, propertyName);
            if (tb != null)
                tb.BorderBrush = Brushes.Red;
        }

        /// <summary>
        /// Clears all red borders from <see cref="TextBox"/> controls in the UI.
        /// </summary>
        private void ResetTextBoxBorders()
        {
            foreach (var tb in GetAllChildren<TextBox>(this))
                tb.ClearValue(Border.BorderBrushProperty);
        }

        /// <summary>
        /// Recursively retrieves all children of type <typeparamref name="T"/> within a visual tree.
        /// </summary>
        /// <typeparam name="T">The type of UI element to retrieve.</typeparam>
        /// <param name="parent">The parent element to search within.</param>
        /// <returns>An enumerable of all matching descendants.</returns>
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
        /// Validates the user input fields in the form.
        /// Checks for empty required fields and highlights any invalid entries.
        /// </summary>
        /// <returns><c>true</c> if all inputs are valid; otherwise, <c>false</c>.</returns>
        private bool ValidateInputs()
        {
            bool isValid = true;
            ResetTextBoxBorders();

            if (string.IsNullOrWhiteSpace(CurrentCall.VerbalDescription))
            {
                HighlightInvalidField("VerbalDescription");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(CurrentCall.Address))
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
