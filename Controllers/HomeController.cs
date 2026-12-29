using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ValousWorld.Web.Data;

namespace ValousWorld.Web.Controllers;

public class HomeController : Controller
{
    private const int PageSize = 25; 

    private readonly AppDbContext _db;
    public HomeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(int page = 1)
    {
        if (page < 1) page = 1;

        // ---------- Paged new-arrival products ----------
        var baseQuery = _db.Products
            .Include(p => p.Category)
            .Where(p => p.Category.IsActive && p.IsNewArrival && p.IsActive);

        var totalCount = await baseQuery.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        if (page > totalPages) page = totalPages;

        var products = await baseQuery.AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();
        
        // ---------- View data ----------
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages  = totalPages;
        ViewBag.TotalCount  = totalCount;
        ViewBag.PageSize    = PageSize;

        ViewBag.Categories = await _db.Categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();

            // ---------- latest uploaded product image for each category ----------
            var latestPerCategory = await _db.Products.AsNoTracking()
                .Where(p => p.IsActive
                            && p.Category.IsActive
                            && !string.IsNullOrEmpty(p.Image1))
                .OrderByDescending(p => p.CreatedAt)
                .ThenByDescending(p => p.ProductId)
                .Select(p => new { p.CategoryId, p.Image1 })
                .ToListAsync();

            ViewBag.CategoryImages = latestPerCategory
                .GroupBy(p => p.CategoryId)
                .ToDictionary(g => g.Key, g => g.First().Image1);    


        ViewBag.TotalProducts = await _db.Products
            .CountAsync(p => p.IsActive && p.Category.IsActive);

           var banners = await _db.HomeBanners
            .AsNoTracking()
            .Where(b => b.IsActive)
            .OrderByDescending(b => b.Id)
            .ToListAsync();

        ViewBag.HeroBanners = banners.Where(b => b.Position != "Bottom").ToList();
        ViewBag.BottomBanners = banners.Where(b => b.Position == "Bottom").ToList();

        ViewBag.InstagramAds = await _db.InstagramAds
            .AsNoTracking()
            .Where(a => a.IsActive)
            .OrderBy(a => a.DisplayOrder)
            .ThenByDescending(a => a.Id)
            .ToListAsync();    

        return View("~/Views/Home/Index.cshtml", products);
    }

    public IActionResult Privacy() => View();
    public IActionResult Terms() => View();
    public IActionResult Returns() => View();
    public IActionResult About() => View();
}