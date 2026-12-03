using CornDome.Common.Repository;
using CornDome.Models;
using CornDome.Models.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CornDome.Pages.Admin
{
    [Authorize(Policy = "admin")]
    public class UserManagementModel(IUserRepository userRepository, IRoleRepository roleRepository, IUserRoleRepository userRoleRepository) : BasePageModel
    {
        public List<User> Users { get; set; }
        public List<UserRole> UserRoles { get; set; }
        public List<Role> Roles { get; set; }
        [BindProperty]
        public int AddRoleId { get; set; }
        [BindProperty]
        public int AddRoleUserId { get; set; }
        [BindProperty]
        public int DeleteUserId { get; set; }

        public async void OnGet()
        {
            await PopulateTables();
        }

        private async Task PopulateTables()
        {
            var users = await userRepository.GetAll();
            Users = users.ToList();
            var userRoles = await userRoleRepository.GetAll();
            UserRoles = userRoles.ToList();
            var roles = await roleRepository.GetAll();
            Roles = roles.ToList();
        }

        public async Task<IActionResult> OnPostAddRole()
        {
            await PopulateTables();

            if (AddRoleId > 0 && AddRoleUserId > 0)
            {
                var user = Users.FirstOrDefault(x => x.Id == AddRoleUserId);
                var role = Roles.FirstOrDefault(x => x.Id == AddRoleId);
                if (user != null && role != null)
                {
                    var isSuccess = await userRoleRepository.AddToRole(user, role);

                    if (isSuccess)
                    {
                        TempData["SuccessMessage"] = "Add role succeeded";
                        await PopulateTables();
                        return Page();
                    }
                }
            }

            TempData["ErrorMessage"] = "Add role failed";
            return Page();
        }

        public async Task<IActionResult> OnPostRemoveRole()
        {
            await PopulateTables();

            if (AddRoleId > 0 && AddRoleUserId > 0)
            {
                var user = Users.FirstOrDefault(x => x.Id == AddRoleUserId);
                var role = Roles.FirstOrDefault(x => x.Id == AddRoleId);
                if (user != null && role != null)
                {
                    var isSuccess = await userRoleRepository.RemoveFromRole(user, role);

                    if (isSuccess)
                    {
                        TempData["SuccessMessage"] = "Remove role succeeded";
                        await PopulateTables();
                        return Page();
                    }
                }
            }

            await PopulateTables();
            TempData["ErrorMessage"] = "Remove role failed";
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteUser()
        {
            if (DeleteUserId <= 0)
            {
                TempData["ErrorMessage"] = "Invalid user.";
                await PopulateTables();
                return Page();
            }

            var user = await userRepository.GetUserById(DeleteUserId);

            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                await PopulateTables();
                return Page();
            }

            

            var success = await userRepository.DeleteUser(DeleteUserId);

            if (success)
                TempData["SuccessMessage"] = $"Successfully deleted {user.Email}.";
            else
                TempData["ErrorMessage"] = "Failed to delete user.";

            await PopulateTables();
            return Page();
        }
    }
}
