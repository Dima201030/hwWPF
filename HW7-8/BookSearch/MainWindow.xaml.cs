using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace BookSearch;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<Book> books;

    public MainWindow()
    {
        InitializeComponent();
        books =
        [
            new Book { Title = "Мастер и Маргарита", Author = "Булгаков", Genre = "Роман", Year = 1967 },
            new Book { Title = "Преступление и наказание", Author = "Достоевский", Genre = "Роман", Year = 1866 },
            new Book { Title = "Война и мир", Author = "Толстой", Genre = "Роман", Year = 1869 },
            new Book { Title = "Гарри Поттер и философский камень", Author = "Роулинг", Genre = "Фэнтези", Year = 1997 },
            new Book { Title = "1984", Author = "Оруэлл", Genre = "Антиутопия", Year = 1949 },
            new Book { Title = "Хоббит", Author = "Толкин", Genre = "Фэнтези", Year = 1937 }
        ];
        BooksList.ItemsSource = books;
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        string query = SearchBox.Text.Trim();
        if (query.Length == 0)
        {
            BooksList.ItemsSource = books;
            return;
        }

        var found = books.Where(book =>
            book.Title.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
            book.Author.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
            book.Genre.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
            book.Year.ToString().Contains(query, StringComparison.CurrentCultureIgnoreCase));

        BooksList.ItemsSource = found.ToList();
    }
}
