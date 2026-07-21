using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using UniversityAttendanceSystem.Data;
using UniversityAttendanceSystem.Utilities.Enums;
using UniversityAttendanceSystem.ViewModels;

namespace UniversityAttendanceSystem.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController()
        {
            _context = new ApplicationDbContext();
        }


        // GET: Dashboard
        public ActionResult Index()
        {
            var totalStudents =
                _context.Students.Count();


            var activeLecturers =
                _context.Lecturers.Count();


            var activeModules =
                _context.Modules.Count();


            var totalAttendanceRecords =
                _context.Attendances.Count();


            var presentAttendanceRecords =
                _context.Attendances.Count(a =>
                    a.Status == AttendanceStatus.Present
                );


            double attendanceRate = 0;


            if (totalAttendanceRecords > 0)
            {
                attendanceRate =
                    (double)presentAttendanceRecords /
                    totalAttendanceRecords *
                    100;
            }


            var recentAttendance =
                _context.Attendances
                    .Include(a => a.Student)
                    .Include(a => a.Module)
                    .OrderByDescending(a => a.AttendanceDate)
                    .Take(5)
                    .ToList();


            var model = new DashboardViewModel
            {
                TotalStudents = totalStudents,

                ActiveLecturers = activeLecturers,

                ActiveModules = activeModules,

                AttendanceRate = attendanceRate,

                RecentAttendance = recentAttendance
            };


            return View(model);
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}