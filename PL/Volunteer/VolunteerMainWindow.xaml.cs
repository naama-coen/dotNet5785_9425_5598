using BO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace PL.Volunteer
{
    public partial class VolunteerMainWindow : Window, INotifyPropertyChanged
    {
        /// <summary>
        /// Raises the <see cref="PropertyChanged"/> event for the specified property name.
        /// </summary>
        /// <param name="propertyName">The name of the property that changed.</param>
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        /// <summary>
        /// Gets or sets the current volunteer. Triggers UI updates when changed.
        /// </summary>
        private BO.Volunteer _volunteer;
        public BO.Volunteer Volunteer
        {
            get => _volunteer;
            set
            {
                _volunteer = value;
                OnPropertyChanged(nameof(Volunteer));
                OnPropertyChanged(nameof(IsCallSelectionEnabled));
                OnPropertyChanged(nameof(IsVolunteerCanBeInactive));
            }
        }

        /// <summary>
        /// Gets or sets the currently active call. Updates UI state accordingly.
        /// </summary>
        private BO.Call? _currentCall;
        public BO.Call? CurrentCall
        {
            get => _currentCall;
            set
            {
                _currentCall = value;
                OnPropertyChanged(nameof(CurrentCall));
                OnPropertyChanged(nameof(IsCurrentCallVisible));
                OnPropertyChanged(nameof(IsCallSelectionEnabled));
                OnPropertyChanged(nameof(IsVolunteerCanBeInactive));
            }
        }

        public bool IsCallSelectionEnabled => CurrentCall == null;
        public bool IsCurrentCallVisible => CurrentCall != null;
        public bool IsVolunteerCanBeInactive => CurrentCall == null;

        public IEnumerable<DistanceType> DistanceTypes => Enum.GetValues(typeof(DistanceType)).Cast<DistanceType>();
        
        private SelectCallWindow? selectCallWindow;

        private CallHistoryWindow? callHistoryWindow;

        /// <summary>
        /// Initializes the volunteer main window with the specified volunteer ID.
        /// Loads volunteer data and their active call (if any).
        /// </summary>
        /// <param name="volunteerId">The ID of the volunteer.</param>
        public VolunteerMainWindow(int volunteerId)
        {
            InitializeComponent();
            Volunteer = s_bl.Volunteer.GetVolunteerDetails(volunteerId);

            if (Volunteer.CallInProgress is not null)
            {
                var call = s_bl.Call.GetCallDetails(Volunteer.CallInProgress.CallId);
                if (call.Status is not Status.Expired)
                {
                    CurrentCall = call;
                }
            }

            DataContext = this;
        }

        /// <summary>
        /// Handles the click event of the update button.
        /// Validates inputs and updates volunteer details in the system.
        /// </summary>
        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs())
            {
                MessageBox.Show("Please fix the highlighted fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                Mouse.OverrideCursor = Cursors.Wait;
                s_bl.Volunteer.Update(Volunteer.Id, Volunteer);
                MessageBox.Show("Details updated successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Update failed:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }

        /// <summary>
        /// Handles the click event for finishing a call.
        /// Marks the current call as completed in the system.
        /// </summary>
        private void FinishCallButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Mouse.OverrideCursor = Cursors.Wait;
                s_bl.Call.EndOfTreatmentUpdate(Volunteer.Id, Volunteer.CallInProgress.Id);
                CurrentCall = null;
                MessageBox.Show("Call marked as finished.", "Finished", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to finish call:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }

        /// <summary>
        /// Handles the click event for cancelling a call.
        /// Cancels the treatment associated with the current call.
        /// </summary>
        private void CancelCallButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Mouse.OverrideCursor = Cursors.Wait;
                s_bl.Call.CancelOfTreatment(Volunteer.Id, Volunteer.CallInProgress.CallId);
                CurrentCall = null;
                MessageBox.Show("Call treatment cancelled.", "Cancelled", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to cancel call:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }

        /// <summary>
        /// Observer method that reloads volunteer and call data when updates occur.
        /// </summary>
        private volatile DispatcherOperation? _observerOperation = null;
        private void volunteerObserver()
        {
            if (_observerOperation is null || _observerOperation.Status == DispatcherOperationStatus.Completed)
                _observerOperation = Dispatcher.BeginInvoke(() =>
                {

                    int id = Volunteer!.Id;
                    Volunteer = null;
                    Volunteer = s_bl.Volunteer.GetVolunteerDetails(id);
                    CurrentCall = Volunteer.CallInProgress != null ?
                        s_bl.Call.GetCallDetails(Volunteer.CallInProgress.CallId)
                        : null;
                });
        }

        /// <summary>
        /// Subscribes to volunteer data updates when the window loads.
        /// </summary>
        private void Volunteer_Window_Loaded(object sender, RoutedEventArgs e)
        {
            s_bl.Volunteer.AddObserver(Volunteer!.Id, volunteerObserver);
        }

        /// <summary>
        /// Unsubscribes from volunteer data updates and closes open child windows when the window closes.
        /// </summary>
        private void Volunteer_Window_Closed(object sender, EventArgs e)
        {
            s_bl.Volunteer.RemoveObserver(Volunteer!.Id, volunteerObserver);

            if (selectCallWindow != null && selectCallWindow.IsLoaded)
                selectCallWindow.Close();

            if (callHistoryWindow != null && callHistoryWindow.IsLoaded)
                callHistoryWindow.Close();

        }

        /// <summary>
        /// Refreshes the volunteer and current call data manually.
        /// </summary>
        public void RefreshVolunteerData()
        {
            if (Volunteer == null) return;

            int id = Volunteer.Id;
            Volunteer = s_bl.Volunteer.GetVolunteerDetails(id);
            CurrentCall = Volunteer.CallInProgress != null
                ? s_bl.Call.GetCallDetails(Volunteer.CallInProgress.CallId)
                : null;
        }

        /// <summary>
        /// Handles the click event to open the call selection window.
        /// Ensures only one instance is open at a time.
        /// </summary>
        private void SelectCallButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectCallWindow == null || !selectCallWindow.IsLoaded)
            {
                selectCallWindow = new SelectCallWindow(Volunteer.Id, this);
                selectCallWindow.Closed += (s, args) => selectCallWindow = null;
                selectCallWindow.Show();
            }
            else
            {
                selectCallWindow.Focus();
            }
        }

        /// <summary>
        /// Handles the click event to open the call history window.
        /// Ensures only one instance is open at a time.
        /// </summary>
        private void HistoryButton_Click(object sender, RoutedEventArgs e)
        {
            if (callHistoryWindow == null || !callHistoryWindow.IsLoaded)
            {
                callHistoryWindow = new CallHistoryWindow(Volunteer.Id);
                callHistoryWindow.Closed += (s, args) => callHistoryWindow = null;
                callHistoryWindow.Show();
            }
            else
            {
                callHistoryWindow.Focus();
            }
        }

        /// <summary>
        /// Recursively finds a TextBox in the visual tree that is bound to a specific property path.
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
        /// Highlights the specified input field by setting its border to red.
        /// </summary>
        private void HighlightInvalidField(string propertyName)
        {
            var tb = FindTextBoxByBindingPath(this, propertyName);
            if (tb != null)
                tb.BorderBrush = Brushes.Red;
        }

        /// <summary>
        /// Clears all red borders from input fields in the window.
        /// </summary>
        private void ResetTextBoxBorders()
        {
            foreach (var tb in GetAllChildren<TextBox>(this))
                tb.ClearValue(Border.BorderBrushProperty);
        }

        /// <summary>
        /// Recursively gets all child elements of type <typeparamref name="T"/> from the visual tree.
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
        /// Validates volunteer input fields in the form.
        /// Highlights invalid fields and returns whether all fields are valid.
        /// </summary>
        private bool ValidateInputs()
        {
            bool isValid = true;
            ResetTextBoxBorders();

            if (string.IsNullOrWhiteSpace(Volunteer.FullName))
            {
                HighlightInvalidField("FullName");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(Volunteer.Email) || !Volunteer.Email.Contains("@"))
            {
                HighlightInvalidField("Email");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(Volunteer.Phone) || Volunteer.Phone.Length < 9)
            {
                HighlightInvalidField("Phone");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(Volunteer.Address))
            {
                HighlightInvalidField("Address");
                isValid = false;
            }

            if (Volunteer.MaxDistance <= 0)
            {
                HighlightInvalidField("MaxDistance");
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
