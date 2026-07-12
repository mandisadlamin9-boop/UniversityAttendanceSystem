using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using UniversityAttendanceSystem.Utilities.Enums;
using UniversityAttendanceSystem.Utilities.Enums.UniversityAttendanceSystem.Utilities.Enums;

namespace UniversityAttendanceSystem.Models
{
    public class Account
    {
        [Key]
        public int AccountId { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public UserRole Role { get; set; }

        public bool IsActive { get; set; }
    }
}