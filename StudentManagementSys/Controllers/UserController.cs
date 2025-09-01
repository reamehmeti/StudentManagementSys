using Microsoft.AspNet.Identity.EntityFramework;
using StudentManagementSys.Models;
using StudentManagementSys.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace StudentManagementSys.Controllers
{
    [OutputCache(NoStore = true, Duration = 0, VaryByParam = "None")]
    [CustomAuthorize(Roles = "Superadmin")]
    public class UserController : Controller
    {
        UserServices services = new UserServices();

        public ActionResult List()
        {
            return View(UserRoleInfo.ListOfUsers());
        }

        [HttpPost]
        public ActionResult Delete(string id)
        {
            services.DeleteUser(id);
            return Json(new { redirectToUrl = Url.Action("List", "User") });
        }
    }
}