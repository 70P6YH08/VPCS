using LabWork6;
using MongoDB.Driver;

var client = new MongoClient("mongodb://localhost/");

var db = client.GetDatabase("Library");
var books = db.GetCollection<Book>("Books");

Dictionary<string, string> genres = new()
    {
        { "1", "Детектив" },
        { "2",  "Фантастика" },
        { "3", "Ужасы" },
        { "5", "Приключения" },
        { "6", "Стимпанк" },
        { "7", "Ода" },
        { "8", "Поэма" },
        { "9", "Прозма" },
        { "10", "Сказка" },
        { "11", "Романтика" },
        { "12", "Биография" },
    };

Dictionary<string, (string name, Func<Task> action)> actions = new()
{
    { "1" , ("Просмотр библиотеки", GetBooksAsync) },
    { "2" , ("Добавить книгу", AddBookAsync) },
    //{ "3" , "Изменить книгу" },
    //{ "4" , "Удалить книгу" },
};

Console.WriteLine("===== Библиотека =====");
while (true)
{
    foreach (var (key, value) in actions)
        Console.WriteLine($"[{key}] - {value.name}");

    var action = Console.ReadLine();

    if(action == null)
    {
        Console.WriteLine("Введите действие: ");
        continue;
    }

    if (!actions.ContainsKey(action))
    {
        Console.WriteLine("Неизвестное действие: ");
        continue;
    }

    await actions[action].action.Invoke();

    Console.WriteLine("Нажмите Enter, чтобы выйти");
    while (Console.ReadKey().Key != ConsoleKey.Enter) { }
}

async Task UpdateBookAsync()
{

}

async Task AddBookAsync()
{
    Console.WriteLine("Хотите добавить книгу? [по умолчанию ДА]");
    string? agree = Console.ReadLine();

    if (agree.ToLower().Equals("нет"))
        return;

    Console.Write("Введите название книги: ");
    string? bookTitle;
    do
    {
        bookTitle = Console.ReadLine();
        if (String.IsNullOrWhiteSpace(bookTitle))
            Console.Write("НАЗВАНИЕ не может быть пустым: ");

    } while (String.IsNullOrWhiteSpace(bookTitle));


    Console.Write("Введите автора книги: ");
    string? bookAuthor;
    do
    {
        bookAuthor = Console.ReadLine();
        if (String.IsNullOrWhiteSpace(bookTitle))
            Console.Write("АВТОР не может быть пустым: ");

    } while (String.IsNullOrWhiteSpace(bookAuthor));


    Console.Write("Введите год издаиня книги: ");
    string? bookPublicYear;
    short year = 0;
    do
    {
        bookPublicYear = Console.ReadLine();
        if (String.IsNullOrWhiteSpace(bookPublicYear))
        {
            Console.Write("ГОД не может быть пустым: ");
            continue;
        }

        if (short.TryParse(bookPublicYear, out short outYear))
            year = outYear;
        else
            Console.WriteLine("Неверный формат года");
        if (year < 0 && year > 2026)
            Console.WriteLine("Диапазон [0 - 2026]");

    } while (year <= 0);


    Console.WriteLine("Введите жанр книги: ");
    foreach (var genre in genres)
        Console.WriteLine($"[{genre.Key}] - [{genre.Value}]");
    string? bookGenreKey;
    do
    {
        bookGenreKey = Console.ReadLine();
        if (String.IsNullOrWhiteSpace(bookGenreKey))
            Console.Write("ЖАНР не может быть пустым: ");

    } while (!genres.ContainsKey(bookGenreKey));
    var bookGenre = genres[bookGenreKey];


    Console.Write("Введите рейтинг книги [? / 10]: ");
    string? bookRating;
    sbyte rating = -1;
    do
    {
        bookRating = Console.ReadLine();
        if (String.IsNullOrWhiteSpace(bookGenreKey))
            Console.Write("РЕЙТИНГ не может быть пустым: ");
        if (sbyte.TryParse(bookRating, out sbyte outRaiting))
            rating = outRaiting;
        else
            Console.WriteLine($"Неверный формат рейтинга");
        if (rating < 0 && rating > 10)
            Console.WriteLine("Диапазон [0 - 10]");

    } while (rating <= 0);


    await books.InsertOneAsync(new Book
    {
        Title = bookTitle,
        Author = bookAuthor,
        PublicYear = year,
        Genre = bookGenre,
        Rating = rating
    });
}


async Task GetBooksAsync()
{
    var allBooks = await books.Find(_ => true).ToListAsync();

    if(allBooks.Count == 0)
    {
        Console.WriteLine("Библиотека пуста");
        return;
    }

    foreach (var book in allBooks)
    {
        Console.WriteLine($"ID: {book.Id}\n" +
            $"- НАЗВАНИЕ: {book.Title}\n" +
            $"- АВТОР: {book.Author}\n" +
            $"- ГОД ПУБЛИКАЦИИ: {book.PublicYear}\n" +
            $"- ЖАНР: {book.Genre}\n" +
            $"- РЕЙТИНГ: {book.Rating}\n" +
            $"- ДОСТУПНОСТЬ: {book.IsAvailable}\n");
    }
}