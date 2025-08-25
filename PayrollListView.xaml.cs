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
    public partial class PayrollListView : UserControl
    {
        private readonly StaffManagerContext db = new StaffManagerContext();

        public PayrollListView()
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
                MonthFilter.ItemsSource = Enumerable.Range(1, 12).ToList();
                var years = db.Salaries.Select(s => s.Year).Distinct().OrderByDescending(y => y).ToList();
                if (years.Count == 0)
                {
                    years = Enumerable.Range(2000, System.DateTime.Now.Year - 1999).OrderByDescending(y => y).Cast<int?>().ToList();
                }
                YearFilter.ItemsSource = years;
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
                var query = db.Salaries
                    .Include(s => s.Staff)
                    .Include(s => s.Staff.Department)
                    .Include(s => s.Staff.Role)
                    .AsQueryable();

                var staffName = StaffNameBox.Text?.Trim();
                if (!string.IsNullOrEmpty(staffName))
                    query = query.Where(s => s.Staff.FullName.Contains(staffName));

                if (DepartmentFilter.SelectedValue is int departmentId)
                    query = query.Where(s => s.Staff.DepartmentId == departmentId);

                if (RoleFilter.SelectedValue is int roleId)
                    query = query.Where(s => s.Staff.RoleId == roleId);

                if (MonthFilter.SelectedValue is int month)
                    query = query.Where(s => s.Month == month);

                if (YearFilter.SelectedValue is int year)
                    query = query.Where(s => s.Year == year);

                PayrollDataGrid.ItemsSource = query.ToList();
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            StaffNameBox.Text = string.Empty;
            DepartmentFilter.SelectedIndex = -1;
            RoleFilter.SelectedIndex = -1;
            MonthFilter.SelectedIndex = -1;
            YearFilter.SelectedIndex = -1;
            ApplyFilter();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var detailWindow = new PayrollDetailView();
            detailWindow.ShowDialog();
            ApplyFilter();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (PayrollDataGrid.SelectedItem is Salary selected)
            {
                var detailWindow = new PayrollDetailView(selected.SalaryId);
                detailWindow.ShowDialog();
                ApplyFilter();
            }
            else
            {
                MessageBox.Show("Please select a payroll record to edit.");
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (PayrollDataGrid.SelectedItem is Salary selected)
            {
                if (MessageBox.Show("Are you sure you want to delete this payroll record?", "Confirm Delete", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    using (var db = new StaffManagerContext())
                    {
                        var salaryToDelete = db.Salaries.Find(selected.SalaryId);
                        if (salaryToDelete != null)
                        {
                            db.Salaries.Remove(salaryToDelete);
                            db.SaveChanges();
                        }
                    }
                    ApplyFilter();
                }
            }
            else
            {
                MessageBox.Show("Please select a payroll record to delete.");
            }
        }
    }
}
