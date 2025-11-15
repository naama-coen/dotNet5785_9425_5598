using BO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using DO;
using System.Windows.Threading;

namespace PL
{
    /// <summary>
    /// Interaction logic for ManagerMainWindow.xaml
    /// </summary>
    public partial class ManagerMainWindow : Window, INotifyPropertyChanged
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        /// <summary>
        /// Gets or sets the current system time displayed in the manager window.
        /// </summary>
        public DateTime CurrentTime
        {
            get { return (DateTime)GetValue(CurrentTimeProperty); }
            set { SetValue(CurrentTimeProperty, value); }
        }
        public static readonly DependencyProperty CurrentTimeProperty =
            DependencyProperty.Register("CurrentTime", typeof(DateTime), typeof(ManagerMainWindow));

        /// <summary>
        /// Gets or sets the risk range threshold used for highlighting risky calls.
        /// </summary>
        public TimeSpan RiskRange
        {
            get { return (TimeSpan)GetValue(RiskRangeProperty); }
            set { SetValue(RiskRangeProperty, value); }
        }
        public static readonly DependencyProperty RiskRangeProperty =
            DependencyProperty.Register("RiskRange", typeof(TimeSpan), typeof(ManagerMainWindow));

        /// <summary>
        /// Gets or sets a value indicating whether the simulator is currently running.
        /// </summary>
        public bool IsSimulatorRunning
        {
            get => (bool)GetValue(IsSimulatorRunningProperty);
            set => SetValue(IsSimulatorRunningProperty, value);
        }
        public static readonly DependencyProperty IsSimulatorRunningProperty =
            DependencyProperty.Register(nameof(IsSimulatorRunning), typeof(bool), typeof(ManagerMainWindow), new PropertyMetadata(false));

        /// <summary>
        /// Gets or sets the interval (in seconds) between simulation events.
        /// </summary>
        public int Interval
        {
            get => (int)GetValue(IntervalProperty);
            set => SetValue(IntervalProperty, value);
        }
        public static readonly DependencyProperty IntervalProperty =
            DependencyProperty.Register(nameof(Interval), typeof(int), typeof(ManagerMainWindow), new PropertyMetadata(1));

        private int _Id;
        /// <summary>
        /// Initializes a new instance of the <see cref="ManagerMainWindow"/> class with the specified manager ID.
        /// </summary>
        /// <param name="Id">The ID of the manager.</param>
        public ManagerMainWindow(int Id)
        {
            InitializeComponent();
            _Id = Id;

        }

        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises the PropertyChanged event for the specified property.
        /// </summary>
        /// <param name="propertyName">The name of the property that changed. Automatically provided by the compiler.</param>
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Advances the clock by one minute.
        /// </summary>
        private void btnAddOneMinute_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Admin.ForwardClock(BO.TimeUnit.Minute);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Advances the clock by one hour.
        /// </summary>
        private void btnAddOneHour_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Admin.ForwardClock(BO.TimeUnit.Hour);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Advances the clock by one day.
        /// </summary>
        private void btnAddOneDay_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Admin.ForwardClock(BO.TimeUnit.Day);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Advances the clock by one month.
        /// </summary>
        private void btnAddOneMonth_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Admin.ForwardClock(BO.TimeUnit.Month);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Advances the clock by one year.
        /// </summary>
        private void btnAddOneYear_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Admin.ForwardClock(BO.TimeUnit.Year);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates the risk time frame configuration using the current RiskRange value.
        /// </summary>
        private void btnUpdateConfig_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Admin.SetRiskTimeFrame(RiskRange);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating configuration: {ex.Message}");
            }
        }

        /// <summary>
        /// Initializes data and registers observers when the ManagerMainWindow is loaded.
        /// </summary>
        private void ManagerMainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                CurrentTime = s_bl.Admin.GetClock();
                RiskRange = s_bl.Admin.GetRiskTimeFrame();
                s_bl.Admin.AddClockObserver(clockObserver);
                s_bl.Admin.AddConfigObserver(configObserver);
                s_bl.Call.AddObserver(RefreshStatusCounts);
                s_bl.Admin.AddClockObserver(RefreshStatusCounts);
                RefreshStatusCounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load data: {ex.Message}");
            }
        }

        /// <summary>
        /// Observer method that updates the CurrentTime when the clock is changed.
        /// </summary>
        private volatile DispatcherOperation? _clockObserverOperation = null;
        private void clockObserver()
        {
            if (_clockObserverOperation is null || _clockObserverOperation.Status == DispatcherOperationStatus.Completed)
                _clockObserverOperation = Dispatcher.BeginInvoke(() =>
                {
                    CurrentTime = s_bl.Admin.GetClock();
                });
        }

        /// <summary>
        /// Observer method that updates the RiskRange when the configuration changes.
        /// </summary>
        private volatile DispatcherOperation? _configObserverOperation = null;
        private void configObserver()
        {
            if (_configObserverOperation is null || _configObserverOperation.Status == DispatcherOperationStatus.Completed)
                _configObserverOperation = Dispatcher.BeginInvoke(() =>
                {
                    RiskRange = s_bl.Admin.GetRiskTimeFrame();
                });
        }

        /// <summary>
        /// Handles cleanup when the ManagerMainWindow is closed.
        /// Stops the simulator if it's running and removes observers.
        /// </summary>
        private void ManagerMainWindow_Closed(object sender, EventArgs e)
        {
            if (IsSimulatorRunning)
            {
                s_bl.Admin.StopSimulator();
                IsSimulatorRunning = false;
            }
            s_bl.Admin.RemoveClockObserver(clockObserver);
            s_bl.Admin.RemoveConfigObserver(configObserver);
            s_bl.Call.RemoveObserver(RefreshStatusCounts);
            s_bl.Admin.RemoveClockObserver(RefreshStatusCounts);
        }

        private int[] _statusQuantities = new int[6];

        public string OpenCountText { get; set; }
        public string InTreatmentCountText { get; set; }
        public string ClosedCountText { get; set; }
        public string ExpiredCountText { get; set; }
        public string OpenAtRiskCountText { get; set; }
        public string InTreatmentOfRiskCountText { get; set; }

        /// <summary>
        /// Updates the UI counters for the different call statuses.
        /// </summary>
        private void updateNumbersOfStatus()
        {
           OpenCountText = $"Open: {_statusQuantities[(int)Status.Open]}";
           InTreatmentCountText = $"In treatment: {_statusQuantities[(int)Status.InTreatment]}";
           ClosedCountText = $"Closed: {_statusQuantities[(int)Status.Closed]}";
           ExpiredCountText = $"Expired: {_statusQuantities[(int)Status.Expired]}";
           OpenAtRiskCountText = $"Open at risk: {_statusQuantities[(int)Status.OpenAtRisk]}";
           InTreatmentOfRiskCountText = $"Treat at risk: {_statusQuantities[(int)Status.InTreatmentOfRisk]}";
        }

        /// <summary>
        /// Observer method that refreshes the call status counters from the business layer.
        /// </summary>
        private volatile DispatcherOperation? _statusObserverOperation = null;
        private void RefreshStatusCounts()
        {
            if (_statusObserverOperation is null || _statusObserverOperation.Status == DispatcherOperationStatus.Completed)
                _statusObserverOperation = Dispatcher.BeginInvoke(() =>
                {
                    try
                    {
                        _statusQuantities = s_bl.Call.GetCallsQuantities();
                        updateNumbersOfStatus();
                        OnPropertyChanged(nameof(OpenCountText));
                        OnPropertyChanged(nameof(InTreatmentCountText));
                        OnPropertyChanged(nameof(ClosedCountText));
                        OnPropertyChanged(nameof(ExpiredCountText));
                        OnPropertyChanged(nameof(OpenAtRiskCountText));
                        OnPropertyChanged(nameof(InTreatmentOfRiskCountText));
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading data: {ex.Message}");
                    }
                });
        }

        /// <summary>
        /// Opens the call list window with an optional status filter.
        /// </summary>
        /// <param name="status">Optional call status to filter the list by.</param>
        private void OpenCallListWindow(Status? status = null)
        {
            if (callWindow == null || !callWindow.IsLoaded)
            {
                callWindow = new Call.CallListWindow(_Id, status);
                callWindow.Closed += (s, args) => callWindow = null;
                callWindow.Show();
            }
            else
            {
                callWindow.CurrentStatus = status;
                callWindow.Focus();
            }
        }

        /// <summary>Opens the call list window filtered by Open status.</summary>
        private void BtnOpen_Click(object sender, RoutedEventArgs e)
        {
            OpenCallListWindow(Status.Open);
        }

        /// <summary>Opens the call list window filtered by InTreatment status.</summary>
        private void BtnInTreatment_Click(object sender, RoutedEventArgs e)
        {
            OpenCallListWindow(Status.InTreatment);
        }

        /// <summary>Opens the call list window filtered by Closed status.</summary>
        private void BtnClosed_Click(object sender, RoutedEventArgs e)
        {
            OpenCallListWindow(Status.Closed);
        }

        /// <summary>Opens the call list window filtered by Expired status.</summary>
        private void BtnExpired_Click(object sender, RoutedEventArgs e)
        {
            OpenCallListWindow(Status.Expired);
        }

        /// <summary>Opens the call list window filtered by OpenAtRisk status.</summary>
        private void BtnOpenAtRisk_Click(object sender, RoutedEventArgs e)
        {
            OpenCallListWindow(Status.OpenAtRisk);
        }

        /// <summary>Opens the call list window filtered by InTreatmentOfRisk status.</summary>
        private void BtnInTreatmentOfRisk_Click(object sender, RoutedEventArgs e)
        {
            OpenCallListWindow(Status.InTreatmentOfRisk);
        }

        /// <summary>
        /// Initializes the database after user confirmation.
        /// </summary>
        private void btnInitialize_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to initialize the database?", "Confirm", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    Mouse.OverrideCursor = Cursors.Wait;

                    s_bl.Admin.InitializeDB();

                    RefreshStatusCounts();

                    MessageBox.Show("Database initialized successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}");
                }
                finally
                {
                    Mouse.OverrideCursor = null;
                }
            }
        }

        /// <summary>
        /// Resets the database after user confirmation.
        /// </summary>
        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to reset the database?", "Confirm", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    Mouse.OverrideCursor = Cursors.Wait;

                    s_bl.Admin.ResetDB();

                    RefreshStatusCounts();

                    MessageBox.Show("Database reset successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}");
                }
                finally
                {
                    Mouse.OverrideCursor = null;
                }
            }
        }

        private Volunteer.VolunteerListWindow volunteerWindow;
        private Call.CallListWindow callWindow;

        /// <summary>
        /// Opens the volunteer list window, or brings it to focus if already open.
        /// </summary>
        private void btnVolunteerList_Click(object sender, RoutedEventArgs e)
        {
            if (volunteerWindow == null || !volunteerWindow.IsLoaded)
            {
                volunteerWindow = new Volunteer.VolunteerListWindow();
                volunteerWindow.Closed += (s, args) => volunteerWindow = null;
                volunteerWindow.Show();
            }
            else
            {
                volunteerWindow.Focus();
            }
        }

        /// <summary>
        /// Opens the call list window without filtering.
        /// </summary>
        private void btnCallList_Click(object sender, RoutedEventArgs e)
        {
            OpenCallListWindow();
        }

        /// <summary>
        /// Toggles the simulator on or off depending on its current state.
        /// </summary>
        private void ToggleSimulator_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (IsSimulatorRunning)
                {
                    s_bl.Admin.StopSimulator();
                    IsSimulatorRunning = false;
                }
                else
                {
                    s_bl.Admin.StartSimulator(Interval);
                    IsSimulatorRunning = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בעת הפעלת/עצירת הסימולטור: {ex.Message}");
            }
        }
    }
}