using employee_crud_for_react.Dtos;
using employee_crud_for_react.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace employee_crud_for_react.Controllers
{
    [Route("api/User")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;   
        }
        #region Commands
        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register(registerDto registerDto)
        {
            if (registerDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _userRepository.Register(registerDto);
            return Ok(new { message = result });
        }
        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
           if (dto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
           var result = await _userRepository.Login(dto);
            return Ok(result);
        }
        #endregion
        #region Queries

        #endregion
    }
}
