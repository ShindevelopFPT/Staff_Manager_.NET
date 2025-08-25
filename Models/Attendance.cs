using System;
using System.Collections.Generic;

namespace StaffManager.Models;

public partial class Attendance
{
    public int AttendanceId { get; set; }

    public int? StaffId { get; set; }

    public DateOnly Date { get; set; }

    public TimeOnly? CheckInTime { get; set; }

    public TimeOnly? CheckOutTime { get; set; }

    public string? Status { get; set; }

    public virtual Staff? Staff { get; set; }
}
