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

namespace StaffManager
{
    public partial class MainWindow : Window
    {
        private readonly string _roleName;
        public MainWindow(string roleName = null)
        {
            InitializeComponent();
            _roleName = roleName;
        }

        private void StaffButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new StaffListView();
        }

        private void DepartmentButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new DepartmentListView();
        }

        private void RoleButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new RoleListView();
        }

        private void PayrollButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new PayrollListView();
        }

        private void ReportButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new ReportView();
        }

        private void ReportAttendanceButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new ReportAttendanceView();
        }

        private void UserButton_Click(object sender, RoutedEventArgs e)
        {
            if (_roleName != null && _roleName.ToLower() == "manager")
            {
                MainContent.Content = new UserAccountListView();
            }
            else
            {
                MessageBox.Show($"You do not have permission to access user account management. User's role: {_roleName}");
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}
