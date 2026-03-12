using employee_crud_for_react.Data;
using employee_crud_for_react.Dtos;
using employee_crud_for_react.models;
using employee_crud_for_react.Models;
using employee_crud_for_react.Repository.IRepository;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace employee_crud_for_react.Repository
{
    [Authorize]
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _dbcontext;
        public ProductRepository(ApplicationDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public async Task<string> CreateProduct(ProductDto product)
        {
           if (product == null)
            {
                return "Product Data Required";
            }
            var productinDb = await _dbcontext.Products.FirstOrDefaultAsync(pr => pr.Name == product.Name);
            if (productinDb != null)
            {
                return "Product already Exists in Db!";
            }
          var productfordb=  product.Adapt<Product>();
            await _dbcontext.AddAsync(productfordb);
            await _dbcontext.SaveChangesAsync();
            return "Product Created Successfully!";
        }

        public async Task<string> DeleteProduct(int ProductId)
        {
            if(ProductId <= 0)
            {
                return "Product Id Required";
            }
            int deletedproduct = await _dbcontext.Products.Where(pr => pr.Id == ProductId).ExecuteDeleteAsync();
            return deletedproduct > 0 ? "Product Deleted Successfully" : "No Product Found";
        }

        public async Task<GetAllProductsResponseDto> GetAllProducts()
        {
            var products = await _dbcontext.Products.ToListAsync();
            int product_count = products.Count();
            GetAllProductsResponseDto allProductsResponseDto = new GetAllProductsResponseDto()
            {
                Products=products,
                Count=product_count
            };
            return allProductsResponseDto;
        }
    }
}
