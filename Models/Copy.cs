namespace LibraryApi.Models;

public class Copy
{
    public long Id { get; set; }

    public long BookId { get; set; }

    public Book Book { get; set; } = null!;
}
