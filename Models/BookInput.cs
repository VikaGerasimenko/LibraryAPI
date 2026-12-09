using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.Models;

public class BookInput
{
    [Required(ErrorMessage = "Название обязательно")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Автор обязателен")]
    [StringLength(100)]
    public string Author { get; set; } = string.Empty;

    [Range(1000, 2100, ErrorMessage = "Год должен быть от 1000 до 2100")]
    public int Year { get; set; }

    [Required(ErrorMessage = "Жанр обязателен")]
    [StringLength(50)]
    public string Genre { get; set; } = string.Empty;

    [Required(ErrorMessage = "ISBN обязателен")]
    [StringLength(20)]
    public string Isbn { get; set; } = string.Empty;
}