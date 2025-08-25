using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using StaffManager.Models;

namespace StaffManager
{
    public partial class AttendanceListView : UserControl
    {
        private readonly StaffManagerContext db = new StaffManagerContext();
        private readonly int _userId;
        private readonly int? _staffId;

        public AttendanceListView(int userId)
        {
            InitializeComponent();
            _userId = userId;
            _staffId = db.UserAccounts.Where(u => u.UserId == userId).Select(u => u.StaffId).FirstOrDefault();
            LoadAttendance();
        }

        private void LoadAttendance()
        {
            if (DateFilterPicker.SelectedDate.HasValue)
            {
                var selectedDate = DateOnly.FromDateTime(DateFilterPicker.SelectedDate.Value);
                var staff = db.Staff.FirstOrDefault(s => s.StaffId == _staffId);
                var att = db.Attendances.FirstOrDefault(a => a.StaffId == _staffId && a.Date == selectedDate);
                object displayItem;
                if (att != null)
                {
                    if (att.CheckInTime.HasValue && att.CheckInTime.Value > new TimeOnly(8, 0))
                    {
                        att.Status = "Late";
                    }
                    displayItem = new
                    {
                        att.AttendanceId,
                        Staff = staff,
                        att.Date,
                        att.CheckInTime,
                        att.CheckOutTime,
                        att.Status
                    };
                }
                else
                {
                    displayItem = new
                    {
                        AttendanceId = 0,
                        Staff = staff,
                        Date = selectedDate,
                        CheckInTime = (TimeOnly?)null,
                        CheckOutTime = (TimeOnly?)null,
                        Status = "Absent"
                    };
                }
                AttendanceDataGrid.ItemsSource = new[] { displayItem };
            }
            else
            {
                var staff = db.Staff.FirstOrDefault(s => s.StaffId == _staffId);
                var attendances = db.Attendances
                    .Where(a => a.StaffId == _staffId)
                    .OrderByDescending(a => a.Date)
                    .ThenByDescending(a => a.CheckInTime)
                    .ToList();
                var displayList = attendances.Select(att =>
                {
                    string status = att.Status;
                    if (att.CheckInTime.HasValue && att.CheckInTime.Value > new TimeOnly(9, 0))
                    {
                        status = "Late";
                    }
                    return new
                    {
                        att.AttendanceId,
                        Staff = staff,
                        att.Date,
                        att.CheckInTime,
                        att.CheckOutTime,
                        Status = status
                    };
                }).ToList();
                AttendanceDataGrid.ItemsSource = displayList;
            }
        }

        private void CheckInButton_Click(object sender, RoutedEventArgs e)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var now = TimeOnly.FromDateTime(DateTime.Now);
            // Check if already checked in today
            bool alreadyCheckedIn = db.Attendances.Any(a => a.StaffId == _staffId && a.Date == today);
            if (alreadyCheckedIn)
            {
                MessageBox.Show("You have already checked in today!");
                return;
            }
            var attendance = new Attendance
            {
                StaffId = _staffId,
                Date = today,
                CheckInTime = now,
                Status = "Present"
            };
            db.Attendances.Add(attendance);
            db.SaveChanges();
            LoadAttendance();
            MessageBox.Show("Check in successful!");
        }

        private void CheckOutButton_Click(object sender, RoutedEventArgs e)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var now = TimeOnly.FromDateTime(DateTime.Now);
            var attendance = db.Attendances.FirstOrDefault(a => a.StaffId == _staffId && a.Date == today);
            if (attendance == null)
            {
                MessageBox.Show("You have not checked in today!");
                return;
            }
            if (attendance.CheckOutTime != null)
            {
                MessageBox.Show("You have already checked out today!");
                return;
            }
            attendance.CheckOutTime = now;
            db.SaveChanges();
            LoadAttendance();
            MessageBox.Show("Check out successful!");
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            Window parentWindow = Window.GetWindow(this);
            if (parentWindow != null)
            {
                var loginWindow = new LoginWindow();
                loginWindow.Show();
                parentWindow.Close();
            }
        }

        private void DateFilterPicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadAttendance();
        }

        private void ClearDateFilterButton_Click(object sender, RoutedEventArgs e)
        {
            DateFilterPicker.SelectedDate = null;
            LoadAttendance();
        }
    }
} 