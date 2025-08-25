using System;
using System.Collections.Generic;

namespace StaffManager.Models;

public partial class Salary
{
    public int SalaryId { get; set; }

    public int? StaffId { get; set; }

    public int? Month { get; set; }

    public int? Year { get; set; }

    public decimal BaseSalary { get; set; }

    public decimal? Bonus { get; set; }

    public decimal? Deductions { get; set; }

    public decimal? FinalSalary { get; set; }

    public bool? Paid { get; set; }

    public virtual Staff? Staff { get; set; }
}
