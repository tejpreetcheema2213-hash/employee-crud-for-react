using employee_crud_for_react.Data;
using employee_crud_for_react.Dtos;
using employee_crud_for_react.models;

namespace employee_crud_for_react.Repository.IRepository
{
    public interface IUserRepository
    {
        Task<string> Register(registerDto user);
        Task<LoginResponse> Login(LoginDto loginDto);
    }
}
