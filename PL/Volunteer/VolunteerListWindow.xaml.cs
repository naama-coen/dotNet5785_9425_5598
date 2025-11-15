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
    public partial class VolunteerListWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        public BO.VolunteerSortField SortField { get; set; } = BO.VolunteerSortField.None;
        public BO.VolunteerStatus FilterField { get; set; } = BO.VolunteerStatus.All;

        /// <summary>
        /// Gets or sets the list of volunteers displayed in the UI.
        /// Bound to a ListView or similar control in the interface.
        /// </summary>
        public IEnumerable<BO.VolunteerInList> VolunteerList
        {
            get { return (IEnumerable<BO.VolunteerInList>)GetValue(VolunteerListProperty); }
            set { SetValue(VolunteerListProperty, value); }
        }

        public static readonly DependencyProperty VolunteerListProperty =
            DependencyProperty.Register("VolunteerList", typeof(IEnumerable<BO.VolunteerInList>), typeof(VolunteerListWindow), new PropertyMetadata(null));

        /// <summary>
        /// Initializes a new instance of the <see cref="VolunteerListWindow"/> class.
        /// </summary>
        public VolunteerListWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles selection changes in the sort field combo box.
        /// Triggers re-query of the volunteer list.
        /// </summary>
        private void SortFieldComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
            => queryVolunteerList();

        /// <summary>
        /// Handles selection changes in the filter field combo box.
        /// Triggers re-query of the volunteer list.
        /// </summary>
        private void FilterFieldComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
            => queryVolunteerList();

        /// <summary>
        /// Queries the business layer for the list of volunteers based on current filter and sort fields.
        /// Updates the <see cref="VolunteerList"/>.
        /// </summary>
        private void queryVolunteerList()
    => VolunteerList = s_bl?.Volunteer.GetVolunteerList(FilterField,
                                                        SortField == BO.VolunteerSortField.None ? BO.VolunteerSortField.None : SortField);

        /// <summary>
        /// Observer callback method that updates the volunteer list when data changes.
        /// Ensures safe dispatching to the UI thread.
        /// </summary>
        private volatile DispatcherOperation? _observerOperation = null; 
        private void VolunteerListObserver()
        {
            if (_observerOperation is null || _observerOperation.Status == DispatcherOperationStatus.Completed)
                _observerOperation = Dispatcher.BeginInvoke(() =>
                {
                    queryVolunteerList();
                });
        }

        /// <summary>
        /// Handles the Loaded event of the window.
        /// Subscribes to volunteer data changes via observer pattern.
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
            => s_bl.Volunteer.AddObserver(VolunteerListObserver);

        /// <summary>
        /// Handles the Closed event of the window.
        /// Removes the volunteer data observer to prevent memory leaks.
        /// </summary>
        private void Window_Closed(object sender, EventArgs e)
            => s_bl.Volunteer.RemoveObserver(VolunteerListObserver);

        /// <summary>
        /// Handles double-click events on the volunteer list.
        /// Opens a new window with details of the selected volunteer.
        /// </summary>
        public BO.VolunteerInList? selectedVolunteer { get; set; }
        private void lsvVolunteersList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (selectedVolunteer != null)
                new VolunteerWindow(selectedVolunteer.Id).Show();
        }

        /// <summary>
        /// Handles the click event of the "Add" button.
        /// Opens a new window for adding a new volunteer.
        /// </summary>
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            new VolunteerWindow().Show();
        }
    }
}
