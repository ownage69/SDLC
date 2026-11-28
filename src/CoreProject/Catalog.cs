using Microsoft.Data.Sqlite;

namespace BookShelf;

public sealed record Book(long Id, string Title, string Author, int TotalPages, int CurrentPage)
{
    public string Status => CurrentPage == 0 ? "Не начата" : CurrentPage == TotalPages ? "Прочитана" : "Читаю";
    public decimal Percent => Math.Round(100m * CurrentPage / TotalPages, 1, MidpointRounding.AwayFromZero);
    public string Progress => $"{CurrentPage} / {TotalPages} · {Percent:F1} % · {Status}";
}

public sealed class Catalog(string databasePath)
{
    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(new SqliteConnectionStringBuilder {
            DataSource = databasePath, Pooling = false, DefaultTimeout = 2
        }.ToString());
        connection.Open();
        return connection;
    }

    public void Initialize()
    {
        using var db = Open();
        using var cmd = db.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS Books (
                Id INTEGER PRIMARY KEY, Title TEXT NOT NULL, Author TEXT NOT NULL,
                Genre TEXT, PublicationYear INTEGER, Isbn TEXT,
                TotalPages INTEGER NOT NULL CHECK(TotalPages > 0),
                CurrentPage INTEGER NOT NULL DEFAULT 0 CHECK(CurrentPage BETWEEN 0 AND TotalPages),
                UpdatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP);
            """;
        cmd.ExecuteNonQuery();
    }

    public long Add(string title, string author, int total)
    {
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author) || total <= 0)
            throw new ArgumentException("Укажите название, автора и положительное число страниц.");
        using var db = Open();
        using var cmd = db.CreateCommand();
        cmd.CommandText = "INSERT INTO Books (Title, Author, TotalPages) VALUES ($t, $a, $n) RETURNING Id";
        cmd.Parameters.AddWithValue("$t", title.Trim());
        cmd.Parameters.AddWithValue("$a", author.Trim());
        cmd.Parameters.AddWithValue("$n", total);
        return (long)cmd.ExecuteScalar()!;
    }

    public List<Book> Read()
    {
        using var db = Open();
        using var cmd = db.CreateCommand();
        cmd.CommandText = "SELECT Id, Title, Author, TotalPages, CurrentPage FROM Books ORDER BY Id";
        using var rows = cmd.ExecuteReader();
        var books = new List<Book>();
        while (rows.Read())
            books.Add(new Book(rows.GetInt64(0), rows.GetString(1), rows.GetString(2),
                               rows.GetInt32(3), rows.GetInt32(4)));
        return books;
    }

    public Book SetPage(Book book, int page)
    {
        if (page < 0 || page > book.TotalPages)
            throw new ArgumentException($"Введите целое число от 0 до {book.TotalPages}.");
        using var db = Open();
        using var cmd = db.CreateCommand();
        cmd.CommandText = """
            UPDATE Books SET CurrentPage = $p, UpdatedAt = CURRENT_TIMESTAMP
            WHERE Id = $id AND TotalPages = $n
            """;
        cmd.Parameters.AddWithValue("$id", book.Id);
        cmd.Parameters.AddWithValue("$n", book.TotalPages);
        cmd.Parameters.AddWithValue("$p", page);
        if (cmd.ExecuteNonQuery() != 1)
            throw new InvalidOperationException("Запись изменилась или удалена. Откройте каталог заново.");
        return book with { CurrentPage = page };
    }
}
