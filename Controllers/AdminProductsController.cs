using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ValousWorld.Web.Data;
using ValousWorld.Web.Models.Entities;
using ValousWorld.Web.Services;

namespace ValousWorld.Web.Controllers;

[Authorize(Roles = "Admin")]
[Route("Admin/Products")]
public class AdminProductsController : Controller
{
    private readonly AppDbContext _db;
    private readonly IFileService _files;

    public AdminProductsController(AppDbContext db, IFileService files)
    {
        _db = db;
        _files = files;
    }

    // ============================================================
    // INDEX
    // ============================================================
    [Route("")]
    public async Task<IActionResult> Index(int page = 1, string? q = null)
    {
        const int pageSize = 15;
        if (page < 1) page = 1;

        var query = _db.Products.AsNoTracking();

        // ---------- Search filter ----------
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            query = query.Where(p =>
                p.Name.Contains(term) ||
                (p.SKU != null && p.SKU.Contains(term)) ||
                (p.Brand != null && p.Brand.Contains(term)) ||
                (p.Category != null && p.Category.Name.Contains(term)));
        }

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        if (page > totalPages) page = totalPages;

        var products = await query
            .Include(p => p.Category)
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.ProductId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.Page = page;
        ViewBag.PageSize = pageSize;
        ViewBag.TotalCount = totalCount;
        ViewBag.TotalPages = totalPages;
        ViewBag.SearchQuery = q ?? "";

        return View("~/Views/Admin/Products/Index.cshtml", products);
    }

    // ============================================================
    // CREATE
    // ============================================================
    [Route("Create")]
    public async Task<IActionResult> Create()
    {
        await LoadCategoriesAsync();
        return View("~/Views/Admin/Products/Create.cshtml",
            new Product { IsActive = true, IsNewArrival = true, Stock = 100 });
    }

    [HttpPost, Route("Create")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(130 * 1024 * 1024)]
    public async Task<IActionResult> Create(
        Product model,
        IFormFile? img1,
        IFormFile? img2,
        IFormFile? img3,
        IFormFile? img4,
        IFormFile? video)
    {
        ModelState.Remove(nameof(Product.Category));

        var uploadedCount = new[] { img1, img2, img3, img4 }
            .Count(f => f != null && f.Length > 0);
        if (uploadedCount < 2)
            ModelState.AddModelError("", "At least 2 images are required.");
       
        if (video != null && video.Length > 100 * 1024 * 1024)
    ModelState.AddModelError("", "Video is too large. Max 15 MB allowed.");

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(model.CategoryId);
            return View("~/Views/Admin/Products/Create.cshtml", model);
        }

        try
        {
            var uploads = new[] { img1, img2, img3, img4 };
            var saved = new List<string>();
            foreach (var f in uploads)
            {
                if (f != null && f.Length > 0)
                    saved.Add(await _files.SaveImageAsync(f, "products"));
            }

            model.Image1 = saved.ElementAtOrDefault(0) ?? string.Empty;
            model.Image2 = saved.ElementAtOrDefault(1) ?? string.Empty;
            model.Image3 = saved.ElementAtOrDefault(2);
            model.Image4 = saved.ElementAtOrDefault(3);
            model.VideoUrl = (video != null && video.Length > 0)
            ? await _files.SaveVideoAsync(video, "products")
            : null;
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            await LoadCategoriesAsync(model.CategoryId);
            return View("~/Views/Admin/Products/Create.cshtml", model);
        }

        model.SavePercent = (model.SalePrice.HasValue && model.SalePrice.Value > 0 && model.MRP > 0 && model.SalePrice.Value < model.MRP)
        ? (int?)Math.Round((model.MRP - model.SalePrice.Value) / model.MRP * 100)
        : null;
        model.CreatedAt = DateTime.UtcNow;

        _db.Products.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Product created.";
        return RedirectToAction(nameof(Index));
    }

    // ============================================================
    // EDIT
    // ============================================================
    [Route("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound();

        await LoadCategoriesAsync(product.CategoryId);
        return View("~/Views/Admin/Products/Edit.cshtml", product);
    }

    [HttpPost, Route("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(150 * 1024 * 1024)]
    public async Task<IActionResult> Edit(
        int id,
        Product model,
        IFormFile? img1,
        IFormFile? img2,
        IFormFile? img3,
        IFormFile? img4,
        IFormFile? video,
        bool removeVideo = false)
    {
        if (id != model.ProductId) return BadRequest();

        ModelState.Remove(nameof(Product.Category));
        if (video != null && video.Length > 100 * 1024 * 1024)
    ModelState.AddModelError("", "Video is too large. Max 15 MB allowed.");

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(model.CategoryId);
            return View("~/Views/Admin/Products/Edit.cshtml", model);
        }

        var existing = await _db.Products.FindAsync(id);
        if (existing == null) return NotFound();

        try
        {
            if (img1 != null && img1.Length > 0)
            {
                var old = existing.Image1;
                existing.Image1 = await _files.SaveImageAsync(img1, "products");
                _files.DeleteImage(old);
            }
            if (img2 != null && img2.Length > 0)
            {
                var old = existing.Image2;
                existing.Image2 = await _files.SaveImageAsync(img2, "products");
                _files.DeleteImage(old);
            }
            if (img3 != null && img3.Length > 0)
            {
                var old = existing.Image3;
                existing.Image3 = await _files.SaveImageAsync(img3, "products");
                _files.DeleteImage(old);
            }
            if (img4 != null && img4.Length > 0)
            {
                var old = existing.Image4;
                existing.Image4 = await _files.SaveImageAsync(img4, "products");
                _files.DeleteImage(old);
            }
            if (video != null && video.Length > 0)
            {
                var old = existing.VideoUrl;
                existing.VideoUrl = await _files.SaveVideoAsync(video, "products");
                _files.DeleteImage(old);
            }
            else if (removeVideo)
            {
                _files.DeleteImage(existing.VideoUrl);
                existing.VideoUrl = null;
            }
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            await LoadCategoriesAsync(model.CategoryId);
            return View("~/Views/Admin/Products/Edit.cshtml", model);
        }

        // Basic
        existing.Name = model.Name;
        existing.ShortDescription = model.ShortDescription;
        existing.Description = model.Description;

        // Pricing
        existing.MRP = model.MRP;
        existing.SalePrice = model.SalePrice;
       existing.SavePercent = (model.SalePrice.HasValue && model.SalePrice.Value > 0 && model.MRP > 0 && model.SalePrice.Value < model.MRP)
        ? (int?)Math.Round((model.MRP - model.SalePrice.Value) / model.MRP * 100)
        : null;
        existing.CategoryId = model.CategoryId;
        existing.Sizes = model.Sizes;
        existing.Colors = model.Colors;
        existing.Stock = model.Stock;

        // Additional Details
        existing.SKU = model.SKU;
        existing.Brand = model.Brand;
        existing.Composition = model.Composition;
        existing.GSM = model.GSM;
        existing.PrintType = model.PrintType;
        existing.Neckline = model.Neckline;
        existing.FitType = model.FitType;
        existing.CountryOfProduction = model.CountryOfProduction;
        existing.WashCare = model.WashCare;
        existing.SizingNote = model.SizingNote;
        existing.MRPNote = model.MRPNote;
        existing.AdditionalNote = model.AdditionalNote;
        existing.Tags = model.Tags;
        existing.Benefits = model.Benefits;

        // Voucher
        existing.VoucherCode = string.IsNullOrWhiteSpace(model.VoucherCode) ? null : model.VoucherCode.Trim();
        existing.VoucherDiscountPercent = model.VoucherDiscountPercent;
        existing.VoucherMinOrderValue = model.VoucherMinOrderValue;
        existing.VoucherMaxDiscount = model.VoucherMaxDiscount;
        existing.VoucherValidUntil = model.VoucherValidUntil;
        existing.VoucherIsActive = model.VoucherIsActive;

        // Flags
        existing.IsActive = model.IsActive;
        existing.IsFeatured = model.IsFeatured;
        existing.IsNewArrival = model.IsNewArrival;
        existing.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        TempData["Success"] = "Product updated.";
        return RedirectToAction(nameof(Index));
    }

    // ============================================================
    // DELETE
    // ============================================================
    [HttpPost, Route("Delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null)
        {
            TempData["Error"] = "Product not found.";
            return RedirectToAction(nameof(Index));
        }

        // 1. Ordered before? Keep it (order history must stay intact)
        var hasOrders = await _db.OrderItems.AnyAsync(o => o.ProductId == id);
        if (hasOrders)
        {
            TempData["Error"] = $"Cannot delete '{product.Name}' because customers have already ordered it. " +
                                "Edit the product and set it to Inactive instead, so it is hidden from the store but order history stays intact.";
            return RedirectToAction(nameof(Index));
        }

        var imgs = new[] { product.Image1, product.Image2, product.Image3, product.Image4, product.VideoUrl };

        try
        {
            // 2. Remove it from any customer carts (temporary data, safe to remove)
            var cartItems = await _db.CartItems.Where(c => c.ProductId == id).ToListAsync();
            _db.CartItems.RemoveRange(cartItems);

            // 3. Delete the product (both deletes go in one transaction)
            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = $"Cannot delete '{product.Name}' because it is still used by other data. " +
                                "Set it to Inactive instead.";
            return RedirectToAction(nameof(Index));
        }

        // 4. Only reached if the DB delete succeeded: remove image files
        foreach (var img in imgs)
            _files.DeleteImage(img);

        TempData["Success"] = "Product deleted.";
        return RedirectToAction(nameof(Index));
    }

    // ============================================================
    // BULK DELETE
    // ============================================================
    [HttpPost, Route("BulkDelete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BulkDelete(List<int> ids)
    {
        if (ids == null || ids.Count == 0)
        {
            TempData["Error"] = "No products selected.";
            return RedirectToAction(nameof(Index));
        }

        var products = await _db.Products
            .Where(p => ids.Contains(p.ProductId))
            .ToListAsync();

        if (products.Count == 0)
        {
            TempData["Error"] = "Selected products not found.";
            return RedirectToAction(nameof(Index));
        }

        // 1. Ordered products cannot be deleted
        var orderedIds = await _db.OrderItems
            .Where(o => ids.Contains(o.ProductId))
            .Select(o => o.ProductId)
            .Distinct()
            .ToListAsync();

        var deletable = products.Where(p => !orderedIds.Contains(p.ProductId)).ToList();
        var skipped   = products.Where(p =>  orderedIds.Contains(p.ProductId)).ToList();

        if (deletable.Count == 0)
        {
            TempData["Error"] = "None of the selected products can be deleted — they have existing orders. Set them to Inactive instead.";
            return RedirectToAction(nameof(Index));
        }

        var imgs = deletable
            .SelectMany(p => new[] { p.Image1, p.Image2, p.Image3, p.Image4, p.VideoUrl })
            .ToList();

        try
        {
            // 2. Remove from carts
            var cartItems = await _db.CartItems
                .Where(c => ids.Contains(c.ProductId))
                .ToListAsync();
            _db.CartItems.RemoveRange(cartItems);

            // 3. Delete products
            _db.Products.RemoveRange(deletable);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Some products could not be deleted because they are still referenced by other data. Set them to Inactive instead.";
            return RedirectToAction(nameof(Index));
        }

        // 4. Delete image files
        foreach (var img in imgs)
            _files.DeleteImage(img);

        TempData["Success"] = skipped.Count > 0
            ? $"Deleted {deletable.Count} product(s). {skipped.Count} skipped (existing orders)."
            : $"Deleted {deletable.Count} product(s).";

        return RedirectToAction(nameof(Index));
    }

    // ============================================================
    // HELPERS
    // ============================================================
    private async Task LoadCategoriesAsync(int? selected = null)
    {
        var cats = await _db.Categories.ToListAsync();
        ViewBag.Categories = new SelectList(cats, "CategoryId", "Name", selected);
    }
}