using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;
using MvcMovie.Models;

namespace MvcMovie.Controllers
{
    public class BooksController : Controller
    {
        private readonly MvcMovieContext _context;
        private readonly IWebHostEnvironment _env;

        public BooksController(MvcMovieContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: /Books
        public async Task<IActionResult> Index()
        {
            var data = await _context.Books.AsNoTracking().ToListAsync();
            return View(data);
        }

        // GET: /Books/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id is null) return NotFound();
            var book = await _context.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
            if (book is null) return NotFound();
            return View(book);
        }

        // GET: /Books/Create
        public IActionResult Create() => View();

        // POST: /Books/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book, IFormFile? portadaArchivo)
        {
            if (!ModelState.IsValid) return View(book);

            if (portadaArchivo is not null && portadaArchivo.Length > 0)
            {
                var uploadsPath = Path.Combine(_env.WebRootPath, "uploads", "books");
                Directory.CreateDirectory(uploadsPath);

                var nombre = $"{Guid.NewGuid()}{Path.GetExtension(portadaArchivo.FileName)}";
                var destino = Path.Combine(uploadsPath, nombre);
                using (var fs = new FileStream(destino, FileMode.Create))
                    await portadaArchivo.CopyToAsync(fs);

                book.Portada = $"/uploads/books/{nombre}";
            }

            _context.Add(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Books/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null) return NotFound();
            var book = await _context.Books.FindAsync(id);
            if (book is null) return NotFound();
            return View(book);
        }

        // POST: /Books/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book form, IFormFile? portadaArchivo)
        {
            if (id != form.Id) return NotFound();
            if (!ModelState.IsValid) return View(form);

            var book = await _context.Books.FindAsync(id);
            if (book is null) return NotFound();

            book.Nombre = form.Nombre;
            book.Autor = form.Autor;
            book.Lanzamiento = form.Lanzamiento;

            if (portadaArchivo is not null && portadaArchivo.Length > 0)
            {
                var uploadsPath = Path.Combine(_env.WebRootPath, "uploads", "books");
                Directory.CreateDirectory(uploadsPath);
                var nombre = $"{Guid.NewGuid()}{Path.GetExtension(portadaArchivo.FileName)}";
                var destino = Path.Combine(uploadsPath, nombre);
                using (var fs = new FileStream(destino, FileMode.Create))
                    await portadaArchivo.CopyToAsync(fs);

                book.Portada = $"/uploads/books/{nombre}";
            }
            else
            {
                book.Portada = form.Portada;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Books/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();
            var book = await _context.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
            if (book is null) return NotFound();
            return View(book);
        }

        // POST: /Books/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book is not null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: /Books/Prestar/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Prestar(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book is null) return NotFound();
            book.Prestado = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // POST: /Books/Devolver/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Devolver(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book is null) return NotFound();
            book.Prestado = false;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
