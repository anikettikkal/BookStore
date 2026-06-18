
using BookStore.Filters;
using BookStore.Models;
using BookStore.Repositories;
using BookStore.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace BookStore.Controllers
{

    [Authorize]
    public class BooksController : Controller
    {
        private readonly IBookRepository _bookRepository;
        private readonly ICategoryRepository _categoryRepository;

        public BooksController(
            IBookRepository bookRepository,
            ICategoryRepository categoryRepository)
        {
            _bookRepository = bookRepository;
            _categoryRepository = categoryRepository;
        }

        // GET: /Books
        [AllowAnonymous]
        public async Task<IActionResult> Index(string? searchTerm)
        {
            List<Book> books=null ;
            try
            {
                books = string.IsNullOrWhiteSpace(searchTerm)
                       ? await _bookRepository.GetAllAsync()
                       : await _bookRepository.SearchAsync(searchTerm);
            }
            catch (Exception ex)
            {

                Console.WriteLine();
            }

            ViewBag.SearchTerm = searchTerm;

            return View(books);
        }

        // GET: /Books/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // GET: /Books/Create
        public async Task<IActionResult> Create()
        {
            try
            {
                var model = new CreateBookViewModel();

                await LoadCategories(model);

                return View(model);
            }
            catch (Exception ex)
            {

                return View(null);
            }
        }

        // POST: /Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateBookViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategories(model);

                return View(model);
            }

            var book = new Book
            {
                Title = model.Title,
                Author = model.Author,
                Price = model.Price,
                Description = model.Description,
                CategoryId = model.CategoryId,
                ISBN = model.ISBN,
                PublishedYear = model.PublishedYear
            };

            await _bookRepository.AddAsync(book);

            TempData["SuccessMessage"] =
                "Book created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: /Books/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            var model = new EditBookViewModel
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Price = book.Price,
                Description = book.Description,
                CategoryId = book.CategoryId,
                ISBN = book.ISBN,
                PublishedYear = book.PublishedYear
            };

            await LoadCategories(model);

            return View(model);
        }

        // POST: /Books/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            EditBookViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategories(model);

                return View(model);
            }

            var book = await _bookRepository.GetByIdAsync(model.Id);

            if (book == null)
            {
                return NotFound();
            }

            book.Title = model.Title;
            book.Author = model.Author;
            book.Price = model.Price;
            book.Description = model.Description;
            book.CategoryId = model.CategoryId;
            book.ISBN = model.ISBN;
            book.PublishedYear = model.PublishedYear;

            await _bookRepository.UpdateAsync(book);

            TempData["SuccessMessage"] =
                "Book updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: /Books/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // POST: /Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _bookRepository.DeleteAsync(id);

            TempData["SuccessMessage"] =
                "Book deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        // -----------------------------
        // Private Helper Methods
        // -----------------------------

        private async Task LoadCategories(
            CreateBookViewModel model)
        {
            var categories =
                await _categoryRepository.GetAllAsync();

            model.Categories = categories
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToList();
        }

        private async Task LoadCategories(
            EditBookViewModel model)
        {
            var categories =
                await _categoryRepository.GetAllAsync();

            model.Categories = categories
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToList();
        }
    }

}
