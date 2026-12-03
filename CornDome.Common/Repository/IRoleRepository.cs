using CornDome.Models.Users;

namespace CornDome.Common.Repository
{
    public interface IRoleRepository
    {
        Task<bool> CreateRole(Role role);
        Task<bool> UpdateRole(Role role);
        Task<bool> DeleteRole(Role role);
        Task<Role> FindById(int id);
        Task<Role> FindByName(string roleName);
        Task<IEnumerable<Role>> GetAll();
        IQueryable<Role> GetAllRolesQueryable();
    }
}
