using employee_crud_for_react.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace employee_crud_for_react.Controllers
{
    [Route("api/Permissions")]
    [ApiController]
    [Authorize(Roles =Sd.Role_Admin)]
    public class PermissionsController : ControllerBase
    {
        private readonly IPermissionsRepository _permissionsRepository;
        public PermissionsController(IPermissionsRepository permissionsRepository)
        {
            _permissionsRepository = permissionsRepository;
        }
        #region commands
        [HttpPost]
        [Route("AssignPermissions")]
        public async Task<IActionResult> AssignPermissions([FromQuery] int roleId,int permissionId)
        {
           var result = await  _permissionsRepository.AssignPermissions(roleId, permissionId);
            return Ok(new { messsage=result});
        }

        [HttpPost]
        [Route("AssignPermissionsinBulk")]
        public async Task<IActionResult> AssignPermissions([FromQuery] int roleId,[FromBody] List<int> permissionIds)
        {
            var result = await _permissionsRepository.AssignPermissionsInBulk(roleId, permissionIds);
            return Ok(result);
        }
        [HttpPost]
        [Route("RemovePermission")]
        public async Task<IActionResult> RemovePermission([FromQuery] int roleId, int permissionId)
        {
           var result = await _permissionsRepository.RemovePermissions(roleId,permissionId);
            return Ok(new { message = result });
        }

        [HttpPost]
        [Route("RemovePermissionsinBulk")]
        public async Task<IActionResult> RemovePermissionsinBulk([FromQuery] int roleId, [FromBody] List<int> permissionIds)
        {
            var result = await _permissionsRepository.RemovePermissionsInBulk(roleId, permissionIds);
            return Ok(result);
        }
        #endregion
        #region Queries
        [HttpGet]
        [Route("GetRolesAndPermissions")]
        public async Task<IActionResult> GetData()
        {
            return Ok(await _permissionsRepository.GetRolesAndPermissions());
        }
        [HttpGet]
        [Route("GetExisitingPermissionsForRole")]
        public async Task<IActionResult> GetExisitingPermissionsForRole([FromQuery] int roleId)
        {
            var result =await _permissionsRepository.GetExistingPermission(roleId);
            return Ok(result);
        }
        #endregion
    }
}
