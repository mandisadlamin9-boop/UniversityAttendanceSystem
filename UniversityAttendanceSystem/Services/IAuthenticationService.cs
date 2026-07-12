
namespace UniversityAttendanceSystem.Services.Interfaces
{
    public interface IAuthenticationService
    {
        bool Login(string usernameOrEmail, string password);

        void Logout();

        bool IsAuthenticated();

        int? GetCurrentAccountId();
    }
}