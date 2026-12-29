using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ValousWorld.Web.Data;
using ValousWorld.Web.Models.Entities;

namespace ValousWorld.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _db;
    public AdminController(AppDbContext db) => _db = db;

    private static readonly HashSet<string> AllowedImageExts = new(StringComparer.OrdinalIgnoreCase)
        { ".jpg", ".jpeg", ".png", ".webp" };

    private static readonly HashSet<string> AllowedVideoExts = new(StringComparer.OrdinalIgnoreCase)
        { ".mp4", ".webm" };

    public async Task<IActionResult> Dashboard()
    {
        ViewBag.UserCount = await _db.Users.CountAsync();
        ViewBag.ProductCount = await _db.Products.CountAsync();
        ViewBag.CategoryCount = await _db.Categories.CountAsync();
        ViewBag.NewArrivals = await _db.Products.CountAsync(p => p.IsNewArrival);
        ViewBag.AnnouncementCount = await _db.Announcements.CountAsync(a => a.IsActive);
        ViewBag.OrderCount = await _db.Orders.CountAsync();
        ViewBag.OrderConfirmed = await _db.Orders.CountAsync(o => o.Status == "Confirmed");
        ViewBag.OrderShipped = await _db.Orders.CountAsync(o => o.Status == "Shipped");
        ViewBag.OrderDelivered = await _db.Orders.CountAsync(o => o.Status == "Delivered");
        ViewBag.OrderCancelled = await _db.Orders.CountAsync(o => o.Status == "Cancelled");
        ViewBag.CodPending = await _db.Orders.CountAsync(o =>
            o.PaymentMethod == "COD" &&
            o.PaymentStatus == "CodPending" &&
            o.Status != "Cancelled" &&
            o.Status != "Delivered");
        return View("~/Views/Admin/Dashboard.cshtml");
    }

    // ================= BANNER CONFIG =================
    [HttpGet]
public async Task<IActionResult> Banners()
{
    var banners = await _db.HomeBanners
        .AsNoTracking()
        .OrderByDescending(b => b.Id)
        .ToListAsync();

    ViewBag.Categories = await _db.Categories
        .AsNoTracking()
        .Where(c => c.IsActive)
        .OrderBy(c => c.Name)
        .ToListAsync();

    ViewBag.Products = await _db.Products
    .AsNoTracking()
    .Where(p => p.IsActive)
    .OrderBy(p => p.Name)
    .Select(p => new { p.ProductId, p.Name, p.CategoryId })
    .ToListAsync();

    return View("~/Views/Admin/Banners.cshtml", banners);
}

[HttpPost]
[ValidateAntiForgeryToken]
[RequestSizeLimit(104_857_600)]
public async Task<IActionResult> CreateBanner(
    IFormFile file,
    [FromServices] IWebHostEnvironment env,
    int? categoryId,
    int? productId,
    string? position)
{
    if (file == null || file.Length <= 0)
    {
        TempData["Error"] = "Select an image or video file.";
        return RedirectToAction(nameof(Banners));
    }

    var ext = Path.GetExtension(file.FileName);
    var isImage = AllowedImageExts.Contains(ext);
    var isVideo = AllowedVideoExts.Contains(ext);
    if (!isImage && !isVideo)
    {
        TempData["Error"] = "Only .jpg, .jpeg, .png, .webp, .mp4, .webm allowed.";
        return RedirectToAction(nameof(Banners));
    }

    var uploadRoot = Path.Combine(env.WebRootPath, "uploads", "banners");
    Directory.CreateDirectory(uploadRoot);

    var safeName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
    var diskPath = Path.Combine(uploadRoot, safeName);

    await using (var stream = System.IO.File.Create(diskPath))
    {
        await file.CopyToAsync(stream);
    }

    // Build LinkUrl based on dropdown selection:
    // product selected → /product/{id}
    // only category → /category/{id}
    // neither → null (Explore button hidden)
    // if only a product is selected, use that product's category
    if (!(categoryId > 0) && productId > 0)
        categoryId = await _db.Products.Where(p => p.ProductId == productId)
            .Select(p => (int?)p.CategoryId).FirstOrDefaultAsync();

    string? linkUrl = categoryId > 0 ? $"/shop?categoryId={categoryId}" : null;

    _db.HomeBanners.Add(new HomeBanner
    {
        Position = position == "Bottom" ? "Bottom" : "Hero",
        MediaType = isVideo ? "video" : "image",
        DesktopImage = $"/uploads/banners/{safeName}",
        ButtonText = linkUrl != null ? "Explore" : null,
        LinkUrl = linkUrl,
        IsActive = true,
        DisplayOrder = 1
    });

    await _db.SaveChangesAsync();
    TempData["Success"] = "Banner uploaded.";
    return RedirectToAction(nameof(Banners));
}

[HttpPost]
[ValidateAntiForgeryToken]
[RequestSizeLimit(104_857_600)]
public async Task<IActionResult> EditBanner(
    int id,
    IFormFile? file,
    [FromServices] IWebHostEnvironment env,
    int? categoryId,
    int? productId)
{
    var banner = await _db.HomeBanners.FindAsync(id);
    if (banner == null) return NotFound();

    if (file != null && file.Length > 0)
    {
        var ext = Path.GetExtension(file.FileName);
        var isImage = AllowedImageExts.Contains(ext);
        var isVideo = AllowedVideoExts.Contains(ext);
        if (!isImage && !isVideo)
        {
            TempData["Error"] = "Only .jpg, .jpeg, .png, .webp, .mp4, .webm allowed.";
            return RedirectToAction(nameof(Banners));
        }

        if (!string.IsNullOrWhiteSpace(banner.DesktopImage) &&
            banner.DesktopImage.StartsWith("/uploads/banners/"))
        {
            var relative = banner.DesktopImage.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(env.WebRootPath, relative);
            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }

        var uploadRoot = Path.Combine(env.WebRootPath, "uploads", "banners");
        Directory.CreateDirectory(uploadRoot);

        var safeName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
        var diskPath = Path.Combine(uploadRoot, safeName);

        await using (var stream = System.IO.File.Create(diskPath))
        {
            await file.CopyToAsync(stream);
        }

        banner.MediaType = isVideo ? "video" : "image";
        banner.DesktopImage = $"/uploads/banners/{safeName}";
    }

    // Update LinkUrl from dropdowns
    // if only a product is selected, use that product's category
    if (!(categoryId > 0) && productId > 0)
        categoryId = await _db.Products.Where(p => p.ProductId == productId)
            .Select(p => (int?)p.CategoryId).FirstOrDefaultAsync();

    string? linkUrl = categoryId > 0 ? $"/shop?categoryId={categoryId}" : null;

    banner.LinkUrl = linkUrl;
    banner.ButtonText = linkUrl != null ? "Explore" : null;

    await _db.SaveChangesAsync();
    TempData["Success"] = "Banner updated.";
    return RedirectToAction(nameof(Banners));
}

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteBanner(int id, [FromServices] IWebHostEnvironment env)
    {
        var banner = await _db.HomeBanners.FindAsync(id);
        if (banner == null) return NotFound();

        if (!string.IsNullOrWhiteSpace(banner.DesktopImage) &&
            banner.DesktopImage.StartsWith("/uploads/banners/"))
        {
            var relative = banner.DesktopImage.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(env.WebRootPath, relative);
            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }

        _db.HomeBanners.Remove(banner);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Banner removed.";
        return RedirectToAction(nameof(Banners));
    }

    
    // ================= INSTAGRAM ADS =================

[HttpGet]
public async Task<IActionResult> InstagramAds()
{
    var ads = await _db.InstagramAds
        .AsNoTracking()
        .OrderBy(a => a.DisplayOrder)
        .ThenByDescending(a => a.Id)
        .ToListAsync();

    return View("~/Views/Admin/InstagramAds.cshtml", ads);
}

[HttpPost]
[ValidateAntiForgeryToken]
[RequestSizeLimit(104_857_600)]
public async Task<IActionResult> CreateInstagramAd(string url, string? type, IFormFile? file,
    [FromServices] IWebHostEnvironment env)
{
    if (string.IsNullOrWhiteSpace(url) ||
        !Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
        !(uri.Host.Contains("instagram.com")))
    {
        TempData["Error"] = "Enter a valid Instagram link (instagram.com).";
        return RedirectToAction(nameof(InstagramAds));
    }

    // Auto-detect type from URL: reels URLs contain "/reel/" or "/reels/"
    var normalizedType = (type ?? "").ToLowerInvariant();
    if (normalizedType != "reel" && normalizedType != "post")
    {
        normalizedType = url.Contains("/reel/", StringComparison.OrdinalIgnoreCase) ||
                         url.Contains("/reels/", StringComparison.OrdinalIgnoreCase)
                         ? "reel" : "post";
    }

    string? mediaUrl = null;
    if (file != null && file.Length > 0)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var isVideo = AllowedVideoExts.Contains(ext);
        if (!isVideo && !AllowedImageExts.Contains(ext))
        {
            TempData["Error"] = "Only .jpg, .jpeg, .png, .webp, .mp4, .webm allowed.";
            return RedirectToAction(nameof(InstagramAds));
        }

        var folder = Path.Combine(env.WebRootPath, "uploads", "instagram");
        Directory.CreateDirectory(folder);
        var name = $"{Guid.NewGuid():N}{ext}";
        await using (var stream = System.IO.File.Create(Path.Combine(folder, name)))
        {
            await file.CopyToAsync(stream);
        }
        mediaUrl = $"/uploads/instagram/{name}";
        normalizedType = isVideo ? "reel" : "post";
    }

    var nextOrder = (await _db.InstagramAds
        .Select(a => (int?)a.DisplayOrder)
        .MaxAsync() ?? 0) + 1;

    _db.InstagramAds.Add(new InstagramAd
    {
        Url = url.Trim(),
        MediaUrl = mediaUrl,
        Type = normalizedType,
        DisplayOrder = nextOrder,
        IsActive = true
    });

    await _db.SaveChangesAsync();
    TempData["Success"] = "Instagram ad added.";
    return RedirectToAction(nameof(InstagramAds));
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteInstagramAd(int id, [FromServices] IWebHostEnvironment env)
{
    var ad = await _db.InstagramAds.FindAsync(id);
    if (ad == null) return NotFound();

    if (ad.MediaUrl?.StartsWith("/uploads/instagram/") == true) 
    {
        var path = Path.Combine(env.WebRootPath, "uploads", "instagram", Path.GetFileName(ad.MediaUrl));
        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
    }

    _db.InstagramAds.Remove(ad);
    await _db.SaveChangesAsync();
    TempData["Success"] = "Instagram ad removed.";
    return RedirectToAction(nameof(InstagramAds));
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> ToggleInstagramAd(int id)
{
    var ad = await _db.InstagramAds.FindAsync(id);
    if (ad == null) return NotFound();

    ad.IsActive = !ad.IsActive;
    await _db.SaveChangesAsync();
    TempData["Success"] = "Status updated.";
    return RedirectToAction(nameof(InstagramAds));
}
}