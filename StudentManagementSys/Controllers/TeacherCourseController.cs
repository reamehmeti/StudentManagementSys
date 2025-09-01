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
    public class TeacherCourseController : Controller
    {
        TeacherCourseServices services = new TeacherCourseServices();
        TeacherServices tservices = new TeacherServices();
        CourseServices cservices = new CourseServices();
        AcademicYearServices aservices = new AcademicYearServices();

        public ActionResult List()
        {
            ViewBag.TeacherCourse = services.GetAllTeacherCourse().Tables[0];
            return View();
        }

        public ActionResult Create()
        {
            ViewBag.Teachers = new SelectList(tservices.GetAllTeachers().Tables[0].AsDataView(), "ID", "Teacher");
            ViewBag.Courses = new SelectList(cservices.GetAllCourses().Tables[0].AsDataView(), "CourseID", "Course");
            ViewBag.AcademicYears = new SelectList(aservices.GetAllAcademicYears().Tables[0].AsDataView(), "ID", "AcademicYear");
            return View();
        }

        [HttpPost]
        public ActionResult Create(TeacherCourse tc)
        {
            ViewBag.Teachers = new SelectList(tservices.GetAllTeachers().Tables[0].AsDataView(), "ID", "Teacher");
            ViewBag.Courses = new SelectList(cservices.GetAllCourses().Tables[0].AsDataView(), "CourseID", "Course");
            ViewBag.AcademicYears = new SelectList(aservices.GetAllAcademicYears().Tables[0].AsDataView(), "ID", "AcademicYear");

            foreach (DataRow dt in services.GetAllTeacherCourse().Tables[0].Rows)
            {
                if (int.Parse(dt["TeacherID"].ToString()) == tc.TeacherId &&
                    int.Parse(dt["CourseID"].ToString()) == tc.CourseId &&
                    int.Parse(dt["Academic_YearID"].ToString()) == tc.Academic_YearId)
                {
                    ModelState.AddModelError("", "Item already exists.");
                }
            }

            if (ModelState.IsValid)
            {
                services.InsertTeacherCourse(tc, User.Identity.GetUserId());
                return RedirectToAction("List");
            }
            return View();
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Teachers = new SelectList(tservices.GetAllTeachers().Tables[0].AsDataView(), "ID", "Teacher");
            ViewBag.Courses = new SelectList(cservices.GetAllCourses().Tables[0].AsDataView(), "CourseID", "Course");
            ViewBag.AcademicYears = new SelectList(aservices.GetAllAcademicYears().Tables[0].AsDataView(), "ID", "AcademicYear");

            TeacherCourse obj = new TeacherCourse();
            foreach (DataRow dt in services.GetTeacherCourseById(id).Tables[0].Rows)
            {
                obj.TeacherId = int.Parse(dt["TeacherID"].ToString());
                obj.CourseId = int.Parse(dt["CourseID"].ToString());
                obj.Academic_YearId = int.Parse(dt["Academic_YearID"].ToString());
            }
            return View(obj);
        }

        [HttpPost]
        public ActionResult Edit(int id, TeacherCourse tc)
        {
            ViewBag.Teachers = new SelectList(tservices.GetAllTeachers().Tables[0].AsDataView(), "ID", "Teacher");
            ViewBag.Courses = new SelectList(cservices.GetAllCourses().Tables[0].AsDataView(), "CourseID", "Course");
            ViewBag.AcademicYears = new SelectList(aservices.GetAllAcademicYears().Tables[0].AsDataView(), "ID", "AcademicYear");

            foreach (DataRow dt in services.GetAllTeacherCourse().Tables[0].Rows)
            {
                if (int.Parse(dt["ID"].ToString()) != id)
                {
                    if (int.Parse(dt["TeacherID"].ToString()) == tc.TeacherId &&
                        int.Parse(dt["CourseID"].ToString()) == tc.CourseId &&
                        int.Parse(dt["Academic_YearID"].ToString()) == tc.Academic_YearId)
                    {
                        ModelState.AddModelError("", "Item already exists.");
                    }
                }
            }

            if (ModelState.IsValid)
            {
                services.EditTeacherCourse(id, tc, User.Identity.GetUserId());
                return RedirectToAction("List");
            }
            return View();
        }

        [HttpPost]
        public ActionResult Delete(int id)
        {
            services.DeleteTeacherCourse(id);
            return Json(new { redirectToUrl = Url.Action("List", "TeacherCourse") });
        }
    }
}