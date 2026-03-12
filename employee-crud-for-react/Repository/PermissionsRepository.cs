using employee_crud_for_react.Data;
using employee_crud_for_react.Dtos;
using employee_crud_for_react.models;
using employee_crud_for_react.Repository.IRepository;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Security;

namespace employee_crud_for_react.Repository
{
    public class PermissionsRepository : IPermissionsRepository
    {
        private readonly ApplicationDbContext _context;
        public PermissionsRepository(ApplicationDbContext dbContext)
        {
            _context = dbContext;
        }

        public async Task<string> AssignPermissions(int roleId, int permissionId)
        {
            if(roleId == 0 || permissionId == 0)
            {
                return "Role Id and permsission id is Required";
            }
            var existingpermission = await _context.RolePermissions.
                FirstOrDefaultAsync(rolepermission=> rolepermission.RoleId==roleId && rolepermission.PermissionId==permissionId);
            if (existingpermission != null)
            {
                return "The Permission Already Exists!";
            }
             RolePermission permission = new RolePermission()
             {
                 RoleId = roleId,
                 PermissionId=permissionId
             };
            await _context.RolePermissions.AddAsync(permission);
            await _context.SaveChangesAsync();
            return "Permission Assigned SuccessFully";

        }

        public async Task<BulkPermissionAssignReponse> AssignPermissionsInBulk(int roleId, IList<int> permissionIds)
        {
            IList<int> duplicatedPermissions= [];
            foreach(int permission in permissionIds)
            {
                var existingpermisssion = await _context.RolePermissions
                .FirstOrDefaultAsync(rolepermission=>rolepermission.RoleId == roleId && rolepermission.PermissionId == permission);
                if(existingpermisssion == null)
                {
                    RolePermission permissionforsave = new RolePermission()
                    {
                        RoleId = roleId,
                        PermissionId = permission
                    };
                   await  _context.RolePermissions.AddAsync(permissionforsave);
                   await _context.SaveChangesAsync();
       
                }
                else
                {
                    duplicatedPermissions.Add(permission);
                }

            }
            return new BulkPermissionAssignReponse()
            {
                Message="Permissions Added Successfully",
                DuplicatedPermissionIds=duplicatedPermissions
            };
        }

        public async Task<IList<RolePermission>> GetExistingPermission(int roleId)
        {
            var permissionlist = await _context.RolePermissions
     .Where(rp => rp.RoleId == roleId)
     .Include(rp => rp.Permission)
     .ToListAsync();
            return permissionlist;
        }

        public async Task<PermissionsDataDto> GetRolesAndPermissions()
        {
            var roles = await  _context.Roles.ToListAsync();
            
            var permissions = await _context.Permissions.ToListAsync();
            var permissionsdatadto = new PermissionsDataDto() {
            Roles=roles,
            Permissions=permissions
            };
            return permissionsdatadto;

        }

        public async Task<string> RemovePermissions(int roleId, int permissionsId)
        {
            if (roleId == 0 || permissionsId == 0)
            {
                return "Role Id and permission id is required";
            }
            int deletedemployees = await _context.RolePermissions.Where(rolepermission => rolepermission.RoleId == roleId && rolepermission.PermissionId==permissionsId).ExecuteDeleteAsync();
            return deletedemployees > 0 ? "Permission removed Successfully" : "No Permissions Exists To be Removed ";
        }

        public async Task<BulkPermissionDeleteReponse> RemovePermissionsInBulk(int roleId, IList<int> permissionIds)
        {
            IList<int> notFoundPermissions = new List<int>();
            foreach (int permissionId in permissionIds)
            {
                bool permissionExists = await  _context.RolePermissions.
                    AnyAsync(rolepermission=>rolepermission.RoleId==roleId && rolepermission.PermissionId==permissionId);
                if (permissionExists)
                {
                    await _context.RolePermissions.Where(rolepermission => rolepermission.RoleId == roleId
                    && rolepermission.PermissionId == permissionId).ExecuteDeleteAsync();
                }
                else
                {
                    notFoundPermissions.Add(permissionId);
                }
               
            }
            return new BulkPermissionDeleteReponse()
            {
                Message = "Permissions Deleted SuccessFully!",
                NotExistedIds = notFoundPermissions
            };
        }
    }
}
