using BookStore.Models;

namespace BookStore.Repositories
{
  
    public interface IBookRepository
    {
        Task<List<Book>> GetAllAsync();

        Task<Book?> GetByIdAsync(int id);

        Task AddAsync(Book book);

        Task UpdateAsync(Book book);

        Task DeleteAsync(int id);

        Task <List<Book> >SearchAsync(string searchTerm);
    }
}
