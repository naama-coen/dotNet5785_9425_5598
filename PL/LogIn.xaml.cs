using BO;
using PL.Volunteer;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PL
{
    public partial class LogIn : Window, INotifyPropertyChanged 
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        private int _userId;
        private string _password;

        /// <summary>
        /// Gets or sets the user ID entered in the login form.
        /// Notifies property change when the value is updated.
        /// </summary>
        public int UserId
        {
            get => _userId;
            set
            {
                _userId = value;
                OnPropertyChanged(nameof(UserId));
            }
        }

        /// <summary>
        /// Gets or sets the password entered in the login form.
        /// Notifies property change when the value is updated.
        /// </summary>
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged(nameof(Password));
            }
        }

        /// <summary>
        /// Raises the PropertyChanged event for a given property name.
        /// </summary>
        /// <param name="name">The name of the property that changed.</param>
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        /// <summary>
        /// Initializes the login window and UI components.
        /// </summary>
        public LogIn()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the login button click.
        /// Authenticates the user and opens the appropriate main window based on their role.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">Event data.</param>
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                BO.Position position = s_bl.Volunteer.LoginSystem(UserId, Password);
                if (position == BO.Position.Volunteer)
                    new VolunteerMainWindow(UserId).Show();
                if (position == BO.Position.Management)
                    new ManagerMainWindow(UserId).Show();
                UserId = 0;
                Password = "";
            }
            catch (BO.BlLoginException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            catch (BO.BlDoesNotExistException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }
    }
}
