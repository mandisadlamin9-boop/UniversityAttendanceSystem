namespace UniversityAttendanceSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AcademicYears",
                c => new
                    {
                        AcademicYearId = c.Int(nullable: false, identity: true),
                        Year = c.String(nullable: false, maxLength: 9),
                    })
                .PrimaryKey(t => t.AcademicYearId);
            
            CreateTable(
                "dbo.Accounts",
                c => new
                    {
                        AccountId = c.Int(nullable: false, identity: true),
                        Email = c.String(nullable: false, maxLength: 100),
                        PasswordHash = c.String(nullable: false),
                        Role = c.Int(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.AccountId);
            
            CreateTable(
                "dbo.Attendances",
                c => new
                    {
                        AttendanceId = c.Int(nullable: false, identity: true),
                        StudentId = c.Int(nullable: false),
                        ModuleId = c.Int(nullable: false),
                        SemesterId = c.Int(nullable: false),
                        AcademicYearId = c.Int(nullable: false),
                        AttendanceDate = c.DateTime(nullable: false),
                        Status = c.Int(nullable: false),
                        Remarks = c.String(maxLength: 250),
                    })
                .PrimaryKey(t => t.AttendanceId)
                .ForeignKey("dbo.AcademicYears", t => t.AcademicYearId)
                .ForeignKey("dbo.Modules", t => t.ModuleId)
                .ForeignKey("dbo.Semesters", t => t.SemesterId)
                .ForeignKey("dbo.Students", t => t.StudentId)
                .Index(t => t.StudentId)
                .Index(t => t.ModuleId)
                .Index(t => t.SemesterId)
                .Index(t => t.AcademicYearId);
            
            CreateTable(
                "dbo.Modules",
                c => new
                    {
                        ModuleId = c.Int(nullable: false, identity: true),
                        ModuleCode = c.String(nullable: false, maxLength: 20),
                        ModuleName = c.String(nullable: false, maxLength: 100),
                        Credits = c.Int(nullable: false),
                        ProgrammeId = c.Int(nullable: false),
                        LecturerId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ModuleId)
                .ForeignKey("dbo.Programmes", t => t.ProgrammeId)
                .ForeignKey("dbo.Lecturers", t => t.LecturerId)
                .Index(t => t.ProgrammeId)
                .Index(t => t.LecturerId);
            
            CreateTable(
                "dbo.Lecturers",
                c => new
                    {
                        LecturerId = c.Int(nullable: false, identity: true),
                        EmployeeNumber = c.String(nullable: false, maxLength: 20),
                        FirstName = c.String(nullable: false, maxLength: 50),
                        LastName = c.String(nullable: false, maxLength: 50),
                        Email = c.String(nullable: false, maxLength: 100),
                        PhoneNumber = c.String(maxLength: 15),
                        DepartmentId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.LecturerId)
                .ForeignKey("dbo.Departments", t => t.DepartmentId)
                .Index(t => t.DepartmentId);
            
            CreateTable(
                "dbo.Departments",
                c => new
                    {
                        DepartmentId = c.Int(nullable: false, identity: true),
                        DepartmentName = c.String(nullable: false, maxLength: 100),
                        Description = c.String(maxLength: 255),
                        FacultyId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.DepartmentId)
                .ForeignKey("dbo.Faculties", t => t.FacultyId)
                .Index(t => t.FacultyId);
            
            CreateTable(
                "dbo.Faculties",
                c => new
                    {
                        FacultyId = c.Int(nullable: false, identity: true),
                        FacultyName = c.String(nullable: false, maxLength: 100),
                        Description = c.String(maxLength: 255),
                    })
                .PrimaryKey(t => t.FacultyId);
            
            CreateTable(
                "dbo.Programmes",
                c => new
                    {
                        ProgrammeId = c.Int(nullable: false, identity: true),
                        ProgrammeCode = c.String(nullable: false, maxLength: 20),
                        ProgrammeName = c.String(nullable: false, maxLength: 100),
                        Duration = c.Int(nullable: false),
                        DepartmentId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ProgrammeId)
                .ForeignKey("dbo.Departments", t => t.DepartmentId)
                .Index(t => t.DepartmentId);
            
            CreateTable(
                "dbo.Students",
                c => new
                    {
                        StudentId = c.Int(nullable: false, identity: true),
                        StudentNumber = c.String(nullable: false, maxLength: 20),
                        FirstName = c.String(nullable: false, maxLength: 50),
                        LastName = c.String(nullable: false, maxLength: 50),
                        Email = c.String(nullable: false, maxLength: 100),
                        PhoneNumber = c.String(maxLength: 15),
                        YearLevel = c.Int(nullable: false),
                        ProgrammeId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.StudentId)
                .ForeignKey("dbo.Programmes", t => t.ProgrammeId)
                .Index(t => t.ProgrammeId);
            
            CreateTable(
                "dbo.Semesters",
                c => new
                    {
                        SemesterId = c.Int(nullable: false, identity: true),
                        SemesterName = c.String(nullable: false, maxLength: 20),
                    })
                .PrimaryKey(t => t.SemesterId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Attendances", "StudentId", "dbo.Students");
            DropForeignKey("dbo.Attendances", "SemesterId", "dbo.Semesters");
            DropForeignKey("dbo.Attendances", "ModuleId", "dbo.Modules");
            DropForeignKey("dbo.Modules", "LecturerId", "dbo.Lecturers");
            DropForeignKey("dbo.Students", "ProgrammeId", "dbo.Programmes");
            DropForeignKey("dbo.Modules", "ProgrammeId", "dbo.Programmes");
            DropForeignKey("dbo.Programmes", "DepartmentId", "dbo.Departments");
            DropForeignKey("dbo.Lecturers", "DepartmentId", "dbo.Departments");
            DropForeignKey("dbo.Departments", "FacultyId", "dbo.Faculties");
            DropForeignKey("dbo.Attendances", "AcademicYearId", "dbo.AcademicYears");
            DropIndex("dbo.Students", new[] { "ProgrammeId" });
            DropIndex("dbo.Programmes", new[] { "DepartmentId" });
            DropIndex("dbo.Departments", new[] { "FacultyId" });
            DropIndex("dbo.Lecturers", new[] { "DepartmentId" });
            DropIndex("dbo.Modules", new[] { "LecturerId" });
            DropIndex("dbo.Modules", new[] { "ProgrammeId" });
            DropIndex("dbo.Attendances", new[] { "AcademicYearId" });
            DropIndex("dbo.Attendances", new[] { "SemesterId" });
            DropIndex("dbo.Attendances", new[] { "ModuleId" });
            DropIndex("dbo.Attendances", new[] { "StudentId" });
            DropTable("dbo.Semesters");
            DropTable("dbo.Students");
            DropTable("dbo.Programmes");
            DropTable("dbo.Faculties");
            DropTable("dbo.Departments");
            DropTable("dbo.Lecturers");
            DropTable("dbo.Modules");
            DropTable("dbo.Attendances");
            DropTable("dbo.Accounts");
            DropTable("dbo.AcademicYears");
        }
    }
}
