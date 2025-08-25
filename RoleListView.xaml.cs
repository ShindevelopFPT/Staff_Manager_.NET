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
using StaffManager.Models;
using Microsoft.EntityFrameworkCore;

namespace StaffManager
{
    public partial class RoleListView : UserControl
    {
        public RoleListView()
        {
            InitializeComponent();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            using (var db = new StaffManagerContext())
            {
                RoleDataGrid.ItemsSource = db.Roles.ToList();
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var detailWindow = new RoleDetailView();
            detailWindow.ShowDialog();
            ApplyFilter();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (RoleDataGrid.SelectedItem is Role selected)
            {
                var detailWindow = new RoleDetailView(selected.RoleId);
                detailWindow.ShowDialog();
                ApplyFilter();
            }
            else
            {
                MessageBox.Show("Please select a role to edit.");
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (RoleDataGrid.SelectedItem is Role selected)
            {
                if (MessageBox.Show("Are you sure you want to delete this role?", "Confirm Delete", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    using (var db = new StaffManagerContext())
                    {
                        var roleToDelete = db.Roles.Find(selected.RoleId);
                        if (roleToDelete != null)
                        {
                            db.Roles.Remove(roleToDelete);
                            db.SaveChanges();
                        }
                    }
                    ApplyFilter();
                }
            }
            else
            {
                MessageBox.Show("Please select a role to delete.");
            }
        }

        private void RoleSearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string keyword = RoleSearchBox.Text.Trim().ToLower();
            using (var db = new StaffManagerContext())
            {
                var filtered = db.Roles
                    .Where(r => r.RoleName.ToLower().Contains(keyword))
                    .ToList();
                RoleDataGrid.ItemsSource = filtered;
            }
        }

        private void RoleResetButton_Click(object sender, RoutedEventArgs e)
        {
            RoleSearchBox.Text = string.Empty;
            ApplyFilter();
        }
    }
}
