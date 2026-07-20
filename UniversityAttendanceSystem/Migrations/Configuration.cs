namespace UniversityAttendanceSystem.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<UniversityAttendanceSystem.Data.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(
    UniversityAttendanceSystem.Data.ApplicationDbContext context)
        {
            context.Accounts.AddOrUpdate(
                a => a.Email,

                new UniversityAttendanceSystem.Models.Account
                {
                    Email = "admin@university.ac.za",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = UniversityAttendanceSystem.Utilities.Enums.UserRole.Administrator,
                    IsActive = true
                },

                new UniversityAttendanceSystem.Models.Account
                {
                    Email = "lecturer@university.ac.za",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Lecturer@123"),
                    Role = UniversityAttendanceSystem.Utilities.Enums.UserRole.Lecturer,
                    IsActive = true
                },

                new UniversityAttendanceSystem.Models.Account
                {
                    Email = "student@university.ac.za",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student@123"),
                    Role = UniversityAttendanceSystem.Utilities.Enums.UserRole.Student,
                    IsActive = true
                }
            );
        }
    }
}
