using EntityFrameworkHomework.Data;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkHomework.Menu;

public class DeleteUserAction : IMenuAction
{
    public string Key => "5";
    public string Title => "Delete user";

    public async Task ExecuteAsync()
    {
        Console.Clear();
        Console.WriteLine("Enter the username to delete:");
        string usernameToDelete = Console.ReadLine() ?? string.Empty;

        using var context = new ApplicationDbContext();
        var user = await context.Users.FirstOrDefaultAsync(u => u.UserName == usernameToDelete);
        if (user != null)
        {
            context.Users.Remove(user);
            await context.SaveChangesAsync();
        }
        else
        {
            Console.WriteLine("User not found.");
        }
    }
}
