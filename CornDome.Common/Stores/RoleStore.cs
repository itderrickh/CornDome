using CornDome.Common.Repository;
using CornDome.Models.Users;
using Microsoft.AspNetCore.Identity;

namespace CornDome.Common.Stores
{
    public class RoleStore(IRoleRepository roleRepository) : IRoleStore<Role>, IQueryableRoleStore<Role>
    {
        public async Task<IdentityResult> CreateAsync(Role role, CancellationToken cancellationToken)
        {
            var result = await roleRepository.CreateRole(new Role() { Id = role.Id, Name = role.Name });
            return result ? IdentityResult.Success : IdentityResult.Failed(new IdentityError { Description = "Role creation failed." });
        }

        public async Task<IdentityResult> UpdateAsync(Role role, CancellationToken cancellationToken)
        {
            var result = await roleRepository.UpdateRole(new Role() { Id = role.Id, Name = role.Name });
            return result ? IdentityResult.Success : IdentityResult.Failed(new IdentityError { Description = "Role update failed." });
        }

        public async Task<IdentityResult> DeleteAsync(Role role, CancellationToken cancellationToken)
        {
            var result = await roleRepository.DeleteRole(new Role() { Id = role.Id, Name = role.Name });
            return result ? IdentityResult.Success : IdentityResult.Failed(new IdentityError { Description = "Role deletion failed." });
        }

        public async Task<Role> FindByIdAsync(string roleId, CancellationToken cancellationToken)
        {
            var result = await roleRepository.FindById(int.Parse(roleId));
            return result;
        }

        public async Task<Role> FindByNameAsync(string normalizedRoleName, CancellationToken cancellationToken)
        {
            var result = await roleRepository.FindByName(normalizedRoleName);
            return result;
        }

        public IQueryable<Role> Roles => roleRepository.GetAllRolesQueryable();

        public void Dispose()
        {
        }

        public async Task<int> GetRoleIdAsync(Role role, CancellationToken cancellationToken)
        {
            return await Task.FromResult(role.Id);
        }

        public async Task<string> GetRoleNameAsync(Role role, CancellationToken cancellationToken)
        {
            return await Task.FromResult(role.Name);
        }

        public Task SetRoleNameAsync(Role role, string roleName, CancellationToken cancellationToken)
        {
            role.Name = roleName;
            return Task.CompletedTask;
        }

        public async Task<string> GetNormalizedRoleNameAsync(Role role, CancellationToken cancellationToken)
        {
            return await Task.FromResult(role.Name);
        }

        public Task SetNormalizedRoleNameAsync(Role role, string normalizedName, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        async Task<string> IRoleStore<Role>.GetRoleIdAsync(Role role, CancellationToken cancellationToken)
        {
            var result = await GetRoleIdAsync(role, cancellationToken);
            return result.ToString();
        }
    }
}
