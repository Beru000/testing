using EntityFrameworkHomework.Data;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkHomework.Menu;

public class FindUserAction : IMenuAction
{
    public string Key => "2";
    public string Title => "Find specific user";

    public async Task ExecuteAsync()
    {
        Console.Clear();
        Console.WriteLine("Enter the username to find:");
        string usernameToFind = Console.ReadLine() ?? string.Empty;

        using var context = new ApplicationDbContext();
        var user = await context.Users.FirstOrDefaultAsync(u => u.UserName == usernameToFind);
        if (user != null)
        {
            Console.WriteLine($"UserID: {user.UserID}, UserName: {user.UserName}");
        }
        else
        {
            Console.WriteLine("User not found.");
        }
    }
}
