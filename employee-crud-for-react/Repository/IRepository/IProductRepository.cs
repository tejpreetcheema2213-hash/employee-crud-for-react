using employee_crud_for_react.Dtos;

namespace employee_crud_for_react.Repository.IRepository
{
    public interface IProductRepository
    {
        Task<string> CreateProduct(ProductDto product);
        Task<string> DeleteProduct(int ProductId);
        Task<GetAllProductsResponseDto> GetAllProducts();
    }
}
