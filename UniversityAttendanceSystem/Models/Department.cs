using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace UniversityAttendanceSystem.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        [StringLength(100)]
        public string DepartmentName { get; set; }

        [StringLength(255)]
        public string Description { get; set; }

        [Required]
        public int FacultyId { get; set; }

      
        public virtual Faculty Faculty { get; set; }
        public virtual ICollection<Programme> Programmes { get; set; }
        public virtual ICollection<Lecturer> Lecturers { get; set; }

        public Department()
        {
            Programmes = new HashSet<Programme>();
            Lecturers = new HashSet<Lecturer>();
        }
    }
}