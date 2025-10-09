using System;
using System.Collections.Generic;
using System.IO;

using System.Linq;
using System.Web;
using StudentManagementSystem.DAL;
using StudentManagementSystem.Models;
using System.Web.Mvc;

namespace StudentManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        StudentRepository repo = new StudentRepository();
        // GET: Student
        public ActionResult Index() 
        {
            return View();
        }

        public ActionResult GetAll()
        {
            var students = repo.GetAll(); 
            return Json(students, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDepartments()
        {
            var depts = repo.GetDepartments();
            return Json(depts, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCoursesByDept(int deptId)
        {
            var courses = repo.GetCourses()
                            .Where(c=> c.DeptId == deptId)
                            .Select(c=> new { c.CourseId, c.Name })
                            .ToList();
            return Json(courses, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetClasses()
        {
            var classes = repo.GetClasses();
            return Json(classes, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult Create(Student s, string photo)
        {
            s.Photo = photo;
            var rollno = repo.Create(s);
            return Json(new { success = true, rollno });
        }


        [HttpPost]
        public ActionResult Update(Student s)
        {
            repo.Update(s);
            return Json(new { success = true });
        }

        [HttpPost]
        public ActionResult Delete(int rollno)
        {
            repo.Delete(rollno);
            return Json(new { success = true });
        }

        [HttpPost]
        public ActionResult UploadPhoto()
        {
            if (Request.Files.Count == 0)
                return Json(new { success = false, message = "No file" });

            var file = Request.Files[0];
            var folder = Server.MapPath("~/Content/Uploads");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            var name = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var path = Path.Combine(folder, name);
            file.SaveAs(path);

            var relative = "/Content/Uploads/" + name;
            return Json(new { success = true, path = relative });
        }


    }


}