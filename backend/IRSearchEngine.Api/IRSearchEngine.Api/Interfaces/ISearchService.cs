
namespace IRSearchEngine.Api.Interfaces
{
    public interface ISearchService
    {
        Task<string?> SearchAsync(string query);
    }
}
