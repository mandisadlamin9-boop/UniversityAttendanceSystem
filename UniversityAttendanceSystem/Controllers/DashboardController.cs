using System.Web.Mvc;

namespace UniversityAttendanceSystem.Controllers
{
    public class DashboardController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
    }
}