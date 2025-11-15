using BO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace PL.Volunteer
{
    /// <summary>
    /// Interaction logic for SelectCallWindow.xaml
    /// </summary>
    public partial class SelectCallWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        public BO.OpenCallFields SortField { get; set; } = BO.OpenCallFields.None;
        public CallType? FilterType { get; set; } = BO.CallType.None;

        /// <summary>
        /// Gets or sets the currently selected open call.
        /// When changed, triggers asynchronous initialization (e.g., updating the map).
        /// </summary>
        public BO.OpenCallInList? SelectedOpenCall
        {
            get { return (BO.OpenCallInList?)GetValue(OpenCallProperty); }
            set { SetValue(OpenCallProperty, value); }
        }

        /// <summary>
        /// Identifies the <see cref="SelectedOpenCall"/> dependency property.
        /// </summary>
        public static readonly DependencyProperty OpenCallProperty =
        DependencyProperty.Register(
                    "SelectedOpenCall",
                    typeof(BO.OpenCallInList),
                    typeof(SelectCallWindow),
                    new PropertyMetadata(null, OnSelectedOpenCallChanged));

        /// <summary>
        /// Called when the SelectedOpenCall property changes.
        /// Triggers asynchronous initialization (e.g., map update).
        /// </summary>
        private static void OnSelectedOpenCallChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is SelectCallWindow window && window.SelectedOpenCall != null)
            {
                window.InitializeAsync();
            }
        }

        /// <summary>
        /// Gets or sets the list of open calls available for the volunteer.
        /// Bound to the UI and updated dynamically.
        /// </summary>
        public IEnumerable<BO.OpenCallInList> OpenCallInList
        {
            get { return (IEnumerable<BO.OpenCallInList>)GetValue(OpenCallInListProperty); }
            set { SetValue(OpenCallInListProperty, value); }
        }

        /// <summary>
        /// Identifies the <see cref="OpenCallInList"/> dependency property.
        /// </summary>
        public static readonly DependencyProperty OpenCallInListProperty =
            DependencyProperty.Register("OpenCallInList", typeof(IEnumerable<BO.OpenCallInList>), typeof(SelectCallWindow), new PropertyMetadata(null));

        /// <summary>
        /// Handles selection change in the sort field combo box.  
        /// Triggers a query to refresh the list.
        /// </summary>
        private void SortField_SelectionChanged(object sender, SelectionChangedEventArgs e)
    => queryOpenCallsList();

        /// <summary>
        /// Handles selection change in the filter field combo box.  
        /// Triggers a query to refresh the list.
        /// </summary>
        private void FilterType_SelectionChanged(object sender, SelectionChangedEventArgs e)
            => queryOpenCallsList();

        /// <summary>
        /// Queries the business layer for open calls for the current volunteer based on filter and sort settings.
        /// Updates the <see cref="OpenCallInList"/>.
        /// </summary>
        private void queryOpenCallsList()
        {
            if (!_isInitialized) return;

            OpenCallInList = s_bl?.Call.GetOpenCallsByVolunteer(_volunteerId, FilterType,
                SortField == BO.OpenCallFields.None ? BO.OpenCallFields.None : SortField);
        }

        private readonly int _volunteerId;
        private bool _isInitialized = false;
        private readonly VolunteerMainWindow _volunteerWindow;

        /// <summary>
        /// Initializes a new instance of the <see cref="SelectCallWindow"/> class.
        /// Associates the window with a specific volunteer and their main window context.
        /// </summary>
        /// <param name="volunteerId">The ID of the volunteer selecting a call.</param>
        /// <param name="volunteerWindow">Reference to the volunteer's main window, used for refreshing context after selection.</param>
        public SelectCallWindow(int volunteerId, VolunteerMainWindow volunteerWindow)
        {
            InitializeComponent();
            _volunteerWindow = volunteerWindow;
            _volunteerId = volunteerId;
        }

        /// <summary>
        /// Observer callback that refreshes the call list when volunteer data changes.
        /// </summary>
        private volatile DispatcherOperation? _observerOperation = null;
        private void OpenCallsObserver() 
        {
            if (_observerOperation is null || _observerOperation.Status == DispatcherOperationStatus.Completed)
            {
                _observerOperation = Dispatcher.BeginInvoke(() =>
                {
                    queryOpenCallsList();
                });
            }
        }

        /// <summary>
        /// Handles the window's Loaded event.  
        /// Subscribes to updates and initializes the call list.
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _isInitialized = true;
            s_bl.Call.AddObserver(OpenCallsObserver);
            s_bl.Volunteer.AddObserver(OpenCallsObserver);
            OpenCallsObserver();
            //queryOpenCallsList();
        }

        /// <summary>
        /// Handles the window's Closed event.  
        /// Unsubscribes from updates to prevent memory leaks.
        /// </summary>
        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Call.RemoveObserver(OpenCallsObserver);
            s_bl.Volunteer.RemoveObserver(OpenCallsObserver);
        }

        /// <summary>
        /// Handles the click event for the select call button.  
        /// Assigns the selected call to the volunteer and closes the window on success.
        /// </summary>
        private void SelectCallButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedOpenCall is BO.OpenCallInList call)
            {
                try
                {
                    s_bl.Call.ChoosingCallForTreatment(_volunteerId, call.Id);
                    MessageBox.Show("Call selected successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    _volunteerWindow.RefreshVolunteerData();
                    SelectedOpenCall = null;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error selecting call: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("No call selected.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Handles the click event to update the volunteer's address (logic currently commented out).
        /// </summary>
        private void UpdateVolunteerAddress_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //s_bl.Volunteer.UpdateAddress(_volunteerId, VolunteerAddress);
                MessageBox.Show("Address updated.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update address: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Gets or sets the URI for the map view shown in the UI, based on selected call and volunteer location.
        /// </summary>
        public Uri MapView
        {
            get { return (Uri)GetValue(MapViewProperty); }
            set { SetValue(MapViewProperty, value); }
        }

        /// <summary>
        /// Identifies the <see cref="MapView"/> dependency property.
        /// </summary>
        public static readonly DependencyProperty MapViewProperty =
            DependencyProperty.Register("MapView", typeof(Uri), typeof(SelectCallWindow), new PropertyMetadata(null));

        /// <summary>
        /// Asynchronously initializes the window when a call is selected,
        /// by retrieving call and volunteer coordinates and setting the map URI.
        /// </summary>
        private async void InitializeAsync()
        {
            try
            {
                var Call = s_bl.Call.GetCallDetails(SelectedOpenCall.Id);
                var Volunteer = s_bl.Volunteer.GetVolunteerDetails(_volunteerId);
                string url = $"https://www.google.com/maps/dir/?api=1&origin={Volunteer.Latitude},{Volunteer.Longitude}&destination={Call.Latitude},{Call.Longitude}&travelmode=driving";
                MapView = new Uri(url);
            }
            catch (BO.BlDoesNotExistException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
    }
}