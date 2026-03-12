using employee_crud_for_react.Dtos;
using employee_crud_for_react.models;

namespace employee_crud_for_react.Repository.IRepository
{
    public interface IPermissionsRepository
    {
        Task<PermissionsDataDto> GetRolesAndPermissions();
        Task<string> AssignPermissions(int roleId,int permissionId);
        Task<BulkPermissionAssignReponse> AssignPermissionsInBulk(int roleId,IList<int> permissionIds);
        Task<string> RemovePermissions(int roleId,int permissionsId);
        Task<BulkPermissionDeleteReponse> RemovePermissionsInBulk(int roleId,IList<int> permissionIds);
        Task<IList<RolePermission>> GetExistingPermission(int roleId);
    }
}
