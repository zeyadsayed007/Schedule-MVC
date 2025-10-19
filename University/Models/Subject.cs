using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace University.Models
{
    public class Subject
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "You have to provide a valid name.")]
        [MinLength(2, ErrorMessage = "Full name mustn't be less than 2 characters.")]
        [MaxLength(20, ErrorMessage = "Full Name mustn't exceed 20 characters. ")]
        public string Name { get; set; }
        public string Description { get; set; }
        [ValidateNever]
        public List<Student> students { get; set; }
    }
}
