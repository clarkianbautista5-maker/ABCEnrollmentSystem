using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ABCEnrollmentSystem
{
    internal class SubjectRepository : IRepository<Subject>
    {
        private static string MyId()
        {
            Session.RequireLogin();
            if (!Session.IsTeacher || string.IsNullOrEmpty(Session.TeacherId))
                throw new UnauthorizedAccessException("Teacher access required.");
            return Session.TeacherId;
        }
        private List<Subject> AllRaw()
        {
            return ToList(Database.GetTable("SELECT * FROM Subjects ORDER BY SubjectCode", null));
        }

        public List<Subject> GetAll() //1
        {
            Session.RequireLogin();

            if (Session.IsAdmin)
                return AllRaw();

            return ToList(Database.GetTable(
                "SELECT * FROM Subjects WHERE TeacherId=@k ORDER BY SubjectCode", MyId()));
        }

        public Subject GetByID(string id) //2
        {
            Session.RequireLogin();

            List<Subject> list = ToList(Database.GetTable(
                "SELECT * FROM Subjects WHERE SubjectCode = @k", id));
            if (list.Count == 0)
                return null;

            if (!Session.IsAdmin && list[0].TeacherId != MyId())
                return null;

            return list[0];
        }

        public List<Subject> Search(string keyword) //3
        {
            Session.RequireLogin();

            if (Session.IsAdmin)
            {
                string sql = "SELECT * FROM Subjects WHERE SubjectCode LIKE @k OR SubjectName LIKE @k " +
                             "ORDER BY SubjectCode";
                return ToList(Database.GetTable(sql, "%" + keyword + "%"));
            }

            string key = (keyword ?? "").Trim();
            List<Subject> mine = GetAll();
            mine.RemoveAll(s => key.Length > 0 &&
                (s.SubjectCode + " " + s.SubjectName).IndexOf(key, StringComparison.OrdinalIgnoreCase) < 0);
            return mine;
        }

        public void Add(Subject s)
        {
            Session.RequireAdmin();

            string sql = "INSERT INTO Subjects (SubjectCode, SubjectName, Description, Units, TeacherId) " +
                         "VALUES (@SubjectCode, @SubjectName, @Description, @Units, @TeacherId)";

            foreach (Subject existing in AllRaw())
            {
                if (existing.SubjectCode == s.SubjectCode)
                    throw new DuplicateRecordException("Subject code " + s.SubjectCode + " already exists.");
                if (existing.SubjectName.ToLower() == s.SubjectName.ToLower())
                    throw new DuplicateRecordException("Subject name " + s.SubjectName + " already exists.");
            }

            Database.Execute(sql, ToValues(s));
        }

        public void Update(Subject s)
        {
            Session.RequireLogin();

            if (!Session.IsAdmin)
            {
                string me = MyId();
                Subject current = null;
                foreach (Subject x in AllRaw())
                {
                    if (x.SubjectCode == s.SubjectCode) { current = x; break; }
                }
                if (current == null)
                    throw new RecordNotFoundException("Subject code " + s.SubjectCode + " was not found.");
                if (current.TeacherId != me)
                    throw new UnauthorizedAccessException("You can only edit your own subjects.");

                s.TeacherId = me;
            }

            string sql = "UPDATE Subjects SET SubjectName=@SubjectName, Description=@Description, " +
                         "Units=@Units, TeacherId=@TeacherId WHERE SubjectCode=@SubjectCode";

            foreach (Subject existing in AllRaw())
            {
                if (existing.SubjectCode != s.SubjectCode &&
                    existing.SubjectName.ToLower() == s.SubjectName.ToLower())
                {
                    throw new DuplicateRecordException("Subject name " + s.SubjectName + " already exists.");
                }
            }

            int rows = Database.Execute(sql, ToValues(s));
            if (rows == 0)
                throw new RecordNotFoundException("Subject code " + s.SubjectCode + " was not found.");
        }

        public void Delete(string id)
        {
            Session.RequireAdmin();

            Dictionary<string, object> values = new Dictionary<string, object>();
            values["@id"] = id;
            int rows = Database.Execute("DELETE FROM Subjects WHERE SubjectCode = @id", values);
            if (rows == 0)
                throw new RecordNotFoundException("Subject code " + id + " was not found.");
        }

        private Dictionary<string, object> ToValues(Subject s)
        {
            Dictionary<string, object> values = new Dictionary<string, object>();
            values["@SubjectCode"] = s.SubjectCode;
            values["@SubjectName"] = s.SubjectName;
            values["@Description"] = s.Description;
            values["@Units"] = s.Units;
            values["@TeacherId"] = s.TeacherId;
            return values;
        }

        private List<Subject> ToList(DataTable table)
        {
            List<Subject> list = new List<Subject>();
            foreach (DataRow row in table.Rows)
            {
                Subject s = new Subject();
                s.SubjectCode = row["SubjectCode"].ToString();
                s.SubjectName = row["SubjectName"].ToString();
                s.Description = row["Description"].ToString();
                s.Units = Convert.ToInt32(row["Units"]);
                s.TeacherId = row["TeacherId"].ToString();
                list.Add(s);
            }
            return list;
        }
    }
}