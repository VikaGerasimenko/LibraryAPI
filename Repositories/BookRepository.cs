using LibraryAPI.Data;
using LibraryAPI.Models;

namespace LibraryAPI.Repositories;

public class BookRepository : IBookRepository
{
    private readonly AppDbContext _context;
    public BookRepository(AppDbContext context) => _context = context;

    public IEnumerable<Book> GetAll(string? title, string? author, string? genre, int? year, int page, int pageSize)
    {
        var query = _context.Books.ToList();

        if (!string.IsNullOrWhiteSpace(title))
            query = query.Where(b => b.Title.Contains(title, StringComparison.OrdinalIgnoreCase)).ToList();

        if (!string.IsNullOrWhiteSpace(author))
            query = query.Where(b => b.Author.Contains(author, StringComparison.OrdinalIgnoreCase)).ToList();

        if (!string.IsNullOrWhiteSpace(genre))
            query = query.Where(b => b.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase)).ToList();

        if (year.HasValue)
            query = query.Where(b => b.Year == year.Value).ToList();

        return query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
    }

    public int GetTotalCount(string? title, string? author, string? genre, int? year)
    {
        var query = _context.Books.ToList();

        if (!string.IsNullOrWhiteSpace(title))
            query = query.Where(b => b.Title.Contains(title, StringComparison.OrdinalIgnoreCase)).ToList();

        if (!string.IsNullOrWhiteSpace(author))
            query = query.Where(b => b.Author.Contains(author, StringComparison.OrdinalIgnoreCase)).ToList();

        if (!string.IsNullOrWhiteSpace(genre))
            query = query.Where(b => b.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase)).ToList();

        if (year.HasValue)
            query = query.Where(b => b.Year == year.Value).ToList();

        return query.Count;
    }

    public Book? GetById(int id) => _context.Books.FirstOrDefault(b => b.Id == id);

    public Book Add(BookInput input)
    {
        var book = new Book { Title = input.Title, Author = input.Author, Year = input.Year, Genre = input.Genre, Isbn = input.Isbn };
        _context.Books.Add(book);
        _context.SaveChanges();
        return book;
    }

    public bool Update(int id, BookInput input)
    {
        var book = _context.Books.FirstOrDefault(b => b.Id == id);
        if (book == null) return false;
        book.Title = input.Title; book.Author = input.Author; book.Year = input.Year; book.Genre = input.Genre; book.Isbn = input.Isbn;
        _context.SaveChanges();
        return true;
    }

    public bool Delete(int id)
    {
        var book = _context.Books.FirstOrDefault(b => b.Id == id);
        if (book == null) return false;
        _context.Books.Remove(book);
        _context.SaveChanges();
        return true;
    }
}