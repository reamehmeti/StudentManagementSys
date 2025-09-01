using StudentManagementSys.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using StudentManagementSys.Models;
using System.Data;
using Microsoft.AspNet.Identity;

namespace StudentManagementSys.Controllers
{
    [OutputCache(NoStore = true, Duration = 0, VaryByParam = "None")]
    [CustomAuthorize(Roles = "Admin,Superadmin")]
    public class StudentController : Controller
    {
        StudentServices services = new StudentServices();
        UserServices uservices = new UserServices();

        List<Gender> genders = new List<Gender>()
        {
            new Gender("Female", "F"),
            new Gender("Male", "M")
        };

        public ActionResult List()
        {
            ViewBag.Students = services.GetAllStudents().Tables[0];
            return View();
        }

        public ActionResult Create()
        {
            ViewBag.Genders = new SelectList(genders, "GenderShort", "GenderName");
            ViewBag.Users = new SelectList(uservices.GetAllStudentAccounts().Tables[0].AsDataView(), "Id", "Email");

            return View();
        }

        [HttpPost]
        public ActionResult Create(Student std)
        {
            if (std.StudentId != null) { std.StudentId = std.StudentId.Replace(" ", ""); }
            ViewBag.Genders = new SelectList(genders, "GenderShort", "GenderName");
            ViewBag.Users = new SelectList(uservices.GetAllStudentAccounts().Tables[0].AsDataView(), "Id", "Email");

            DataRow[] rows = services.GetAllStudents().Tables[0].Select("StudentID ='" + std.StudentId + "'");
            if (rows.Length > 0) { ModelState.AddModelError("StudentId", "StudentID already taken."); }

            DataRow[] rows2 = services.GetAllStudents().Tables[0].Select("UserID ='" + std.UserId + "'");
            if (rows2.Length > 0) { ModelState.AddModelError("UserId", "Account already taken."); }

            if (ModelState.IsValid)
            {
                services.InsertStudent(std, User.Identity.GetUserId());
                return RedirectToAction("List");
            }
            return View();
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Genders = new SelectList(genders, "GenderShort", "GenderName");
            ViewBag.Users = new SelectList(uservices.GetAllStudentAccounts().Tables[0].AsDataView(), "Id", "Email");

            Student std = new Student();
            foreach (DataRow dt in services.GetStudentById(id).Tables[0].Rows)
            {
                std.StudentId = dt["StudentID"].ToString();
                std.UserId = dt["UserID"].ToString();
                std.FirstName = dt["FirstName"].ToString();
                std.LastName = dt["LastName"].ToString();
                std.Gender = dt["Gender"].ToString();
                std.Birthdate = DateTime.Parse(dt["Birthdate"].ToString());
                std.Address = dt["Address"].ToString();
                std.EnrollmentDate = DateTime.Parse(dt["EnrollmentDate"].ToString());
                std.TuitionFee = decimal.Parse(dt["TuitionFee"].ToString());
                std.PrivateEmail = dt["PrivateEmail"].ToString();
            }
            return View(std);
        }

        [HttpPost]
        public ActionResult Edit(int id, Student std)
        {
            if (std.StudentId != null) { std.StudentId = std.StudentId.Replace(" ", ""); }
            ViewBag.Genders = new SelectList(genders, "GenderShort", "GenderName");
            ViewBag.Users = new SelectList(uservices.GetAllStudentAccounts().Tables[0].AsDataView(), "Id", "Email");

            int count1 = 0;
            int count2 = 0;

            foreach (DataRow dt in services.GetAllStudents().Tables[0].Rows)
            {
                if(int.Parse(dt["ID"].ToString()) != id)
                {
                    if (dt["StudentID"].ToString().Equals(std.StudentId, StringComparison.OrdinalIgnoreCase)) { count1++; }
                    if (dt["UserID"].ToString() == std.UserId) { count2++; }
                }
            }

            if (count1 > 0) { ModelState.AddModelError("StudentId", "StudentID already taken."); }
            if (count2 > 0) { ModelState.AddModelError("UserId", "Account already taken."); }

            if (ModelState.IsValid)
            {
                services.EditStudent(id, std, User.Identity.GetUserId());
                return RedirectToAction("List");
            }
            return View();
        }

        [HttpPost]
        public ActionResult Delete(int id)
        {
            services.DeleteStudent(id);
            return Json(new { redirectToUrl = Url.Action("List", "Student") });
        }
    }

    public class Gender
    {
        public Gender(string genderName, string genderShort)
        {
            GenderName = genderName;
            GenderShort = genderShort;
        }
        public string GenderName { get; set; }
        public string GenderShort { get; set; }
    }
}