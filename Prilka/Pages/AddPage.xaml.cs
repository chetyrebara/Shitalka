using Shitalka.Database;

namespace Shitalka.Pages;

public partial class AddPage : ContentView
{
    private List<Product> _allProducts = new();
    private List<Category> _allCategories = new();
    private List<Subcategory> _allSubcategories = new();
    private Product? _selectedProduct;

    public AddPage()
    {
        InitializeComponent();
        LoadDataAsync();
        DatePicker.Date = DateTime.Today;
        UnitTypePicker.SelectedIndex = 0; // "за 1 кг" по умолчанию
    }

    private async void LoadDataAsync()
    {
        _allProducts = await DatabaseService.Instance.GetProductsAsync();
        _allCategories = await DatabaseService.Instance.GetCategoriesAsync();
        _allSubcategories = await DatabaseService.Instance.GetSubcategoriesAsync();

        CategoryPicker.ItemsSource = _allCategories.Select(c => c.Name).ToList();
    }

    private async void OnProductNameTextChanged(object sender, TextChangedEventArgs e)
    {
        var query = ProductNameEntry.Text?.Trim();
        
        if (string.IsNullOrEmpty(query) || query.Length < 2)
        {
            ProductSuggestionsList.IsVisible = false;
            return;
        }

        var suggestions = _allProducts
            .Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
            .Take(10)
            .ToList();

        ProductSuggestionsList.ItemsSource = suggestions;
        ProductSuggestionsList.IsVisible = suggestions.Any();
    }

    private void OnProductSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Product product)
            return;

        _selectedProduct = product;
        ProductNameEntry.Text = product.Name;
        ProductSuggestionsList.IsVisible = false;
        ProductSuggestionsList.SelectedItem = null;

        // Заполняем поля данными товара
        ManufacturerEntry.Text = product.Manufacturer;
        BarcodeEntry.Text = product.Barcode;
        NotesEditor.Text = product.Notes;

        // Находим категорию и подкатегорию
        var subcategory = _allSubcategories.FirstOrDefault(s => s.Id == product.SubcategoryId);
        if (subcategory != null)
        {
            var categoryIndex = _allCategories.FindIndex(c => c.Id == subcategory.CategoryId);
            if (categoryIndex >= 0)
                CategoryPicker.SelectedIndex = categoryIndex;

            UpdateSubcategoryPicker(subcategory.CategoryId);
            
            var subcategoryIndex = _allSubcategories
                .Where(s => s.CategoryId == subcategory.CategoryId)
                .ToList()
                .FindIndex(s => s.Id == subcategory.Id);
            
            var currentSubcats = _allSubcategories.Where(s => s.CategoryId == subcategory.CategoryId).ToList();
            if (subcategoryIndex >= 0 && subcategoryIndex < currentSubcats.Count)
                SubcategoryPicker.SelectedIndex = subcategoryIndex;
        }

        // Заполняем последние данные о цене/весе
        if (product.LastWeight > 0)
        {
            WeightEntry.Text = product.LastWeight.ToString();
            UnitTypePicker.SelectedIndex = 0; // кг
        }
        else if (product.LastQuantity > 0)
        {
            WeightEntry.Text = product.LastQuantity.ToString();
            UnitTypePicker.SelectedIndex = 1; // шт
        }

        if (product.PricePerKg > 0)
        {
            PriceEntry.Text = product.PricePerKg.ToString();
        }
        else if (product.PricePerUnit > 0)
        {
            PriceEntry.Text = product.PricePerUnit.ToString();
        }

        if (product.LastTotalCost > 0)
        {
            TotalCostEntry.Text = product.LastTotalCost.ToString();
        }
    }

    private void OnCategorySelected(object sender, EventArgs e)
    {
        if (CategoryPicker.SelectedIndex < 0)
            return;

        var selectedCategory = _allCategories[CategoryPicker.SelectedIndex];
        UpdateSubcategoryPicker(selectedCategory.Id);
    }

    private void UpdateSubcategoryPicker(int categoryId)
    {
        var subcategories = _allSubcategories
            .Where(s => s.CategoryId == categoryId)
            .Select(s => s.Name)
            .ToList();

        SubcategoryPicker.ItemsSource = subcategories;
        SubcategoryPicker.SelectedIndex = -1;
    }

    private void OnUnitTypeChanged(object sender, EventArgs e)
    {
        if (UnitTypePicker.SelectedIndex == 0)
            WeightEntry.Placeholder = "Вес (кг)";
        else
            WeightEntry.Placeholder = "Количество (шт)";
    }

    private void OnPriceOrWeightChanged(object sender, TextChangedEventArgs e)
    {
        CalculateCost();
    }

    private void OnTotalCostChanged(object sender, TextChangedEventArgs e)
    {
        CalculatePriceFromCost();
    }

    private void CalculateCost()
    {
        if (!double.TryParse(PriceEntry.Text, out double price))
            price = 0;

        if (!double.TryParse(WeightEntry.Text, out double weight))
            weight = 0;

        if (price > 0 && weight > 0)
        {
            var totalCost = price * weight;
            TotalCostEntry.Text = totalCost.ToString("0.##");
        }
    }

    private void CalculatePriceFromCost()
    {
        if (!double.TryParse(TotalCostEntry.Text, out double totalCost))
            return;

        if (!double.TryParse(WeightEntry.Text, out double weight))
            return;

        if (weight > 0 && totalCost > 0)
        {
            var price = totalCost / weight;
            PriceEntry.Text = price.ToString("0.##");
        }
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        // Проверка обязательного поля
        if (string.IsNullOrWhiteSpace(TotalCostEntry.Text))
        {
            RequiredLabel.IsVisible = true;
            return;
        }
        RequiredLabel.IsVisible = false;

        if (!double.TryParse(TotalCostEntry.Text, out double totalCost))
        {
            await DisplayAlert("Ошибка", "Некорректная стоимость", "OK");
            return;
        }

        double price = 0;
        double.TryParse(PriceEntry.Text, out price);

        double weight = 0;
        double.TryParse(WeightEntry.Text, out weight);

        int quantity = 0;
        if (UnitTypePicker.SelectedIndex == 1)
            int.TryParse(WeightEntry.Text, out quantity);

        string unitType = UnitTypePicker.SelectedIndex == 0 ? "кг" : "шт";

        // Получаем или создаём продукт
        int productId = _selectedProduct?.Id ?? 0;
        
        if (_selectedProduct == null)
        {
            // Создаём новый продукт
            var subcategoryName = SubcategoryPicker.SelectedItem?.ToString();
            var subcategory = _allSubcategories.FirstOrDefault(s => s.Name == subcategoryName);
            
            if (subcategory == null)
            {
                await DisplayAlert("Ошибка", "Выберите подкатегорию", "OK");
                return;
            }

            var newProduct = new Product
            {
                Name = ProductNameEntry.Text ?? "Без названия",
                SubcategoryId = subcategory.Id,
                Manufacturer = ManufacturerEntry.Text ?? "",
                Barcode = BarcodeEntry.Text ?? "",
                Notes = NotesEditor.Text ?? "",
                PricePerKg = UnitTypePicker.SelectedIndex == 0 ? price : 0,
                PricePerUnit = UnitTypePicker.SelectedIndex == 1 ? price : 0
            };

            productId = await DatabaseService.Instance.SaveProductAsync(newProduct);
            _selectedProduct = newProduct;
            _selectedProduct.Id = productId;
            _allProducts.Add(_selectedProduct);
        }

        // Создаём запись
        var record = new Record
        {
            ProductId = productId,
            PricePerKg = UnitTypePicker.SelectedIndex == 0 ? price : 0,
            PricePerUnit = UnitTypePicker.SelectedIndex == 1 ? price : 0,
            UnitType = unitType,
            Weight = UnitTypePicker.SelectedIndex == 0 ? weight : 0,
            Quantity = UnitTypePicker.SelectedIndex == 1 ? quantity : 0,
            TotalCost = totalCost,
            DateAdded = DatePicker.Date
        };

        await DatabaseService.Instance.SaveRecordAsync(record);

        // Сохраняем данные товара если включён переключатель
        if (SaveProductSwitch.IsToggled && _selectedProduct != null)
        {
            _selectedProduct.LastTotalCost = totalCost;
            _selectedProduct.LastWeight = UnitTypePicker.SelectedIndex == 0 ? weight : 0;
            _selectedProduct.LastQuantity = UnitTypePicker.SelectedIndex == 1 ? quantity : 0;
            
            if (UnitTypePicker.SelectedIndex == 0)
                _selectedProduct.PricePerKg = price;
            else
                _selectedProduct.PricePerUnit = price;

            await DatabaseService.Instance.SaveProductAsync(_selectedProduct);
        }

        await DisplayAlert("Успешно", "Покупка добавлена", "OK");
        
        // Очистка формы
        ClearForm();
    }

    private void ClearForm()
    {
        ProductNameEntry.Text = "";
        ProductSuggestionsList.IsVisible = false;
        CategoryPicker.SelectedIndex = -1;
        SubcategoryPicker.SelectedIndex = -1;
        PriceEntry.Text = "";
        WeightEntry.Text = "";
        TotalCostEntry.Text = "";
        ManufacturerEntry.Text = "";
        NotesEditor.Text = "";
        BarcodeEntry.Text = "";
        DatePicker.Date = DateTime.Today;
        SaveProductSwitch.IsToggled = false;
        _selectedProduct = null;
        RequiredLabel.IsVisible = false;
    }

    private async Task DisplayAlert(string title, string message, string cancel)
    {
        await Application.Current!.MainPage!.DisplayAlert(title, message, cancel);
    }
}