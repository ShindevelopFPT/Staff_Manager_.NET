using System.Linq;
using System.Windows;
using StaffManager.Models;

namespace StaffManager
{
    public partial class UserAccountDetailView : Window
    {
        private readonly StaffManagerContext db = new StaffManagerContext();
        private readonly int? editingUserId;

        public UserAccountDetailView(int? userId = null)
        {
            InitializeComponent();
            editingUserId = userId;
            RoleBox.ItemsSource = db.Roles.ToList();
            StaffBox.ItemsSource = db.Staff.ToList();
            if (editingUserId.HasValue)
            {
                LoadUser(editingUserId.Value);
            }
        }

        private void LoadUser(int userId)
        {
            var user = db.UserAccounts.FirstOrDefault(u => u.UserId == userId);
            if (user != null)
            {
                UsernameBox.Text = user.Username;
                // Không set PasswordBox vì không lấy lại được mật khẩu gốc
                RoleBox.SelectedValue = user.RoleId;
                StaffBox.SelectedValue = user.StaffId;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsernameBox.Text) || RoleBox.SelectedValue == null || StaffBox.SelectedValue == null)
            {
                MessageBox.Show("Please fill all required fields.");
                return;
            }
            if (editingUserId.HasValue)
            {
                // Edit
                var user = db.UserAccounts.FirstOrDefault(u => u.UserId == editingUserId.Value);
                if (user != null)
                {
                    user.Username = UsernameBox.Text.Trim();
                    if (!string.IsNullOrWhiteSpace(PasswordBox.Password))
                        user.Password = PasswordBox.Password;
                    user.RoleId = (int)RoleBox.SelectedValue;
                    user.StaffId = (int)StaffBox.SelectedValue;
                    db.SaveChanges();
                }
            }
            else
            {
                // Add
                var newUser = new UserAccount
                {
                    Username = UsernameBox.Text.Trim(),
                    Password = PasswordBox.Password,
                    RoleId = (int)RoleBox.SelectedValue,
                    StaffId = (int)StaffBox.SelectedValue
                };
                db.UserAccounts.Add(newUser);
                db.SaveChanges();
            }
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void StaffBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (StaffBox.SelectedValue is int staffId)
            {
                var staff = db.Staff.FirstOrDefault(s => s.StaffId == staffId);
                if (staff != null)
                {
                    var role = db.Roles.FirstOrDefault(r => r.RoleId == staff.RoleId);
                    if (role != null)
                    {
                        RoleBox.SelectedValue = role.RoleId;
                    }
                }
            }
        }
    }
} 