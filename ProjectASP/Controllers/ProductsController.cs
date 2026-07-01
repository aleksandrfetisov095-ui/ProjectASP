using Microsoft.AspNetCore.Mvc;
using ProjectASP.DTOs;
using ProjectASP.Models;
using ProjectASP.Repositories.Interfaces;

namespace ProjectASP.Controllers;

/// <summary>
/// Контроллер для управления товарами.
/// Использует репозиторий для работы с данными (паттерн Repository).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _productRepository;
    private readonly IProductCategoryRepository _categoryRepository;
    public ProductsController(
        IProductRepository productRepository,
        IProductCategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    /// <summary>
    /// Получить список всех товаров с их категориями
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Product>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var products = await _productRepository.GetAllAsync();
        return Ok(products);
    }
    /// <summary>
    /// Получить товар по идентификатору
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Product), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            return NotFound(new { message = "Товар не найден" });

        return Ok(product);
    }
    /// <summary>
    /// Создать новый товар
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Product), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        if (!ModelState.IsValid) 
            return BadRequest(ModelState);

        var categoryExists = await _categoryRepository.ExistsAsync(dto.CategoryId);
        if (!categoryExists)
            return BadRequest(new { message = "Категория с таким ID не существует" });
        var product = await _productRepository.CreateAsync(dto);

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    /// <summary>
    /// Обновить существующий товар
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(Product), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var categoryExists = await _categoryRepository.ExistsAsync(dto.CategoryId);
        if (!categoryExists)
            return BadRequest(new { message = "Категория с таким ID не существует" });

        var updatedProduct = await _productRepository.UpdateAsync(id, dto);

        if (updatedProduct == null)
            return NotFound(new { message = "Товар не найден" });

        return Ok(updatedProduct);
    }

    /// <summary>
    /// Удалить товар по идентификатору
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _productRepository.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { message = "Товар не найден" });
        return NoContent();
    }
}