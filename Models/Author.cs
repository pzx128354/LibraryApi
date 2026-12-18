using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Models;

public class Author
{
    public long Id { get; set; }

    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
