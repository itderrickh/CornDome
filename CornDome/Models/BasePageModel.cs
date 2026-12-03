using CornDome.Common;
using CornDome.Common.Repository;
using CornDome.Models.Users;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace CornDome.Models
{
    public abstract class BasePageModel : PageModel
    {
        private CardDweebConfiguration Config => HttpContext.RequestServices.GetRequiredService<CardDweebConfiguration>();
        private IUserRepository UserRepository => HttpContext.RequestServices.GetRequiredService<IUserRepository>();
        public string BaseUrl => Config.BaseUrl;

        public async Task<User> GetUser()
        {
            if (User.Identity.IsAuthenticated)
            {
                var identifier = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
                var loggedInUser = await UserRepository.GetUserById(int.Parse(identifier));
                return loggedInUser;
            }

            return null;
        }
    }
}
