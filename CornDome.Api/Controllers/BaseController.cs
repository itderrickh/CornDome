using CornDome.Models.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CornDome.Api.Controllers
{
    public abstract class BaseController : ControllerBase
    {
        private string UserAgent => Request.Headers.UserAgent.ToString();
    }

    [Authorize]
    public abstract class AuthorizedBaseController(UserManager<User> userManager) : BaseController
    {
        protected async Task<User?> GetUser()
        {
            var user = await userManager.GetUserAsync(User);
            return user;
        }
    }
}
