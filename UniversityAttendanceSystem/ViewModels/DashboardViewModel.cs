using System.Collections.Generic;
using UniversityAttendanceSystem.Models;

namespace UniversityAttendanceSystem.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalStudents { get; set; }

        public int ActiveLecturers { get; set; }

        public int ActiveModules { get; set; }

        public double AttendanceRate { get; set; }

        public List<Attendance> RecentAttendance { get; set; }
    }
}