using System.ComponentModel.DataAnnotations;

namespace LibraryClient;

public class CreateBookRequest
{
    [Required(ErrorMessage = "Title is required.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Author is required.")]
    public string Author { get; set; } = string.Empty;

    public string Isbn { get; set; } = string.Empty;

    [Range(1, 2100, ErrorMessage = "Enter a valid published year.")]
    public int PublishedYear { get; set; } = DateTime.UtcNow.Year;

    public bool IsAvailable { get; set; } = true;
}