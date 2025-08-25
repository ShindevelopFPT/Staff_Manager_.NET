using System.Linq;
using System.Windows;
using System.Windows.Controls;
using StaffManager.Models;

namespace StaffManager
{
    public partial class DepartmentListView : UserControl
    {
        public DepartmentListView()
        {
            InitializeComponent();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            using (var db = new StaffManagerContext())
            {
                DepartmentDataGrid.ItemsSource = db.Departments.ToList();
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var detailWindow = new DepartmentDetailView();
            detailWindow.ShowDialog();
            ApplyFilter();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (DepartmentDataGrid.SelectedItem is Department selected)
            {
                var detailWindow = new DepartmentDetailView(selected.DepartmentId);
                detailWindow.ShowDialog();
                ApplyFilter();
            }
            else
            {
                MessageBox.Show("Please select a department to edit.");
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (DepartmentDataGrid.SelectedItem is Department selected)
            {
                if (MessageBox.Show("Are you sure you want to delete this department?", "Confirm Delete", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    using (var db = new StaffManagerContext())
                    {
                        var deptToDelete = db.Departments.Find(selected.DepartmentId);
                        if (deptToDelete != null)
                        {
                            db.Departments.Remove(deptToDelete);
                            db.SaveChanges();
                        }
                    }
                    ApplyFilter();
                }
            }
            else
            {
                MessageBox.Show("Please select a department to delete.");
            }
        }

        private void DepartmentSearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string keyword = DepartmentSearchBox.Text.Trim().ToLower();
            using (var db = new StaffManagerContext())
            {
                var filtered = db.Departments
                    .Where(d => d.DepartmentName.ToLower().Contains(keyword))
                    .ToList();
                DepartmentDataGrid.ItemsSource = filtered;
            }
        }

        private void DepartmentResetButton_Click(object sender, RoutedEventArgs e)
        {
            DepartmentSearchBox.Text = string.Empty;
            ApplyFilter();
        }
    }
}
