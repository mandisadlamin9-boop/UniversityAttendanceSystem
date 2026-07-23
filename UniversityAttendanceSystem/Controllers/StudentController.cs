using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using UniversityAttendanceSystem.Data;
using UniversityAttendanceSystem.Models;

namespace UniversityAttendanceSystem.Controllers
{
    [Authorize]
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext db =
            new ApplicationDbContext();


        // =====================================================
        // GET: Student
        // =====================================================

        public ActionResult Index()
        {
            var students = db.Students
                .Include(s => s.Programme)
                .ToList();

            return View(students);
        }


        // =====================================================
        // GET: Student/Create
        // =====================================================

        public ActionResult Create()
        {
            LoadProgrammes();

            return View();
        }


        // =====================================================
        // POST: Student/Create
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                db.Students.Add(student);

                db.SaveChanges();

                return RedirectToAction("Index");
            }


            // If validation fails,
            // reload the programme dropdown.

            LoadProgrammes(student.ProgrammeId);

            return View(student);
        }


        // =====================================================
        // LOAD PROGRAMMES
        // =====================================================

        private void LoadProgrammes(int? selectedProgramme = null)
        {
            ViewBag.ProgrammeId = new SelectList(
                db.Programmes
                    .OrderBy(p => p.ProgrammeName)
                    .ToList(),
                "ProgrammeId",
                "ProgrammeName",
                selectedProgramme
            );
        }


        // =====================================================
        // DISPOSE
        // =====================================================

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}