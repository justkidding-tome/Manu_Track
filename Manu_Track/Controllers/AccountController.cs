using Manu_Track.Models;
using Manu_Track.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDBContext _context;
        private readonly ILogger<AccountController> _logger;
        private readonly IEmailService _emailService;

        public AccountController(ApplicationDBContext context, ILogger<AccountController> logger, IEmailService emailService)
        {
            _context = context;
            _logger = logger;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpGet]
        public IActionResult DatabaseStatus()
        {
            var status = new
            {
                CanConnect = false,
                ErrorMessage = "",
                ConnectionString = "",
                ServerTime = DateTime.UtcNow
            };

            try
            {
                status = new
                {
                    CanConnect = _context.Database.CanConnect(),
                    ErrorMessage = status.CanConnect ? "Connected successfully" : "Cannot connect",
                    ConnectionString = _context.Database.GetConnectionString()?
                        .Replace("password=", "password=***")
                        .Replace("Password=", "Password=***")
                        .Replace("Pwd=", "Pwd=***") ?? "Not configured",
                    ServerTime = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                status = new
                {
                    CanConnect = false,
                    ErrorMessage = ex.Message,
                    ConnectionString = "Error retrieving connection string",
                    ServerTime = DateTime.UtcNow
                };
            }

            // If requesting JSON (from JavaScript), return JSON
            if (Request.Headers["Accept"].Contains("application/json"))
            {
                return Json(status);
            }

            // Otherwise return the view
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Validate user against database
                
                
                var user = _context.Users.FirstOrDefault(u => u.Email == model.Email);
                
                if (user != null && user.IsActive)
                {
                    bool passwordValid = false;
                    
                    // Verify password (BCrypt will handle hashed passwords)
                    try
                    {
                        passwordValid = user.VerifyPassword(model.Password);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Password verification error: {ex.Message}");
                        passwordValid = false;
                    }
                    
                    if (passwordValid)
                    {
                        // Store user info in session for authentication
                        HttpContext.Session.SetString("UserId", user.User_Id.ToString());
                        HttpContext.Session.SetString("UserEmail", user.Email);
                        HttpContext.Session.SetString("UserRole", user.Role.ToLower());
                        HttpContext.Session.SetString("UserFullName", $"{user.FirstName} {user.LastName}");
                        
                        // Update last login time
                        user.LastLoginAt = DateTime.UtcNow;
                        _context.SaveChanges();

                        // Send login notification email
                        try
                        {
                            var loginTime = DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt");
                            await _emailService.SendEmailAsync(
                                user.Email,
                                "Login Notification - Manu Track",
                                $"""
                                <h2>Hello, {user.FirstName} {user.LastName}!</h2>
                                <p>You have successfully logged in to <strong>Manu Track</strong>.</p>
                                <p><strong>Time:</strong> {loginTime}</p>
                                <p><strong>Role:</strong> {user.Role}</p>
                                <p>If this was not you, please contact your administrator immediately.</p>
                                """
                            );
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "Login notification email could not be sent to {Email}", user.Email);
                        }

                        // Redirect based on user role
                        return RedirectBasedOnRole(user.Role.ToLower());
                    }
                }
                
                ModelState.AddModelError(string.Empty, "Invalid email or password");
            }

            return View(model);
        }

        private IActionResult RedirectBasedOnRole(string role)
        {
            return role?.ToLower() switch
            {
                "superadmin" => RedirectToAction("Dashboard", "SuperAdmin"),
                "admin" => RedirectToAction("Dashboard", "Admin"),
                "inventory" => RedirectToAction("Dashboard", "Inventory"),
                "manufacturer" => RedirectToAction("Dashboard", "Manufacturer"),
                "sales" => RedirectToAction("Dashboard", "Sales"),
                _ => RedirectToAction("Index", "Home")
            };
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            // Clear session data
            HttpContext.Session.Clear();
            
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            ViewBag.RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            return View();
        }
    }
}
