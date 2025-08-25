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
    public partial class PayrollDetailView : Window
    {
        private readonly StaffManagerContext db = new StaffManagerContext();
        private Salary editingSalary;
        private bool isEditMode = false;

        public PayrollDetailView(int? salaryId = null)
        {
            InitializeComponent();
            StaffBox.ItemsSource = db.Staff.ToList();
            if (salaryId.HasValue)
            {
                isEditMode = true;
                LoadSalary(salaryId.Value);
            }
        }

        private void LoadSalary(int salaryId)
        {
            editingSalary = db.Salaries.FirstOrDefault(s => s.SalaryId == salaryId);
            if (editingSalary != null)
            {
                StaffBox.SelectedValue = editingSalary.StaffId;
                MonthBox.Text = editingSalary.Month.ToString();
                YearBox.Text = editingSalary.Year.ToString();
                BaseSalaryBox.Text = editingSalary.BaseSalary.ToString();
                BonusBox.Text = editingSalary.Bonus.ToString();
                DeductionsBox.Text = editingSalary.Deductions.ToString();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            int.TryParse(MonthBox.Text, out int month);
            int.TryParse(YearBox.Text, out int year);
            decimal.TryParse(BaseSalaryBox.Text, out decimal baseSalary);
            decimal.TryParse(BonusBox.Text, out decimal bonus);
            decimal.TryParse(DeductionsBox.Text, out decimal deductions);

            if (isEditMode && editingSalary != null)
            {
                editingSalary.StaffId = (int?)StaffBox.SelectedValue;
                editingSalary.Month = month;
                editingSalary.Year = year;
                editingSalary.BaseSalary = baseSalary;
                editingSalary.Bonus = bonus;
                editingSalary.Deductions = deductions;
            }
            else
            {
                var newSalary = new Salary
                {
                    StaffId = (int?)StaffBox.SelectedValue,
                    Month = month,
                    Year = year,
                    BaseSalary = baseSalary,
                    Bonus = bonus,
                    Deductions = deductions
                };
                db.Salaries.Add(newSalary);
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
