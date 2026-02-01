using System.ComponentModel.DataAnnotations;

namespace ENEMP1.Models.Dto
{
    public class EmployeeDto
    {
        [Key]
        public string EmployeeId { get; set; }
        [Required(ErrorMessage = "First Name required")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "Last Name required")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "Email required")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Phone number required")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "Designation required")]
        public string Designation { get; set; }
    }
}
