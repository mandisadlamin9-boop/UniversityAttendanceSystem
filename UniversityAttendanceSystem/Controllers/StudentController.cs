using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;
using UniversityAttendanceSystem.Data;
using UniversityAttendanceSystem.Models;

namespace UniversityAttendanceSystem.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();


        public ActionResult Index()
        {
            var students = db.Students
                             .Include(s => s.Account)
                             .Include(s => s.Programme);

            return View(students.ToList());
        }
        // GET: Student/Create
        public ActionResult Create()
        {
            ViewBag.ProgrammeId = new SelectList(
                db.Programmes,
                "ProgrammeId",
                "ProgrammeName");

            return View();
        }
    }
}