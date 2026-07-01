using System.ComponentModel.DataAnnotations;

namespace ProjectASP.DTOs;

public class CreateProductCategoryDto
{
    [Required(ErrorMessage = "Название категории обязательно")]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Description { get; set; }
}