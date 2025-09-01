using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace StudentManagementSys.Models
{
    public class Course
    {
        [Required]
        public string Code { get; set; }

        [Required]
        public string Name { get; set; }

        [DataType(DataType.MultilineText)]
        public string Description { get; set; }

        [Required]
        public string Type { get; set; }

        [Required]
        public int Credits { get; set; }
    }
}