using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Product
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .OrderByDescending(p => p.ProductId)
                .ToListAsync();

            ViewBag.Categories = await _context.Categories
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            return View(products);
        }

        // GET: Product/Form
        [HttpGet]
        public async Task<IActionResult> Form(int? id)
        {
            Product? product;

            if (id == null || id == 0)
            {
                product = new Product();
            }
            else
            {
                product = await _context.Products
                    .FirstOrDefaultAsync(p => p.ProductId == id);

                if (product == null)
                {
                    return NotFound();
                }
            }

            await PopulateCategoriesAsync(product.CategoryId);
            return PartialView("_ProductForm", product);
        }

        // POST: Product/Save
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(Product product)
        {
            product.ProductCode = product.ProductCode?.Trim().ToUpperInvariant() ?? string.Empty;
            product.ProductName = product.ProductName?.Trim() ?? string.Empty;
            product.Unit = product.Unit?.Trim().ToUpperInvariant() ?? string.Empty;
            product.Description = string.IsNullOrWhiteSpace(product.Description)
                ? null
                : product.Description.Trim();

            ModelState.Clear();
            TryValidateModel(product);

            if (string.IsNullOrWhiteSpace(product.ProductCode))
                ModelState.AddModelError(nameof(Product.ProductCode), "Product code is required.");

            if (string.IsNullOrWhiteSpace(product.ProductName))
                ModelState.AddModelError(nameof(Product.ProductName), "Product name is required.");

            if (string.IsNullOrWhiteSpace(product.Unit))
                ModelState.AddModelError(nameof(Product.Unit), "Unit is required.");

            if (product.PurchasePrice < 0)
                ModelState.AddModelError(nameof(Product.PurchasePrice), "Purchase price cannot be negative.");

            if (product.SellingPrice < 0)
                ModelState.AddModelError(nameof(Product.SellingPrice), "Selling price cannot be negative.");

            if (product.OpeningStock < 0)
                ModelState.AddModelError(nameof(Product.OpeningStock), "Opening stock cannot be negative.");

            if (product.MinimumStock < 0)
                ModelState.AddModelError(nameof(Product.MinimumStock), "Minimum stock cannot be negative.");

            // Validate selected category exists
            if (product.CategoryId > 0)
            {
                var categoryExists = await _context.Categories
                    .AnyAsync(c => c.CategoryId == product.CategoryId);

                if (!categoryExists)
                {
                    ModelState.AddModelError(nameof(Product.CategoryId), "Selected category does not exist.");
                }
            }

            if (!ModelState.IsValid)
            {
                await PopulateCategoriesAsync(product.CategoryId);
                return PartialView("_ProductForm", product);
            }

            // Duplicate ProductCode check
            var normalizedCode = product.ProductCode.ToLower();
            var isDuplicate = await _context.Products.AnyAsync(p =>
                p.ProductId != product.ProductId &&
                p.ProductCode.ToLower() == normalizedCode);

            if (isDuplicate)
            {
                ModelState.AddModelError(
                    nameof(Product.ProductCode),
                    "A product with this code already exists.");

                await PopulateCategoriesAsync(product.CategoryId);
                return PartialView("_ProductForm", product);
            }

            var isNew = product.ProductId == 0;

            if (isNew)
            {
                product.CreatedAt = DateTime.UtcNow;
                _context.Products.Add(product);
            }
            else
            {
                var existing = await _context.Products
                    .FirstOrDefaultAsync(p => p.ProductId == product.ProductId);

                if (existing == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Product not found or was already deleted."
                    });
                }

                existing.ProductCode = product.ProductCode;
                existing.ProductName = product.ProductName;
                existing.CategoryId = product.CategoryId;
                existing.Description = product.Description;
                existing.Unit = product.Unit;
                existing.PurchasePrice = product.PurchasePrice;
                existing.SellingPrice = product.SellingPrice;
                existing.OpeningStock = product.OpeningStock;
                existing.MinimumStock = product.MinimumStock;
                existing.IsActive = product.IsActive;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Unable to save product. Please check that the product code is unique and try again.");

                await PopulateCategoriesAsync(product.CategoryId);
                return PartialView("_ProductForm", product);
            }

            return Json(new
            {
                success = true,
                message = isNew
                    ? "Product created successfully."
                    : "Product updated successfully."
            });
        }

        // POST: Product/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Product not found or was already deleted."
                });
            }

            try
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Json(new
                {
                    success = false,
                    message = "Cannot delete this product because it is referenced by existing records."
                });
            }

            return Json(new
            {
                success = true,
                message = "Product deleted successfully."
            });
        }

        private async Task PopulateCategoriesAsync(int selectedCategoryId = 0)
        {
            var categories = await _context.Categories
                .Where(c => c.IsActive || c.CategoryId == selectedCategoryId)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            ViewBag.CategoryList = new SelectList(
                categories,
                nameof(Category.CategoryId),
                nameof(Category.CategoryName),
                selectedCategoryId);
        }
    }
}
