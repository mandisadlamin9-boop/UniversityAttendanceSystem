using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using UniversityAttendanceSystem.Utilities.Enums;

namespace UniversityAttendanceSystem.Models
{
    public class Attendance
    {
        [Key]
        public int AttendanceId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public int ModuleId { get; set; }

        [Required]
        public int LecturerId { get; set; }

        [Required]
        public int SemesterId { get; set; }

        [Required]
        public int AcademicYearId { get; set; }

        [Required]
        public DateTime AttendanceDate { get; set; }

        [Required]
        public AttendanceStatus Status { get; set; }

        [StringLength(250)]
        public string Remarks { get; set; }

        // Navigation Properties
        public virtual Student Student { get; set; }
        public virtual Module Module { get; set; }
        public virtual Lecturer Lecturer { get; set; }
        public virtual Semester Semester { get; set; }
        public virtual AcademicYear AcademicYear { get; set; }
    }
}