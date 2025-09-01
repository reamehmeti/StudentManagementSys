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
    public class CourseController : Controller
    {
        CourseServices services = new CourseServices();

        List<Type> types = new List<Type>()
        {
            new Type("Obligative", "O"),
            new Type("Zgjedhore", "Z")
        };

        public ActionResult List()
        {
            ViewBag.Courses = services.GetAllCourses().Tables[0];
            return View();
        }

        public ActionResult Create()
        {
            ViewBag.Types = new SelectList(types, "TypeShort", "TypeName");
            return View();
        }

        [HttpPost]
        public ActionResult Create(Course course)
        {
            if(course.Code != null) { course.Code = course.Code.Replace(" ", ""); }
            if(course.Description == null) { course.Description = ""; }
            ViewBag.Types = new SelectList(types, "TypeShort", "TypeName");

            DataRow[] rows = services.GetAllCourses().Tables[0].Select("Code ='" + course.Code + "'");
            if (rows.Length > 0) { ModelState.AddModelError("Code", "Code already taken."); }

            if (ModelState.IsValid)
            {
                services.InsertCourse(course, User.Identity.GetUserId());
                return RedirectToAction("List");
            }
            return View();
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Types = new SelectList(types, "TypeShort", "TypeName");

            Course obj = new Course();
            foreach (DataRow dt in services.GetCourseById(id).Tables[0].Rows)
            {
                obj.Code = dt["Code"].ToString();
                obj.Name = dt["Name"].ToString();
                obj.Description = dt["Description"].ToString();
                obj.Type = dt["Type"].ToString();
                obj.Credits = int.Parse(dt["Credits"].ToString());
            }
            return View(obj);
        }

        [HttpPost]
        public ActionResult Edit(int id, Course course)
        {
            if (course.Code != null) { course.Code = course.Code.Replace(" ", ""); }
            if (course.Description == null) { course.Description = ""; }
            ViewBag.Types = new SelectList(types, "TypeShort", "TypeName");

            int count = 0;

            foreach (DataRow dt in services.GetAllCourses().Tables[0].Rows)
            {
                if (int.Parse(dt["CourseID"].ToString()) != id)
                {
                    if (dt["Code"].ToString().Equals(course.Code, StringComparison.OrdinalIgnoreCase)) { count++; }
                }
            }

            if (count > 0) { ModelState.AddModelError("Code", "Code already taken."); }

            if (ModelState.IsValid)
            {
                services.EditCourse(id, course, User.Identity.GetUserId());
                return RedirectToAction("List");
            }
            return View();
        }

        [HttpPost]
        public ActionResult Delete(int id)
        {
            services.DeleteCourse(id);
            return Json(new { redirectToUrl = Url.Action("List", "Course") });
        }
    }

    public class Type
    {
        public Type(string typeName, string typeShort)
        {
            TypeName = typeName;
            TypeShort = typeShort;
        }
        public string TypeName { get; set; }
        public string TypeShort { get; set; }
    }
}