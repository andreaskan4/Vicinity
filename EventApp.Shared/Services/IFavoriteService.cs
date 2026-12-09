namespace EventApp.Shared.Services;

public interface IFavoriteService
{
    Task<IEnumerable<int>> GetMyFavoriteEventIdsAsync(int userId);
    Task<bool> ToggleFavoriteAsync(int userId, int eventId);
}
