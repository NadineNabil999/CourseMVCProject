using CourseMVCProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseMVCProject.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Category
        [HttpGet]
        public IActionResult Index(string searchName)
        {
            var categoriesQuery = _context.Categories.AsQueryable();

            // Filtering by name
            if (!string.IsNullOrEmpty(searchName))
            {
                categoriesQuery = categoriesQuery
                    .Where(c => c.Name.Contains(searchName));
            }

            var categories = categoriesQuery.ToList();

               ViewBag.SearchName = searchName;

            return View(categories);
        }


        // GET: Category/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Category/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                _context.Categories.Add(category);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: Category/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null)
                return NotFound();

            return View(category);
        }

        // POST: Category/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Category category)
        {
            if (id != category.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                _context.Entry(category).State = EntityState.Modified;
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: Category/Delete/5
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var category = _context.Categories.FirstOrDefault(c => c.Id == id);
            if (category == null)
                return NotFound();

            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null)
                return NotFound();

            // 1️⃣ جلب المنتجات المرتبطة بالفئة
            var productsWithCategory = _context.Products
                .Where(p => p.CategoryId == id)
                .ToList();

            // 2️⃣ تعديل الـ CategoryId ليكون null
            foreach (var product in productsWithCategory)
            {
                product.CategoryId = null;
            }

            // 3️⃣ حفظ التعديلات في المنتجات
            _context.SaveChanges();

            // 4️⃣ حذف الفئة نفسها
            _context.Categories.Remove(category);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

    }
}
