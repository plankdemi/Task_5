using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Task5.Data;


namespace Task5.Controllers;

[AllowAnonymous]
public class LoginController : Controller
{
    private readonly AppDbContext _context;

    public LoginController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Index(string Email, string Password, bool RememberMe)
    {
      
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == Email && u.Password == Password);

        if (user == null)
        {
            ViewBag.Error = "Invalid email or password.";
            return View();
        }
        
        if (user.Status == Models.User.UserStatus.Blocked)
        {
            ViewBag.Error = "This account is blocked.";
            return View();
        }
        
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Email),
            new Claim("UserId", user.Id.ToString()),
            new Claim("UserStatus", user.Status.ToString())
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = RememberMe
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity),
            authProperties
        );

        
        user.LastSeen = DateTime.UtcNow;
        await _context.SaveChangesAsync();

       
        return RedirectToAction("Index", "Home");
    }
}
