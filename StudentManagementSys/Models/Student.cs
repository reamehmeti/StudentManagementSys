using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace StudentManagementSys.Models
{
    public class Student
    {
        [Required]
        [Display(Name = "StudentID")]
        public string StudentId { get; set; }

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
        public string Address { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Enrollment Date")]
        [Range(typeof(DateTime), "1/1/1753", "12/31/9999", ErrorMessage = "Invalid date supplied.")]
        public DateTime EnrollmentDate { get; set; }

        [Required]
        [Display(Name = "Tuition Fee")]
        public decimal TuitionFee { get; set; }

        [Required]
        [Display(Name = "Private Email")]
        [EmailAddress]
        public string PrivateEmail { get; set; }
    }
}