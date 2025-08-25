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
    public partial class StaffDetailView : Window
    {
        private readonly StaffManagerContext db = new StaffManagerContext();
        private Staff editingStaff;
        private bool isEditMode = false;

        public StaffDetailView(int? staffId = null)
        {
            InitializeComponent();
            DepartmentBox.ItemsSource = db.Departments.ToList();
            RoleBox.ItemsSource = db.Roles.ToList();
            if (staffId.HasValue)
            {
                isEditMode = true;
                LoadStaff(staffId.Value);
            }
            else
            {
                HireDatePicker.SelectedDate = DateTime.Today;
            }
        }

        private void LoadStaff(int staffId)
        {
            editingStaff = db.Staff.FirstOrDefault(s => s.StaffId == staffId);
            if (editingStaff != null)
            {
                NameBox.Text = editingStaff.FullName;
                PhoneBox.Text = editingStaff.Phone;
                EmailBox.Text = editingStaff.Email;
                AddressBox.Text = editingStaff.Address;
                DOBPicker.SelectedDate = editingStaff.DateOfBirth.HasValue ? (DateTime?)new DateTime(editingStaff.DateOfBirth.Value.Year, editingStaff.DateOfBirth.Value.Month, editingStaff.DateOfBirth.Value.Day) : null;
                GenderBox.SelectedItem = null;
                if (!string.IsNullOrEmpty(editingStaff.Gender))
                {
                    foreach (ComboBoxItem item in GenderBox.Items)
                    {
                        if (item.Content.ToString() == editingStaff.Gender)
                        {
                            GenderBox.SelectedItem = item;
                            break;
                        }
                    }
                }
                DepartmentBox.SelectedValue = editingStaff.DepartmentId;
                RoleBox.SelectedValue = editingStaff.RoleId;
                HireDatePicker.SelectedDate = editingStaff.HireDate.HasValue ? (DateTime?)new DateTime(editingStaff.HireDate.Value.Year, editingStaff.HireDate.Value.Month, editingStaff.HireDate.Value.Day) : null;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string gender = (GenderBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
            DateOnly? dob = DOBPicker.SelectedDate.HasValue ? DateOnly.FromDateTime(DOBPicker.SelectedDate.Value) : null;
            DateOnly? hireDate = HireDatePicker.SelectedDate.HasValue ? DateOnly.FromDateTime(HireDatePicker.SelectedDate.Value) : null;
            if (isEditMode && editingStaff != null)
            {
                editingStaff.FullName = NameBox.Text;
                editingStaff.Phone = PhoneBox.Text;
                editingStaff.Email = EmailBox.Text;
                editingStaff.Address = AddressBox.Text;
                editingStaff.DateOfBirth = dob;
                editingStaff.Gender = gender;
                editingStaff.DepartmentId = (int?)DepartmentBox.SelectedValue;
                editingStaff.RoleId = (int?)RoleBox.SelectedValue;
                // editingStaff.HireDate = hireDate; // Do not allow editing hire date
            }
            else
            {
                var newStaff = new Staff
                {
                    FullName = NameBox.Text,
                    Phone = PhoneBox.Text,
                    Email = EmailBox.Text,
                    Address = AddressBox.Text,
                    DateOfBirth = dob,
                    Gender = gender,
                    DepartmentId = (int?)DepartmentBox.SelectedValue,
                    RoleId = (int?)RoleBox.SelectedValue,
                    HireDate = hireDate
                };
                db.Staff.Add(newStaff);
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
