using System.ComponentModel.DataAnnotations;

namespace employee_crud_for_react.Dtos
{
    public class registerDto
    {
        public string Name { get; set; }
        [Required(ErrorMessage = "Email Is Required")]
        [EmailAddress(ErrorMessage = "Required A Valid Email")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Address Is Required")]
        public string Address { get; set; }
        [Required(ErrorMessage = "State Is Required!")]
        public string State { get; set; }
        [Required(ErrorMessage = "City is Required")]
        public string City { get; set; }
        [Required]
        [MaxLength(12)]
        [MinLength(6)]
        public string PasswordHash { get; set; }
    }
}
