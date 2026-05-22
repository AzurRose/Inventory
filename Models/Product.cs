using System.ComponentModel;

namespace InventoryWpfLab.Models;

public class Product : IDataErrorInfo
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
    public ICollection<StockMovement> Movements { get; set; } = new List<StockMovement>();

    public string Error => string.Empty;

    public string this[string columnName]
    {
        get
        {
            return columnName switch
            {
                nameof(Name) when string.IsNullOrWhiteSpace(Name) => "Введите название товара",
                nameof(SKU) when string.IsNullOrWhiteSpace(SKU) => "Введите артикул",
                nameof(Quantity) when Quantity < 0 => "Остаток не может быть отрицательным",
                _ => string.Empty
            };
        }
    }
}
