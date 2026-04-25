using EntityFrameworkHomework.Data;
using EntityFrameworkHomework.Data.Modules;

namespace EntityFrameworkHomework.Menu;

public class AddUserAction : IMenuAction
{
    public string Key => "3";
    public string Title => "Add new user";

    public async Task ExecuteAsync()
    {
        Console.Clear();
        Console.WriteLine("Enter the username to add:");
        string usernameToAdd = Console.ReadLine() ?? string.Empty;

        using var context = new ApplicationDbContext();
        var newUser = new User { UserName = usernameToAdd };
        await context.Users.AddAsync(newUser);
        await context.SaveChangesAsync();
    }
}
