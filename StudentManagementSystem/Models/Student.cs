using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        public int Rollno { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public int DeptId { get; set; }
        public int CourseId { get; set; }
        public int ClassId { get; set; }
        public string Photo{  get; set; }
        public string DOB { get; set; }

        public string DeptName { get; set; }
        public string CourseName { get; set; }
        public string ClassSection { get; set; }
    }
}