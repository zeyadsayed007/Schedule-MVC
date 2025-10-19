using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace University.Models
{
    public class Student
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "You have to provide a valid full name.")]
        [MinLength(8, ErrorMessage = "Full name mustn't be less than 8 characters.")]
        [MaxLength(50, ErrorMessage = "Full Name mustn't exceed 50 characters. ")]
        public string FullName { get; set; }
        [MinLength(14, ErrorMessage = "National Id mustn't be less than 14 characters")]
        [MaxLength(14, ErrorMessage = "National Id mustn't exceed 14 characters")]
        public string NationalId { get; set; }
        public string Email { get; set; }
        public string Department { get; set; }
        public string PhoneNo { get; set; }
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime EnrollmentDateAndTime { get; set; }
        [Required(ErrorMessage ="GPA field is required")]
        [Range(0,4, ErrorMessage = "GPA must be between 0 and 4.")]
        [Column(TypeName ="decimal(3,2)")]
        public decimal GPA { get; set; }
        public int Attendance {  get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
        [Range(1,int.MaxValue, ErrorMessage ="Select a valid Subject.")]
        public int SubjectId { get; set; }
        [DeleteBehavior(DeleteBehavior.NoAction)]
        [ValidateNever]
        public Subject Subject { get; set; }  

    }
}
