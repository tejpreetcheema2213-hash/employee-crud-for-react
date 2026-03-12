using employee_crud_for_react.Models;
using System.Collections.Generic;

namespace employee_crud_for_react.Dtos
{
    public class GetAllProductsResponseDto
    {
        public IList<Product> ?Products { get; set; }
        public int Count { get; set; }
    }
}
