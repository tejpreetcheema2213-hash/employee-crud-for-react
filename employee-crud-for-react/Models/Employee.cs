using System.ComponentModel.DataAnnotations;

namespace employee_crud_for_react.models
{
    public class Employee
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Name Is Required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "designation Is Required")]
        public string Designation { get; set; }
        [Required(ErrorMessage = "Age Is Required")]
        public int Age { get; set; }
        [Required(ErrorMessage = "Address Is Required")]
        public string Address { get; set; }
    }
}
