using LibraryAPI.Models;

namespace LibraryAPI.Repositories;

public interface IBookRepository
{
    IEnumerable<Book> GetAll(string? title, string? author, string? genre, int? year, int page, int pageSize);
    int GetTotalCount(string? title, string? author, string? genre, int? year); 
    Book? GetById(int id);
    Book Add(BookInput input);
    bool Update(int id, BookInput input);
    bool Delete(int id);
}