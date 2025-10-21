using BlogWithCommentTextEditorASPMVC.Data;
using BlogWithCommentTextEditorASPMVC.Models.Dtos.User;
using BlogWithCommentTextEditorASPMVC.Models.Entities.User;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BlogWithCommentTextEditorASPMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<AppUser> _passwordHasher;

        public AccountController(ApplicationDbContext context, PasswordHasher<AppUser> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        [HttpGet]
        public async Task<IActionResult> Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            try
            {
                var isUserExists = await _context.AppUsers.AnyAsync(u => u.UserName == dto.UserName || u.Email == dto.Email);
                if (isUserExists)
                {
                    ModelState.AddModelError(string.Empty, "User with the same username or email already exists.");
                    return View(dto);
                }


                AppUser newUser = new()
                {
                    Id = Guid.CreateVersion7(),
                    UserName = dto.UserName,
                    Email = dto.Email,
                    Role = "user",
                    RegisteredAt = DateTime.UtcNow,
                };

                newUser.PasswordHash = _passwordHasher.HashPassword(newUser, dto.Password);

                await _context.AppUsers.AddAsync(newUser);
                await _context.SaveChangesAsync();
                return RedirectToAction("Login");

            }
            catch (DbUpdateException db)
            {
                ModelState.AddModelError(string.Empty, "A database error occurred while registering. Please try again.");
                return View(dto);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "An unexpected error occurred. Please try again later.");
                return View(dto);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            try
            {
                AppUser? user = await _context.AppUsers.FirstOrDefaultAsync(u => u.UserName == dto.UserName);

                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "Invalid username or password.");
                    return View(dto);
                }


                var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
                if (result == PasswordVerificationResult.Failed)
                {
                    ModelState.AddModelError(string.Empty, "Invalid username or password.");
                    return View(dto);
                }

                if (result == PasswordVerificationResult.Success)
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                        new Claim(ClaimTypes.Name, user.UserName),
                        new Claim(ClaimTypes.Email, user.Email),
                        new Claim(ClaimTypes.Role, user.Role)
                    };

                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);

                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = dto.RememberMe,
                        ExpiresUtc = dto.RememberMe ? DateTimeOffset.UtcNow.AddDays(30) : DateTimeOffset.UtcNow.AddHours(1)
                    };

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    return Unauthorized("Invalid login attempt.");
                }
            }
            catch (DbUpdateException dbEx)
            {
                ModelState.AddModelError(string.Empty, "A database error occurred. Please try again later.");
                return View(dto);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An unexpected error occurred. Please try again later.");
                return View(dto);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");

        }
    }
}
