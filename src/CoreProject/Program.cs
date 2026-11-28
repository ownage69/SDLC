using System.IO;
using System.Windows;

namespace BookShelf;

internal static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        if (args.SequenceEqual(["--self-test"])) return CatalogCheck.Run();
        try
        {
            var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BookShelf");
            Directory.CreateDirectory(folder);
            var catalog = new Catalog(Path.Combine(folder, "bookshelf.db"));
            catalog.Initialize();
            return new Application().Run(new MainWindow(catalog));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or Microsoft.Data.Sqlite.SqliteException)
        {
            MessageBox.Show("Не удалось открыть личный каталог. Проверьте доступ к папке данных.", "BookShelf");
            return 1;
        }
    }
}
