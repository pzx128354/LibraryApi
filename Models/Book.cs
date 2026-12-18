using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Models;

public class Book
{
    public long Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int Year { get; set; }

    public long AuthorId { get; set; }

    public Author Author { get; set; } = null!;

    public ICollection<Copy> Copies { get; set; } = new List<Copy>();
}
