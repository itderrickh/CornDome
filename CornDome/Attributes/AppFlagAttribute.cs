using CornDome.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CornDome.Attributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class AppFlagAttribute(string flagName) : Attribute, IAsyncActionFilter, IAsyncPageFilter
    {
        public async Task OnActionExecutionAsync(
            ActionExecutingContext context,
            ActionExecutionDelegate next)
        {
            var appFlags = context.HttpContext.RequestServices
                .GetRequiredService<AppFlagHelper>();

            var isActive = appFlags.IsActive(flagName);

            if (!isActive)
            {
                context.Result = new JsonResult(new
                {
                    message = "Feature not available"
                })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };

                return;
            }

            await next();
        }

        public async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
        {
            var appFlags = context.HttpContext.RequestServices
                .GetRequiredService<AppFlagHelper>();

            var isActive = appFlags.IsActive(flagName);

            if (!isActive)
            {
                context.Result = new NotFoundResult();
                return;
            }

            await next();
        }

        public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context)
        {
            return Task.CompletedTask;
        }
    }
}
