using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace StudentManagementSys.Models
{
    public class StudentCourse
    {
        [Required]
        [Display(Name = "Student")]
        [Range(1, Int32.MaxValue, ErrorMessage = "The Student field is required.")]
        public int StudentId { get; set; }

        [Required]
        [Display(Name = "Course")]
        [Range(1, Int32.MaxValue, ErrorMessage = "The Course field is required.")]
        public int CourseId { get; set; }

        [Required]
        [Display(Name = "Academic Year")]
        [Range(1, Int32.MaxValue, ErrorMessage = "The Academic Year field is required.")]
        public int Academic_YearId { get; set; }
    }
}