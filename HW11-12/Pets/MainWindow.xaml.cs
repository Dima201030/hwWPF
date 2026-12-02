using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace Pets;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<Pet> pets =
    [
        new Pet { Name = "Барсик", Description = "Рыжий кот", Age = 3 },
        new Pet { Name = "Шарик", Description = "Дворняга", Age = 5 },
        new Pet { Name = "Кеша", Description = "Волнистый попугай", Age = 2 },
        new Pet { Name = "Мурка", Description = "Серая кошка", Age = 4 }
    ];

    private Pet? editing;

    public MainWindow()
    {
        InitializeComponent();
        PetsGrid.ItemsSource = pets;
    }

    private void PetsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (PetsGrid.SelectedItem is not Pet pet)
        {
            return;
        }

        editing = pet;
        NameBox.Text = pet.Name;
        DescriptionBox.Text = pet.Description;
        AgeBox.Text = pet.Age.ToString();
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (!TryRead(out string name, out string description, out int age))
        {
            return;
        }

        pets.Add(new Pet { Name = name, Description = description, Age = age });
        Clear();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (editing is null || !pets.Contains(editing))
        {
            MessageBox.Show("Этот питомец уже удалён или не выбран");
            editing = null;
            return;
        }

        if (!TryRead(out string name, out string description, out int age))
        {
            return;
        }

        editing.Name = name;
        editing.Description = description;
        editing.Age = age;

        PetsGrid.ItemsSource = null;
        PetsGrid.ItemsSource = pets;
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        Pet? pet = editing ?? PetsGrid.SelectedItem as Pet;
        if (pet is null || !pets.Contains(pet))
        {
            MessageBox.Show("Сначала выберите питомца");
            editing = null;
            return;
        }

        pets.Remove(pet);
        editing = null;
        Clear();
    }

    private bool TryRead(out string name, out string description, out int age)
    {
        name = NameBox.Text.Trim();
        description = DescriptionBox.Text.Trim();
        age = 0;

        if (name.Length == 0 || description.Length == 0)
        {
            MessageBox.Show("Заполните имя и описание");
            return false;
        }

        if (!int.TryParse(AgeBox.Text.Trim(), out age) || age < 0)
        {
            MessageBox.Show("Возраст должен быть неотрицательным числом");
            return false;
        }

        return true;
    }

    private void Clear()
    {
        NameBox.Text = "";
        DescriptionBox.Text = "";
        AgeBox.Text = "";
        PetsGrid.SelectedItem = null;
    }
}
