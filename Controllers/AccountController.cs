
using MediConnect.Data;
using MediConnect.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace MediConnect.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<User>();
        }

        private List<Claim> CreateClaims(User user)
        {
            return new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("SecurityStamp", user.SecurityStamp)
            };
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string email = model.Email.Trim().ToLowerInvariant();

            bool emailExists = await _context.Users.AnyAsync(
                u => u.Email.ToLower() == email
            );

            if (emailExists)
            {
                ModelState.AddModelError(
                    "Email",
                    "This email is already registered."
                );

                return View(model);
            }

            var user = new User
            {
                FullName = model.FullName.Trim(),
                Email = email,
                Role = "User"
            };

            user.PasswordHash = _passwordHasher.HashPassword(
                user, model.Password
            );

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("LoginPolicy")]
        public async Task<IActionResult> Login(string email, string password, string? returnUrl = null)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Invalid Email or Password";
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            email = email.Trim().ToLowerInvariant();

            var user = await _context.Users.FirstOrDefaultAsync(
                u => u.Email == email
            );

            if (user == null)
            {
                ViewBag.Error = "Invalid Email or Password";
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            if (user.LockoutEnd.HasValue &&
                user.LockoutEnd.Value > DateTime.UtcNow)
            {
                ViewBag.Error =
                    "Account temporarily locked. Please try again later.";
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            if (user.LockoutEnd.HasValue &&
                user.LockoutEnd.Value <= DateTime.UtcNow)
            {
                user.LockoutEnd = null;
                user.FailedLoginAttempts = 0;
            }

            var result = _passwordHasher.VerifyHashedPassword(
                user, user.PasswordHash, password
            );

            if (result == PasswordVerificationResult.Failed)
            {
                user.FailedLoginAttempts++;

                if (user.FailedLoginAttempts >= 5)
                {
                    user.LockoutEnd = DateTime.UtcNow.AddMinutes(15);
                    user.FailedLoginAttempts = 0;
                }

                await _context.SaveChangesAsync();

                ViewBag.Error = "Invalid Email or Password";
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            if (result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash = _passwordHasher.HashPassword(
                    user, password
                );
            }

            if (string.IsNullOrWhiteSpace(user.SecurityStamp))
            {
                user.SecurityStamp = Guid.NewGuid().ToString();
            }

            user.FailedLoginAttempts = 0;
            user.LockoutEnd = null;

            await _context.SaveChangesAsync();

            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var identity = new ClaimsIdentity(
                CreateClaims(user),
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity)
            );

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            if (user.Role == "Admin")
            {
                return RedirectToAction("Index", "Admin");
            }

            return RedirectToAction(nameof(Dashboard));
        }

        [Authorize]
        [HttpGet]
        public IActionResult Dashboard()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction(nameof(Login));
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(userId, out int id))
                return Unauthorized();

            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound();

            var model = new ProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role
            };

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(userId, out int id))
                return Unauthorized();

            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound();

            model.Role = user.Role;

            if (!ModelState.IsValid)
                return View(model);

            string email = model.Email.Trim().ToLowerInvariant();

            bool emailExists = await _context.Users.AnyAsync(
                u => u.Id != user.Id && u.Email.ToLower() == email
            );

            if (emailExists)
            {
                ModelState.AddModelError(
                    "Email",
                    "This email is already registered."
                );
            }

            bool changingPassword =
                !string.IsNullOrWhiteSpace(model.NewPassword);

            if (changingPassword)
            {
                if (string.IsNullOrWhiteSpace(model.CurrentPassword))
                {
                    ModelState.AddModelError(
                        "CurrentPassword",
                        "Current password is required."
                    );
                }
                else
                {
                    var passwordResult =
                        _passwordHasher.VerifyHashedPassword(
                            user,
                            user.PasswordHash,
                            model.CurrentPassword
                        );

                    if (passwordResult ==
                        PasswordVerificationResult.Failed)
                    {
                        ModelState.AddModelError(
                            "CurrentPassword",
                            "Current password is incorrect."
                        );
                    }
                }

                if (model.NewPassword!.Length < 8 ||
                    !Regex.IsMatch(
                        model.NewPassword,
                        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).+$"))
                {
                    ModelState.AddModelError(
                        "NewPassword",
                        "Password must contain uppercase, lowercase, number and special character."
                    );
                }

                if (model.NewPassword != model.ConfirmPassword)
                {
                    ModelState.AddModelError(
                        "ConfirmPassword",
                        "Passwords do not match."
                    );
                }
            }

            if (!ModelState.IsValid)
                return View(model);

            user.FullName = model.FullName.Trim();
            user.Email = email;

            if (changingPassword)
            {
                user.PasswordHash = _passwordHasher.HashPassword(
                    user,
                    model.NewPassword!
                );

                // Invalidate old login sessions
                user.SecurityStamp = Guid.NewGuid().ToString();
            }

            await _context.SaveChangesAsync();

            var identity = new ClaimsIdentity(
                CreateClaims(user),
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity)
            );

            TempData["Success"] = "Profile updated successfully!";

            return RedirectToAction(nameof(Profile));
        }
    }
}
