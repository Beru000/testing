using EntityFrameworkHomework.Data;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkHomework.Menu;

public class ListUsersAction : IMenuAction
{
    public string Key => "1";
    public string Title => "List all users";

    public async Task ExecuteAsync()
    {
        Console.Clear();
        using var context = new ApplicationDbContext();
        var users = await context.Users.ToListAsync();

        foreach (var user in users)
        {
            Console.WriteLine($"UserID: {user.UserID}, UserName: {user.UserName}");
        }
    }
}
