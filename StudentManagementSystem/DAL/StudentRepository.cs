using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Configuration;
using StudentManagementSystem.Models;
using System.Linq;
using System.Web;

namespace StudentManagementSystem.DAL
{
    public class StudentRepository
    {
        string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

        public List<Student> GetAll()
        {
            var list = new List<Student>();
            string query = @"
                SELECT s.Rollno, s.FirstName, s.LastName, s.Email, s.Mobile, s.DOB, s.Photo,
                       d.DeptId, d.Name AS DeptName,
                       c.CourseId, c.Name AS CourseName,
                       cl.ClassId, cl.Section AS ClassSection
                FROM Students s
                LEFT JOIN Departments d ON s.DeptId = d.DeptId
                LEFT JOIN Courses c ON s.CourseId = c.CourseId
                LEFT JOIN Classes cl ON s.ClassId = cl.ClassId";
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                con.Open();
                using(var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new Student
                        {
                            Rollno = dr["Rollno"] == DBNull.Value ? 0 : (int)dr["Rollno"],
                            FirstName = dr["FirstName"] == DBNull.Value ? "" : dr["FirstName"].ToString(),
                            LastName = dr["LastName"] == DBNull.Value ? "" : dr["LastName"].ToString(),
                            Email = dr["Email"] == DBNull.Value ? "" : dr["Email"].ToString(),
                            Mobile = dr["Mobile"] == DBNull.Value ? "" : dr["Mobile"].ToString(),
                            DeptId = dr["DeptId"] == DBNull.Value ? 0: (int)dr["DeptId"],
                            CourseId = dr["CourseId"] == DBNull.Value ? 0 : (int)dr["CourseId"],
                            ClassId = dr["ClassId"] == DBNull.Value ? 0 : (int)dr["ClassId"],
                            DeptName = dr["DeptName"] == DBNull.Value ? "" : dr["DeptName"].ToString(),
                            CourseName = dr["CourseName"] == DBNull.Value ? "" : dr["CourseName"].ToString(),
                            ClassSection = dr["ClassSection"] == DBNull.Value ? "" : dr["ClassSection"].ToString(),

                            Photo = dr["Photo"] == DBNull.Value ? "" : dr["Photo"].ToString(),
                            DOB = dr["DOB"] == DBNull.Value ? null : ((DateTime)dr["DOB"]).ToString("yyyy-MM-dd")
                        });
                    }
                }
            }
            return list;
        }

        public List<Department> GetDepartments()
        {
            var list = new List<Department>();
            string query = "SELECT DeptId, Name FROM Departments";
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new Department
                        {
                            DeptId = (int)dr["DeptId"],
                            Name = dr["Name"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public List<Course> GetCourses()
        {
            var list = new List<Course>();
            string query = "SELECT CourseId, DeptId, Name FROM Courses";
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new Course
                        {
                            CourseId = (int)dr["CourseId"],
                            DeptId = (int)dr["DeptId"],
                            Name = dr["Name"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public List<Class> GetClasses()
        {
            var list = new List<Class>();
            string query = "SELECT ClassId, CourseId, Section FROM Classes";
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new Class
                        {
                            ClassId = (int)dr["ClassId"],
                            CourseId = (int)dr["CourseId"],
                            Section = dr["Section"].ToString()
                        });
                    }
                }
            }
            return list;
        }





        public int GetNextRollno()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                string query = @"
            SELECT MIN(t1.Rollno + 1) AS NextRollno
            FROM Students t1
            LEFT JOIN Students t2 ON t1.Rollno + 1 = t2.Rollno 
            WHERE t2.Rollno IS NULL";
                SqlCommand cmd = new SqlCommand(query, con);
                object result = cmd.ExecuteScalar();

                if (result != DBNull.Value && result != null)
                    return Convert.ToInt32(result);

                // Agar table empty hai, ya koi gap nahi hai, max+1 le lo
                SqlCommand cmdMax = new SqlCommand("SELECT ISNULL(MAX(Rollno), 0) + 1 FROM Students", con);
                return Convert.ToInt32(cmdMax.ExecuteScalar());
            }
        }

        public int Create(Student s)
        {
            s.Rollno = GetNextRollno();

            string query = @"INSERT INTO Students
        (Rollno, FirstName, LastName, Email, Mobile, DeptId, CourseId, ClassId, Photo, DOB)
        VALUES (@Rollno,@FirstName,@LastName,@Email,@Mobile,@DeptId,@CourseId,@ClassId,@Photo,@DOB);";
            //SELECT @Rollno;";

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Rollno", s.Rollno);
                cmd.Parameters.AddWithValue("@FirstName", s.FirstName);
                cmd.Parameters.AddWithValue("@LastName", s.LastName);
                cmd.Parameters.AddWithValue("@Email", s.Email);
                cmd.Parameters.AddWithValue("@Mobile", s.Mobile);
                cmd.Parameters.AddWithValue("@DeptId", s.DeptId);
                cmd.Parameters.AddWithValue("@CourseId", s.CourseId);
                cmd.Parameters.AddWithValue("@ClassId", s.ClassId);
                cmd.Parameters.AddWithValue("@Photo", (object)s.Photo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DOB", (object)s.DOB ?? DBNull.Value);
                con.Open();
                cmd.ExecuteNonQuery();
                return s.Rollno;
            }
        }



        public void Update(Student s)
        {
            string query = @"UPDATE Students SET
                FirstName=@FirstName, LastName=@LastName, Email=@Email, Mobile=@Mobile,
                DeptId=@DeptId, CourseId=@CourseId, ClassId=@ClassId,
                Photo=@Photo, DOB=@DOB
                WHERE Rollno=@Rollno";

            using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Rollno", s.Rollno);
                cmd.Parameters.AddWithValue("@FirstName", s.FirstName);
                cmd.Parameters.AddWithValue("@LastName", s.LastName);
                cmd.Parameters.AddWithValue("@Email", s.Email);
                cmd.Parameters.AddWithValue("@Mobile", s.Mobile);
                cmd.Parameters.AddWithValue("@DeptId", s.DeptId);
                cmd.Parameters.AddWithValue("@CourseId", s.CourseId);
                cmd.Parameters.AddWithValue("@ClassId", s.ClassId);
                cmd.Parameters.AddWithValue("@Photo", (object)s.Photo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DOB", (object)s.DOB ?? DBNull.Value);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int rollno)
        {
            using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand("UPDATE Students SET IsDeleted = 1 WHERE Rollno = @rollno", con))
            {
                cmd.Parameters.AddWithValue("@Rollno", rollno);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}