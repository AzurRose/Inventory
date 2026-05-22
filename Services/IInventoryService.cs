using InventoryWpfLab.Models;

namespace InventoryWpfLab.Services;

public interface IInventoryService
{
    Task<List<Product>> GetProductsAsync();
    Task<List<Category>> GetCategoriesAsync();
    Task<List<StockMovement>> GetMovementsAsync();
    Task AddCategoryAsync(string name);
    Task AddProductAsync(Product product);
    Task RegisterMovementAsync(int productId, MovementType type, int quantity, string? comment);
}
