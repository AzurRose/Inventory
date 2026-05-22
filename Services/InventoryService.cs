using InventoryWpfLab.Data;
using InventoryWpfLab.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryWpfLab.Services;

public class InventoryService : IInventoryService
{
    public async Task<List<Product>> GetProductsAsync()
    {
        await using var db = new InventoryDbContext();
        return await db.Products
            .Include(p => p.Category)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        await using var db = new InventoryDbContext();
        return await db.Categories.OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<List<StockMovement>> GetMovementsAsync()
    {
        await using var db = new InventoryDbContext();
        return await db.StockMovements
            .Include(m => m.Product)
            .OrderByDescending(m => m.Date)
            .ToListAsync();
    }


    public async Task AddCategoryAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("Введите название категории");

        var normalizedName = name.Trim();

        await using var db = new InventoryDbContext();
        var exists = await db.Categories.AnyAsync(c => c.Name.ToLower() == normalizedName.ToLower());
        if (exists)
            throw new InvalidOperationException("Такая категория уже существует");

        db.Categories.Add(new Category { Name = normalizedName });
        await db.SaveChangesAsync();
    }

    public async Task AddProductAsync(Product product)
    {
        await using var db = new InventoryDbContext();

        var skuExists = await db.Products.AnyAsync(p => p.SKU == product.SKU);
        if (skuExists)
            throw new InvalidOperationException("Товар с таким артикулом уже существует");

        db.Products.Add(product);
        await db.SaveChangesAsync();
    }

    public async Task RegisterMovementAsync(int productId, MovementType type, int quantity, string? comment)
    {
        if (quantity <= 0)
            throw new InvalidOperationException("Количество должно быть больше нуля");

        await using var db = new InventoryDbContext();
        await using var transaction = await db.Database.BeginTransactionAsync();

        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == productId);
        if (product is null)
            throw new InvalidOperationException("Товар не найден");

        if (type == MovementType.Out && product.Quantity < quantity)
            throw new InvalidOperationException("Недостаточно товара на складе");

        product.Quantity = type == MovementType.In
            ? product.Quantity + quantity
            : product.Quantity - quantity;

        db.StockMovements.Add(new StockMovement
        {
            ProductId = productId,
            Type = type,
            Quantity = quantity,
            Date = DateTime.Now,
            Comment = comment
        });

        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
