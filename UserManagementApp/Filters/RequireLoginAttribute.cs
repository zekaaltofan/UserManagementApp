using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace UserManagementApp.Filters;

public class RequireLoginAttribute : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var username = context.HttpContext.Session.GetString("Username");
        if (string.IsNullOrWhiteSpace(username))
        {
            context.Result = new RedirectToActionResult("Login", "Auth", null);
            return;
        }

        await next();
    }
}