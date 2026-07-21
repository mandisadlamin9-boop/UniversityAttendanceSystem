using System.Web.Mvc;
using UniversityAttendanceSystem.Data;
using UniversityAttendanceSystem.Models;

namespace UniversityAttendanceSystem.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            return View();
        }
    }
}