using employee_crud_for_react.Data;
using employee_crud_for_react.Dtos;
using employee_crud_for_react.models;
using employee_crud_for_react.Repository.IRepository;
using employee_crud_for_react.Services.IServices;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace employee_crud_for_react.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly PasswordHasher<registerDto> _passwordHasher;
        private readonly PasswordHasher<LoginDto> _passwordHasherforlogin;
        private readonly ITokenService _tokenService;
        public UserRepository(ApplicationDbContext dbcontext,ITokenService tokenService)
        {
           _dbContext = dbcontext;
            _passwordHasher = new PasswordHasher<registerDto>();
            _passwordHasherforlogin = new PasswordHasher<LoginDto>();
            _tokenService=tokenService;
        }

        public async Task<LoginResponse> Login(LoginDto loginDto)
        {
            var user = _dbContext.Users
        .Include(u => u.Role)
        .FirstOrDefault(u => u.Name == loginDto.UserName
                          || u.Email == loginDto.UserName);
            if (user == null)
            {
                return new LoginResponse()
                {
                    Message="User Not Found",
                    UserName="",
                    Token=null
                };
            }
            var result = _passwordHasherforlogin.VerifyHashedPassword(loginDto, user.PasswordHash, loginDto.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                return new LoginResponse()
                {
                    Message = "Wrong Password",
                    UserName = "",
                    Token = null
                };
            }
            var token = _tokenService.GenerateToken(user);
            return new LoginResponse()
            {
                Message = "Login Successfull",
                UserName = user.Email,
                Token = token
            };

        }

        public async Task<string> Register(registerDto user)
        {
           if(user == null)
            {
                return "User Data Required";
            }
            var existinguser = _dbContext.Users.FirstOrDefault(u => u.Name == user.Name || u.Email == user.Email);
            if (existinguser!=null)
            {
                return "user Alreaddy Exists";
            }
            user.PasswordHash = _passwordHasher.HashPassword(user, user.PasswordHash);
            var userdata = user.Adapt<User>();
            _dbContext.Users.Add(userdata);
            await _dbContext.SaveChangesAsync();
            return "User Created Successfully!";
        }
    }
}
