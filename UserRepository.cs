using System;
using System.Collections.Generic;
using System.Data;

namespace ABCEnrollmentSystem
{
    internal static class UserRepository
    {
        public static void UpgradePassword(int userId, string plainPassword)
        {
            Dictionary<string, object> v = new Dictionary<string, object>();
            v["@p"] = PasswordHasher.Hash(plainPassword);
            v["@id"] = userId;
            Database.Execute(
                "UPDATE Users SET Password=@p WHERE UserId=@id AND Password NOT LIKE 'PBKDF2$%'", v);
        }
        public static void CreateTeacherAccount(string teacherId, string username, string password)
        {
            Session.RequireAdmin();

            if (string.IsNullOrWhiteSpace(teacherId) || string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrEmpty(password))
                throw new ArgumentException("Teacher, username, and password are required.");

            if (password.Length < 8)
                throw new ArgumentException("Password must be at least 8 characters.");

            username = username.Trim();

            if (Database.GetTable("SELECT 1 FROM Users WHERE Username=@k", username).Rows.Count > 0)
                throw new DuplicateRecordException($"Username {username} already exists.");

            Dictionary<string, object> v = new Dictionary<string, object>();
            v["@u"] = username;
            v["@p"] = PasswordHasher.Hash(password);
            v["@t"] = teacherId;
            Database.Execute(
                "INSERT INTO Users (Username, Password, Role, TeacherId) VALUES (@u, @p, 'TEACHER', @t)", v);
        }
        public static void ResetTeacherPassword(string teacherId, string newPassword)
        {
            Session.RequireAdmin();

            if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 8)
                throw new ArgumentException("Password must be at least 8 characters.");

            Dictionary<string, object> v = new Dictionary<string, object>();
            v["@p"] = PasswordHasher.Hash(newPassword);
            v["@t"] = teacherId;
            int rows = Database.Execute(
                "UPDATE Users SET Password=@p WHERE TeacherId=@t AND Role='TEACHER'", v);

            if (rows == 0)
                throw new RecordNotFoundException($"No account found for teacher {teacherId}.");
        }

        public static string GetUsernameByTeacher(string teacherId)
        {
            Session.RequireAdmin();

            DataTable t = Database.GetTable(
                "SELECT Username FROM Users WHERE TeacherId=@k AND Role='TEACHER'", teacherId);

            return t.Rows.Count == 0 ? null : t.Rows[0]["Username"].ToString();
        }
    }
}