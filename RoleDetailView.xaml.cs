using System.Windows;
using StaffManager.Models;

namespace StaffManager
{
    public partial class RoleDetailView : Window
    {
        private readonly StaffManagerContext db = new StaffManagerContext();
        private Role editingRole;
        private bool isEditMode = false;

        public RoleDetailView(int? roleId = null)
        {
            InitializeComponent();
            if (roleId.HasValue)
            {
                isEditMode = true;
                LoadRole(roleId.Value);
            }
        }

        private void LoadRole(int roleId)
        {
            editingRole = db.Roles.FirstOrDefault(r => r.RoleId == roleId);
            if (editingRole != null)
            {
                RoleNameBox.Text = editingRole.RoleName;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (isEditMode && editingRole != null)
            {
                editingRole.RoleName = RoleNameBox.Text;
            }
            else
            {
                var newRole = new Role
                {
                    RoleName = RoleNameBox.Text
                };
                db.Roles.Add(newRole);
            }
            db.SaveChanges();
            MessageBox.Show("Saved!");
            this.Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
} 