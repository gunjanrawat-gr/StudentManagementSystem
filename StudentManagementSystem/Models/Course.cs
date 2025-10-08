using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentManagementSystem.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        public int DeptId { get; set; }
        public string Name { get; set; }
    }
}