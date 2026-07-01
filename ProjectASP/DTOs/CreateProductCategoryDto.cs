using System.ComponentModel.DataAnnotations;

namespace ProjectASP.DTOs;

public class CreateProductDto
{
    [Required(ErrorMessage = "Название товара обязательно")]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Цена обязательна")]
    [Range(0.1, 100000, ErrorMessage = "Некорректная цена")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Категория обязательна")]
    public int CategoryId { get; set; }
}