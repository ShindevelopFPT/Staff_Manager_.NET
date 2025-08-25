using Microsoft.EntityFrameworkCore;
using StaffManager.Models;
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
    public partial class LoginWindow : Window
    {
        private readonly StaffManagerContext db = new StaffManagerContext();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string username = UsernameBox.Text;
                string password = PasswordBox.Password;
                var user = db.UserAccounts
                    .Include(u => u.Role)
                    .FirstOrDefault(u => u.Username == username && u.Password == password);

                if (user != null)
                {
                    if ((user.Role?.RoleName ?? "").ToLower() == "manager")
                    {
                        MainWindow mainWindow = new MainWindow(user.Role?.RoleName);
                        mainWindow.Show();
                    }
                    else
                    {
                        var attendanceWindow = new Window
                        {
                            Title = "Attendance",
                            Content = new AttendanceListView(user.UserId),
                            Width = 750,
                            Height = 450
                        };
                        attendanceWindow.Show();
                    }
                    this.Close();
                }
                else
                {
                    ErrorText.Text = "Incorrect username or password!";
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }
    }
}
