using System.Web.Mvc;
using UniversityAttendanceSystem.Services.Implementations;
using UniversityAttendanceSystem.Services.Interfaces;
using UniversityAttendanceSystem.ViewModels;

namespace UniversityAttendanceSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthenticationService _authenticationService;

        public AccountController()
        {
            _authenticationService = new AuthenticationService();
        }

        [HttpGet]
        public ActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool isAuthenticated = _authenticationService.Login(model.UsernameOrEmail, model.Password);

            if (!isAuthenticated)
            {
                ModelState.AddModelError("", "Invalid username/email or password.");
                return View(model);
            }

            return RedirectToAction("Dashboard");
        }
    }
}