using employee_crud_for_react.models;

namespace employee_crud_for_react.Services.IServices
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
