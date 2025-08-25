using System.Linq;
using System.Windows;
using System.Windows.Controls;
using StaffManager.Models;
using Microsoft.EntityFrameworkCore;

namespace StaffManager
{
    public partial class UserAccountListView : UserControl
    {
        private readonly StaffManagerContext db = new StaffManagerContext();

        public UserAccountListView()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            UserAccountDataGrid.ItemsSource = db.UserAccounts
                .Include(u => u.Role)
                .Include(u => u.Staff)
                .ToList();
        }

        private void UserSearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string keyword = UserSearchBox.Text.Trim().ToLower();
            UserAccountDataGrid.ItemsSource = db.UserAccounts
                .Include(u => u.Role)
                .Include(u => u.Staff)
                .Where(u => u.Username.ToLower().Contains(keyword)
                    || (u.Role != null && u.Role.RoleName.ToLower().Contains(keyword))
                    || (u.Staff != null && u.Staff.FullName.ToLower().Contains(keyword)))
                .ToList();
        }

        private void UserResetButton_Click(object sender, RoutedEventArgs e)
        {
            UserSearchBox.Text = string.Empty;
            LoadData();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var detailWindow = new UserAccountDetailView();
            detailWindow.ShowDialog();
            LoadData();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (UserAccountDataGrid.SelectedItem is UserAccount selected)
            {
                var detailWindow = new UserAccountDetailView(selected.UserId);
                detailWindow.ShowDialog();
                LoadData();
            }
            else
            {
                MessageBox.Show("Please select a user account to edit.");
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (UserAccountDataGrid.SelectedItem is UserAccount selected)
            {
                if (MessageBox.Show("Are you sure you want to delete this user account?", "Confirm Delete", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    db.UserAccounts.Remove(selected);
                    db.SaveChanges();
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Please select a user account to delete.");
            }
        }
    }
} 