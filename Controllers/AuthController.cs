
using System.Security.Claims;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using ValousWorld.Web.Data;
using ValousWorld.Web.Models.Entities;
using ValousWorld.Web.Models.ViewModels;
using ValousWorld.Web.Services;

namespace ValousWorld.Web.Controllers;

public class AuthController : Controller
{
    private const string ExternalScheme = "ExternalTemp";

    private readonly AppDbContext _db;
    private readonly ITokenService _tokenService;
    private readonly IOtpService _otp;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        AppDbContext db,
        ITokenService tokenService,
        IOtpService otp,
        ILogger<AuthController> logger)
    {
        _db = db;
        _tokenService = tokenService;
        _otp = otp;
        _logger = logger;
    }

    // ============================================================
    // LOGIN
    // ============================================================

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var identifier = model.EmailOrPhone?.Trim() ?? "";

        var user = await _db.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u =>
                u.Email == identifier || u.Phone == identifier);

        if (user == null || !user.IsActive ||
            user.Password != model.Password)
        {
            ModelState.AddModelError(
                "",
                "Invalid email/phone or password."
            );

            return View(model);
        }

        await SignInUserAsync(user);

        return user.Role?.RoleName == "Admin"
            ? RedirectToAction("Dashboard", "Admin")
            : RedirectToAction("Index", "Home");
    }

    // ============================================================
    // REGISTER
    // ============================================================

    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (model.Password != model.ConfirmPassword)
        {
            ModelState.AddModelError("", "Passwords do not match.");
            return View(model);
        }

        var email = model.Email?.Trim();

        if (string.IsNullOrWhiteSpace(email))
        {
            ModelState.AddModelError(nameof(model.Email), "Email is required.");
            return View(model);
        }

        if (await _db.Users.AnyAsync(u => u.Email == email))
        {
            ModelState.AddModelError("", "Email already registered.");
            return View(model);
        }

        var phone = model.Phone?.Trim();

        if (!string.IsNullOrWhiteSpace(phone) &&
            await _db.Users.AnyAsync(u => u.Phone == phone))
        {
            ModelState.AddModelError("", "Phone number already registered.");
            return View(model);
        }

        var userRole = await _db.Roles
            .FirstOrDefaultAsync(r => r.RoleName == "User");

        if (userRole == null)
        {
            _logger.LogError("User role not found in database.");

            ModelState.AddModelError(
                "",
                "Registration is temporarily unavailable."
            );

            return View(model);
        }

        var user = new User
        {
            FullName = model.FullName!,
            Email = email,
            Phone = phone,
            Password = model.Password,
            RoleId = userRole.RoleId,
            IsActive = true
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        user = await _db.Users
            .Include(u => u.Role)
            .FirstAsync(u => u.UserId == user.UserId);

        await SignInUserAsync(user);

        TempData["Success"] = "Account created successfully!";

        return RedirectToAction("Index", "Home");
    }

    // ============================================================
    // REGISTER OTP - STEP 1
    // ============================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SendRegisterOtp(RegisterViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.FullName) ||
            string.IsNullOrWhiteSpace(model.Email) ||
            string.IsNullOrWhiteSpace(model.Phone) ||
            string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError("", "All fields are required.");
            return View("Register", model);
        }

        if (model.Password != model.ConfirmPassword)
        {
            ModelState.AddModelError("", "Passwords do not match.");
            return View("Register", model);
        }

        var email = model.Email.Trim();
        var phone = model.Phone.Trim();

        if (await _db.Users.AnyAsync(u => u.Email == email))
        {
            ModelState.AddModelError("", "Email already registered.");
            return View("Register", model);
        }

        if (await _db.Users.AnyAsync(u => u.Phone == phone))
        {
            ModelState.AddModelError("", "Phone number already registered.");
            return View("Register", model);
        }

        var (success, error) = await _otp.SendOtpAsync(phone, "Register");

        if (!success)
        {
            ModelState.AddModelError(
                "",
                error ?? "Failed to send OTP."
            );

            return View("Register", model);
        }

        TempData["Reg_FullName"] = model.FullName;
        TempData["Reg_Email"] = email;
        TempData["Reg_Phone"] = phone;
        TempData["Reg_Password"] = model.Password;

        return RedirectToAction(nameof(VerifyRegisterOtp));
    }

    // ============================================================
    // REGISTER OTP - STEP 2
    // ============================================================

    [HttpGet]
    public IActionResult VerifyRegisterOtp()
    {
        var phone = TempData["Reg_Phone"] as string;

        if (string.IsNullOrEmpty(phone))
            return RedirectToAction(nameof(Register));

        TempData.Keep("Reg_FullName");
        TempData.Keep("Reg_Email");
        TempData.Keep("Reg_Phone");
        TempData.Keep("Reg_Password");

        ViewBag.Phone = phone;

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyRegisterOtp(string otp)
    {
        var phone = TempData["Reg_Phone"] as string;
        var fullName = TempData["Reg_FullName"] as string;
        var email = TempData["Reg_Email"] as string;
        var password = TempData["Reg_Password"] as string;

        if (string.IsNullOrEmpty(phone) ||
            string.IsNullOrEmpty(email) ||
            string.IsNullOrEmpty(password))
        {
            return RedirectToAction(nameof(Register));
        }

        TempData.Keep("Reg_FullName");
        TempData.Keep("Reg_Email");
        TempData.Keep("Reg_Phone");
        TempData.Keep("Reg_Password");

        var (success, error) =
            await _otp.VerifyOtpAsync(phone, otp, "Register");

        if (!success)
        {
            ModelState.AddModelError(
                "",
                error ?? "Invalid OTP."
            );

            ViewBag.Phone = phone;
            return View();
        }

        if (await _db.Users.AnyAsync(u =>
            u.Email == email || u.Phone == phone))
        {
            TempData["Error"] =
                "Email or phone number is already registered.";

            return RedirectToAction(nameof(Register));
        }

        var userRole = await _db.Roles
            .FirstOrDefaultAsync(r => r.RoleName == "User");

        if (userRole == null)
        {
            TempData["Error"] = "Registration is temporarily unavailable.";
            return RedirectToAction(nameof(Register));
        }

        var user = new User
        {
            FullName = fullName!,
            Email = email,
            Phone = phone,
            Password = password,
            RoleId = userRole.RoleId,
            IsActive = true
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        user = await _db.Users
            .Include(u => u.Role)
            .FirstAsync(u => u.UserId == user.UserId);

        await SignInUserAsync(user);

        TempData["Success"] = "Account created successfully!";

        return RedirectToAction("Index", "Home");
    }

    // ============================================================
    // GOOGLE LOGIN - STEP 1
    // ============================================================

    [HttpGet]
    public IActionResult GoogleLogin(string? returnUrl = null)
    {
        if (!string.IsNullOrEmpty(returnUrl) &&
            !Url.IsLocalUrl(returnUrl))
        {
            returnUrl = null;
        }

        var redirectUrl = Url.Action(
            nameof(GoogleCallback),
            "Auth",
            new { returnUrl }
        );

        var properties = new AuthenticationProperties
        {
            RedirectUri = redirectUrl
        };

        return Challenge(
            properties,
            GoogleDefaults.AuthenticationScheme
        );
    }

    // ============================================================
    // GOOGLE CALLBACK - STEP 2
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> GoogleCallback(
        string? returnUrl = null)
    {
        try
        {
            if (!string.IsNullOrEmpty(returnUrl) &&
                !Url.IsLocalUrl(returnUrl))
            {
                returnUrl = null;
            }

            // Read existing Google authentication ticket.
            // Do not overwrite the ExternalTemp cookie here.

            var result = await HttpContext.AuthenticateAsync(
                ExternalScheme
            );

            if (!result.Succeeded || result.Principal == null)
            {
                _logger.LogWarning(
                    "Google external authentication ticket not found."
                );

                TempData["Error"] =
                    "Google login session expired. Please try again.";

                return RedirectToAction(nameof(Login));
            }

            var principal = result.Principal;

            var email =
                principal.FindFirstValue(ClaimTypes.Email)
                ?? principal.FindFirstValue("email");

            var googleName =
                principal.FindFirstValue(ClaimTypes.Name)
                ?? principal.FindFirstValue("name");

            if (string.IsNullOrWhiteSpace(email))
            {
                await HttpContext.SignOutAsync(ExternalScheme);

                TempData["Error"] =
                    "Google did not provide an email address.";

                return RedirectToAction(nameof(Login));
            }

            email = email.Trim();

            // Find existing account.

            var user = await _db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == email);

            // EXISTING USER

            if (user != null)
            {
                if (!user.IsActive)
                {
                    await HttpContext.SignOutAsync(ExternalScheme);

                    TempData["Error"] =
                        "Your account is inactive. Please contact support.";

                    return RedirectToAction(nameof(Login));
                }

                // Existing Google account with incomplete profile.
                if (string.IsNullOrWhiteSpace(user.Password))
                {
                    TempData["GoogleReturnUrl"] = returnUrl;

                    return RedirectToAction(nameof(CompleteProfile));
                }

                // Existing account - direct login.

                await SignInUserAsync(user);

                await HttpContext.SignOutAsync(ExternalScheme);

                if (!string.IsNullOrEmpty(returnUrl))
                    return Redirect(returnUrl);

                return user.Role?.RoleName == "Admin"
                    ? RedirectToAction("Dashboard", "Admin")
                    : RedirectToAction("Index", "Home");
            }

            // NEW USER - COMPLETE PROFILE

            TempData["GoogleReturnUrl"] = returnUrl;

            ViewBag.GoogleName = googleName;

            return RedirectToAction(nameof(CompleteProfile));
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Google authentication callback failed."
            );

            await HttpContext.SignOutAsync(ExternalScheme);

            TempData["Error"] =
                "Unable to complete Google login. Please try again.";

            return RedirectToAction(nameof(Login));
        }
    }

    // ============================================================
    // GOOGLE COMPLETE PROFILE - GET
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> CompleteProfile()
    {
        var result = await HttpContext.AuthenticateAsync(
            ExternalScheme
        );

        if (!result.Succeeded || result.Principal == null)
        {
            TempData["Error"] =
                "Google session expired. Please sign in again.";

            return RedirectToAction(nameof(Login));
        }

        var email =
            result.Principal.FindFirstValue(ClaimTypes.Email)
            ?? result.Principal.FindFirstValue("email");

        var name =
            result.Principal.FindFirstValue(ClaimTypes.Name)
            ?? result.Principal.FindFirstValue("name");

        if (string.IsNullOrWhiteSpace(email))
        {
            return RedirectToAction(nameof(Login));
        }

        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Email == email);

        var model = new CompleteProfileViewModel
        {
            Email = email,
            FullName = user?.FullName
                ?? name
                ?? email.Split('@')[0]
        };

        ViewBag.ReturnUrl = TempData.Peek("GoogleReturnUrl");

        return View(model);
    }

    // ============================================================
    // GOOGLE COMPLETE PROFILE - POST
    // ============================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteProfile(
        CompleteProfileViewModel model)
    {
        var result = await HttpContext.AuthenticateAsync(
            ExternalScheme
        );

        if (!result.Succeeded || result.Principal == null)
        {
            TempData["Error"] =
                "Google session expired. Please sign in again.";

            return RedirectToAction(nameof(Login));
        }

        var email =
            result.Principal.FindFirstValue(ClaimTypes.Email)
            ?? result.Principal.FindFirstValue("email");

        if (string.IsNullOrWhiteSpace(email))
        {
            await HttpContext.SignOutAsync(ExternalScheme);

            return RedirectToAction(nameof(Login));
        }

        email = email.Trim();

        if (!ModelState.IsValid)
        {
            ViewBag.ReturnUrl = TempData.Peek("GoogleReturnUrl");
            return View(model);
        }

        var phone = model.Phone?.Trim();

        if (string.IsNullOrWhiteSpace(phone))
        {
            ModelState.AddModelError(
                nameof(model.Phone),
                "Phone number is required."
            );

            return View(model);
        }

        // Find account again to avoid duplicate account creation.

        var existingUser = await _db.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == email);

        if (existingUser != null && !existingUser.IsActive)
        {
            await HttpContext.SignOutAsync(ExternalScheme);

            TempData["Error"] = "Your account is inactive.";

            return RedirectToAction(nameof(Login));
        }

        // Phone must not belong to another account.

        var phoneExists = await _db.Users.AnyAsync(u =>
            u.Phone == phone &&
            (existingUser == null ||
             u.UserId != existingUser.UserId));

        if (phoneExists)
        {
            ModelState.AddModelError(
                nameof(model.Phone),
                "Phone number is already registered."
            );

            ViewBag.ReturnUrl = TempData.Peek("GoogleReturnUrl");
            return View(model);
        }

        // New account or existing incomplete Google account.

        if (existingUser == null)
        {
            var userRole = await _db.Roles
                .FirstOrDefaultAsync(r => r.RoleName == "User");

            if (userRole == null)
            {
                _logger.LogError("User role not found.");

                ModelState.AddModelError(
                    "",
                    "Registration is temporarily unavailable."
                );

                return View(model);
            }

            var user = new User
            {
                FullName = model.FullName?.Trim()
                    ?? email.Split('@')[0],

                Email = email,
                Phone = phone,
                Password = model.Password,
                RoleId = userRole.RoleId,
                IsActive = true
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            existingUser = await _db.Users
                .Include(u => u.Role)
                .FirstAsync(u => u.UserId == user.UserId);
        }
        else
        {
            // Update existing incomplete Google account.
            // Do not create a duplicate user.

            existingUser.FullName = model.FullName?.Trim()
                ?? existingUser.FullName;

            existingUser.Phone = phone;

            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                existingUser.Password = model.Password;
            }

            await _db.SaveChangesAsync();

            existingUser = await _db.Users
                .Include(u => u.Role)
                .FirstAsync(u => u.UserId == existingUser.UserId);
        }

        // Final application login.

        await SignInUserAsync(existingUser);

        // Clear temporary Google authentication.

        await HttpContext.SignOutAsync(ExternalScheme);

        var savedReturnUrl =
            TempData["GoogleReturnUrl"] as string;

        TempData["Success"] =
            "Your account is ready! Welcome to ValousWorld.";

        if (!string.IsNullOrEmpty(savedReturnUrl) &&
            Url.IsLocalUrl(savedReturnUrl))
        {
            return Redirect(savedReturnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    // ============================================================
    // LOGOUT
    // ============================================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        await HttpContext.SignOutAsync(ExternalScheme);

        Response.Cookies.Delete("access_token");
        Response.Cookies.Delete("refresh_token");

        return RedirectToAction(nameof(Login));
    }

    // ============================================================
    // SIGN IN USER - COOKIE + JWT + REFRESH TOKEN
    // ============================================================

    private async Task SignInUserAsync(User user)
    {
        var accessToken =
            _tokenService.GenerateAccessToken(user);

        var refreshToken =
            _tokenService.GenerateRefreshToken();

        _db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.UserId,
            Token = refreshToken,
            ExpiryDate = DateTime.UtcNow.AddDays(7)
        });

        await _db.SaveChangesAsync();

        Response.Cookies.Append(
            "access_token",
            accessToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddHours(1),
                Path = "/"
            }
        );

        Response.Cookies.Append(
            "refresh_token",
            refreshToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                Path = "/"
            }
        );

        var claims = new List<Claim>
        {
            new(
                ClaimTypes.NameIdentifier,
                user.UserId.ToString()
            ),

            new(
                ClaimTypes.Name,
                user.FullName ?? ""
            ),

            new(
                ClaimTypes.Role,
                user.Role?.RoleName ?? "User"
            )
        };

        if (!string.IsNullOrWhiteSpace(user.Email))
        {
            claims.Add(
                new Claim(ClaimTypes.Email, user.Email)
            );
        }

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(1),
                AllowRefresh = true
            }
        );
    }
}
