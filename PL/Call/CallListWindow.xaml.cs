using BO;
using PL.Call;
using PL;
using PL.Volunteer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using System.Runtime.CompilerServices;
using System.Windows.Threading;

namespace PL.Call
{
    /// <summary>
    /// Interaction logic for CallListWindow.xaml
    /// </summary>
    public partial class CallListWindow : Window, INotifyPropertyChanged
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        public BO.CallFields SortField { get; set; } = BO.CallFields.None;
        public BO.CallFields FilterField { get; set; } = BO.CallFields.None;
        public GroupByOptions GroupByField { get; set; } = BO.GroupByOptions.None;

        /// <summary>
        /// Gets or sets the filter value entered by the user.  
        /// Changing this value triggers <see cref="OnPropertyChanged"/>.
        /// </summary>
        private object? _filterValue;
        public object? FilterValue
        {
            get => _filterValue;
            set { _filterValue = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Gets or sets the current status for filtering calls.  
        /// When set to null, resets sorting, filtering, grouping, and filter value to default,
        /// and re-queries the call list.
        /// </summary>
        private Status? _currentStatus;
        public Status? CurrentStatus
        {
            get => _currentStatus;
            set
            {
                _currentStatus = value;

                if (value == null)
                {
                    SortField = FilterField = CallFields.None;
                    GroupByField = GroupByOptions.None;
                    FilterValue = "";
                }

                QueryCallList();
            }
        }

        /// <summary>
        /// Gets or sets the list of calls displayed in the UI.
        /// This is a dependency property and supports data binding.
        /// </summary>
        public IEnumerable<CallInList> CallsList
        {
            get => (IEnumerable<CallInList>)GetValue(CallsListProperty);
            set => SetValue(CallsListProperty, value);
        }

        /// <summary>
        /// Identifies the <see cref="CallsList"/> dependency property,
        /// which holds the list of calls shown in the CallListWindow.
        /// </summary>
        public static readonly DependencyProperty CallsListProperty =
           DependencyProperty.Register(nameof(CallsList),
                                       typeof(IEnumerable<CallInList>),
                                       typeof(CallListWindow),
                                       new PropertyMetadata(null));

        private int _Id;

        /// <summary>
        /// Initializes a new instance of the <see cref="CallListWindow"/> class,
        /// sets the status filter (if provided), stores the given ID, and loads the relevant call list.
        /// </summary>
        /// <param name="id">The ID associated with this window (e.g., volunteer ID).</param>
        /// <param name="statusFilter">An optional status filter to apply when displaying the calls.</param>
        public CallListWindow(int id, Status? statusFilter = null)
        {
            InitializeComponent();
            CurrentStatus = statusFilter;
            _Id = id;
            QueryCallList();
        }

        private volatile DispatcherOperation? _observerOperation = null;

        /// <summary>
        /// Observer callback that updates the call list when notified.
        /// Ensures updates are dispatched on the UI thread without overlap.
        /// </summary>
        private void CallListObserver()
        {
            if (_observerOperation is null || _observerOperation.Status == DispatcherOperationStatus.Completed)
                _observerOperation = Dispatcher.BeginInvoke(() =>
                {
                    QueryCallList();
                });
        }

        /// <summary>
        /// Handles the Loaded event of the window.  
        /// Registers the call list observer to receive updates.
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        { 
            s_bl.Call.AddObserver(CallListObserver);
            s_bl.Admin.AddClockObserver(CallListObserver);
        }

        /// <summary>
        /// Handles the Closed event of the window.  
        /// Unregisters the call list observer to avoid memory leaks or background updates.
        /// </summary>
        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Call.RemoveObserver(CallListObserver);
            s_bl.Admin.RemoveClockObserver(CallListObserver);
        }

        /// <summary>
        /// Handles selection change in the sort field combo box.  
        /// Re-queries the call list accordingly.
        /// </summary>
        private void SortFieldComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
           => QueryCallList();

        /// <summary>
        /// Handles selection change in the group-by field combo box.  
        /// Re-queries the call list accordingly.
        /// </summary>
        private void GroupByFieldComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
=> QueryCallList();

        /// <summary>
        /// Handles click on the filter button.  
        /// Triggers a query of the call list based on current filters.
        /// </summary>
        private void FilterButton_Click(object sender, RoutedEventArgs e)
=> QueryCallList();

        /// <summary>
        /// Handles click on the reset button.  
        /// Resets sorting, filtering, and grouping fields to default values, then refreshes the call list.
        /// </summary>
        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            SortField = CallFields.None;
            GroupByField = GroupByOptions.None;
            FilterField = CallFields.None;
            FilterValue = "";

            OnPropertyChanged(nameof(SortField));
            OnPropertyChanged(nameof(GroupByField));
            OnPropertyChanged(nameof(FilterField));
            OnPropertyChanged(nameof(FilterValue));

            QueryCallList();
        }

        /// <summary>
        /// Queries the business layer for the current list of calls,  
        /// applies filtering, sorting, and grouping,  
        /// and updates the bound <see cref="CallsList"/>.
        /// </summary>
        private void QueryCallList()
        {
            IEnumerable<CallInList> list =
                s_bl.Call.GetCallList(FilterField, FilterValue, SortField);

            if (CurrentStatus is Status st)
                list = list.Where(c => c.Status == st);

            var view = CollectionViewSource.GetDefaultView(list);
            view.GroupDescriptions.Clear();

            if (GroupByField == GroupByOptions.CallType)
                view.GroupDescriptions.Add(new PropertyGroupDescription(nameof(CallInList.CallType)));
            else if (GroupByField == GroupByOptions.Status)
                view.GroupDescriptions.Add(new PropertyGroupDescription(nameof(CallInList.Status)));


            CallsList = list;
        }

        public CallInList? SelectedCall { get; set; }
        /// <summary>
        /// Handles the double-click event on a call in the list view.
        /// Opens a <see cref="CallWindow"/> to display or edit the selected call.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">Mouse button event arguments.</param>
        private void lsvCallsList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SelectedCall != null && _Id != null)
                new CallWindow(_Id, SelectedCall.Id ?? 0).Show();
        }

        /// <summary>
        /// Handles the click event on the "Add" button.
        /// Opens a new <see cref="CallWindow"/> to add a new call.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">Routed event arguments.</param>
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (_Id != null)
                new CallWindow(_Id).Show();
        }

        /// <summary>
        /// Raises the <see cref="PropertyChanged"/> event to notify the UI of property changes.
        /// </summary>
        /// <param name="p">The name of the property that changed. Automatically provided by the compiler.</param>
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? p = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
    }
}

