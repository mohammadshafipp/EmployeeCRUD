using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeCRUD.Models
{
    [Table("tbl_Employee")]
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(255, ErrorMessage = "Name cannot exceed 255 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [StringLength(255, ErrorMessage = "Email cannot exceed 255 characters")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Department is required")]
        [StringLength(255)]
        [Display(Name = "Department")]
        public string Department { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Joining Date")]
        [CustomValidation(typeof(Employee), nameof(ValidateJoinDate))]
        public DateTime JoinDate { get; set; }

        // Custom valiation to check the date from server side
        public static ValidationResult ValidateJoinDate(DateTime joinDate, ValidationContext context)
        {
            // if the date from future returning the validation result
            if (joinDate > DateTime.Today)
                return new ValidationResult("Joining Date cannot be in the future.");
            return ValidationResult.Success;
        }
    }
}