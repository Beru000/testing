using EntityFrameworkHomework.Data;
using EntityFrameworkHomework.Data.Modules;
using Microsoft.EntityFrameworkCore;

class Program
{
    async static Task Main()
    {
        using (var context = new ApplicationDbContext())
        {
            var users = new List<User>
            {
                new User { UserName = "alex.johnson" },
                new User { UserName = "maria.garcia" },
                new User { UserName = "david.lee" },
                new User { UserName = "sophia.kim" },
                new User { UserName = "james.smith" }
            };

            await context.Users.AddRangeAsync(users);
            await context.SaveChangesAsync();
        }

        while (true)
        {
            Console.WriteLine("\nChoose one of the options listed below:\n");
            Console.WriteLine("1. List all users");
            Console.WriteLine("2. Find specific user");
            Console.WriteLine("3. Add new user");
            Console.WriteLine("4. Change user details");
            Console.WriteLine("5. Delete user");
            string choice = Console.ReadLine() ?? string.Empty;

            switch (choice)
            {
                case "1":
                    Console.Clear();
                    using (var context = new ApplicationDbContext())
                    {
                        var users = await context.Users.ToListAsync();
                        foreach (var user in users)
                        {
                            Console.WriteLine($"UserID: {user.UserID}, UserName: {user.UserName}");
                        }
                    }
                    break;
                case "2":
                    Console.Clear();
                    Console.WriteLine("Enter the username to find:");
                    string usernameToFind = Console.ReadLine() ?? string.Empty;
                    using (var context = new ApplicationDbContext())
                    {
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
                    break;
                case "3":
                    Console.Clear();
                    Console.WriteLine("Enter the username to add:");
                    string usernameToAdd = Console.ReadLine() ?? string.Empty;
                    using (var context = new ApplicationDbContext())
                    {
                        var newUser = new User { UserName = usernameToAdd };
                        await context.Users.AddAsync(newUser);
                        await context.SaveChangesAsync();
                    }
                    break;
                case "4":
                    Console.Clear();
                    Console.WriteLine("Enter the username to change:");
                    string usernameToChange = Console.ReadLine() ?? string.Empty;
                    using (var context = new ApplicationDbContext())
                    {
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
                    break;
                case "5":
                    Console.Clear();
                    Console.WriteLine("Enter the username to delete:");
                    string usernameToDelete = Console.ReadLine() ?? string.Empty;
                    using (var context = new ApplicationDbContext())
                    {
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
                    break;
            }
        }

    }
}