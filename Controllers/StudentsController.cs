using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApp.Data;
using StudentApp.Models;

namespace StudentApp.Controllers;

[Authorize]
public class StudentsController : Controller
{
    private const int PageSize = 5;
    private const long MaxPhotoBytes = 2 * 1024 * 1024;
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };

    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<StudentsController> _logger;

    public StudentsController(ApplicationDbContext db, IWebHostEnvironment env, ILogger<StudentsController> logger)
    {
        _db = db;
        _env = env;
        _logger = logger;
    }

    // Іздеу (аты немесе мамандық бойынша) және пагинация. Іздеу шарты беттер арасында сақталады.
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        var query = _db.Students.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(s => s.FullName.Contains(term) || s.Major.Contains(term));
        }

        var total = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
        page = Math.Clamp(page, 1, totalPages);

        var items = await query
            .OrderBy(s => s.FullName)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        return View(new StudentListViewModel
        {
            Items = items,
            Search = search,
            Page = page,
            TotalPages = totalPages,
            TotalCount = total
        });
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var student = await _db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        return student is null ? NotFound() : View(student);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View(new Student());

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("FullName,Major,Course,Email")] Student student, IFormFile? photo)
    {
        if (photo is { Length: > 0 })
        {
            var error = await ValidatePhotoAsync(photo);
            if (error is not null)
            {
                ModelState.AddModelError("photo", error);
                _logger.LogWarning("Рұқсат етілмеген файл жүктеу әрекеті қабылданбады: {Reason}", error);
            }
        }

        if (!ModelState.IsValid) return View(student);

        if (photo is { Length: > 0 })
        {
            student.PhotoPath = await SavePhotoAsync(photo);
        }

        _db.Students.Add(student);
        await _db.SaveChangesAsync();
        _logger.LogInformation("Студент қосылды. Id={Id}", student.Id);

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var student = await _db.Students.FindAsync(id);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, [Bind("FullName,Major,Course,Email")] Student input, IFormFile? photo)
    {
        var student = await _db.Students.FindAsync(id);
        if (student is null) return NotFound();

        if (photo is { Length: > 0 })
        {
            var error = await ValidatePhotoAsync(photo);
            if (error is not null)
            {
                ModelState.AddModelError("photo", error);
                _logger.LogWarning("Рұқсат етілмеген файл жүктеу әрекеті қабылданбады: {Reason}", error);
            }
        }

        if (!ModelState.IsValid)
        {
            input.Id = id;
            input.PhotoPath = student.PhotoPath;
            return View(input);
        }

        student.FullName = input.FullName;
        student.Major = input.Major;
        student.Course = input.Course;
        student.Email = input.Email;

        if (photo is { Length: > 0 })
        {
            DeletePhoto(student.PhotoPath);
            student.PhotoPath = await SavePhotoAsync(photo);
        }

        await _db.SaveChangesAsync();
        _logger.LogInformation("Студент өзгертілді. Id={Id}", student.Id);

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var student = await _db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var student = await _db.Students.FindAsync(id);
        if (student is not null)
        {
            DeletePhoto(student.PhotoPath);
            _db.Students.Remove(student);
            await _db.SaveChangesAsync();
            _logger.LogInformation("Студент жойылды. Id={Id}", id);
        }

        return RedirectToAction(nameof(Index));
    }

    // Файлды ұзартпасы, өлшемі және нақты мазмұны (JPEG/PNG қолтаңбасы) бойынша тексереді.
    private static async Task<string?> ValidatePhotoAsync(IFormFile photo)
    {
        if (photo.Length > MaxPhotoBytes)
            return "Файл өлшемі 2 МБ-тан аспауы керек.";

        var extension = Path.GetExtension(photo.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            return "Тек JPEG немесе PNG файлдарына рұқсат етілген.";

        var header = new byte[8];
        await using var stream = photo.OpenReadStream();
        var read = await stream.ReadAsync(header.AsMemory(0, header.Length));

        var isJpeg = read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        var isPng = read >= 8 && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E &&
                    header[3] == 0x47 && header[4] == 0x0D && header[5] == 0x0A &&
                    header[6] == 0x1A && header[7] == 0x0A;

        return isJpeg || isPng ? null : "Файл мазмұны сурет форматына сәйкес емес.";
    }

    private async Task<string> SavePhotoAsync(IFormFile photo)
    {
        var extension = Path.GetExtension(photo.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var folder = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(folder);

        await using var target = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
        await photo.CopyToAsync(target);
        return fileName;
    }

    private void DeletePhoto(string? fileName)
    {
        if (string.IsNullOrEmpty(fileName)) return;
        var path = Path.Combine(_env.WebRootPath, "uploads", Path.GetFileName(fileName));
        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
    }
}
