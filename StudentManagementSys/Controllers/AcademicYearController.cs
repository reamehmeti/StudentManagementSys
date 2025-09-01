using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using StudentManagementSys.Models;
using StudentManagementSys.Services;

namespace StudentManagementSys.Controllers
{
    [OutputCache(NoStore = true, Duration = 0, VaryByParam = "None")]
    [CustomAuthorize(Roles = "Admin,Superadmin")]
    public class AcademicYearController : Controller
    {
        AcademicYearServices services = new AcademicYearServices();

        public ActionResult List()
        {
            ViewBag.AcademicYears = services.GetAllAcademicYears().Tables[0];
            return View();
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(AcademicYear year)
        {
            if (ModelState.IsValid)
            {
                services.InsertAcademicYear(year, User.Identity.GetUserId());
                return RedirectToAction("List");
            }
            return View();
        }

        public ActionResult Edit(int id)
        {
            AcademicYear obj = new AcademicYear();
            foreach (DataRow dt in services.GetAcademicYearById(id).Tables[0].Rows)
            {
                obj.StartDate = DateTime.Parse(dt["StartDate"].ToString());
                obj.EndDate = DateTime.Parse(dt["EndDate"].ToString());
            }
            return View(obj);
        }

        [HttpPost]
        public ActionResult Edit(int id, AcademicYear year)
        {
            if (ModelState.IsValid)
            {
                services.EditAcademicYear(id, year, User.Identity.GetUserId());
                return RedirectToAction("List");
            }
            return View();
        }

        [HttpPost]
        public ActionResult Delete(int id)
        {
            services.DeleteAcademicYear(id);
            return Json(new { redirectToUrl = Url.Action("List", "AcademicYear") });
        }
    }
}