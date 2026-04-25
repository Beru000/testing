namespace EntityFrameworkHomework.Menu;

public class MenuEngine
{
    private readonly IReadOnlyList<IMenuAction> _actions;

    public MenuEngine(IReadOnlyList<IMenuAction> actions)
    {
        _actions = actions;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            Console.WriteLine("\nChoose one of the options listed below:\n");
            foreach (var action in _actions)
            {
                Console.WriteLine($"{action.Key}. {action.Title}");
            }

            string choice = Console.ReadLine() ?? string.Empty;
            var actionToRun = _actions.FirstOrDefault(action => action.Key == choice);

            if (actionToRun == null)
            {
                Console.WriteLine("I didn't recognize that option. Please try again.");
                continue;
            }

            await actionToRun.ExecuteAsync();

            if (actionToRun is ExitAction)
            {
                return;
            }
        }
    }
}
