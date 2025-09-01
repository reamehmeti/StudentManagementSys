using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentManagementSys.Models
{
    public class Attendance
    {
        public int ClassId { get; set; }
        public int StudentId { get; set; }
        public string Student { get; set; }
        public int IsPresent { get; set; }
        public string Comment { get; set; }
    }
}