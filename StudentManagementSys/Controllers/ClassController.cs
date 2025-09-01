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
    public class ClassController : Controller
    {
        ClassServices services = new ClassServices();
        TeacherServices tservices = new TeacherServices();
        CourseServices cservices = new CourseServices();

        public ActionResult List()
        {
            ViewBag.Classes = services.GetAllClasses().Tables[0];
            return View();
        }

        public ActionResult Create()
        {
            ViewBag.Teachers = new SelectList(tservices.GetAllTeachers().Tables[0].AsDataView(), "ID", "Teacher");
            ViewBag.Courses = new SelectList(cservices.GetAllCourses().Tables[0].AsDataView(), "CourseID", "Course");
            return View();
        }

        [HttpPost]
        public ActionResult Create(Class clss)
        {
            ViewBag.Teachers = new SelectList(tservices.GetAllTeachers().Tables[0].AsDataView(), "ID", "Teacher");
            ViewBag.Courses = new SelectList(cservices.GetAllCourses().Tables[0].AsDataView(), "CourseID", "Course");

            if (ModelState.IsValid)
            {
                services.InsertClass(clss, User.Identity.GetUserId());
                return RedirectToAction("List");
            }
            return View();
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Teachers = new SelectList(tservices.GetAllTeachers().Tables[0].AsDataView(), "ID", "Teacher");
            ViewBag.Courses = new SelectList(cservices.GetAllCourses().Tables[0].AsDataView(), "CourseID", "Course");

            Class obj = new Class();
            foreach (DataRow dt in services.GetClassById(id).Tables[0].Rows)
            {
                obj.TeacherId = int.Parse(dt["TeacherID"].ToString());
                obj.CourseId = int.Parse(dt["CourseID"].ToString());
                obj.Date = DateTime.Parse(dt["Date"].ToString());
                obj.Duration = DateTime.Parse(dt["Duration"].ToString());
                obj.Topic = dt["Topic"].ToString();
            }
            return View(obj);
        }

        [HttpPost]
        public ActionResult Edit(int id, Class clss)
        {
            ViewBag.Teachers = new SelectList(tservices.GetAllTeachers().Tables[0].AsDataView(), "ID", "Teacher");
            ViewBag.Courses = new SelectList(cservices.GetAllCourses().Tables[0].AsDataView(), "CourseID", "Course");

            if (ModelState.IsValid)
            {
                services.EditClass(id, clss, User.Identity.GetUserId());
                return RedirectToAction("List");
            }
            return View();
        }

        [HttpPost]
        public ActionResult Delete(int id)
        {
            services.DeleteClass(id);
            return Json(new { redirectToUrl = Url.Action("List", "Class") });
        }
    }
}