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
    [CustomAuthorize(Roles = "Admin,Superadmin")]
    public class StudentCourseController : Controller
    {
        StudentCourseServices services = new StudentCourseServices();
        StudentServices sservices = new StudentServices();
        CourseServices cservices = new CourseServices();
        AcademicYearServices aservices = new AcademicYearServices();

        public ActionResult List()
        {
            ViewBag.StudentCourse = services.GetAllStudentCourse().Tables[0];
            return View();
        }

        public ActionResult Create()
        {
            ViewBag.Students = new SelectList(sservices.GetAllStudents().Tables[0].AsDataView(), "ID", "Student");
            ViewBag.Courses = new SelectList(cservices.GetAllCourses().Tables[0].AsDataView(), "CourseID", "Course");
            ViewBag.AcademicYears = new SelectList(aservices.GetAllAcademicYears().Tables[0].AsDataView(), "ID", "AcademicYear");
            return View();
        }

        [HttpPost]
        public ActionResult Create(StudentCourse sc)
        {
            ViewBag.Students = new SelectList(sservices.GetAllStudents().Tables[0].AsDataView(), "ID", "Student");
            ViewBag.Courses = new SelectList(cservices.GetAllCourses().Tables[0].AsDataView(), "CourseID", "Course");
            ViewBag.AcademicYears = new SelectList(aservices.GetAllAcademicYears().Tables[0].AsDataView(), "ID", "AcademicYear");

            foreach (DataRow dt in services.GetAllStudentCourse().Tables[0].Rows)
            {
                if (int.Parse(dt["StudentID"].ToString()) == sc.StudentId &&
                    int.Parse(dt["CourseID"].ToString()) == sc.CourseId &&
                    int.Parse(dt["Academic_YearID"].ToString()) == sc.Academic_YearId)
                {
                    ModelState.AddModelError("", "Item already exists.");
                }
            }

            if (ModelState.IsValid)
            {
                services.InsertStudentCourse(sc, User.Identity.GetUserId());
                return RedirectToAction("List");
            }
            return View();
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Students = new SelectList(sservices.GetAllStudents().Tables[0].AsDataView(), "ID", "Student");
            ViewBag.Courses = new SelectList(cservices.GetAllCourses().Tables[0].AsDataView(), "CourseID", "Course");
            ViewBag.AcademicYears = new SelectList(aservices.GetAllAcademicYears().Tables[0].AsDataView(), "ID", "AcademicYear");

            StudentCourse obj = new StudentCourse();
            foreach (DataRow dt in services.GetStudentCourseById(id).Tables[0].Rows)
            {
                obj.StudentId = int.Parse(dt["StudentID"].ToString());
                obj.CourseId = int.Parse(dt["CourseID"].ToString());
                obj.Academic_YearId = int.Parse(dt["Academic_YearID"].ToString());
            }
            return View(obj);
        }

        [HttpPost]
        public ActionResult Edit(int id, StudentCourse sc)
        {
            ViewBag.Students = new SelectList(sservices.GetAllStudents().Tables[0].AsDataView(), "ID", "Student");
            ViewBag.Courses = new SelectList(cservices.GetAllCourses().Tables[0].AsDataView(), "CourseID", "Course");
            ViewBag.AcademicYears = new SelectList(aservices.GetAllAcademicYears().Tables[0].AsDataView(), "ID", "AcademicYear");

            foreach (DataRow dt in services.GetAllStudentCourse().Tables[0].Rows)
            {
                if (int.Parse(dt["ID"].ToString()) != id)
                {
                    if (int.Parse(dt["StudentID"].ToString()) == sc.StudentId &&
                        int.Parse(dt["CourseID"].ToString()) == sc.CourseId &&
                        int.Parse(dt["Academic_YearID"].ToString()) == sc.Academic_YearId)
                    {
                        ModelState.AddModelError("", "Item already exists.");
                    }
                }
            }

            if (ModelState.IsValid)
            {
                services.EditStudentCourse(id, sc, User.Identity.GetUserId());
                return RedirectToAction("List");
            }
            return View();
        }

        [HttpPost]
        public ActionResult Delete(int id)
        {
            services.DeleteStudentCourse(id);
            return Json(new { redirectToUrl = Url.Action("List", "StudentCourse") });
        }
    }
}