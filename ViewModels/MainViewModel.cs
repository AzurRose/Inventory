using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using InventoryWpfLab.Commands;
using InventoryWpfLab.Models;
using InventoryWpfLab.Services;

namespace InventoryWpfLab.ViewModels;

public class MainViewModel : BaseViewModel, IDataErrorInfo
{
    private readonly IInventoryService _inventoryService;
    private Product? _selectedProduct;
    private Category? _selectedCategory;
    private MovementType _selectedMovementType = MovementType.In;
    private string _newCategoryName = string.Empty;
    private string _newProductName = string.Empty;
    private string _newProductSku = string.Empty;
    private string _movementQuantity = string.Empty;
    private string _movementComment = string.Empty;
    private string _statusMessage = string.Empty;

    public ObservableCollection<Product> Products { get; } = new();
    public ObservableCollection<Category> Categories { get; } = new();
    public ObservableCollection<StockMovement> Movements { get; } = new();
    public ObservableCollection<MovementType> MovementTypes { get; } = new(Enum.GetValues<MovementType>());

    public ICommand AddCategoryCommand { get; }
    public ICommand AddProductCommand { get; }
    public ICommand RegisterMovementCommand { get; }
    public ICommand RefreshCommand { get; }

    public string Error => string.Empty;

    public string this[string columnName]
    {
        get
        {
            return columnName switch
            {
                nameof(NewCategoryName) when string.IsNullOrWhiteSpace(NewCategoryName) => "Введите название категории",
                nameof(NewProductName) when string.IsNullOrWhiteSpace(NewProductName) => "Введите название товара",
                nameof(NewProductSku) when string.IsNullOrWhiteSpace(NewProductSku) => "Введите артикул",
                nameof(MovementQuantity) when !string.IsNullOrWhiteSpace(MovementQuantity) && !int.TryParse(MovementQuantity, out _) => "Количество должно быть числом",
                _ => string.Empty
            };
        }
    }

    public MainViewModel() : this(new InventoryService())
    {
    }

    public MainViewModel(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
        AddCategoryCommand = new RelayCommand(async _ => await AddCategoryAsync());
        AddProductCommand = new RelayCommand(async _ => await AddProductAsync());
        RegisterMovementCommand = new RelayCommand(async _ => await RegisterMovementAsync());
        RefreshCommand = new RelayCommand(async _ => await LoadAsync());
        _ = LoadAsync();
    }

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set => SetProperty(ref _selectedProduct, value);
    }

    public Category? SelectedCategory
    {
        get => _selectedCategory;
        set => SetProperty(ref _selectedCategory, value);
    }

    public MovementType SelectedMovementType
    {
        get => _selectedMovementType;
        set => SetProperty(ref _selectedMovementType, value);
    }

    public string NewCategoryName
    {
        get => _newCategoryName;
        set => SetProperty(ref _newCategoryName, value);
    }

    public string NewProductName
    {
        get => _newProductName;
        set => SetProperty(ref _newProductName, value);
    }

    public string NewProductSku
    {
        get => _newProductSku;
        set => SetProperty(ref _newProductSku, value);
    }

    public string MovementQuantity
    {
        get => _movementQuantity;
        set => SetProperty(ref _movementQuantity, value);
    }

    public string MovementComment
    {
        get => _movementComment;
        set => SetProperty(ref _movementComment, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    private async Task LoadAsync()
    {
        Products.Clear();
        Categories.Clear();
        Movements.Clear();

        foreach (var category in await _inventoryService.GetCategoriesAsync())
            Categories.Add(category);

        foreach (var product in await _inventoryService.GetProductsAsync())
            Products.Add(product);

        foreach (var movement in await _inventoryService.GetMovementsAsync())
            Movements.Add(movement);

        SelectedCategory ??= Categories.FirstOrDefault();
        StatusMessage = "Данные загружены";
    }

    private async Task AddCategoryAsync()
    {
        try
        {
            var categoryName = NewCategoryName.Trim();
            await _inventoryService.AddCategoryAsync(categoryName);
            NewCategoryName = string.Empty;
            await LoadAsync();
            SelectedCategory = Categories.FirstOrDefault(c => c.Name == categoryName);
            StatusMessage = "Категория добавлена";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private async Task AddProductAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(NewProductName) || string.IsNullOrWhiteSpace(NewProductSku))
                throw new InvalidOperationException("Заполните название и артикул товара");

            await _inventoryService.AddProductAsync(new Product
            {
                Name = NewProductName.Trim(),
                SKU = NewProductSku.Trim(),
                Quantity = 0,
                CategoryId = SelectedCategory?.Id
            });

            NewProductName = string.Empty;
            NewProductSku = string.Empty;
            await LoadAsync();
            StatusMessage = "Товар добавлен";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private async Task RegisterMovementAsync()
    {
        try
        {
            if (SelectedProduct is null)
                throw new InvalidOperationException("Выберите товар");

            if (!int.TryParse(MovementQuantity, out var quantity))
                throw new InvalidOperationException("Введите корректное количество");

            await _inventoryService.RegisterMovementAsync(
                SelectedProduct.Id,
                SelectedMovementType,
                quantity,
                MovementComment.Trim());

            MovementQuantity = string.Empty;
            MovementComment = string.Empty;
            await LoadAsync();
            StatusMessage = "Операция зарегистрирована";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
