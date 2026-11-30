using System;

namespace ABCEnrollmentSystem
{
    internal static class Session
    {
        public static int UserId { get; private set; }
        public static string Username { get; private set; }
        public static string Role { get; private set; }
        public static string TeacherId { get; private set; }

        public static string CurrentUser { get { return Username; } }

        public static bool IsLoggedIn { get { return !string.IsNullOrEmpty(Username); } }
        public static bool IsAdmin { get { return IsLoggedIn && Role == "ADMIN"; } }
        public static bool IsTeacher { get { return IsLoggedIn && Role == "TEACHER"; } }

        public static void Start(int userId, string username, string role, string teacherId)
        {
            UserId = userId;
            Username = username;
            Role = role;
            TeacherId = teacherId;
        }

        public static void Clear()
        {
            UserId = 0;
            Username = Role = TeacherId = null;
        }

        public static void RequireLogin()
        {
            if (!IsLoggedIn)
                throw new UnauthorizedAccessException("Please log in first.");
        }

        public static void RequireAdmin()
        {
            RequireLogin();
            if (!IsAdmin)
                throw new UnauthorizedAccessException("Administrator access is required.");
        }
    }
}