using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace Products;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<Product> products = [];
    private readonly List<string> categories = ["Телефон", "Ноутбук", "Телевизор"];
    private Product? editing;

    public MainWindow()
    {
        InitializeComponent();

        CategoryFilter.ItemsSource = categories;
        AddCategory.ItemsSource = categories;
        EditCategory.ItemsSource = categories;

        products.Add(new Product
        {
            Name = "iPhone",
            Description = "Телефон Apple",
            Price = 100_000,
            Category = categories[0],
            ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6e/IPhone_14_vector.svg/120px-IPhone_14_vector.svg.png"
        });
        products.Add(new Product
        {
            Name = "Xiaomi",
            Description = "Телефон",
            Price = 20_000,
            Category = categories[0],
            ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/2/29/Xiaomi_logo.svg/120px-Xiaomi_logo.svg.png"
        });
        products.Add(new Product
        {
            Name = "MacBook",
            Description = "Ноутбук Apple",
            Price = 150_000,
            Category = categories[1],
            ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5a/MacBook_Air.svg/160px-MacBook_Air.svg.png"
        });

        ProductList.ItemsSource = products;
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

    private void CategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilter();

    private void ApplyFilter()
    {
        string query = SearchBox.Text.Trim();
        string? category = CategoryFilter.SelectedItem as string;

        IEnumerable<Product> result = products;
        if (query.Length > 0)
        {
            result = result.Where(product =>
                product.Name.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                product.Description.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                product.Category.Contains(query, StringComparison.CurrentCultureIgnoreCase));
        }

        if (!string.IsNullOrEmpty(category))
        {
            result = result.Where(product => product.Category == category);
        }

        ProductList.ItemsSource = result.ToList();
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (!TryRead(AddName, AddDescription, AddPrice, AddImage, AddCategory,
                out string name, out string description, out decimal price, out string image, out string category))
        {
            return;
        }

        products.Add(new Product
        {
            Name = name,
            Description = description,
            Price = price,
            Category = category,
            ImageUrl = image
        });

        AddName.Text = "";
        AddDescription.Text = "";
        AddPrice.Text = "";
        AddImage.Text = "";
        AddCategory.SelectedItem = null;
        ApplyFilter();
    }

    private void ProductList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ProductList.SelectedItem is not Product product)
        {
            return;
        }

        editing = product;
        EditName.Text = product.Name;
        EditDescription.Text = product.Description;
        EditPrice.Text = product.Price.ToString();
        EditImage.Text = product.ImageUrl;
        EditCategory.SelectedItem = product.Category;
        EditPanel.Visibility = Visibility.Visible;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (editing is null || !products.Contains(editing))
        {
            MessageBox.Show("Этот товар уже удалён. Редактировать его нельзя.");
            editing = null;
            EditPanel.Visibility = Visibility.Collapsed;
            return;
        }

        if (!TryRead(EditName, EditDescription, EditPrice, EditImage, EditCategory,
                out string name, out string description, out decimal price, out string image, out string category))
        {
            return;
        }

        editing.Name = name;
        editing.Description = description;
        editing.Price = price;
        editing.ImageUrl = image;
        editing.Category = category;
        ApplyFilter();
    }

    private void HideEdit_Click(object sender, RoutedEventArgs e)
    {
        editing = null;
        EditPanel.Visibility = Visibility.Collapsed;
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not Product product)
        {
            return;
        }

        products.Remove(product);
        if (ReferenceEquals(editing, product))
        {
            editing = null;
            EditPanel.Visibility = Visibility.Collapsed;
        }

        ApplyFilter();
    }

    private static bool TryRead(
        TextBox nameBox,
        TextBox descriptionBox,
        TextBox priceBox,
        TextBox imageBox,
        ComboBox categoryBox,
        out string name,
        out string description,
        out decimal price,
        out string image,
        out string category)
    {
        name = nameBox.Text.Trim();
        description = descriptionBox.Text.Trim();
        image = imageBox.Text.Trim();
        category = categoryBox.SelectedItem as string ?? "";
        price = 0;

        if (name.Length == 0 || description.Length == 0 || category.Length == 0)
        {
            MessageBox.Show("Заполните название, описание и категорию");
            return false;
        }

        if (!decimal.TryParse(priceBox.Text.Trim(), out price))
        {
            MessageBox.Show("Цена должна быть числом");
            return false;
        }

        return true;
    }
}
