using CornDome.Models.Users;

namespace CornDome.Common.Repository
{
    public interface IUserRoleRepository
    {
        Task<bool> AddToRole(User user, Role role);
        Task<bool> RemoveFromRole(User user, Role role);
        Task<bool> IsInRole(User user, Role role);
        Task<IEnumerable<Role>> GetRolesForUser(User user);
        Task<IEnumerable<User>> GetUsersInRole(Role role);
        Task<IEnumerable<UserRole>> GetAll();
    }
}
