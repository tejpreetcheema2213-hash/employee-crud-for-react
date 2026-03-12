using System.ComponentModel.DataAnnotations;

namespace employee_crud_for_react.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Name Is Required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Brand Is Required")]
        public string Brand { get; set; }
        [Required(ErrorMessage = "Price Is Required")]
        public int Price { get; set; }
        [Required(ErrorMessage = "Name Is Required")]
        public string Description { get; set; } 
    }
}
