using BE.Models;

namespace BE.Service.UserRoles
{
    public interface IUserRoleService
    {
        List<UserRole> GetAllUserRole();
        bool AddUserRole(UserRole userRole);
        bool UpdateUserRole(UserRole userRole);
        bool RemoveUserRole(UserRole userRole);
    }
}
