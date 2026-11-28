using Library.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Library.PL.Controllers
{
    public class AuthorsController : Controller
    {
        private const int PageSize = 10;
        private readonly IAuthorService _authorService;

        public AuthorsController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        // GET: Authors
        public async Task<IActionResult> Index(int pageIndex = 1)
        {
            var result = await _authorService.GetAllAsync(pageIndex, PageSize);

            if (!result.Successeded || result.Data is null)
                return Problem(result.Error);

            return View(result.Data);
        }

        // GET: Authors/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
            => await AuthorControllerHandlerAsync(id, nameof(Details));

        // GET: Authors/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Authors/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Author author)
        {
            if (!ModelState.IsValid)
                return View(author);

            var result = await _authorService.CreateAsync(author);

            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                return View(author);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Authors/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
            => await AuthorControllerHandlerAsync(id, nameof(Edit));

        // POST: Authors/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Author author)
        {
            if (id != author.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(author);

            var result = await _authorService.UpdateAsync(author);

            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                return View(author);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Authors/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
            => await AuthorControllerHandlerAsync(id, nameof(Delete));

        // POST: Authors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _authorService.DeleteAsync(id);

            if (!result.Successeded)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> AuthorControllerHandlerAsync(int? id, string viewName)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _authorService.GetAuthorWithBooksAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            return View(viewName, result.Data);
        }
    }
}
