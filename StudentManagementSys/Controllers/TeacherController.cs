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
    public class TeacherController : Controller
    {
        TeacherServices services = new TeacherServices();
        UserServices uservices = new UserServices();

        List<Gender> genders = new List<Gender>()
        {
            new Gender("Female", "F"),
            new Gender("Male", "M")
        };

        public ActionResult List()
        {
            ViewBag.Teachers = services.GetAllTeachers().Tables[0];
            return View();
        }

        public ActionResult Create()
        {
            ViewBag.Genders = new SelectList(genders, "GenderShort", "GenderName");
            ViewBag.Users = new SelectList(uservices.GetAllTeacherAccounts().Tables[0].AsDataView(), "Id", "Email");

            return View();
        }

        [HttpPost]
        public ActionResult Create(Teacher teacher)
        {
            if (teacher.TeacherId != null) { teacher.TeacherId = teacher.TeacherId.Replace(" ", ""); }
            ViewBag.Genders = new SelectList(genders, "GenderShort", "GenderName");
            ViewBag.Users = new SelectList(uservices.GetAllTeacherAccounts().Tables[0].AsDataView(), "Id", "Email");

            DataRow[] rows = services.GetAllTeachers().Tables[0].Select("TeacherID ='" + teacher.TeacherId + "'");
            if (rows.Length > 0) { ModelState.AddModelError("TeacherId", "TeacherID already taken."); }

            DataRow[] rows2 = services.GetAllTeachers().Tables[0].Select("UserID ='" + teacher.UserId + "'");
            if (rows2.Length > 0) { ModelState.AddModelError("UserId", "Account already taken."); }

            if (ModelState.IsValid)
            {
                services.InsertTeacher(teacher, User.Identity.GetUserId());
                return RedirectToAction("List");
            }
            return View();
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Genders = new SelectList(genders, "GenderShort", "GenderName");
            ViewBag.Users = new SelectList(uservices.GetAllTeacherAccounts().Tables[0].AsDataView(), "Id", "Email");

            Teacher obj = new Teacher();
            foreach (DataRow dt in services.GetTeacherById(id).Tables[0].Rows)
            {
                obj.TeacherId = dt["TeacherID"].ToString();
                obj.UserId = dt["UserID"].ToString();
                obj.FirstName = dt["FirstName"].ToString();
                obj.LastName = dt["LastName"].ToString();
                obj.Gender = dt["Gender"].ToString();
                obj.Birthdate = DateTime.Parse(dt["Birthdate"].ToString());
                obj.JoinDate = DateTime.Parse(dt["JoinDate"].ToString());
                obj.Salary = decimal.Parse(dt["Salary"].ToString());
                obj.PrivateEmail = dt["PrivateEmail"].ToString();
            }
            return View(obj);
        }

        [HttpPost]
        public ActionResult Edit(int id, Teacher teacher)
        {
            if (teacher.TeacherId != null) { teacher.TeacherId = teacher.TeacherId.Replace(" ", ""); }
            ViewBag.Genders = new SelectList(genders, "GenderShort", "GenderName");
            ViewBag.Users = new SelectList(uservices.GetAllTeacherAccounts().Tables[0].AsDataView(), "Id", "Email");

            int count1 = 0;
            int count2 = 0;

            foreach (DataRow dt in services.GetAllTeachers().Tables[0].Rows)
            {
                if (int.Parse(dt["ID"].ToString()) != id)
                {
                    if (dt["TeacherID"].ToString().Equals(teacher.TeacherId, StringComparison.OrdinalIgnoreCase)) { count1++; }
                    if (dt["UserID"].ToString() == teacher.UserId) { count2++; }
                }
            }

            if (count1 > 0) { ModelState.AddModelError("TeacherId", "TeacherID already taken."); }
            if (count2 > 0) { ModelState.AddModelError("UserId", "Account already taken."); }

            if (ModelState.IsValid)
            {
                services.EditTeacher(id, teacher, User.Identity.GetUserId());
                return RedirectToAction("List");
            }
            return View();
        }

        [HttpPost]
        public ActionResult Delete(int id)
        {
            services.DeleteTeacher(id);
            return Json(new { redirectToUrl = Url.Action("List", "Teacher") });
        }
    }
}