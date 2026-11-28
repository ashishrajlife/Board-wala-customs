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
    private readonly AppDbContext _db;
    private readonly ITokenService _tokenService;
    private readonly IOtpService _otp;

    public AuthController(AppDbContext db, ITokenService tokenService, IOtpService otp)
    {
        _db = db;
        _tokenService = tokenService;
        _otp = otp;
    }

    // ============================================================
    // LOGIN (Password) — UNCHANGED
    // ============================================================
    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var identifier = model.EmailOrPhone?.Trim() ?? "";

        // Look up by email OR phone (case-insensitive email)
        var user = await _db.Users.Include(u => u.Role)
            .FirstOrDefaultAsync(u =>
                u.Email == identifier || u.Phone == identifier);

        if (user == null || !user.IsActive || user.Password != model.Password)
        {
            ModelState.AddModelError("", "Invalid email/phone or password.");
            return View(model);
        }

        await SignInUserAsync(user);

        return user.Role!.RoleName == "Admin"
            ? RedirectToAction("Dashboard", "Admin")
            : RedirectToAction("Index", "Home");
    }

    // ============================================================
    // REGISTER — Direct (no OTP)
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

        if (await _db.Users.AnyAsync(u => u.Email == model.Email))
        {
            ModelState.AddModelError("", "Email already registered.");
            return View(model);
        }

        if (!string.IsNullOrWhiteSpace(model.Phone) &&
            await _db.Users.AnyAsync(u => u.Phone == model.Phone))
        {
            ModelState.AddModelError("", "Phone number already registered.");
            return View(model);
        }

        var userRole = await _db.Roles.FirstAsync(r => r.RoleName == "User");

        var user = new User
        {
            FullName = model.FullName!,
            Email = model.Email,
            Phone = model.Phone,
            Password = model.Password,
            RoleId = userRole.RoleId,
            IsActive = true
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        user = await _db.Users.Include(u => u.Role)
            .FirstAsync(u => u.UserId == user.UserId);

        await SignInUserAsync(user);

        TempData["Success"] = "Account created successfully!";
        return RedirectToAction("Index", "Home");
    }

    // Called by register form — sends OTP for phone verification
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SendRegisterOtp(RegisterViewModel model)
    {
        // Validate name/email/phone/password all present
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

        // Check duplicates
        if (await _db.Users.AnyAsync(u => u.Email == model.Email))
        {
            ModelState.AddModelError("", "Email already registered.");
            return View("Register", model);
        }

        if (await _db.Users.AnyAsync(u => u.Phone == model.Phone))
        {
            ModelState.AddModelError("", "Phone number already registered.");
            return View("Register", model);
        }

        // Send OTP
        var (success, error) = await _otp.SendOtpAsync(model.Phone, "Register");

        if (!success)
        {
            ModelState.AddModelError("", error ?? "Failed to send OTP.");
            return View("Register", model);
        }

        // Save form data in TempData (so OTP page can use it)
        TempData["Reg_FullName"] = model.FullName;
        TempData["Reg_Email"] = model.Email;
        TempData["Reg_Phone"] = model.Phone;
        TempData["Reg_Password"] = model.Password;

        return RedirectToAction(nameof(VerifyRegisterOtp));
    }

    // ============================================================
    // REGISTER — Step 2: OTP verification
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

        if (string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(email))
            return RedirectToAction(nameof(Register));

        TempData.Keep("Reg_FullName");
        TempData.Keep("Reg_Email");
        TempData.Keep("Reg_Phone");
        TempData.Keep("Reg_Password");

        var (success, error) = await _otp.VerifyOtpAsync(phone, otp, "Register");

        if (!success)
        {
            ModelState.AddModelError("", error ?? "Invalid OTP.");
            ViewBag.Phone = phone;
            return View();
        }

        // Create user
        var userRole = await _db.Roles.FirstAsync(r => r.RoleName == "User");

        var user = new User
        {
            FullName = fullName!,
            Email = email,
            Phone = phone,
            Password = password,     // plain text as per your choice
            RoleId = userRole.RoleId,
            IsActive = true
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        // Reload with Role
        user = await _db.Users.Include(u => u.Role)
            .FirstAsync(u => u.UserId == user.UserId);

        // Auto-login
        await SignInUserAsync(user);

        TempData["Success"] = "Account created successfully!";
        return RedirectToAction("Index", "Home");
    }

    // ============================================================
    // LOGOUT
    // ============================================================
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        // 1. Main auth cookie clear
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        // 2. Temp external cookie clear (Google profile-complete flow ke liye)
        await HttpContext.SignOutAsync("ExternalTemp");

        // 3. JWT cookies clear (agar use ho rahe hain)
        Response.Cookies.Delete("access_token");
        Response.Cookies.Delete("refresh_token");

        return RedirectToAction("Login", "Auth");
    }

    // ============================================================
    // HELPER — Sign in user (cookie + JWT + refresh token)
    // ============================================================
    private async Task SignInUserAsync(User user)
    {
        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();

        _db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.UserId,
            Token = refreshToken,
            ExpiryDate = DateTime.UtcNow.AddDays(7)
        });
        await _db.SaveChangesAsync();

        Response.Cookies.Append("access_token", accessToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddHours(1)
        });
        Response.Cookies.Append("refresh_token", refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddDays(7)
        });

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name, user.FullName ?? ""),
            new(ClaimTypes.Role, user.Role?.RoleName ?? "User")
        };

        if (!string.IsNullOrWhiteSpace(user.Email))
            claims.Add(new Claim(ClaimTypes.Email, user.Email));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));
    }

    // ============================================================
// GOOGLE OAUTH — Step 1
// ============================================================
[HttpGet]
public IActionResult GoogleLogin(string? returnUrl = null)
{
    var redirectUrl = Url.Action(nameof(GoogleCallback), "Auth", new { returnUrl });
    var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
    return Challenge(properties, GoogleDefaults.AuthenticationScheme);
}

// ============================================================
// GOOGLE OAUTH — Step 2 (callback)
// ============================================================

[HttpGet]
public async Task<IActionResult> CompleteProfile()
{
    var result = await HttpContext.AuthenticateAsync("ExternalTemp");
    if (!result.Succeeded || result.Principal == null)
        return RedirectToAction(nameof(Login));

    var email = result.Principal.FindFirstValue(ClaimTypes.Email);
    var name  = result.Principal.FindFirstValue(ClaimTypes.Name);

    if (string.IsNullOrWhiteSpace(email))
        return RedirectToAction(nameof(Login));

    return View(new CompleteProfileViewModel
    {
        Email    = email,
        FullName = name ?? email.Split('@')[0]
    });
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> CompleteProfile(CompleteProfileViewModel model)
{
    var result = await HttpContext.AuthenticateAsync("ExternalTemp");
    if (!result.Succeeded || result.Principal == null)
        return RedirectToAction(nameof(Login));

    var email = result.Principal.FindFirstValue(ClaimTypes.Email);
    if (string.IsNullOrWhiteSpace(email))
        return RedirectToAction(nameof(Login));

    if (!ModelState.IsValid)
        return View(model);

    // Duplicate checks (email temp cookie se aa raha hai, override mat karo)
    if (await _db.Users.AnyAsync(u => u.Phone == model.Phone))
    {
        ModelState.AddModelError(nameof(model.Phone), "Phone already registered.");
        return View(model);
    }
    if (await _db.Users.AnyAsync(u => u.Email == model.Email && u.Email != email))
    {
        ModelState.AddModelError(nameof(model.Email), "Email already registered.");
        return View(model);
    }

    var userRole = await _db.Roles.FirstAsync(r => r.RoleName == "User");

    var user = new User
    {
        FullName = model.FullName,
        Email    = email,                 // Google email hi rakho (safe)
        Phone    = model.Phone,
        Password = model.Password,        // ab password set hai
        RoleId   = userRole.RoleId,
        IsActive = true
    };

    _db.Users.Add(user);
    await _db.SaveChangesAsync();

    user = await _db.Users.Include(u => u.Role)
        .FirstAsync(u => u.UserId == user.UserId);

    await SignInUserAsync(user);                         // ab main cookie
    await HttpContext.SignOutAsync("ExternalTemp");      // temp cookie clear

    TempData["Success"] = "Account ready! Welcome.";
    return RedirectToAction("Index", "Home");
}


[HttpGet]
public async Task<IActionResult> GoogleCallback(string? returnUrl = null)
{
    // Ab Google ki jagah temp cookie se authenticate karo
    var result = await HttpContext.AuthenticateAsync("ExternalTemp");
    if (!result.Succeeded || result.Principal == null)
    {
        TempData["Error"] = "Google login failed. Please try again.";
        return RedirectToAction(nameof(Login));
    }

    var email = result.Principal.FindFirstValue(ClaimTypes.Email);
    var name  = result.Principal.FindFirstValue(ClaimTypes.Name);

    if (string.IsNullOrWhiteSpace(email))
    {
        TempData["Error"] = "Google did not return an email address.";
        await HttpContext.SignOutAsync("ExternalTemp");
        return RedirectToAction(nameof(Login));
    }

    var user = await _db.Users.Include(u => u.Role)
        .FirstOrDefaultAsync(u => u.Email == email);

    // ---------- NAYA USER ----------
    if (user == null)
    {
        // Temp cookie me identity rakho, profile page pe bhejo
        var tempClaims = new List<Claim>
        {
            new(ClaimTypes.Email, email),
            new(ClaimTypes.Name, string.IsNullOrWhiteSpace(name) ? email.Split('@')[0] : name)
        };
        var tempIdentity = new ClaimsIdentity(tempClaims, "ExternalTemp");
        await HttpContext.SignInAsync("ExternalTemp", new ClaimsPrincipal(tempIdentity));

        // Main app cookie abhi mat do — profile complete hone ke baad milegi
        return RedirectToAction(nameof(CompleteProfile));
    }

    // ---------- EXISTING USER ----------
    if (!user.IsActive)
    {
        TempData["Error"] = "Your account is inactive.";
        await HttpContext.SignOutAsync("ExternalTemp");
        return RedirectToAction(nameof(Login));
    }

    // Agar existing user ka password null hai (pehle Google se bana tha,
    // profile complete nahi hui) — usko bhi profile pe bhejo
    if (string.IsNullOrWhiteSpace(user.Password))
    {
        var tempClaims = new List<Claim>
        {
            new(ClaimTypes.Email, email),
            new(ClaimTypes.Name, user.FullName ?? email.Split('@')[0]),
            new(ClaimTypes.NameIdentifier, user.UserId.ToString())
        };
        var tempIdentity = new ClaimsIdentity(tempClaims, "ExternalTemp");
        await HttpContext.SignInAsync("ExternalTemp", new ClaimsPrincipal(tempIdentity));
        return RedirectToAction(nameof(CompleteProfile));
    }

    // Sab theek — login karo
    await SignInUserAsync(user);
    await HttpContext.SignOutAsync("ExternalTemp");   // temp cookie clear

    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        return Redirect(returnUrl);

    return user.Role!.RoleName == "Admin"
        ? RedirectToAction("Dashboard", "Admin")
        : RedirectToAction("Index", "Home");
}

}