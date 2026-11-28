using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.Sqlite;

namespace BookShelf;

public partial class MainWindow : Window
{
    private readonly Catalog catalog;
    private List<Book> books;

    public MainWindow(Catalog catalog)
    {
        this.catalog = catalog;
        books = catalog.Read();
        InitializeComponent();
        ShowBooks();
    }

    private void ShowBooks(long? selected = null)
    {
        var term = Query.Text.Trim();
        var visible = books.Where(b => b.Title.Contains(term, StringComparison.OrdinalIgnoreCase)
                                    || b.Author.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        Grid.ItemsSource = visible;
        Grid.SelectedItem = visible.FirstOrDefault(b => b.Id == selected) ?? visible.FirstOrDefault();
        ShowSelection();
    }

    private void ShowSelection()
    {
        var book = Grid.SelectedItem as Book;
        Summary.Text = book is null ? "Нет выбранной книги" : $"{book.Title} — {book.Progress}";
        PageNumber.Text = book?.CurrentPage.ToString() ?? "";
        SaveButton.IsEnabled = book is not null;
    }

    private void SelectBook(object sender, SelectionChangedEventArgs e) => ShowSelection();
    private void Filter(object sender, TextChangedEventArgs e)
    {
        if (IsInitialized) ShowBooks((Grid.SelectedItem as Book)?.Id);
    }

    private void Add(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(Total.Text, out var n)) { Feedback.Text = "Введите целое число страниц."; return; }
        try
        {
            var id = catalog.Add(BookTitle.Text, Author.Text, n);
            books.Add(new Book(id, BookTitle.Text.Trim(), Author.Text.Trim(), n, 0));
            Query.Clear();
            ShowBooks(id);
            BookTitle.Clear(); Author.Clear(); Total.Clear();
            Feedback.Text = "Книга добавлена.";
        }
        catch (ArgumentException ex) { Feedback.Text = ex.Message; }
        catch (SqliteException) { Feedback.Text = "Не удалось записать книгу. Проверьте доступ к базе."; }
    }

    private void Save(object sender, RoutedEventArgs e)
    {
        if (Grid.SelectedItem is not Book book) return;
        if (!int.TryParse(PageNumber.Text, out var page)) { Feedback.Text = "Введите целый номер страницы."; return; }
        try
        {
            var saved = catalog.SetPage(book, page);
            books[books.IndexOf(book)] = saved;
            ShowBooks(saved.Id);
            Feedback.Text = "Позиция сохранена.";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException) { Feedback.Text = ex.Message; }
        catch (SqliteException) { Feedback.Text = "Не удалось сохранить страницу. Повторите попытку."; }
    }
}
