using System.ComponentModel.DataAnnotations.Schema;

namespace employee_crud_for_react.models
{
    public class RolePermission
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        [ForeignKey("RoleId")]
        public Role role { get; set; }
        public int PermissionId { get; set; }
        [ForeignKey("PermissionId")]
        public Permission Permission { get; set; }

    }
}
