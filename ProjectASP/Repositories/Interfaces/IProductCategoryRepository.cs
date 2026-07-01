using ProjectASP.DTOs;
using ProjectASP.Models;

namespace ProjectASP.Repositories.Interfaces;

/// <summary>
/// Интерфейс репозитория для работы с категориями товаров.
/// </summary>
public interface IProductCategoryRepository
{
    /// <summary>
    /// Получить все категории
    /// </summary>
    Task<List<ProductCategory>> GetAllAsync();
    /// <summary>
    /// Получить категорию по ID
    /// </summary>
    Task<ProductCategory?> GetByIdAsync(int id);
    /// <summary>
    /// Создать новую категорию
    /// </summary>
    Task<ProductCategory> CreateAsync(CreateProductCategoryDto dto);
    /// <summary>
    /// Обновить существующую категорию
    /// </summary>
    Task<ProductCategory?> UpdateAsync(int id, UpdateProductCategoryDto dto);
    /// <summary>
    /// Удалить категорию по ID
    /// </summary>
    Task<bool> DeleteAsync(int id);
    /// <summary>
    /// Проверить существование категории
    /// </summary>
    Task<bool> ExistsAsync(int id);
}