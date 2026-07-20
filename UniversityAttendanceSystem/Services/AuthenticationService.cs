using System.Linq;
using System.Web;
using UniversityAttendanceSystem.Data;
using UniversityAttendanceSystem.Services.Interfaces;

namespace UniversityAttendanceSystem.Services.Implementations
{
    public class AuthenticationService : IAuthenticationService
    {
        public bool Login(string usernameOrEmail, string password)
        {
            using (var context = new ApplicationDbContext())
            {
                var account = context.Accounts
                    .FirstOrDefault(a =>
                        a.Email == usernameOrEmail &&
                        a.IsActive);

                if (account == null)
                {
                    return false;
                }

                bool passwordValid =
                    BCrypt.Net.BCrypt.Verify(
                        password,
                        account.PasswordHash
                    );

                if (!passwordValid)
                {
                    return false;
                }

                HttpContext.Current.Session["AccountId"] =
                    account.AccountId;

                HttpContext.Current.Session["Email"] =
                    account.Email;

                HttpContext.Current.Session["Role"] =
                    account.Role.ToString();

                return true;
            }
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