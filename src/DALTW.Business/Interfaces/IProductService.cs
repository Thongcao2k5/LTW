using DALTW.Business.DTOs;
using DALTW.Business.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DALTW.Business.Interfaces
{
    public interface IProductService
    {
        Task<PagedList<ProductDto>> GetPagedProductsAsync(int pageNumber, int pageSize);
        Task<IEnumerable<ProductDto>> GetFeaturedProductsAsync(int count);
        Task<ProductDto> GetProductBySlugAsync(string slug);
    }
}
