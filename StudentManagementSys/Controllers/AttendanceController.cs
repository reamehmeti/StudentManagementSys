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
    public class AttendanceController : Controller
    {
        AttendanceServices services = new AttendanceServices();
        ClassServices cservices = new ClassServices();
        StudentCourseServices scservices = new StudentCourseServices();

        List<AttendanceStatus> list = new List<AttendanceStatus>
        {
            new AttendanceStatus(-1,"Not Set"),
            new AttendanceStatus(1,"Present"),
            new AttendanceStatus(0,"Absent")
        };

        public ActionResult Classes()
        {
            ViewBag.Classes = cservices.GetClassesByTeacher(User.Identity.GetUserId()).Tables[0];
            return View();
        }

        public ActionResult Create(int id)
        {
            ViewBag.Status = new SelectList(list, "Value", "DisplayText");
            List<Attendance> at = new List<Attendance>();
            foreach (DataRow dt in scservices.GetStudents(id).Tables[0].Rows)
            {
                Attendance obj = new Attendance();
                obj.ClassId = id;
                obj.StudentId = int.Parse(dt["ID"].ToString());
                obj.Student = dt["Student"].ToString();
                obj.IsPresent = -1;
                foreach(DataRow dr in services.GetAllAttendance().Tables[0].Rows)
                {
                    if(dr["ClassID"].ToString() == obj.ClassId.ToString() && dr["StudentID"].ToString() == obj.StudentId.ToString())
                    {
                        if(dr["IsPresent"].ToString() == "True") { obj.IsPresent = 1; }
                        if (dr["IsPresent"].ToString() == "False") { obj.IsPresent = 0; }
                        obj.Comment = dr["Comment"].ToString(); 
                    }
                }
                at.Add(obj);
            }
            return View(at);
        }

        [HttpPost]
        public ActionResult Create(int id, List<Attendance> attendance)
        {
            ViewBag.Status = new SelectList(list, "Value", "DisplayText");
            services.DeleteAttendance(id);
            foreach (var item in attendance)
            {
                if (item.Comment == null) { item.Comment = ""; }
                if (item.IsPresent != -1)
                {
                    services.InsertAttendance(item, User.Identity.GetUserId());
                }
            }
            return RedirectToAction("Create");
        }
    }

    public class AttendanceStatus
    {
        public AttendanceStatus(int value, string displayText)
        {
            Value = value;
            DisplayText = displayText;
        }

        public int Value { get; set; }
        public string DisplayText { get; set; }
    }
}