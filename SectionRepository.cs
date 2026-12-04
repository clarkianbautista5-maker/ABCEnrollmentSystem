using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ABCEnrollmentSystem
{
    internal class SectionRepository : IRepository<Section>
    {
        // sections kung saan may enrollment sa subject ng teacher
        private const string MySections =
            "SectionCode IN (SELECT e.SectionCode FROM Enrollments e " +
            "INNER JOIN Subjects s ON s.SubjectCode = e.SubjectCode WHERE s.TeacherId = @k AND s.IsArchived = 0)";

        private static string MyId()
        {
            Session.RequireLogin();
            if (!Session.IsTeacher || string.IsNullOrEmpty(Session.TeacherId))
                throw new UnauthorizedAccessException("Teacher access required.");
            return Session.TeacherId;
        }

        public List<Section> GetAll() //1
        {
            Session.RequireLogin();

            if (Session.IsAdmin)
                return ToList(Database.GetTable("SELECT * FROM Sections WHERE IsArchived = 0 ORDER BY SectionCode", null));

            return ToList(Database.GetTable(
                "SELECT * FROM Sections WHERE IsArchived = 0 AND " + MySections + " ORDER BY SectionCode", MyId()));
        }

        public Section GetByID(string id) //2
        {
            Session.RequireLogin();

            if (Session.IsAdmin)
            {
                List<Section> list = ToList(Database.GetTable("SELECT * FROM Sections WHERE SectionCode = @k AND IsArchived = 0", id));
                return list.Count == 0 ? null : list[0];
            }

            foreach (Section s in GetAll())
            {
                if (s.SectionCode == id)
                    return s;
            }
            return null;
        }

        public List<Section> Search(string keyword) //3
        {
            Session.RequireLogin();

            if (Session.IsAdmin)
            {
                string sql = "SELECT * FROM Sections WHERE IsArchived = 0 AND (SectionCode LIKE @k OR SectionName LIKE @k) " +
                             "ORDER BY SectionCode";
                return ToList(Database.GetTable(sql, "%" + keyword + "%"));
            }

            string key = (keyword ?? "").Trim();
            List<Section> mine = GetAll();
            mine.RemoveAll(s => key.Length > 0 &&
                (s.SectionCode + " " + s.SectionName).IndexOf(key, StringComparison.OrdinalIgnoreCase) < 0);
            return mine;
        }

        public void Add(Section s)
        {
            Session.RequireAdmin();

            string sql = "INSERT INTO Sections (SectionCode, SectionName, Description) " +
                         "VALUES (@SectionCode, @SectionName, @Description)";
            if (Database.GetTable("SELECT 1 FROM Sections WHERE SectionCode=@k", s.SectionCode).Rows.Count > 0) // kasama ang archived
            {
                throw new DuplicateRecordException("Section code " + s.SectionCode + " already exists.");
            }
            Database.Execute(sql, ToValues(s));
        }

        public void Update(Section s)
        {
            Session.RequireAdmin();

            string sql = "UPDATE Sections SET SectionName=@SectionName, Description=@Description " +
                         "WHERE SectionCode=@SectionCode AND IsArchived = 0";
            int rows = Database.Execute(sql, ToValues(s));
            if (rows == 0)
            {
                throw new RecordNotFoundException("Section code " + s.SectionCode + " was not found.");
            }
        }

        public void Delete(string id)
        {
            Session.RequireAdmin();

            Dictionary<string, object> values = new Dictionary<string, object>();
            values["@id"] = id;
            int rows = Database.Execute("UPDATE Sections SET IsArchived = 1 WHERE SectionCode=@id AND IsArchived = 0", values);
            if (rows == 0)
            {
                throw new RecordNotFoundException("Section code " + id + " was not found.");
            }
        }

        private Dictionary<string, object> ToValues(Section s)
        {
            Dictionary<string, object> values = new Dictionary<string, object>();
            values["@SectionCode"] = s.SectionCode;
            values["@SectionName"] = s.SectionName;
            values["@Description"] = s.Description;
            return values;
        }

        public List<Section> ToList(DataTable table)
        {
            List<Section> list = new List<Section>();
            foreach (DataRow row in table.Rows)
            {
                Section s = new Section();
                s.SectionCode = row["SectionCode"].ToString();
                s.SectionName = row["SectionName"].ToString();
                s.Description = row["Description"].ToString();
                list.Add(s);
            }
            return list;
        }
    }
}