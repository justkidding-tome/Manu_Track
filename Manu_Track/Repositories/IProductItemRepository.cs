using Manu_Track.Models;

namespace Manu_Track.Repositories
{
    public interface IProductItemRepository : IRepository<ProductItem>
    {
        Task<IEnumerable<ProductItem>> GetByCategoryAsync(string category);
        Task<ProductItem> GetByNameAsync(string productName);
    }
}
