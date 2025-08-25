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
    public partial class ReportView : UserControl
    {
        private StaffManagerContext db = new StaffManagerContext();

        public ReportView()
        {
            InitializeComponent();
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            // Example: export salary list
            var report = db.Salaries
                .Include(s => s.Staff)
                .Select(s => new
                {
                    s.Staff.FullName,
                    s.BaseSalary,
                    s.Bonus,
                    s.Deductions,
                    s.FinalSalary
                })
                .ToList();

            // Display on DataGrid or export to file (as needed)
            ReportDataGrid.ItemsSource = report;
            MessageBox.Show("Report exported!");
        }
    }
}
