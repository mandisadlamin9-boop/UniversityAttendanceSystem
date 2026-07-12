using System.Web;
using UniversityAttendanceSystem.Services.Interfaces;

namespace UniversityAttendanceSystem.Services.Implementations
{
    public class AuthenticationService : IAuthenticationService
    {
        public bool Login(string usernameOrEmail, string password)
        {
            // Will be implemented when we connect to the database.
            throw new System.NotImplementedException();
        }

        public void Logout()
        {
            HttpContext.Current.Session.Clear();
            HttpContext.Current.Session.Abandon();
        }

        public bool IsAuthenticated()
        {
            return HttpContext.Current.Session["AccountId"] != null;
        }

        public int? GetCurrentAccountId()
        {
            return HttpContext.Current.Session["AccountId"] as int?;
        }
    }
}