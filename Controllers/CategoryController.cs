
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Category
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
                .OrderByDescending(x => x.CategoryId)
                .ToListAsync();

            return View(categories);
        }

        // GET: Category/Form
        // Same method for Add and Edit
        [HttpGet]
        public async Task<IActionResult> Form(int? id)
        {
            Category? category;

            if (id == null || id == 0)
            {
                // Add: Return empty model
                category = new Category();
            }
            else
            {
                // Edit: Get existing category
                category = await _context.Categories
                    .FirstOrDefaultAsync(x => x.CategoryId == id);

                if (category == null)
                {
                    return NotFound();
                }
            }

            return PartialView("_CategoryForm", category);
        }

        // POST: Category/Save
        // Same method for Insert and Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(Category category)
        {
            category.CategoryName = category.CategoryName?.Trim() ?? string.Empty;
            category.Description = string.IsNullOrWhiteSpace(category.Description)
                ? null
                : category.Description.Trim();

            if (string.IsNullOrWhiteSpace(category.CategoryName))
            {
                ModelState.AddModelError(
                    nameof(Category.CategoryName),
                    "Category name is required.");
            }

            if (!ModelState.IsValid)
            {
                return PartialView("_CategoryForm", category);
            }

            // Check duplicate category name (case-insensitive, excluding current record on edit)
            var normalizedName = category.CategoryName.ToLower();
            var isDuplicate = await _context.Categories.AnyAsync(x =>
                x.CategoryId != category.CategoryId &&
                x.CategoryName.ToLower() == normalizedName);

            if (isDuplicate)
            {
                ModelState.AddModelError(
                    nameof(Category.CategoryName),
                    "A category with this name already exists.");

                return PartialView("_CategoryForm", category);
            }

            var isNew = category.CategoryId == 0;

            if (isNew)
            {
                // Insert new category
                category.CreatedAt = DateTime.UtcNow;

                _context.Categories.Add(category);
            }
            else
            {
                // Update existing category
                var existingCategory = await _context.Categories
                    .FirstOrDefaultAsync(x =>
                        x.CategoryId == category.CategoryId);

                if (existingCategory == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Category not found or was already deleted."
                    });
                }

                existingCategory.CategoryName = category.CategoryName;
                existingCategory.Description = category.Description;
                existingCategory.IsActive = category.IsActive;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Unable to save category due to a database conflict. Please try again.");

                return PartialView("_CategoryForm", category);
            }

            return Json(new
            {
                success = true,
                message = isNew
                    ? "Category added successfully."
                    : "Category updated successfully."
            });
        }

        // POST: Category/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories
                .FindAsync(id);

            if (category == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Category not found or was already deleted."
                });
            }

            var hasProducts = await _context.Products.AnyAsync(p => p.CategoryId == id);
            if (hasProducts)
            {
                return Json(new
                {
                    success = false,
                    message = "Cannot delete this category because it is assigned to one or more products."
                });
            }

            _context.Categories.Remove(category);

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Category deleted successfully."
            });
        }
    }
}
