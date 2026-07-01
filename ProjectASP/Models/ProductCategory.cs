using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization; 

namespace ProjectASP.Models;

public class ProductCategory
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название категории обязательно")]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Description { get; set; }

    [JsonIgnore]
    public List<Product> Products { get; set; } = new();
}