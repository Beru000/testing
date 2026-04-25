using EntityFrameworkHomework.Data;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkHomework.Menu;

public class UpdateUserAction : IMenuAction
{
    public string Key => "4";
    public string Title => "Change user details";

    public async Task ExecuteAsync()
    {
        Console.Clear();
        Console.WriteLine("Enter the username to change:");
        string usernameToChange = Console.ReadLine() ?? string.Empty;

        using var context = new ApplicationDbContext();
        var user = await context.Users.FirstOrDefaultAsync(u => u.UserName == usernameToChange);
        if (user != null)
        {
            Console.WriteLine($"UserID: {user.UserID}, UserName: {user.UserName}");
            Console.WriteLine("Enter the new username:");
            string newUsername = Console.ReadLine() ?? string.Empty;
            user.UserName = newUsername;
            await context.SaveChangesAsync();
        }
        else
        {
            Console.WriteLine("User not found.");
        }
    }
}
