using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task5.Data;
using Task5.Models;
using Task5.Services;

namespace Task5.Controllers
{
    [AllowAnonymous]
    public class RegisterController : Controller
    {
        private readonly AppDbContext _context;
        private readonly EmailService _emailService;

        public RegisterController(AppDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

       
        public IActionResult Index()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(User user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }

           
            var existingUser = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == user.Email);

            if (existingUser != null)
            {
                ModelState.AddModelError("Email", "This email is already registered.");
                return View(user);
            }

            user.CreatedAt = DateTime.UtcNow;
            user.Status = Models.User.UserStatus.Unverified;

            _context.Users.Add(user);

            try
            {
                await _context.SaveChangesAsync();

               
                _ = Task.Run(() => _emailService.SendRegistrationEmailAsync(user.Email, user.Name));

                TempData["SuccessMessage"] = "User registered successfully! Check your email!";
                return RedirectToAction("Index", "Login");
            }
            catch (DbUpdateException ex)
            {
                
                if (ex.InnerException != null && ex.InnerException.Message.Contains("Duplicate entry"))
                {
                    ModelState.AddModelError("Email", "This email is already registered.");
                }
                else
                {
                    ModelState.AddModelError("", "An error occurred while saving. Please try again.");
                }

                return View(user); 
            }
        }

        [HttpGet]
        public async Task<IActionResult> VerifyEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return BadRequest("Email is empty!");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                return NotFound("User not found!");

            if (user.Status == Models.User.UserStatus.Active)
                return Ok("Account is already active!");

            if (user.Status == Models.User.UserStatus.Blocked)
                return BadRequest("Account is blocked!");

            user.Status = Models.User.UserStatus.Active;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Login");
        }
    }
}
