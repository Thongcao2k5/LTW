using DALTW.Business.DTOs;
using DALTW.Business.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DALTW.Business.Interfaces
{
    public interface IProductService
    {
        Task<PagedList<ProductDto>> GetPagedProductsAsync(int pageNumber, int pageSize, 
            List<int> categoryIds = null, List<int> brandIds = null, List<int> bikeModelIds = null, 
            decimal? minPrice = null, decimal? maxPrice = null, string sortBy = null, string keyword = null);
        Task<IEnumerable<ProductDto>> GetFeaturedProductsAsync(int count);
        Task<ProductDto> GetProductBySlugAsync(string slug);
        Task<ProductDto> GetProductByIdAsync(int id);
    }
}
