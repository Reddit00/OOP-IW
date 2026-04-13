namespace IndependentWork21;
// 1. Singleton + Observer
public class UserActionManager
{
    private static UserActionManager? _instance;
    public static UserActionManager Instance => _instance ??= new UserActionManager();

    public event Action<string>? OnActionCompleted;
    public IDataProcessorStrategy? CurrentStrategy { get; private set; }

    private UserActionManager() { }

    public void SetStrategy(IDataProcessorStrategy strategy) => CurrentStrategy = strategy;

    public void Execute(string userName)
    {
        if (CurrentStrategy == null) throw new InvalidOperationException("Strategy not set");
        CurrentStrategy.Process(userName);
        OnActionCompleted?.Invoke(userName);
    }

    public static void Reset() => _instance = null; 
}

// 2. Strategy + Factory
public interface IDataProcessorStrategy { void Process(string data); }

public class UpdateProfileStrategy : IDataProcessorStrategy 
{ 
    public void Process(string data) => Console.WriteLine($"Updating {data}"); 
}

public static class StrategyFactory
{
    public static IDataProcessorStrategy Create(string type) => type switch
    {
        "Update" => new UpdateProfileStrategy(),
        "Delete" => throw new NotSupportedException("Delete not implemented"),
        _ => throw new ArgumentException("Unknown type")
    };
}