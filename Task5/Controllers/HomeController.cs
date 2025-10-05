using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task5.Data;
using Task5.Models;

namespace Task5.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetUsers()
    {
        var users = await _context.Users
            .OrderByDescending(u=>u.LastSeen)
            .ToListAsync();
        return Ok(users);
         
    }
     

    [HttpPut]
    public async Task<IActionResult> BlockUser(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if(user == null) return NotFound("User not found");

        user.Status = Models.User.UserStatus.Blocked;
        user.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        return Ok("User blocked");
    }

    [HttpPut]
    public async Task<IActionResult> UnblockUser(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if(user == null) return NotFound("User not found");

        user.Status = Models.User.UserStatus.Unverified;
        user.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        return Ok("User unblocked");
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if(user == null) return NotFound("User not found");
         
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return Ok("User deleted");
         
    }

    [HttpDelete]
    public async Task<ActionResult> DeleteUnverified()
    {
        var unverifiedUsers = await _context.Users
            .Where(u=>u.Status == Models.User.UserStatus.Unverified)
            .ToListAsync();
        if (!unverifiedUsers.Any())
            return Ok("No unverified users to delete");
        _context.Users.RemoveRange(unverifiedUsers);
        await _context.SaveChangesAsync();
        return Ok("User deleted");
    }


}