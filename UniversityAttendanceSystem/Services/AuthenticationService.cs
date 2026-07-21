using System;
using System.Linq;
using System.Web;
using System.Web.Security;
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


                // =========================================
                // SESSION AUTHENTICATION DATA
                // =========================================

                HttpContext.Current.Session["AccountId"] =
                    account.AccountId;

                HttpContext.Current.Session["Email"] =
                    account.Email;

                HttpContext.Current.Session["Role"] =
                    account.Role.ToString();


                // =========================================
                // FORMS AUTHENTICATION
                // Required by [Authorize]
                // =========================================

                FormsAuthentication.SetAuthCookie(
                    account.AccountId.ToString(),
                    false
                );


                return true;
            }
        }


        public void Logout()
        {
            // Remove Forms Authentication cookie
            FormsAuthentication.SignOut();


            // Remove session data
            HttpContext.Current.Session.Clear();

            HttpContext.Current.Session.Abandon();
        }


        public bool IsAuthenticated()
        {
            return
                HttpContext.Current.User != null &&
                HttpContext.Current.User.Identity != null &&
                HttpContext.Current.User.Identity.IsAuthenticated;
        }


        public int? GetCurrentAccountId()
        {
            if (!IsAuthenticated())
            {
                return null;
            }


            int accountId;


            if (int.TryParse(
                HttpContext.Current.User.Identity.Name,
                out accountId))
            {
                return accountId;
            }


            return null;
        }
    }
}