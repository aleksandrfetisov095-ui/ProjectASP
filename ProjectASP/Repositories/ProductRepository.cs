using Microsoft.EntityFrameworkCore;
using ProjectASP.Data;
using ProjectASP.DTOs;
using ProjectASP.Models;
using ProjectASP.Repositories.Interfaces;

namespace ProjectASP.Repositories;

/// <summary>
/// Реализация репозитория для работы с товарами.
/// Инкапсулирует всю логику работы с БД для сущности Product.
/// </summary>
public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _db;

    public ProductRepository(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Получить все товары с подгрузкой категорий
    /// </summary>
    public async Task<List<Product>> GetAllAsync()
    {
        return await _db.Products
            .Include(p => p.Category)
            .ToListAsync();
    }

    /// <summary>
    /// Получить товар по ID с категорией
    /// </summary>
    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _db.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    /// <summary>
    /// Создать новый товар из DTO
    /// </summary>
    public async Task<Product> CreateAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            CategoryId = dto.CategoryId
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        return product;
    }

    /// <summary>
    /// Обновить существующий товар
    /// </summary>
    public async Task<Product?> UpdateAsync(int id, UpdateProductDto dto)
    {
        var existingProduct = await _db.Products.FindAsync(id);

        if (existingProduct == null)
            return null;

        existingProduct.Name = dto.Name;
        existingProduct.Description = dto.Description;
        existingProduct.Price = dto.Price;
        existingProduct.CategoryId = dto.CategoryId;

        await _db.SaveChangesAsync();
        return existingProduct;
    }

    /// <summary>
    /// Удалить товар по ID
    /// </summary>
    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);

        if (product == null)
            return false;
        _db.Products.Remove(product);
        await _db.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// Проверить существование товара по ID
    /// </summary>
    public async Task<bool> ExistsAsync(int id)
    {
        return await _db.Products.AnyAsync(p => p.Id == id);
    }
}