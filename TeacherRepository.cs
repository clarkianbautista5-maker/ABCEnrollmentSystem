using System;
using System.Collections.Generic;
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
                return ToList(Database.GetTable("SELECT * FROM Teachers ORDER BY LastName, FirstName", null));

            //sariling record ng teacher lang ang makikita.
            return ToList(Database.GetTable("SELECT * FROM Teachers WHERE TeacherId=@k", MyId()));
        }

        public Teacher GetByID(string id) //2
        {
            Session.RequireLogin();

            // kapag admin, kahit sino. Kapag teacher, sarili lang. 
            if (!Session.IsAdmin && id != MyId())
                return null;

            List<Teacher> list = ToList(Database.GetTable("SELECT * FROM Teachers WHERE TeacherId=@k", id));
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
                    "SELECT * FROM Teachers WHERE " +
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
            if (GetByID(t.TeacherId) != null)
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
                "WHERE TeacherId=@TeacherId";
            int rows = Database.Execute(sql, ToValues(t));
            if (rows == 0)
            {
                throw new RecordNotFoundException($"Teacher ID {t.TeacherId} not found.");
            }
        }

        public void Delete(string id)
        {
            Session.RequireAdmin();
            Dictionary<string, object> acct = new Dictionary<string, object>();
            acct["@id"] = id;
            Database.Execute("DELETE FROM Users WHERE TeacherId=@id AND Role='TEACHER'", acct);

            Dictionary<string, object> values = new Dictionary<string, object>();
            values["@id"] = id;
            int rows = Database.Execute("DELETE FROM Teachers WHERE TeacherId=@id", values);
            if (rows == 0)
            {
                throw new RecordNotFoundException($"Teacher ID {id} not found.");
            }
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
}