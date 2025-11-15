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
    /// Interaction logic for VolunteerListWindow.xaml
    /// </summary>
    public partial class CallHistoryWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        public BO.ClosedCallFields SortField { get; set; } = BO.ClosedCallFields.None;
        public BO.CallType FilterField { get; set; } = BO.CallType.None;

        /// <summary>
        /// Gets or sets the list of closed calls displayed in the UI.
        /// Bound to a UI control for presenting the volunteer's call history.
        /// </summary>
        public IEnumerable<BO.ClosedCallInList> CallList
        {
            get { return (IEnumerable<BO.ClosedCallInList>)GetValue(CallListProperty); }
            set { SetValue(CallListProperty, value); }
        }

        public static readonly DependencyProperty CallListProperty =
            DependencyProperty.Register("CallList", typeof(IEnumerable<BO.ClosedCallInList>), typeof(CallHistoryWindow), new PropertyMetadata(null));
        private readonly int _volunteerId;
        private bool _isInitialized = false;
        /// <summary>
        /// Initializes a new instance of the <see cref="CallHistoryWindow"/> class.
        /// Accepts the volunteer ID for which to display the call history.
        /// </summary>
        /// <param name="volunteerId">The ID of the volunteer whose closed calls will be shown.</param>
        public CallHistoryWindow(int volunteerId)
        {
            InitializeComponent();
            _volunteerId = volunteerId;
        }

        /// <summary>
        /// Handles the selection change event of the sort field combo box.
        /// Triggers a new query of the call list.
        /// </summary>
        private void SortFieldComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
            => queryCallList();

        /// <summary>
        /// Handles the selection change event of the filter field combo box.
        /// Triggers a new query of the call list.
        /// </summary>
        private void FilterFieldComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
            => queryCallList();

        /// <summary>
        /// Queries the business layer to retrieve the list of closed calls for the volunteer,
        /// using the selected filter and sort fields. Updates the <see cref="CallList"/>.
        /// </summary>
        private void queryCallList()
        {
            if (!_isInitialized)
                return;
            CallList = s_bl?.Call.GetClosedCallsByVolunteer(_volunteerId, FilterField,
                                                               SortField == BO.ClosedCallFields.None ? BO.ClosedCallFields.None : SortField);
        }

        /// <summary>
        /// Observer callback method to refresh the call list when relevant data changes in the system.
        /// Ensures updates are dispatched to the UI thread.
        /// </summary>
        private volatile DispatcherOperation? _observerOperation = null;
        private void CallListObserver() 
        {
            if (_observerOperation is null || _observerOperation.Status == DispatcherOperationStatus.Completed)
            {
                _observerOperation = Dispatcher.BeginInvoke(() =>
                {
                    queryCallList();
                });
            }
        }

        /// <summary>
        /// Handles the window's Loaded event.
        /// Marks the window as initialized, subscribes to call updates, and triggers the initial query.
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _isInitialized = true;
            s_bl.Call.AddObserver(CallListObserver);
            queryCallList();
        }

        /// <summary>
        /// Handles the window's Closed event.
        /// Unsubscribes from call update notifications to prevent memory leaks.
        /// </summary>
        private void Window_Closed(object sender, EventArgs e)
            => s_bl.Call.RemoveObserver(CallListObserver);

        public BO.VolunteerInList? selectedCall { get; set; }

        /// <summary>
        /// Handles double-click events on the volunteers list view.
        /// Displays the details of the selected closed call in a message box.
        /// </summary>
        private void lsvVolunteersList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is ClosedCallInList call)
            {
                MessageBox.Show(call.ToString(), "Call Details", MessageBoxButton.OK, MessageBoxImage.Information);
            }        
        }
    }
}
