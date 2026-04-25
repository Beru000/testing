namespace EntityFrameworkHomework.Menu;

public interface IMenuAction
{
    string Key { get; }
    string Title { get; }
    Task ExecuteAsync();
}
