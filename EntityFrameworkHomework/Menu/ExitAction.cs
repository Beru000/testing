namespace EntityFrameworkHomework.Menu;

public class ExitAction : IMenuAction
{
    public string Key => "0";
    public string Title => "Exit";

    public Task ExecuteAsync()
    {
        Console.WriteLine("Goodbye!");
        return Task.CompletedTask;
    }
}
