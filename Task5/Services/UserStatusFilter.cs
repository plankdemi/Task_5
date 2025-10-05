using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Task5.Data;
using Task5.Models;


namespace Task5.Services
{
    public class UserStatusFilter: IAsyncActionFilter
    {
        private readonly AppDbContext _context;

        public UserStatusFilter(AppDbContext context)
        {
            _context = context;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var httpContext = context.HttpContext;
            var userIdentity = httpContext.User.Identity;

            if (userIdentity == null || !userIdentity.IsAuthenticated)
            {
                await next();
                return;

            }

            var email = userIdentity.Name;
            if (string.IsNullOrEmpty(email))
            {
                await next();
                return;
            }
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null || user.Status == User.UserStatus.Blocked)
            {
                await httpContext.SignOutAsync();
                context.Result = new RedirectToActionResult("Index", "Login", null);
                return;
            }
            await next();
        }

    }
}

