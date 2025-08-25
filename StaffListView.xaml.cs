using System.Windows;
using System.Windows.Controls;
using StaffManager.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace StaffManager
{
    public partial class StaffListView : UserControl
    {
        public StaffListView()
        {
            InitializeComponent();
            LoadComboBoxData();
            ApplyFilter();
        }

        private void LoadComboBoxData()
        {
            using (var db = new StaffManagerContext())
            {
                DepartmentFilter.ItemsSource = db.Departments.ToList();
                RoleFilter.ItemsSource = db.Roles.ToList();
            }
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            using (var db = new StaffManagerContext())
            {
                var query = db.Staff
                    .Include(s => s.Department)
                    .Include(s => s.Role)
                    .AsQueryable();

                if (DepartmentFilter.SelectedValue is int departmentId)
                    query = query.Where(s => s.DepartmentId == departmentId);

                if (RoleFilter.SelectedValue is int roleId)
                    query = query.Where(s => s.RoleId == roleId);

                var search = SearchBox.Text?.Trim();
                if (!string.IsNullOrEmpty(search))
                    query = query.Where(s => s.FullName.Contains(search) || s.Email.Contains(search) || s.Phone.Contains(search));

                StaffDataGrid.ItemsSource = query.ToList();
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var detailWindow = new StaffDetailView();
            detailWindow.ShowDialog();
            ApplyFilter();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (StaffDataGrid.SelectedItem is Staff selected)
            {
                var detailWindow = new StaffDetailView(selected.StaffId);
                detailWindow.ShowDialog();
                ApplyFilter();
            }
            else
            {
                MessageBox.Show("Please select a staff member to edit.");
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (StaffDataGrid.SelectedItem is Staff selected)
            {
                if (MessageBox.Show("Are you sure you want to delete this staff member?", "Confirm Delete", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    using (var db = new StaffManagerContext())
                    {
                        var staffToDelete = db.Staff.Find(selected.StaffId);
                        if (staffToDelete != null)
                        {
                            // Delete related user accounts
                            var accountsToDelete = db.UserAccounts.Where(u => u.StaffId == staffToDelete.StaffId).ToList();
                            db.UserAccounts.RemoveRange(accountsToDelete);
                            db.Staff.Remove(staffToDelete);
                            db.SaveChanges();
                        }
                    }
                    ApplyFilter();
                }
            }
            else
            {
                MessageBox.Show("Please select a staff member to delete.");
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = string.Empty;
            DepartmentFilter.SelectedIndex = -1;
            RoleFilter.SelectedIndex = -1;
            ApplyFilter();
        }
    }
}