using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("copies")]
public class CopiesController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public CopiesController(LibraryDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CopyDto>>> GetCopies([FromQuery] long? bookId)
    {
        var query = _context.Copies
            .Include(c => c.Book)
            .ThenInclude(b => b.Author)
            .AsQueryable();

        if (bookId.HasValue)
        {
            query = query.Where(c => c.BookId == bookId.Value);
        }

        var copies = await query
            .Select(c => new CopyDto
            {
                Id = c.Id,
                Book = new BookDto
                {
                    Id = c.Book.Id,
                    Title = c.Book.Title,
                    Year = c.Book.Year,
                    Author = new AuthorDto
                    {
                        Id = c.Book.Author.Id,
                        FirstName = c.Book.Author.FirstName,
                        LastName = c.Book.Author.LastName
                    }
                }
            })
            .ToListAsync();

        return Ok(copies);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CopyDto>> GetCopy(long id)
    {
        var copy = await _context.Copies
            .Include(c => c.Book)
            .ThenInclude(b => b.Author)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (copy == null)
        {
            return NotFound();
        }

        return Ok(new CopyDto
        {
            Id = copy.Id,
            Book = new BookDto
            {
                Id = copy.Book.Id,
                Title = copy.Book.Title,
                Year = copy.Book.Year,
                Author = new AuthorDto
                {
                    Id = copy.Book.Author.Id,
                    FirstName = copy.Book.Author.FirstName,
                    LastName = copy.Book.Author.LastName
                }
            }
        });
    }

    [HttpPost]
    public async Task<ActionResult<CopyDto>> CreateCopy([FromBody] CopyInputDto dto)
    {
        if (!dto.BookId.HasValue)
        {
            return BadRequest();
        }

        var book = await _context.Books
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == dto.BookId.Value);

        if (book == null)
        {
            return BadRequest();
        }

        var copy = new Copy
        {
            BookId = book.Id
        };

        _context.Copies.Add(copy);
        await _context.SaveChangesAsync();

        var result = new CopyDto
        {
            Id = copy.Id,
            Book = new BookDto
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
            }
        };

        return CreatedAtAction(nameof(GetCopy), new { id = copy.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCopy(long id, [FromBody] CopyInputDto dto)
    {
        if (dto.Id.HasValue && dto.Id.Value != id)
        {
            return BadRequest();
        }

        if (!dto.BookId.HasValue)
        {
            return BadRequest();
        }

        var bookExists = await _context.Books.AnyAsync(b => b.Id == dto.BookId.Value);
        if (!bookExists)
        {
            return BadRequest();
        }

        var copy = await _context.Copies.FindAsync(id);
        if (copy == null)
        {
            return NotFound();
        }

        copy.BookId = dto.BookId.Value;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCopy(long id)
    {
        var copy = await _context.Copies.FindAsync(id);
        if (copy == null)
        {
            return NotFound();
        }

        _context.Copies.Remove(copy);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
