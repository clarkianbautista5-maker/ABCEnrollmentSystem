using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ABCEnrollmentSystem
{
    internal class TeacherRepository : IRepository<Teacher>
    {
        private static string MyId()
        {
            Session.RequireLogin();
            if (!Session.IsTeacher || string.IsNullOrEmpty(Session.TeacherId))
                throw new UnauthorizedAccessException("Teacher access required.");
            return Session.TeacherId;
        }

        public List<Teacher> GetAll() //1
        {
            Session.RequireLogin();

            if (Session.IsAdmin)
                return ToList(Database.GetTable("SELECT * FROM Teachers WHERE IsArchived = 0 ORDER BY LastName, FirstName", null));


            return ToList(Database.GetTable("SELECT * FROM Teachers WHERE TeacherId=@k AND IsArchived = 0", MyId()));
        }

        public Teacher GetByID(string id) //2
        {
            Session.RequireLogin();


            if (!Session.IsAdmin && id != MyId())
                return null;

            List<Teacher> list = ToList(Database.GetTable("SELECT * FROM Teachers WHERE TeacherId=@k AND IsArchived = 0", id));
            if (list.Count == 0)
            {
                return null;
            }
            return list[0];
        }

        public List<Teacher> Search(string keyword) //3
        {
            Session.RequireLogin();

            if (Session.IsAdmin)
            {
                string sql =
                    "SELECT * FROM (SELECT * FROM Teachers WHERE IsArchived = 0) AS Teachers WHERE " +
                    "TeacherId LIKE @k OR FirstName LIKE @k OR MiddleName LIKE @k OR LastName LIKE @k " +
                    "OR (FirstName + ' ' + LastName) LIKE @k " +
                    "OR (FirstName + ' ' + MiddleName + ' ' + LastName) LIKE @k " +
                    "OR (LastName + ', ' + FirstName) LIKE @k " +
                    "ORDER BY LastName, FirstName";
                return ToList(Database.GetTable(sql, "%" + keyword + "%"));
            }
            string key = (keyword ?? "").Trim();
            List<Teacher> mine = GetAll();
            mine.RemoveAll(t => key.Length > 0 && !Matches(t, key));
            return mine;
        }

        public void Add(Teacher t)
        {
            Session.RequireAdmin();

            string sql =
                "INSERT INTO Teachers (TeacherId, FirstName, MiddleName, LastName) " +
                "VALUES (@TeacherId, @FirstName, @MiddleName, @LastName)";
            if (Exists(t.TeacherId))
            {
                throw new DuplicateRecordException($"Teacher ID {t.TeacherId} already exists.");
            }
            Database.Execute(sql, ToValues(t));
        }
        public void AddWithAccount(Teacher t, string username, string password)
        {
            Session.RequireAdmin();

            Add(t);
            try
            {
                UserRepository.CreateTeacherAccount(t.TeacherId, username, password);
            }
            catch
            {

                Dictionary<string, object> v = new Dictionary<string, object>();
                v["@id"] = t.TeacherId;
                Database.Execute("DELETE FROM Teachers WHERE TeacherId=@id", v);
                throw;
            }
        }

        public void Update(Teacher t)
        {
            Session.RequireLogin();
            if (!Session.IsAdmin && t.TeacherId != MyId())
                throw new UnauthorizedAccessException("You can only edit your own profile.");

            string sql =
                "UPDATE Teachers SET FirstName=@FirstName, MiddleName=@MiddleName, LastName=@LastName " +
                "WHERE TeacherId=@TeacherId AND IsArchived = 0";
            int rows = Database.Execute(sql, ToValues(t));
            if (rows == 0)
            {
                throw new RecordNotFoundException($"Teacher ID {t.TeacherId} not found.");
            }
        }

        public void Delete(string id)
        {
            Session.RequireAdmin();

            Dictionary<string, object> values = new Dictionary<string, object>();
            values["@id"] = id;
            int rows = Database.Execute("UPDATE Teachers SET IsArchived = 1 WHERE TeacherId=@id AND IsArchived = 0", values);
            if (rows == 0)
            {
                throw new RecordNotFoundException($"Teacher ID {id} not found.");
            }
        }

  
        private static bool Exists(string id)
        {
            return Database.GetTable("SELECT 1 FROM Teachers WHERE TeacherId=@k", id).Rows.Count > 0;
        }

        private static bool Matches(Teacher t, string key)
        {
            string all = t.TeacherId + " " + t.FirstName + " " + t.MiddleName + " " + t.LastName;
            return all.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private Dictionary<string, object> ToValues(Teacher t)
        {
            Dictionary<string, object> values = new Dictionary<string, object>();
            values["@TeacherId"] = t.TeacherId;
            values["@FirstName"] = t.FirstName;
            values["@MiddleName"] = t.MiddleName;
            values["@LastName"] = t.LastName;
            return values;
        }

        private List<Teacher> ToList(System.Data.DataTable table)
        {
            List<Teacher> list = new List<Teacher>();
            foreach (System.Data.DataRow row in table.Rows)
            {
                Teacher t = new Teacher
                {
                    TeacherId = row["TeacherId"].ToString(),
                    FirstName = row["FirstName"].ToString(),
                    MiddleName = row["MiddleName"].ToString(),
                    LastName = row["LastName"].ToString()
                };
                list.Add(t);
            }
            return list;
        }
    }

    // data ng Dashboard at Reports para sa naka-login na teacher
    internal static class TeacherViewRepository
    {
        private static string MyId()
        {
            Session.RequireLogin();
            if (!Session.IsTeacher || string.IsNullOrEmpty(Session.TeacherId))
                throw new UnauthorizedAccessException("Teacher access required.");
            return Session.TeacherId;
        }

        private static int Count(string sql)
        {
            return Convert.ToInt32(Database.GetTable(sql, MyId()).Rows[0][0]);
        }

        public static int CountStudents()
        {
            return Count("SELECT COUNT(DISTINCT e.StudentId) FROM Enrollments e " +
                         "INNER JOIN Subjects s ON s.SubjectCode = e.SubjectCode " +
                         "INNER JOIN Students st ON st.StudentId = e.StudentId " +
                         "WHERE s.TeacherId = @k AND s.IsArchived = 0 AND st.IsArchived = 0");
        }

        public static int CountSubjects()
        {
            return Count("SELECT COUNT(*) FROM Subjects WHERE TeacherId = @k AND IsArchived = 0");
        }

        public static int CountSections()
        {
            return Count("SELECT COUNT(DISTINCT e.SectionCode) FROM Enrollments e " +
                         "INNER JOIN Subjects s ON s.SubjectCode = e.SubjectCode " +
                         "INNER JOIN Sections sec ON sec.SectionCode = e.SectionCode " +
                         "WHERE s.TeacherId = @k AND s.IsArchived = 0 AND sec.IsArchived = 0");
        }

        public static DataTable GetGenderCounts()
        {
            string sql =
                "SELECT ISNULL(NULLIF(st.Gender, ''), 'Not set') AS Gender, COUNT(*) AS Total " +
                "FROM Students st WHERE st.IsArchived = 0 AND st.StudentId IN (" +
                "SELECT e.StudentId FROM Enrollments e " +
                "INNER JOIN Subjects s ON s.SubjectCode = e.SubjectCode " +
                "WHERE s.TeacherId = @k AND s.IsArchived = 0) " +
                "GROUP BY ISNULL(NULLIF(st.Gender, ''), 'Not set')";
            return Database.GetTable(sql, MyId());
        }

        public static DataTable GetEnrollmentsPerSubject()
        {
            string sql =
                "SELECT s.SubjectName, COUNT(e.EnrollmentId) AS Total FROM Subjects s " +
                "LEFT JOIN Enrollments e ON e.SubjectCode = s.SubjectCode " +
                "AND e.StudentId IN (SELECT StudentId FROM Students WHERE IsArchived = 0) " +
                "WHERE s.TeacherId = @k AND s.IsArchived = 0 " +
                "GROUP BY s.SubjectCode, s.SubjectName ORDER BY s.SubjectName";
            return Database.GetTable(sql, MyId());
        }

        public static DataTable GetActivityLast7Days()
        {
            MyId();
            DataTable logs = Database.GetTable(
                "SELECT LogDate FROM ActivityLogs WHERE Username = @k " +
                "AND LogDate >= DATEADD(DAY, -6, CAST(GETDATE() AS DATE))", Session.Username);

            DataTable result = new DataTable();
            result.Columns.Add("Day", typeof(DateTime));
            result.Columns.Add("Total", typeof(int));

            for (int i = 6; i >= 0; i--)
            {
                DateTime day = DateTime.Today.AddDays(-i);
                int total = 0;
                foreach (DataRow row in logs.Rows)
                {
                    if (Convert.ToDateTime(row["LogDate"]).Date == day)
                        total++;
                }
                result.Rows.Add(day, total);
            }
            return result;
        }

        public static DataTable GetRecentActivity()
        {
            MyId();
            return Database.GetTable(
                "SELECT TOP 10 LogDate, Username, [Action], Module, Details FROM ActivityLogs " +
                "WHERE Username = @k ORDER BY LogDate DESC", Session.Username);
        }

        public static DataTable GetClassListPerSection(string schoolYear)
        {
            string sql =
                "SELECT sec.SectionName AS GroupName, st.LastName + ', ' + st.FirstName AS Item, " +
                "st.StudentId, e.SchoolYear FROM Enrollments e " +
                "INNER JOIN Subjects s ON s.SubjectCode = e.SubjectCode " +
                "INNER JOIN Students st ON st.StudentId = e.StudentId " +
                "INNER JOIN Sections sec ON sec.SectionCode = e.SectionCode " +
                "WHERE s.TeacherId = @k AND s.IsArchived = 0 AND st.IsArchived = 0 AND sec.IsArchived = 0 " +
                "ORDER BY sec.SectionName, st.LastName, st.FirstName";
            return ToReport(Database.GetTable(sql, MyId()), schoolYear);
        }

        public static DataTable GetClassListPerSubject(string schoolYear)
        {
            string sql =
                "SELECT s.SubjectName AS GroupName, st.LastName + ', ' + st.FirstName AS Item, " +
                "st.StudentId, e.SchoolYear FROM Enrollments e " +
                "INNER JOIN Subjects s ON s.SubjectCode = e.SubjectCode " +
                "INNER JOIN Students st ON st.StudentId = e.StudentId " +
                "WHERE s.TeacherId = @k AND s.IsArchived = 0 AND st.IsArchived = 0 " +
                "ORDER BY s.SubjectName, st.LastName, st.FirstName";
            return ToReport(Database.GetTable(sql, MyId()), schoolYear);
        }

        public static DataTable GetMySubjects()
        {
            string sql =
                "SELECT t.LastName + ', ' + t.FirstName AS GroupName, s.SubjectName AS Item " +
                "FROM Subjects s INNER JOIN Teachers t ON t.TeacherId = s.TeacherId " +
                "WHERE s.TeacherId = @k AND s.IsArchived = 0 ORDER BY s.SubjectName";
            return Database.GetTable(sql, MyId());
        }

        private static DataTable ToReport(DataTable source, string schoolYear)
        {
            string year = (schoolYear ?? "").Trim();
            HashSet<string> added = new HashSet<string>();

            DataTable result = new DataTable();
            result.Columns.Add("GroupName", typeof(string));
            result.Columns.Add("Item", typeof(string));

            foreach (DataRow row in source.Rows)
            {
                if (year.Length > 0 && row["SchoolYear"].ToString() != year)
                    continue;

                if (added.Add(row["GroupName"] + "|" + row["StudentId"]))
                    result.Rows.Add(row["GroupName"].ToString(), row["Item"].ToString());
            }
            return result;
        }
    }
}