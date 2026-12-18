using System.ComponentModel.DataAnnotations;

namespace LibraryApi.DTOs;

public class BookDto
{
    public long Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public int Year { get; set; }

    public AuthorDto Author { get; set; } = null!;
}

public class BookInputDto
{
    public long? Id { get; set; }

    [Required(AllowEmptyStrings = false)]
    public string Title { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int Year { get; set; }

    [Required]
    public long? AuthorId { get; set; }
}
