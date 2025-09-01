using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace StudentManagementSys.Models
{
    public class Teacher
    {
        [Required]
        [Display(Name = "TeacherID")]
        public string TeacherId { get; set; }

        [Required]
        [Display(Name = "Account")]
        public string UserId { get; set; }

        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Range(typeof(DateTime), "1/1/1753", "12/31/9999", ErrorMessage = "Invalid date supplied.")]
        public DateTime Birthdate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Join Date")]
        [Range(typeof(DateTime), "1/1/1753", "12/31/9999", ErrorMessage = "Invalid date supplied.")]
        public DateTime JoinDate { get; set; }

        [Required]
        public decimal Salary { get; set; }

        [Required]
        [Display(Name = "Private Email")]
        [EmailAddress]
        public string PrivateEmail { get; set; }
    }
}