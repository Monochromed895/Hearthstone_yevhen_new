using System.Text.Json;
using System.Linq;

public static class AuthService
{
    private static string path = "users.json";

    public static async Task<List<PlayerProfile>> LoadAsync()
    {
        if (!File.Exists(path))
            return new List<PlayerProfile>();

        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<PlayerProfile>>(json) ?? new();
    }

    public static async Task SaveAsync(List<PlayerProfile> users)
    {
        File.WriteAllText(path, JsonSerializer.Serialize(users));
    }

    public static async Task<PlayerProfile> LoginAsync()
    {
        var users = await LoadAsync();

        Console.Write("Username: ");
        string username = Console.ReadLine();

        Console.Write("Password: ");
        string password = Console.ReadLine();

        var user = users.FirstOrDefault(u =>
            u.Username == username && u.Password == password);

        if (user == null)
        {
            Console.WriteLine("User not found!");
            return null;
        }

        return user;
    }

    public static async Task<PlayerProfile> RegisterAsync()
    {
        var users = await LoadAsync();

        Console.Write("New username: ");
        string username = Console.ReadLine();

        Console.Write("New password: ");
        string password = Console.ReadLine();

        var user = new PlayerProfile
        {
            Username = username,
            Password = password
        };

        users.Add(user);
        await SaveAsync(users);

        return user;
    }
}