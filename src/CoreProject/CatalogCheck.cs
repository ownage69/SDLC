using System.IO;
using Microsoft.Data.Sqlite;

namespace BookShelf;

internal static class CatalogCheck
{
    public static int Run()
    {
        var folder = Directory.CreateTempSubdirectory("BookShelf-");
        try
        {
            var path = Path.Combine(folder.FullName, "check.db");
            var catalog = new Catalog(path);
            catalog.Initialize();
            catalog.Add(" Дюна ", "Ф. Герберт", 320);
            catalog.Add("Солярис", "С. Лем", 200);
            var book = catalog.Read()[0];
            if (book.Title != "Дюна" || book.Status != "Не начата") throw new Exception("Новая книга");
            foreach (var (page, status, percent) in new[] { (80,"Читаю",25m), (320,"Прочитана",100m),
                         (1,"Читаю",0.3m), (0,"Не начата",0m), (80,"Читаю",25m) })
            {
                var saved = catalog.SetPage(book, page);
                if (saved.Status != status || saved.Percent != percent) throw new Exception("Прогресс");
            }
            foreach (var invalid in new[] {-1, 321})
            {
                try { catalog.SetPage(book, invalid); throw new Exception("Принята неверная страница"); }
                catch (ArgumentException) { }
            }
            using (var blocked = new SqliteConnection($"Data Source={path};Pooling=False"))
            {
                blocked.Open();
                using var exclusive = blocked.BeginTransaction();
                try { catalog.SetPage(book, 10); throw new Exception("Запись при блокировке"); }
                catch (SqliteException ex) when (ex.SqliteErrorCode == 5) { }
            }
            var reopened = new Catalog(path).Read();
            if (reopened.Count != 2 || reopened[0].CurrentPage != 80 || reopened[1].CurrentPage != 0)
                throw new Exception("Нарушена сохранность каталога");
            return 0;
        }
        finally { folder.Delete(true); }
    }
}
