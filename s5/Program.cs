using System;

// === ТОЧКА СБОРКИ (Composition Root) ===
// Это ЕДИНСТВЕННОЕ место в программе, где мы пишем слово "new" для логгеров.
// Вся остальная программа работает только с интерфейсами.
Console.WriteLine("=== ДЕМОНСТРАЦИЯ DI ===");

// 1. Создаем конкретные зависимости (кабели)
ILogger consoleLogger = new ConsoleLogger();
ILogger fileLogger = new FileLogger("log.txt");

// 2. "Внедряем" зависимость в наш сервис через конструктор
BookCatalogService service1 = new BookCatalogService(consoleLogger);
service1.AddBook("Евгений Онегин", "Пушкин");

// Заказчик попросил писать в файл? Без проблем!
// Мы вообще не трогаем код BookCatalogService, просто передаем ему другой логгер:
BookCatalogService service2 = new BookCatalogService(fileLogger);
service2.AddBook("Сборник стихотворений", "Пушкин");


// ==========================================
// 1. ИНТЕРФЕЙСЫ (Стандартные разъемы)
// ==========================================
// Интерфейс описывает, ЧТО нужно делать, но не описывает КАК.
public interface ILogger
{
    void Log(string message);
}

// ==========================================
// 2. КОНКРЕТНЫЕ РЕАЛИЗАЦИИ (Разные кабели)
// ==========================================
public class ConsoleLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"[КОНСОЛЬ] {message}");
    }
}

public class FileLogger : ILogger
{
    private string _filePath;
    public FileLogger(string filePath) { _filePath = filePath; }

    public void Log(string message)
    {
        // В реальном проекте тут запись в файл, но для демо выведем в консоль
        Console.WriteLine($"[ФАЙЛ {_filePath}] {message}");
    }
}

// ==========================================
// 3. НАШ СЕРВИС (Телефон с Type-C)
// ==========================================
public class BookCatalogService
{
    // Поле типа ИНТЕРФЕЙСА. Мы не знаем, какой именно это будет логгер!
    private ILogger _logger;

    // ВНЕДРЕНИЕ ЧЕРЕЗ КОНСТРУКТОР (Constructor Injection)
    // Мы заставляем того, кто создает BookCatalogService, дать нам логгер.
    public BookCatalogService(ILogger logger)
    {
        _logger = logger;
    }

    public void AddBook(string title, string author)
    {
        // Логика сохранения...
        _logger.Log($"Добавлена книга: «{title}» — {author}");
    }
}
