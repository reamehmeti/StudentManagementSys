using Microsoft.AspNet.Identity;
using StudentManagementSys.Models;
using StudentManagementSys.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace StudentManagementSys.Controllers
{
    public class HomeController : Controller
    {
        ApplicationDbContext db = new ApplicationDbContext();
        TeacherServices tservices = new TeacherServices();
        StudentServices services = new StudentServices();
        GradeServices gservices = new GradeServices();
        CourseServices cservices = new CourseServices();

        [Authorize]
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "None")]
        public ActionResult Index()
        {
            if (User.IsInRole("Admin") || User.IsInRole("Superadmin"))
            {
                return RedirectToAction("Dashboard", "Home");
            }
            if (User.IsInRole("Teacher"))
            {
                return RedirectToAction("TeacherProfile", "Home");
            }
            if (User.IsInRole("Student"))
            {
                return RedirectToAction("StudentProfile", "Home");
            }
            return View();
        }

        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "None")]
        [CustomAuthorize(Roles = "Admin,Superadmin")]
        public ActionResult Dashboard()
        {
            if (User.IsInRole("Admin")) { TempData["Message"] = ""; }
            string id = User.Identity.GetUserId();
            ApplicationUser user = db.Users.Where(x => x.Id == id).FirstOrDefault();
            ViewBag.UserCount = db.Users.Count();
            ViewBag.StudentCount = services.GetStudentTotal();
            ViewBag.TeacherCount = tservices.GetTeacherTotal();
            ViewBag.CourseCount = cservices.GetCourseTotal();
            return View(user);
        }

        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "None")]
        [CustomAuthorize(Roles = "Teacher")]
        public ActionResult TeacherProfile()
        {
            string id = User.Identity.GetUserId();
            ViewBag.CurrentUser = db.Users.Where(x => x.Id == id).FirstOrDefault();
            Teacher obj = new Teacher();
            foreach (DataRow dt in tservices.GetTeacherByUserId(User.Identity.GetUserId()).Tables[0].Rows)
            {
                obj.TeacherId = dt["TeacherID"].ToString();
                obj.UserId = dt["UserID"].ToString();
                obj.FirstName = dt["FirstName"].ToString();
                obj.LastName = dt["LastName"].ToString();
                obj.Gender = dt["Gender"].ToString();
                obj.Birthdate = DateTime.Parse(dt["Birthdate"].ToString());
                obj.JoinDate = DateTime.Parse(dt["JoinDate"].ToString());
                obj.Salary = decimal.Parse(dt["MySalary"].ToString());
                obj.PrivateEmail = dt["PrivateEmail"].ToString();
            }
            return View(obj);
        }

        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "None")]
        [CustomAuthorize(Roles = "Student")]
        public ActionResult StudentProfile()
        {
            string id = User.Identity.GetUserId();
            ViewBag.CurrentUser = db.Users.Where(x => x.Id == id).FirstOrDefault();
            Student obj = new Student();
            foreach (DataRow dt in services.GetStudentByUserId(User.Identity.GetUserId()).Tables[0].Rows)
            {
                obj.StudentId = dt["StudentID"].ToString();
                obj.UserId = dt["UserID"].ToString();
                obj.FirstName = dt["FirstName"].ToString();
                obj.LastName = dt["LastName"].ToString();
                obj.Gender = dt["Gender"].ToString();
                obj.Birthdate = DateTime.Parse(dt["Birthdate"].ToString());
                obj.Address = dt["Address"].ToString();
                obj.EnrollmentDate = DateTime.Parse(dt["EnrollmentDate"].ToString());
                obj.TuitionFee = decimal.Parse(dt["Fee"].ToString());
                obj.PrivateEmail = dt["PrivateEmail"].ToString();
            }
            return View(obj);
        }

        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "None")]
        [CustomAuthorize(Roles = "Student")]
        public ActionResult StudentGrades()
        {
            ViewBag.Data = gservices.GetGradesByStudent(User.Identity.GetUserId()).Tables[0];
            int count = 0;
            double average = 0;
            int ects = 0;
            foreach (DataRow dr in gservices.GetGradesByStudent(User.Identity.GetUserId()).Tables[0].Rows)
            {
                if (dr["Grade"].ToString() != null && dr["Grade"].ToString() != "")
                {
                    average += int.Parse(dr["Grade"].ToString());
                    count++;
                }
                ects += int.Parse(dr["Credits"].ToString());
            }
            if (count > 0) { ViewBag.Average = average / count; }
            ViewBag.Credits = ects;
            return View();
        }
    }
}