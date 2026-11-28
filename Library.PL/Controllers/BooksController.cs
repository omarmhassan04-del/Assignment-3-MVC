using Library.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Library.PL.Controllers
{
    public class BooksController : Controller
    {
        private const int PageSize = 10;
        private readonly IBookService _bookService;
        private readonly IAuthorService _authorService;

        public BooksController(IBookService bookService, IAuthorService authorService)
        {
            _bookService = bookService;
            _authorService = authorService;
        }

        // GET: Books
        public async Task<IActionResult> Index(int pageIndex = 1)
        {
            var result = await _bookService.GetAllAsync(pageIndex, PageSize);

            if (!result.Successeded || result.Data is null)
                return Problem(result.Error);

            return View(result.Data);
        }

        // GET: Books/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
            => await BookControllerHandlerAsync(id, nameof(Details));

        // GET: Books/Create
        public async Task<IActionResult> Create()
        {
            await PopulateAuthorsDropDownListAsync();
            return View();
        }

        // POST: Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            if (!ModelState.IsValid)
            {
                await PopulateAuthorsDropDownListAsync(book.AuthorId);
                return View(book);
            }

            var result = await _bookService.CreateAsync(book);

            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                await PopulateAuthorsDropDownListAsync(book.AuthorId);
                return View(book);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Books/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _bookService.GetWithAuthorAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            await PopulateAuthorsDropDownListAsync(result.Data.AuthorId);
            return View(result.Data);
        }

        // POST: Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (id != book.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                await PopulateAuthorsDropDownListAsync(book.AuthorId);
                return View(book);
            }

            var result = await _bookService.UpdateAsync(book);

            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                await PopulateAuthorsDropDownListAsync(book.AuthorId);
                return View(book);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Books/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
            => await BookControllerHandlerAsync(id, nameof(Delete));

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _bookService.DeleteAsync(id);

            if (!result.Successeded)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> BookControllerHandlerAsync(int? id, string viewName)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _bookService.GetWithAuthorAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            return View(viewName, result.Data);
        }

        private async Task PopulateAuthorsDropDownListAsync(object? selectedAuthor = null)
        {
            var authorsResult = await _authorService.GetAllAsync(1, 1000);
            var authors = authorsResult.Successeded && authorsResult.Data != null
                ? authorsResult.Data
                : new List<Author>();

            ViewBag.AuthorId = new SelectList(authors, "Id", "Name", selectedAuthor);
        }
    }
}
