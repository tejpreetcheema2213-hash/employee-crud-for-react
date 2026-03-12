using employee_crud_for_react.Dtos;
using employee_crud_for_react.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace employee_crud_for_react.Controllers
{
    [Route("api/Product")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        public ProductController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        #region Commands
        [HttpPost]
        [Route("CreateProduct")]
        public async Task<IActionResult> CreateProduct([FromBody] ProductDto productDto)
        {
            var response= await _productRepository.CreateProduct(productDto);
            return Ok(new { message = response });
        }
        [HttpPost]
        [Route("DeleteProduct")]
        public async Task<IActionResult> DeleteProduct([FromQuery] int productId)
        {
            var response = await _productRepository.DeleteProduct(productId);
            return Ok(new { message = response });

        }
        #endregion
        #region Queries
        [HttpGet]
        [Route("GetAllProductsWithCount")]
        public async Task<IActionResult> GetAllProductsWithCount()
        {
            var response = await _productRepository.GetAllProducts();
            return Ok(response);
        }
        #endregion
    }
}
