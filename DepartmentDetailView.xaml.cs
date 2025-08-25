using System.Windows;
using StaffManager.Models;

namespace StaffManager
{
    public partial class DepartmentDetailView : Window
    {
        private readonly StaffManagerContext db = new StaffManagerContext();
        private Department editingDepartment;
        private bool isEditMode = false;

        public DepartmentDetailView(int? departmentId = null)
        {
            InitializeComponent();
            if (departmentId.HasValue)
            {
                isEditMode = true;
                LoadDepartment(departmentId.Value);
            }
        }

        private void LoadDepartment(int departmentId)
        {
            editingDepartment = db.Departments.FirstOrDefault(d => d.DepartmentId == departmentId);
            if (editingDepartment != null)
            {
                DepartmentNameBox.Text = editingDepartment.DepartmentName;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (isEditMode && editingDepartment != null)
            {
                editingDepartment.DepartmentName = DepartmentNameBox.Text;
            }
            else
            {
                var newDepartment = new Department
                {
                    DepartmentName = DepartmentNameBox.Text
                };
                db.Departments.Add(newDepartment);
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