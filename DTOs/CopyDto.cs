using System.ComponentModel.DataAnnotations;

namespace LibraryApi.DTOs;

public class CopyDto
{
    public long Id { get; set; }

    public BookDto Book { get; set; } = null!;
}

public class CopyInputDto
{
    public long? Id { get; set; }

    [Required]
    public long? BookId { get; set; }
}
