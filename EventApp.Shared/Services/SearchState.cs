namespace EventApp.Shared.Services;

public class SearchState
{
    public string Query { get; set; } = "";

    public event Action? OnChange;

    public void SetQuery(string? value)
    {
        Query = value ?? "";
        OnChange?.Invoke();
    }
}
