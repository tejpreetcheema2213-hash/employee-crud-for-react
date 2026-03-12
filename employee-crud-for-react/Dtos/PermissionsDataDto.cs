using employee_crud_for_react.models;

namespace employee_crud_for_react.Dtos
{
    public class PermissionsDataDto
    {
        public IList<Role> Roles { get; set; }
        public IList<Permission> Permissions { get; set; }
    }
}
