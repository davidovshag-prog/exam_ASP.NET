using Exam5.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Exam5.Controllers;

public class CategoryController : Controller
{
    private readonly AppDbContext _context;

    public CategoryController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        // Отримуємо список категорій
        var categories = await _context.Categories.OrderBy(c => c.Id).ToListAsync();
        return View(categories);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name)
    {
        // Перевіряємо чи введена назва
        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["Message"] = "Введіть назву категорії.";
            return RedirectToAction(nameof(Index));
        }

        // Створюємо нову категорію
        var category = new CategoryEntity
        {
            Name = name.Trim()
        };

        // Додаємо категорію в базу даних
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        TempData["Message"] = "Категорію додано.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        // Шукаємо категорію за її номером
        var category = await _context.Categories.FindAsync(id);

        // Можливо, її вже видалили
        if (category == null)
        {
            TempData["Message"] = "Категорію не знайдено.";
            return RedirectToAction(nameof(Index));
        }

        // Видаляємо категорію і зберігаємо зміни
        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        TempData["Message"] = "Категорію видалено.";
        return RedirectToAction(nameof(Index));
    }
}
