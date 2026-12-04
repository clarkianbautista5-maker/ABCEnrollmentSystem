using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ABCEnrollmentSystem
{
    internal class StudentRepository : IRepository<Student>
    {
        private static string MyId()
        {
            Session.RequireLogin();
            if (!Session.IsTeacher || string.IsNullOrEmpty(Session.TeacherId))
                throw new UnauthorizedAccessException("Teacher access required.");
            return Session.TeacherId;
        }

        public List<Student> GetAll() //1
        {
            Session.RequireLogin();

            if (Session.IsAdmin)
                return ToList(Database.GetTable("SELECT * FROM Students WHERE IsArchived = 0 ORDER BY LastName, FirstName", null));

            string sql =
                "SELECT * FROM Students WHERE IsArchived = 0 AND StudentId IN (" +
                "SELECT e.StudentID FROM Enrollments e " +
                "INNER JOIN Subjects s ON e.SubjectCode = s.SubjectCode " +
                "WHERE s.TeacherId=@k) ORDER BY LastName, FirstName";
            return ToList(Database.GetTable(sql, MyId()));
        }

        public DataTable GetMyStudentsWithClass(string keyword)
        {
            string sql =
                "SELECT st.StudentId AS [Student ID], " +
                "st.LastName + ', ' + st.FirstName AS [Name], " +
                "sub.SubjectName AS [Subject], " +
                "sec.SectionName AS [Section] " +
                "FROM Enrollments e " +
                "INNER JOIN Students st ON st.StudentId = e.StudentId " +
                "INNER JOIN Subjects sub ON sub.SubjectCode = e.SubjectCode " +
                "INNER JOIN Sections sec ON sec.SectionCode = e.SectionCode " +
                "WHERE sub.TeacherId = @k AND st.IsArchived = 0 AND sub.IsArchived = 0 AND sec.IsArchived = 0 " +
                "ORDER BY sec.SectionName, st.LastName, st.FirstName, sub.SubjectName";

            DataTable all = Database.GetTable(sql, MyId());

            string key = (keyword ?? "").Trim();
            if (key.Length == 0)
                return all;

            DataTable result = all.Clone();
            foreach (DataRow row in all.Rows)
            {
                string text = row["Student ID"] + " " + row["Name"];
                if (text.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0)
                    result.ImportRow(row);
            }
            return result;
        }

        public Student GetByID(string id) //2
        {
            Session.RequireLogin();

            if (Session.IsAdmin)
            {
                List<Student> list = ToList(Database.GetTable("SELECT * FROM Students WHERE StudentID=@k AND IsArchived = 0", id));
                return list.Count == 0 ? null : list[0];
            }

            foreach (Student s in GetAll())
            {
                if (s.StudentId == id)
                    return s;
            }
            return null;
        }

        public List<Student> Search(string keyword) //3
        {
            Session.RequireLogin();

            if (Session.IsAdmin)
            {
                string sql =
                    "SELECT * FROM (SELECT * FROM Students WHERE IsArchived = 0) AS Students WHERE " +
                    "StudentId LIKE @k OR FirstName LIKE @k OR MiddleName LIKE @k OR LastName LIKE @k " +
                    "OR (FirstName + ' ' + LastName) LIKE @k " +
                    "OR (FirstName + ' ' + MiddleName + ' ' + LastName) LIKE @k " +
                    "OR (LastName + ', ' + FirstName) LIKE @k " +
                    "ORDER BY LastName, FirstName";
                return ToList(Database.GetTable(sql, "%" + keyword + "%"));
            }

            string key = (keyword ?? "").Trim();
            List<Student> mine = GetAll();
            mine.RemoveAll(s => key.Length > 0 && !Matches(s, key));
            return mine;
        }

        public void Add(Student s)
        {
            Session.RequireAdmin();

            string sql =
                "INSERT INTO Students (StudentId, FirstName, MiddleName, LastName, HouseNo, Street, " +
                "Municipality, Province, ZipCode, DateOfBirth, Gender, Mobile, Landline, Email, " +
                "GuardianName, GuardianAddress, GuardianMobile, GuardianLandline) " +
                "VALUES (@StudentId, @FirstName, @MiddleName, @LastName, @HouseNo, @Street, " +
                "@Municipality, @Province, @ZipCode, @DateOfBirth, @Gender, @Mobile, @Landline, @Email, " +
                "@GuardianName, @GuardianAddress, @GuardianMobile, @GuardianLandline)";

            if (Exists(s.StudentId))
            {
                throw new DuplicateRecordException($"Student ID {s.StudentId} already exists.");
            }
            Database.Execute(sql, ToValues(s));
        }

        public void Update(Student s)
        {
            Session.RequireAdmin();

            string sql =
                "UPDATE Students SET FirstName=@FirstName, MiddleName=@MiddleName, LastName=@LastName, " +
                "HouseNo=@HouseNo, Street=@Street, Municipality=@Municipality, Province=@Province, " +
                "ZipCode=@ZipCode, DateOfBirth=@DateOfBirth, Gender=@Gender, Mobile=@Mobile, " +
                "Landline=@Landline, Email=@Email, GuardianName=@GuardianName, GuardianAddress=@GuardianAddress, " +
                "GuardianMobile=@GuardianMobile, GuardianLandline=@GuardianLandline WHERE StudentId=@StudentId AND IsArchived = 0";

            int rows = Database.Execute(sql, ToValues(s));
            if (rows == 0)
            {
                throw new RecordNotFoundException($"Student ID {s.StudentId} not found.");
            }
        }

        public void Delete(string id)
        {
            Session.RequireAdmin();

            Dictionary<string, object> values = new Dictionary<string, object>();
            values["@id"] = id;

            int rows = Database.Execute("UPDATE Students SET IsArchived = 1 WHERE StudentId=@id AND IsArchived = 0", values);
            if (rows == 0)
            {
                throw new RecordNotFoundException($"Student ID {id} not found.");
            }
        }

        private static bool Exists(string id)
        {
            return Database.GetTable("SELECT 1 FROM Students WHERE StudentId=@k", id).Rows.Count > 0;
        }

        private static bool Matches(Student s, string key)
        {
            string all = s.StudentId + " " + s.FirstName + " " + s.MiddleName + " " + s.LastName;
            return all.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private Dictionary<string, object> ToValues(Student s)
        {
            Dictionary<string, object> values = new Dictionary<string, object>();
            values["@StudentId"] = s.StudentId;
            values["@FirstName"] = s.FirstName;
            values["@MiddleName"] = s.MiddleName;
            values["@LastName"] = s.LastName;
            values["@HouseNo"] = s.HouseNo;
            values["@Street"] = s.Street;
            values["@Municipality"] = s.Municipality;
            values["@Province"] = s.Province;
            values["@ZipCode"] = s.ZipCode;
            values["@DateOfBirth"] = s.DateOfBirth;
            values["@Gender"] = s.Gender;
            values["@Mobile"] = s.Mobile;
            values["@Landline"] = s.Landline;
            values["@Email"] = s.Email;
            values["@GuardianName"] = s.GuardianName;
            values["@GuardianAddress"] = s.GuardianAddress;
            values["@GuardianMobile"] = s.GuardianMobile;
            values["@GuardianLandline"] = s.GuardianLandline;
            return values;
        }

        private List<Student> ToList(DataTable table)
        {
            List<Student> list = new List<Student>();
            foreach (DataRow row in table.Rows)
            {
                Student s = new Student();
                s.StudentId = row["StudentId"].ToString();
                s.FirstName = row["FirstName"].ToString();
                s.MiddleName = row["MiddleName"].ToString();
                s.LastName = row["LastName"].ToString();
                s.HouseNo = row["HouseNo"].ToString();
                s.Street = row["Street"].ToString();
                s.Municipality = row["Municipality"].ToString();
                s.Province = row["Province"].ToString();
                s.ZipCode = row["ZipCode"].ToString();
                s.DateOfBirth = Convert.ToDateTime(row["DateOfBirth"]);
                s.Gender = row["Gender"].ToString();
                s.Mobile = row["Mobile"].ToString();
                s.Landline = row["Landline"].ToString();
                s.Email = row["Email"].ToString();
                s.GuardianName = row["GuardianName"].ToString();
                s.GuardianAddress = row["GuardianAddress"].ToString();
                s.GuardianMobile = row["GuardianMobile"].ToString();
                s.GuardianLandline = row["GuardianLandline"].ToString();
                list.Add(s);
            }
            return list;
        }
    }
}