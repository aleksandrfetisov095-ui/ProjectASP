using Microsoft.AspNetCore.Mvc;
using ProjectASP.DTOs;
using ProjectASP.Models;
using ProjectASP.Repositories.Interfaces;

namespace ProjectASP.Controllers;

/// <summary>
/// Контроллер для управления категориями товаров.
/// Использует репозиторий для работы с данными.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductCategoriesController : ControllerBase
{
    private readonly IProductCategoryRepository _categoryRepository;
    public ProductCategoriesController(IProductCategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    /// <summary>
    /// Получить список всех категорий
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProductCategory>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _categoryRepository.GetAllAsync();
        return Ok(categories);
    }
    /// <summary>
    /// Получить категорию по идентификатору
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductCategory), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);

        if (category == null)
            return NotFound(new { message = "Категория не найдена" });

        return Ok(category);
    }
    /// <summary>
    /// Создать новую категорию
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProductCategory), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateProductCategoryDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var category = await _categoryRepository.CreateAsync(dto);

        return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
    }

    /// <summary>
    /// Обновить существующую категорию
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProductCategory), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductCategoryDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var updatedCategory = await _categoryRepository.UpdateAsync(id, dto);

        if (updatedCategory == null)
            return NotFound(new { message = "Категория не найдена" });

        return Ok(updatedCategory);
    }

    /// <summary>
    /// Удалить категорию по идентификатору
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _categoryRepository.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = "Категория не найдена" });
        return NoContent();
    }
}