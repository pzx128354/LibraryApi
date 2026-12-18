using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("books")]
public class BooksController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public BooksController(LibraryDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks([FromQuery] long? authorId)
    {
        var query = _context.Books
            .Include(b => b.Author)
            .AsQueryable();

        if (authorId.HasValue)
        {
            query = query.Where(b => b.AuthorId == authorId.Value);
        }

        var books = await query
            .Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Year = b.Year,
                Author = new AuthorDto
                {
                    Id = b.Author.Id,
                    FirstName = b.Author.FirstName,
                    LastName = b.Author.LastName
                }
            })
            .ToListAsync();

        return Ok(books);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BookDto>> GetBook(long id)
    {
        var book = await _context.Books
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
        {
            return NotFound();
        }

        return Ok(new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Year = book.Year,
            Author = new AuthorDto
            {
                Id = book.Author.Id,
                FirstName = book.Author.FirstName,
                LastName = book.Author.LastName
            }
        });
    }

    [HttpPost]
    public async Task<ActionResult<BookDto>> CreateBook([FromBody] BookInputDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || dto.Year < 0 || !dto.AuthorId.HasValue)
        {
            return BadRequest();
        }

        var author = await _context.Authors.FindAsync(dto.AuthorId.Value);
        if (author == null)
        {
            return BadRequest();
        }

        var book = new Book
        {
            Title = dto.Title,
            Year = dto.Year,
            AuthorId = author.Id
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        var result = new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Year = book.Year,
            Author = new AuthorDto
            {
                Id = author.Id,
                FirstName = author.FirstName,
                LastName = author.LastName
            }
        };

        return CreatedAtAction(nameof(GetBook), new { id = book.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBook(long id, [FromBody] BookInputDto dto)
    {
        if (dto.Id.HasValue && dto.Id.Value != id)
        {
            return BadRequest();
        }

        if (string.IsNullOrWhiteSpace(dto.Title) || dto.Year < 0 || !dto.AuthorId.HasValue)
        {
            return BadRequest();
        }

        var authorExists = await _context.Authors.AnyAsync(a => a.Id == dto.AuthorId.Value);
        if (!authorExists)
        {
            return BadRequest();
        }

        var book = await _context.Books.FindAsync(id);
        if (book == null)
        {
            return NotFound();
        }

        book.Title = dto.Title;
        book.Year = dto.Year;
        book.AuthorId = dto.AuthorId.Value;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(long id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null)
        {
            return NotFound();
        }

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
