using EntityFrameworkHomework.Data;
using EntityFrameworkHomework.Data.Modules;
using EntityFrameworkHomework.Menu;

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

        var actions = new List<IMenuAction>
        {
            new ListUsersAction(),
            new FindUserAction(),
            new AddUserAction(),
            new UpdateUserAction(),
            new DeleteUserAction(),
            new ExitAction()
        };

        var menuEngine = new MenuEngine(actions);
        await menuEngine.RunAsync();
    }
}
