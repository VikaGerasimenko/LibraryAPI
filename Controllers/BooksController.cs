using LibraryAPI.Models;
using LibraryAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookRepository _repository;
    public BooksController(IBookRepository repository) => _repository = repository;

    [HttpGet]
    public ActionResult<object> GetAll(
        [FromQuery] string? title,
        [FromQuery] string? author, 
        [FromQuery] string? genre, 
        [FromQuery] int? year,
        [FromQuery] int page = 1, 
        [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 50) pageSize = 50; 

        var books = _repository.GetAll(title, author, genre, year, page, pageSize);
        var totalCount = _repository.GetTotalCount(title, author, genre, year);

        var result = new
        {
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            Items = books
        };

        return Ok(result);
    }

    [HttpGet("{id}")]
    public ActionResult<Book> GetById(int id)
    {
        var book = _repository.GetById(id);
        return book is null ? NotFound() : Ok(book);
    }

    [HttpPost]
    public ActionResult<Book> Create(BookInput input)
    {
        var created = _repository.Add(input);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, BookInput input)
    {
        if (!_repository.Update(id, input)) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (!_repository.Delete(id)) return NotFound();
        return NoContent();
    }
}