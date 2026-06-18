
using BookStore.Models;

namespace BookStore.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly List<Book> _books;
        public BookRepository()
        {
            _books = new List<Book>();

            // Create book1 and set properties individually
            Book book1 = new Book();
            book1.Id = 1;
            book1.Title = "Clean Code";
            book1.Author = "Robert C. Martin";
            book1.Price = 550;
            book1.Description = "A guide to writing clean code.";

            // Create book2
            Book book2 = new Book();
            book2.Id = 2;
            book2.Title = "ASP.NET Core in Action";
            book2.Author = "Andrew Lock";
            book2.Price = 750;
            book2.Description = "Comprehensive guide to ASP.NET Core.";

            // Create book3
            Book book3 = new Book();
            book3.Id = 3;
            book3.Title = "The Pragmatic Programmer";
            book3.Author = "Andrew Hunt, David Thomas";
            book3.Price = 700;
            book3.Description = "Tips and techniques for effective programming.";

            // Add them to the list
            _books.Add(book1);
            _books.Add(book2);
            _books.Add(book3);
        }
        public Task<List<Book>> GetAllAsync()
        {
            return Task.FromResult(_books);
        }

        public Task<Book?> GetByIdAsync(int id)
        {
            var book =
                _books.FirstOrDefault(
                    b => b.Id == id);

            return Task.FromResult(book);
        }
        public Task AddAsync(Book book)
        {
            book.Id =
                _books.Max(b => b.Id) + 1;

            _books.Add(book);

            return Task.CompletedTask;
        }

        public Task UpdateAsync(Book book)
        {
            var existingBook =
                _books.FirstOrDefault(
                    b => b.Id == book.Id);

            if (existingBook != null)
            {
                existingBook.Title =
                    book.Title;

                existingBook.Author =
                    book.Author;

                existingBook.Price =
                    book.Price;

                existingBook.Description =
                    book.Description;
            }

            return Task.CompletedTask;
        }
        public Task DeleteAsync(int id)
        {
            var book =
                _books.FirstOrDefault(
                    b => b.Id == id);

            if (book != null)
            {
                _books.Remove(book);
            }

            return Task.CompletedTask;
        }

        public Task<List<Book>> SearchAsync(string searchTerm)
        {
            //if (string.IsNullOrWhiteSpace(searchTerm))
            //{
            //    return _books;
            //}

            var lb = _books
                    .Where(book =>
                        book.Title.Contains(searchTerm,
                            StringComparison.OrdinalIgnoreCase)

                        ||

                        book.Author.Contains(searchTerm,
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();
            return Task.FromResult(lb);
        }
    }
}