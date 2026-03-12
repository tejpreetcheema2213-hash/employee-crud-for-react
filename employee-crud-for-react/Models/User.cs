using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace employee_crud_for_react.models
{
    public class User
    {
        public int Id { get; set; } = 0;
        [Required(ErrorMessage ="Name Is Required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email Is Required")]
        [EmailAddress(ErrorMessage ="Required A Valid Email")]
        public string Email { get; set; }
        [Required(ErrorMessage ="Address Is Required")]
        public string Address { get; set; }
        [Required(ErrorMessage ="State Is Required!")]
        public string State { get; set; }
        [Required(ErrorMessage ="City is Required")]
        public string City { get; set; }
        [Required]
        public string PasswordHash { get; set; }

        public int RoleId { get; set; } = 5;
        [ForeignKey("RoleId")]
        public Role Role { get; set; }
    }
}
