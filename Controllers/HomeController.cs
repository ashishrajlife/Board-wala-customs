using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ValousWorld.Web.Data;
using ValousWorld.Web.Models.Entities;
using ValousWorld.Web.Models.ViewModels;

namespace ValousWorld.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        private const int ShopPageSize = 24;

        public HomeController(AppDbContext db) => _db = db;

        // ---------- HOME (image-driven storefront) ----------
        public async Task<IActionResult> Index()
        {
            // Layout depends on these — keep them.
            ViewBag.Categories = await _db.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.TotalProducts = await _db.Products
                .CountAsync(p => p.IsActive && p.Category.IsActive);

            var banners = await _db.HomeBanners
                .Where(b => b.IsActive)
                .OrderBy(b => b.SortOrder)
                .ThenBy(b => b.HomeBannerId)
                .ToListAsync();

            var sectionDefs = await _db.HomeSections
                .Where(s => s.IsActive)
                .OrderBy(s => s.SortOrder)
                .ThenBy(s => s.HomeSectionId)
                .ToListAsync();

            var vm = new HomeViewModel { Banners = banners };

            foreach (var s in sectionDefs)
            {
                var q = _db.Products
                    .Include(p => p.Category)
                    .Where(p => p.IsActive && p.Category.IsActive);

                switch (s.SourceType)
                {
                    case "NewArrivals":
                        q = q.Where(p => p.IsNewArrival);
                        break;
                    case "Featured":
                        q = q.Where(p => p.IsFeatured);
                        break;
                    case "Category":
                        if (s.CategoryId.HasValue)
                            q = q.Where(p => p.CategoryId == s.CategoryId.Value);
                        else
                            q = q.Where(p => false); // no category → empty
                        break;
                    default:
                        q = q.Where(p => false);
                        break;
                }

                var take = Math.Clamp(s.ItemCount, 2, 24);

                var products = await q
                    .OrderByDescending(p => p.CreatedAt)
                    .ThenByDescending(p => p.ProductId)
                    .Take(take)
                    .ToListAsync();

                vm.Sections.Add(new HomeSectionVm { Section = s, Products = products });
            }

            return View(vm);
        }

        // ---------- SHOP (old New Arrivals grid, now at /shop) ----------
        [Route("shop")]
        public async Task<IActionResult> Shop(int page = 1, string? q = null)
        {
            if (page < 1) page = 1;

            ViewBag.Categories = await _db.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();

            var query = _db.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive && p.Category.IsActive);

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                query = query.Where(p => EF.Functions.Like(p.Name, $"%{term}%"));
            }

            var total = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)ShopPageSize));
            if (page > totalPages) page = totalPages;

            var items = await query
                .OrderByDescending(p => p.CreatedAt)
                .ThenByDescending(p => p.ProductId)
                .Skip((page - 1) * ShopPageSize)
                .Take(ShopPageSize)
                .ToListAsync();

            ViewBag.TotalProducts = total;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalCount = total;
            ViewBag.PageSize = ShopPageSize;
            ViewBag.SearchQuery = q;

            return View(items);
        }
    }
}