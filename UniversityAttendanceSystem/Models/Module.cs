using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace UniversityAttendanceSystem.Models
{
    public class Module
    {
        [Key]
        public int ModuleId { get; set; }

        [Required]
        [StringLength(20)]
        public string ModuleCode { get; set; }

        [Required]
        [StringLength(100)]
        public string ModuleName { get; set; }

        [Required]
        public int Credits { get; set; }

        [Required]
        public int ProgrammeId { get; set; }

        [Required]
        public int LecturerId { get; set; }

        // Navigation Properties
        public virtual Programme Programme { get; set; }
        public virtual Lecturer Lecturer { get; set; }
    }
}
