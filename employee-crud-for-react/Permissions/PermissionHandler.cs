using employee_crud_for_react.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace employee_crud_for_react.Permissions
{
    public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly ApplicationDbContext _context;

        public PermissionHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement)
        {
            var role = context.User.FindFirst(ClaimTypes.Role)?.Value;

            if (string.IsNullOrEmpty(role))
                return;

            var hasPermission = await _context.RolePermissions
                .Include(rp => rp.role)
                .Include(rp => rp.Permission)
                .AnyAsync(rp =>
                    rp.role.Name == role &&
                    rp.Permission.Name == requirement.Permission);

            if (hasPermission)
                context.Succeed(requirement);
        }
    }
}
