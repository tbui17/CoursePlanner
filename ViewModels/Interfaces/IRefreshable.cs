namespace ViewModels.Interfaces;

public interface IRefreshable
{
    Task RefreshAsync();
}

public interface IRefreshablePage<out T> where T : IRefreshable
{
    T Model { get; }
}