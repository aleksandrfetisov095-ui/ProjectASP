using ProjectASP.DTOs;
using ProjectASP.Models;

namespace ProjectASP.Repositories.Interfaces;

/// <summary>
/// Интерфейс репозитория для работы с товарами.
/// Инкапсулирует всю логику доступа к данным для сущности Product.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Получить все товары с их категориями
    /// </summary>
    Task<List<Product>> GetAllAsync();
    /// <summary>
    /// Получить товар по ID с категорией
    /// </summary>
    Task<Product?> GetByIdAsync(int id);
    /// <summary>
    /// Создать новый товар
    /// </summary>
    Task<Product> CreateAsync(CreateProductDto dto);
    /// <summary>
    /// Обновить существующий товар
    /// </summary>
    Task<Product?> UpdateAsync(int id, UpdateProductDto dto);
    /// <summary>
    /// Удалить товар по ID
    /// </summary>
    Task<bool> DeleteAsync(int id);
    /// <summary>
    /// Проверить существование товара
    /// </summary>
    Task<bool> ExistsAsync(int id);
}