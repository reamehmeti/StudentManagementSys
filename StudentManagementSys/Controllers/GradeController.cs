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
    [OutputCache(NoStore = true, Duration = 0, VaryByParam = "None")]
    [CustomAuthorize(Roles = "Teacher")]
    public class GradeController : Controller
    {
        GradeServices services = new GradeServices();
        StudentCourseServices scservices = new StudentCourseServices();
        TeacherCourseServices tcservices = new TeacherCourseServices();

        public ActionResult Courses()
        {
            ViewBag.Courses = tcservices.GetCoursesByTeacher(User.Identity.GetUserId()).Tables[0];
            return View();
        }

        public ActionResult Create(int courseId, int yearId)
        {
            #region
            ViewBag.CourseID = courseId;
            ViewBag.YearID = yearId;
            #endregion

            List<Grade> grades = new List<Grade>();
            foreach (DataRow dt in scservices.GetEnrollments(courseId, yearId).Tables[0].Rows)
            {
                Grade obj = new Grade();
                obj.Student_CourseId = int.Parse(dt["ID"].ToString());
                obj.Student = dt["Enrollment"].ToString();
                foreach (DataRow dr in services.GetAllGrades().Tables[0].Rows)
                {
                    if (dr["Student_CourseID"].ToString() == obj.Student_CourseId.ToString())
                    {
                        obj.Value = int.Parse(dr["Value"].ToString());
                        obj.Comment = dr["Comment"].ToString();
                    }
                }
                grades.Add(obj);
            }
            return View(grades);
        }

        [HttpPost]
        public ActionResult Create(List<Grade> grades, int courseId, int yearId)
        {
            services.DeleteGrade(courseId, yearId);
            foreach (var item in grades)
            {
                if (item.Comment == null) { item.Comment = ""; }
                if (item.Value != 0)
                {
                    services.InsertGrade(item, User.Identity.GetUserId());
                }
            }
            return RedirectToAction("Create", new { courseId, yearId });
        }
    }
}