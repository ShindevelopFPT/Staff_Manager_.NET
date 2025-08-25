using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using StaffManager.Models;

namespace StaffManager
{
    public partial class ReportAttendanceView : UserControl
    {
        private StaffManagerContext _context = new StaffManagerContext();

        public ReportAttendanceView()
        {
            InitializeComponent();
            LoadDepartments();
            this.DatePicker.SelectedDate = null;
            LoadAttendance();
        }

        private void LoadDepartments()
        {
            var departments = _context.Departments.ToList();
            DepartmentComboBox.ItemsSource = departments;
            DepartmentComboBox.DisplayMemberPath = "DepartmentName";
            DepartmentComboBox.SelectedValuePath = "DepartmentId";
            DepartmentComboBox.SelectedIndex = -1;
        }

        private void LoadAttendance()
        {
            var query = _context.Attendances.AsQueryable();
            if (this.DatePicker.SelectedDate != null)
            {
                var selectedDate = this.DatePicker.SelectedDate.Value.Date;
                query = query.Where(a => a.Date == DateOnly.FromDateTime(selectedDate));
            }
            int? departmentId = DepartmentComboBox.SelectedValue as int?;
            if (departmentId.HasValue)
            {
                query = query.Where(a => a.Staff != null && a.Staff.DepartmentId == departmentId.Value);
            }
            var data = query
                .Select(a => new
                {
                    a.AttendanceId,
                    StaffFullName = a.Staff != null ? a.Staff.FullName : string.Empty,
                    DepartmentName = a.Staff != null && a.Staff.Department != null ? a.Staff.Department.DepartmentName : string.Empty,
                    a.Date,
                    a.CheckInTime,
                    a.CheckOutTime,
                    a.Status
                })
                .ToList();
            AttendanceDataGrid.ItemsSource = data;
        }

        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadAttendance();
        }

        private void DepartmentComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadAttendance();
        }

        private void ResetFilterButton_Click(object sender, RoutedEventArgs e)
        {
            this.DatePicker.SelectedDate = null;
            DepartmentComboBox.SelectedIndex = -1;
            LoadAttendance();
        }
    }
} 