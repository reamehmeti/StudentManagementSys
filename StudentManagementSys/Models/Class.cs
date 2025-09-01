using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace StudentManagementSys.Models
{
    public class Class
    {
        [Required]
        [Display(Name = "Course")]
        [Range(1, Int32.MaxValue, ErrorMessage = "The Course field is required.")]
        public int CourseId { get; set; }

        [Required]
        [Display(Name = "Teacher")]
        [Range(1, Int32.MaxValue, ErrorMessage = "The Teacher field is required.")]
        public int TeacherId { get; set; }

        [Required]
        [Range(typeof(DateTime), "1/1/1753", "12/31/9999", ErrorMessage = "Invalid date supplied.")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd'T'HH:mm:ss}", ApplyFormatInEditMode = true)]
        public DateTime Date { get; set; }

        [Required]
        [DataType(DataType.Time)]
        [DisplayFormat(DataFormatString = "{0:HH:mm:ss}", ApplyFormatInEditMode = true)]
        public DateTime Duration { get; set; }

        [Required]
        public string Topic { get; set; }
    }
}