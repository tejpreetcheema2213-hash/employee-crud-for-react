using Microsoft.AspNetCore.Authorization;

namespace employee_crud_for_react.Permissions
{
    
        public class PermissionRequirement : IAuthorizationRequirement
        {
            public string Permission { get; }

            public PermissionRequirement(string permission)
            {
                Permission = permission;
            }
        }
    
}
