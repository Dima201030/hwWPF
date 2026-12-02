using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace BookCatalog;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<Book> books;
    private Book? editing;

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
        Show(books);
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

    private void ApplyFilter()
    {
        string query = SearchBox.Text.Trim();
        if (query.Length == 0)
        {
            Show(books);
            return;
        }

        var found = books.Where(book =>
            book.Title.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
            book.Author.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
            book.Genre.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
            book.Year.ToString().Contains(query, StringComparison.CurrentCultureIgnoreCase));

        Show(found.ToList());
    }

    private void Show(System.Collections.IEnumerable items)
    {
        BooksList.ItemsSource = null;
        BooksList.ItemsSource = items;
    }

    private void BooksList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (BooksList.SelectedItem is not Book book)
        {
            return;
        }

        editing = book;
        TitleBox.Text = book.Title;
        AuthorBox.Text = book.Author;
        GenreBox.Text = book.Genre;
        YearBox.Text = book.Year.ToString();
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (!TryRead(out string title, out string author, out string genre, out int year))
        {
            return;
        }

        books.Add(new Book { Title = title, Author = author, Genre = genre, Year = year });
        ClearFields();
        ApplyFilter();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (editing is null || !books.Contains(editing))
        {
            MessageBox.Show("Эта книга уже удалена или не выбрана");
            editing = null;
            return;
        }

        if (!TryRead(out string title, out string author, out string genre, out int year))
        {
            return;
        }

        editing.Title = title;
        editing.Author = author;
        editing.Genre = genre;
        editing.Year = year;
        ApplyFilter();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not Book book)
        {
            return;
        }

        books.Remove(book);
        if (ReferenceEquals(editing, book))
        {
            editing = null;
            ClearFields();
        }

        ApplyFilter();
    }

    private bool TryRead(out string title, out string author, out string genre, out int year)
    {
        title = TitleBox.Text.Trim();
        author = AuthorBox.Text.Trim();
        genre = GenreBox.Text.Trim();
        year = 0;

        if (title.Length == 0 || author.Length == 0 || genre.Length == 0)
        {
            MessageBox.Show("Заполните название, автора и жанр");
            return false;
        }

        if (!int.TryParse(YearBox.Text.Trim(), out year))
        {
            MessageBox.Show("Год должен быть числом");
            return false;
        }

        return true;
    }

    private void ClearFields()
    {
        TitleBox.Text = "";
        AuthorBox.Text = "";
        GenreBox.Text = "";
        YearBox.Text = "";
        editing = null;
    }
}
