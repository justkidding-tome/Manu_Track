using Manu_Track.Models;

namespace Manu_Track.Repositories
{
    public interface IProductIssueRepository : IRepository<ProductIssue>
    {
        Task<IEnumerable<ProductIssue>> GetByProductOrderAsync(int productOrderId);
        Task<IEnumerable<ProductIssue>> GetOpenIssuesAsync();
        Task<IEnumerable<ProductIssue>> GetResolvedIssuesAsync();
    }
}
