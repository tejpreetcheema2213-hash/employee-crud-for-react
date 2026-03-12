using System.ComponentModel.DataAnnotations;

namespace employee_crud_for_react.Dtos
{
    public class LoginDto
    {
        [Required(ErrorMessage ="UserName or Email is Required!")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Password Is Required")]
        public string Password { get; set; }
    }
}
