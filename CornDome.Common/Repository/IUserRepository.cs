using CornDome.Models.Users;

namespace CornDome.Common.Repository
{
    public interface IUserRepository
    {
        Task<bool> DeleteUser(int id);
        Task<User> GetUserByEmail(string email);
        Task<bool> UpdateUser(User user);
        Task<bool> CreateUser(User user);
        Task<User> GetUserById(int id);
        Task<User> GetUserByUsername(string username);
        Task<IEnumerable<User>> GetAll();
        Task<bool> LoginSuccess(User user);
        Task<List<User>> GetByIds(int[] ids);
        Task<List<User>> GetPatreonSupporters(string[] patreonRoles);
    }
}
