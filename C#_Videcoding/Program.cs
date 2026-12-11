using System.Security.Cryptography;
using System.Text;
using System.Text.Json;


Console.WriteLine("Hello, World!");
const string AdminCode = "ADMIN-2025";
var store = new GameStore();
store.Load();

while (true)
{
    Console.Clear();
    Ui.Header("PIXEL MARKET - магазин комп'ютерних ігор");
    Console.WriteLine("  1. Переглянути каталог");
    Console.WriteLine("  2. Зареєструватися");
    Console.WriteLine("  3. Увійти");
    Console.WriteLine("  0. Вийти");
    Console.Write("\nОберіть дію: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1": Ui.PrintGames(store.Data.Games); Ui.Pause(); break;
        case "2": Register(store); break;
        case "3": Login(store); break;
        case "0": return;
        default: Ui.Message("Невідома команда.", true); Ui.Pause(); break;
    }
}

static void Register(GameStore store)
{
    Console.Clear();
    Ui.Header("РЕЄСТРАЦІЯ");
    var username = Ui.ReadRequired("Логін: ");
    if (store.Data.Users.Any(x => x.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
    {
        Ui.Message("Такий логін уже зайнятий.", true); Ui.Pause(); return;
    }

    var password = Ui.ReadPassword("Пароль: ");
    Console.WriteLine("\n  1. Зареєструватися як користувач");
    Console.WriteLine("  2. Зареєструватися як адміністратор");
    var roleChoice = Ui.ReadRequired("Тип облікового запису: ");
    var role = "User";
    if (roleChoice == "2")
    {
        if (Ui.ReadRequired("Код адміністратора: ") != AdminCode)
        {
            Ui.Message("Неправильний код адміністратора.", true); Ui.Pause(); return;
        }
        role = "Admin";
    }
    else if (roleChoice != "1")
    {
        Ui.Message("Невірно обрано тип облікового запису.", true); Ui.Pause(); return;
    }

    store.Data.Users.Add(new User { Username = username, PasswordHash = Security.Hash(password), Role = role });
    store.Save();
    Ui.Message($"Обліковий запис {role} успішно створено."); Ui.Pause();
}

static void Login(GameStore store)
{
    Console.Clear(); Ui.Header("ВХІД ДО СИСТЕМИ");
    var username = Ui.ReadRequired("Логін: ");
    var password = Ui.ReadPassword("Пароль: ");
    var user = store.Data.Users.FirstOrDefault(x => x.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && x.PasswordHash == Security.Hash(password));
    if (user is null) { Ui.Message("Неправильний логін або пароль.", true); Ui.Pause(); return; }
    if (user.Role == "Admin") AdminMenu(store, user); else UserMenu(store, user);
}

static void UserMenu(GameStore store, User user)
{
    while (true)
    {
        Console.Clear(); Ui.Header($"КАБІНЕТ КОРИСТУВАЧА: {user.Username}");
        Console.WriteLine("  1. Переглянути каталог\n  2. Купити гру\n  3. Мої покупки\n  0. Вийти з акаунта");
        Console.Write("\nОберіть дію: ");
        switch (Console.ReadLine()?.Trim())
        {
            case "1": Ui.PrintGames(store.Data.Games); Ui.Pause(); break;
            case "2": BuyGame(store, user); break;
            case "3": ShowPurchases(store, user); break;
            case "0": return;
            default: Ui.Message("Невідома команда.", true); Ui.Pause(); break;
        }
    }
}

static void BuyGame(GameStore store, User user)
{
    Console.Clear(); Ui.Header("КУПІВЛЯ ГРИ"); Ui.PrintGames(store.Data.Games);
    var id = Ui.ReadInt("Введіть ID гри (0 - назад): ");
    if (id == 0) return;
    var game = store.Data.Games.FirstOrDefault(x => x.Id == id);
    if (game is null) Ui.Message("Гру з таким ID не знайдено.", true);
    else { user.Purchases.Add(game.Id); store.Save(); Ui.Message($"Гру «{game.Title}» додано до ваших покупок за {game.Price:0.00} грн."); }
    Ui.Pause();
}

static void ShowPurchases(GameStore store, User user)
{
    Console.Clear(); Ui.Header("МОЇ ПОКУПКИ");
    var games = user.Purchases.Select(id => store.Data.Games.FirstOrDefault(x => x.Id == id)).Where(x => x is not null).Cast<Game>().ToList();
    Ui.PrintGames(games); Ui.Pause();
}

static void AdminMenu(GameStore store, User user)
{
    while (true)
    {
        Console.Clear(); Ui.Header($"ПАНЕЛЬ АДМІНІСТРАТОРА: {user.Username}");
        Console.WriteLine("  1. Переглянути каталог\n  2. Додати гру\n  3. Редагувати гру\n  4. Видалити гру\n  0. Вийти з акаунта");
        Console.Write("\nОберіть дію: ");
        switch (Console.ReadLine()?.Trim())
        {
            case "1": Ui.PrintGames(store.Data.Games); Ui.Pause(); break;
            case "2": AddGame(store); break;
            case "3": EditGame(store); break;
            case "4": DeleteGame(store); break;
            case "0": return;
            default: Ui.Message("Невідома команда.", true); Ui.Pause(); break;
        }
    }
}

static void AddGame(GameStore store)
{
    Console.Clear(); Ui.Header("ДОДАВАННЯ ГРИ");
    var game = new Game { Id = store.Data.Games.Count == 0 ? 1 : store.Data.Games.Max(x => x.Id) + 1, Title = Ui.ReadRequired("Назва: "), Genre = Ui.ReadRequired("Жанр: "), Price = Ui.ReadDecimal("Ціна (грн): "), Developer = Ui.ReadRequired("Розробник: ") };
    store.Data.Games.Add(game); store.Save(); Ui.Message("Гру успішно додано."); Ui.Pause();
}

static void EditGame(GameStore store)
{
    Console.Clear(); Ui.Header("РЕДАГУВАННЯ ГРИ"); Ui.PrintGames(store.Data.Games);
    var game = store.Data.Games.FirstOrDefault(x => x.Id == Ui.ReadInt("ID гри (0 - назад): "));
    if (game is null) { Ui.Message("Гру не знайдено.", true); Ui.Pause(); return; }
    Console.WriteLine("Залиште поле порожнім, щоб не змінювати значення.");
    game.Title = Ui.ReadOptional("Назва", game.Title); game.Genre = Ui.ReadOptional("Жанр", game.Genre);
    game.Developer = Ui.ReadOptional("Розробник", game.Developer); game.Price = Ui.ReadOptionalDecimal("Ціна", game.Price);
    store.Save(); Ui.Message("Дані гри оновлено."); Ui.Pause();
}

static void DeleteGame(GameStore store)
{
    Console.Clear(); Ui.Header("ВИДАЛЕННЯ ГРИ"); Ui.PrintGames(store.Data.Games);
    var game = store.Data.Games.FirstOrDefault(x => x.Id == Ui.ReadInt("ID гри (0 - назад): "));
    if (game is null) { Ui.Message("Гру не знайдено.", true); Ui.Pause(); return; }
    if (Ui.ReadRequired($"Видалити «{game.Title}»? (так/ні): ").ToLowerInvariant() == "так") { store.Data.Games.Remove(game); store.Save(); Ui.Message("Гру видалено."); }
    Ui.Pause();
}

sealed class GameStore
{
    private readonly string filePath = Path.Combine(AppContext.BaseDirectory, "data", "store.json");
    public StoreData Data { get; private set; } = new();
    public void Load()
    {
        if (File.Exists(filePath))
        {
            try { Data = JsonSerializer.Deserialize<StoreData>(File.ReadAllText(filePath)) ?? new StoreData(); }
            catch { Data = new StoreData(); }
        }
        if (Data.Games.Count == 0) Data.Games.AddRange(new[]
        {
            new Game { Id = 1, Title = "Cyberpunk 2077", Genre = "RPG", Price = 1199, Developer = "CD Projekt Red" },
            new Game { Id = 2, Title = "The Witcher 3", Genre = "RPG", Price = 799, Developer = "CD Projekt Red" },
            new Game { Id = 3, Title = "Minecraft", Genre = "Sandbox", Price = 899, Developer = "Mojang" },
            new Game { Id = 4, Title = "Hades", Genre = "Action", Price = 499, Developer = "Supergiant Games" }
        });
        if (Data.Users.Count == 0) Data.Users.Add(new User { Username = "admin", PasswordHash = Security.Hash("admin123"), Role = "Admin" });
        Save();
    }
    public void Save() { Directory.CreateDirectory(Path.GetDirectoryName(filePath)!); File.WriteAllText(filePath, JsonSerializer.Serialize(Data, new JsonSerializerOptions { WriteIndented = true })); }
}

sealed class StoreData { public List<Game> Games { get; set; } = new(); public List<User> Users { get; set; } = new(); }
sealed class Game { public int Id { get; set; } public string Title { get; set; } = ""; public string Genre { get; set; } = ""; public decimal Price { get; set; } public string Developer { get; set; } = ""; }
sealed class User { public string Username { get; set; } = ""; public string PasswordHash { get; set; } = ""; public string Role { get; set; } = "User"; public List<int> Purchases { get; set; } = new(); }
static class Security { public static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))); }

static class Ui
{
    public static void Header(string title) { const int width = 72; Console.WriteLine("+" + new string('=', width) + "+"); Console.WriteLine("| " + title.PadRight(width - 1) + "|"); Console.WriteLine("+" + new string('=', width) + "+\n"); }
    public static void PrintGames(IEnumerable<Game> games)
    {
        var list = games.ToList(); Console.WriteLine("+----+------------------------+------------+----------------------+------------+");
        Console.WriteLine("| ID | Назва                  | Жанр       | Розробник            | Ціна, грн  |"); Console.WriteLine("+----+------------------------+------------+----------------------+------------+");
        foreach (var game in list) Console.WriteLine($"| {game.Id,-2} | {Fit(game.Title, 22),-22} | {Fit(game.Genre, 10),-10} | {Fit(game.Developer, 20),-20} | {game.Price,10:0.00} |");
        Console.WriteLine("+----+------------------------+------------+----------------------+------------+"); if (list.Count == 0) Console.WriteLine("Каталог порожній.");
    }
    private static string Fit(string value, int length) => value.Length <= length ? value : value[..(length - 3)] + "...";
    public static string ReadRequired(string prompt) { while (true) { Console.Write(prompt); var value = Console.ReadLine()?.Trim() ?? ""; if (!string.IsNullOrWhiteSpace(value)) return value; Console.WriteLine("Поле не може бути порожнім."); } }
    public static string ReadPassword(string prompt) => ReadRequired(prompt);
    public static int ReadInt(string prompt) { while (true) { if (int.TryParse(ReadRequired(prompt), out var value) && value >= 0) return value; Console.WriteLine("Введіть ціле невід'ємне число."); } }
    public static decimal ReadDecimal(string prompt) { while (true) { if (decimal.TryParse(ReadRequired(prompt), out var value) && value >= 0) return value; Console.WriteLine("Введіть невід'ємну ціну."); } }
    public static string ReadOptional(string name, string old) { Console.Write($"{name} [{old}]: "); var value = Console.ReadLine()?.Trim(); return string.IsNullOrWhiteSpace(value) ? old : value; }
    public static decimal ReadOptionalDecimal(string name, decimal old) { while (true) { Console.Write($"{name} [{old:0.00}]: "); var value = Console.ReadLine()?.Trim(); if (string.IsNullOrWhiteSpace(value)) return old; if (decimal.TryParse(value, out var result) && result >= 0) return result; Console.WriteLine("Введіть коректну ціну."); } }
    public static void Message(string text, bool error = false) { Console.ForegroundColor = error ? ConsoleColor.Red : ConsoleColor.Green; Console.WriteLine($"\n{text}"); Console.ResetColor(); }
    public static void Pause() { Console.WriteLine("\nНатисніть Enter, щоб продовжити..."); Console.ReadLine(); }
}
