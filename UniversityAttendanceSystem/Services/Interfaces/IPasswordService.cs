using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace UniversityAttendanceSystem.Services.Interfaces
{
    public interface IPasswordService
    {
        string HashPassword(string password);
        bool VerifyPassword(string password, string passwordHash);
    }
}