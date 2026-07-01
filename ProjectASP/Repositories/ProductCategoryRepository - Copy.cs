using Microsoft.EntityFrameworkCore;
using ProjectASP.Data;
using ProjectASP.DTOs;
using ProjectASP.Models;
using ProjectASP.Repositories.Interfaces;

namespace ProjectASP.Repositories;
public class ProductCategoryRepository1 : IProductCategoryRepository
{
    private readonly AppDbContext _db;

    public ProductCategoryRepository1(AppDbContext db)
    {
        _db = db;
    }
    /// <summary>
    /// Получить все категории
    /// </summary>
    public async Task<List<ProductCategory>> GetAllAsync()
    {
        return await _db.Categories.ToListAsync();
    }

    /// <summary>
    /// Получить категорию по ID
    /// </summary>
    public async Task<ProductCategory?> GetByIdAsync(int id)
    {
        return await _db.Categories.FindAsync(id);
    }

    /// <summary>
    /// Создать новую категорию из DTO
    /// </summary>
    public async Task<ProductCategory> CreateAsync(CreateProductCategoryDto dto)
    {
        var category = new ProductCategory
        {
            Name = dto.Name,
            Description = dto.Description
        };

        _db.Categories.Add(category);
        await _db.SaveChangesAsync();

        return category;
    }

    /// <summary>
    /// Обновить существующую категорию
    /// </summary>
    public async Task<ProductCategory?> UpdateAsync(int id, UpdateProductCategoryDto dto)
    {
        var existingCategory = await _db.Categories.FindAsync(id);

        if (existingCategory == null)
            return null;

        existingCategory.Name = dto.Name;
        existingCategory.Description = dto.Description;

        await _db.SaveChangesAsync();

        return existingCategory;
    }

    /// <summary>
    /// Удалить категорию по ID
    /// </summary>
    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _db.Categories.FindAsync(id);

        if (category == null)
            return false;

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// Проверить существование категории по ID
    /// </summary>
    public async Task<bool> ExistsAsync(int id)
    {
        return await _db.Categories.AnyAsync(c => c.Id == id);
    }
}