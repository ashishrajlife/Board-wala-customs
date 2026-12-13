using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ValousWorld.Web.Data;
using ValousWorld.Web.Models.Entities;
using ValousWorld.Web.Services;

namespace ValousWorld.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Admin/HomeContent")]
    public class AdminHomeContentController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IFileService _files;

        public AdminHomeContentController(AppDbContext db, IFileService files)
        {
            _db = db;
            _files = files;
        }

        // ---------- INDEX ----------
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            ViewBag.Banners = await _db.HomeBanners
                .OrderBy(b => b.Placement).ThenBy(b => b.SortOrder)
                .ToListAsync();
            ViewBag.Sections = await _db.HomeSections
                .OrderBy(s => s.SortOrder).ThenBy(s => s.HomeSectionId)
                .ToListAsync();
            ViewBag.Categories = await _db.Categories
                .Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
            return View();
        }

        // ---------- BANNER (create + edit) ----------
        [HttpGet("Banner")]
        [HttpGet("Banner/{id:int}")]
        public async Task<IActionResult> Banner(int? id)
        {
            HomeBanner model = id.HasValue
                ? await _db.HomeBanners.FindAsync(id.Value) ?? new HomeBanner()
                : new HomeBanner { IsActive = true, SortOrder = 0, MediaType = "image" };

            ViewBag.Categories = await _db.Categories
                .Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
            return View(model);
        }

        
        [HttpPost("Banner")]
[HttpPost("Banner/{id:int}")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Banner(
    HomeBanner model,
    IFormFile? DesktopFile,
    IFormFile? MobileFile,
    bool RemoveMobile = false)
{
    ModelState.Remove(nameof(HomeBanner.DesktopImage));
    ModelState.Remove(nameof(HomeBanner.MobileImage));

    var isCreate = model.HomeBannerId == 0;
    var existing = isCreate ? null : await _db.HomeBanners.FindAsync(model.HomeBannerId);

    if (isCreate && DesktopFile == null)
        ModelState.AddModelError("DesktopFile", "Desktop file is required on create.");

    var validPlacements = new[] { "Hero", "Tiles", "Banner2", "Banner3" };
    if (!validPlacements.Contains(model.Placement))
        ModelState.AddModelError(nameof(model.Placement), "Invalid placement.");

    // ✅ Category select hui to LinkUrl auto-set
    if (model.CategoryId.HasValue && model.CategoryId.Value > 0)
    {
        var catExists = await _db.Categories
            .AnyAsync(c => c.CategoryId == model.CategoryId.Value && c.IsActive);
        if (!catExists)
        {
            ModelState.AddModelError(nameof(model.CategoryId), "Selected category does not exist.");
        }
        else
        {
            model.LinkUrl = "/category/" + model.CategoryId.Value;
        }
    }
    else
    {
        // Custom LinkUrl use karo (agar diya hai)
        model.CategoryId = null;
    }

    if (!ModelState.IsValid)
    {
        ViewBag.Categories = await _db.Categories
            .Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
        if (existing != null)
        {
            model.DesktopImage = existing.DesktopImage;
            model.MobileImage = existing.MobileImage;
        }
        return View(model);
    }

    // Desktop: video ya image — extension se detect
    if (DesktopFile != null)
    {
        var ext = Path.GetExtension(DesktopFile.FileName).ToLowerInvariant();
        bool isVideo = ext == ".mp4" || ext == ".webm";

        string newPath;
        if (isVideo)
        {
            newPath = await _files.SaveVideoAsync(DesktopFile, "banners");
            model.MediaType = "video";
        }
        else
        {
            newPath = await _files.SaveImageAsync(DesktopFile, "banners");
            model.MediaType = "image";
        }

        if (existing != null && !string.IsNullOrEmpty(existing.DesktopImage))
            _files.DeleteImage(existing.DesktopImage);

        model.DesktopImage = newPath;
    }
    else if (existing != null)
    {
        model.DesktopImage = existing.DesktopImage;
        model.MediaType = existing.MediaType;
    }

    // Mobile image
    if (RemoveMobile && existing != null && !string.IsNullOrEmpty(existing.MobileImage))
    {
        _files.DeleteImage(existing.MobileImage);
        model.MobileImage = null;
    }
    else if (MobileFile != null)
    {
        var newPath = await _files.SaveImageAsync(MobileFile, "banners");
        if (existing != null && !string.IsNullOrEmpty(existing.MobileImage))
            _files.DeleteImage(existing.MobileImage);
        model.MobileImage = newPath;
    }
    else if (existing != null)
    {
        model.MobileImage = existing.MobileImage;
    }

    if (isCreate)
    {
        model.CreatedAt = DateTime.UtcNow;
        _db.HomeBanners.Add(model);
    }
    else
    {
        existing!.Placement = model.Placement;
        existing.DesktopImage = model.DesktopImage;
        existing.MobileImage = model.MobileImage;
        existing.MediaType = model.MediaType;
        existing.Subtitle = model.Subtitle;
        existing.Title = model.Title;
        existing.ButtonText = model.ButtonText;
        existing.LinkUrl = model.LinkUrl;
        existing.CategoryId = model.CategoryId;
        existing.SortOrder = model.SortOrder;
        existing.IsActive = model.IsActive;
    }

    await _db.SaveChangesAsync();
    TempData["Success"] = isCreate ? "Banner created." : "Banner updated.";
    return RedirectToAction(nameof(Index));
}


        [HttpPost("Banner/Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BannerDelete(int id)
        {
            var b = await _db.HomeBanners.FindAsync(id);
            if (b == null) return NotFound();

            if (!string.IsNullOrEmpty(b.DesktopImage)) _files.DeleteImage(b.DesktopImage);
            if (!string.IsNullOrEmpty(b.MobileImage))  _files.DeleteImage(b.MobileImage);

            _db.HomeBanners.Remove(b);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Banner deleted.";
            return RedirectToAction(nameof(Index));
        }

        // ---------- SECTION (create + edit) ----------
        [HttpGet("Section")]
        [HttpGet("Section/{id:int}")]
        public async Task<IActionResult> Section(int? id)
        {
            HomeSection model = id.HasValue
                ? await _db.HomeSections.FindAsync(id.Value) ?? new HomeSection()
                : new HomeSection { IsActive = true, ItemCount = 10, SortOrder = 0 }; // Defaults set
                
            ViewBag.Categories = await _db.Categories
                .Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
            return View(model);
        }

        [HttpPost("Section")]
        [HttpPost("Section/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Section(HomeSection model)
        {
            var validSources = new[] { "NewArrivals", "Featured", "Category" };
            if (!validSources.Contains(model.SourceType))
                ModelState.AddModelError(nameof(model.SourceType), "Invalid source type.");

            if (model.SourceType == "Category" && !model.CategoryId.HasValue)
                ModelState.AddModelError(nameof(model.CategoryId), "Category is required for Category source.");

            model.ItemCount = Math.Clamp(model.ItemCount, 2, 24);

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _db.Categories
                    .Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
                return View(model);
            }

            if (model.HomeSectionId == 0)
            {
                _db.HomeSections.Add(model);
                TempData["Success"] = "Section created.";
            }
            else
            {
                var existing = await _db.HomeSections.FindAsync(model.HomeSectionId);
                if (existing == null) return NotFound();
                existing.Title = model.Title;
                existing.Subtitle = model.Subtitle;
                existing.ButtonText = model.ButtonText;
                existing.ButtonLink = model.ButtonLink;
                existing.SourceType = model.SourceType;
                existing.CategoryId = model.SourceType == "Category" ? model.CategoryId : null;
                existing.ItemCount = model.ItemCount;
                existing.SortOrder = model.SortOrder;
                existing.IsActive = model.IsActive;
                TempData["Success"] = "Section updated.";
            }

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost("Section/Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SectionDelete(int id)
        {
            var s = await _db.HomeSections.FindAsync(id);
            if (s == null) return NotFound();
            _db.HomeSections.Remove(s);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Section deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}