using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace StudentManagementSys.Models
{
    public class Grade
    {
        public int Student_CourseId { get; set; }
        public string Student { get; set; }
        public int Value { get; set; }
        public string Comment { get; set; }
    }
}