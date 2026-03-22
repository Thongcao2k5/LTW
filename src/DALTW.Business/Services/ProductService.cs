using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using DALTW.Business.DTOs;
using DALTW.Business.Helpers;
using DALTW.Business.Interfaces;
using DALTW.Data.Interfaces;
using DALTW.Data.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DALTW.Business.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<PagedList<ProductDto>> GetPagedProductsAsync(int pageNumber, int pageSize, 
            List<int> categoryIds = null, List<int> brandIds = null, List<int> bikeModelIds = null, 
            decimal? minPrice = null, decimal? maxPrice = null, string sortBy = null, string keyword = null)
        {
            var queryable = _productRepository.Find(p => p.IsActive);

            // 0. Tìm kiếm theo keyword (Tên sản phẩm, Thương hiệu, Danh mục)
            if (!string.IsNullOrEmpty(keyword))
            {
                var lowerKeyword = keyword.ToLower();
                queryable = queryable.Where(p => 
                    p.ProductName.ToLower().Contains(lowerKeyword) ||
                    (p.Brand != null && p.Brand.BrandName.ToLower().Contains(lowerKeyword)) ||
                    (p.Category != null && p.Category.CategoryName.ToLower().Contains(lowerKeyword))
                );
            }

            // 1. Lọc theo danh sách Danh mục (Multi-select)
            if (categoryIds != null && categoryIds.Any())
            {
                // Bao gồm cả danh mục con nếu người dùng chọn danh mục cha
                var allCategoryIds = new List<int>(categoryIds);
                var subCategoryIds = _productRepository.Find(p => p.IsActive)
                    .Select(p => p.Category)
                    .Where(c => c.ParentId.HasValue && categoryIds.Contains(c.ParentId.Value))
                    .Select(c => c.CategoryId)
                    .Distinct()
                    .ToList();
                
                allCategoryIds.AddRange(subCategoryIds);
                queryable = queryable.Where(p => p.CategoryId.HasValue && allCategoryIds.Contains(p.CategoryId.Value));
            }

            // 2. Lọc theo danh sách Thương hiệu (Multi-select)
            if (brandIds != null && brandIds.Any())
            {
                queryable = queryable.Where(p => p.BrandId.HasValue && brandIds.Contains(p.BrandId.Value));
            }

            // 3. Lọc theo danh sách Dòng xe (Multi-select)
            if (bikeModelIds != null && bikeModelIds.Any())
            {
                queryable = queryable.Where(p => p.BikeModelId.HasValue && bikeModelIds.Contains(p.BikeModelId.Value));
            }

            // 4. Lọc theo Khoảng giá (Dựa trên giá của Variants)
            if (minPrice.HasValue)
            {
                queryable = queryable.Where(p => p.Variants.Any(v => v.Price >= minPrice.Value));
            }
            if (maxPrice.HasValue)
            {
                queryable = queryable.Where(p => p.Variants.Any(v => v.Price <= maxPrice.Value));
            }

            // 5. Sắp xếp
            switch (sortBy)
            {
                case "price_asc":
                    queryable = queryable.OrderBy(p => p.Variants.Min(v => v.Price));
                    break;
                case "price_desc":
                    queryable = queryable.OrderByDescending(p => p.Variants.Min(v => v.Price));
                    break;
                case "newest":
                    queryable = queryable.OrderByDescending(p => p.CreatedDate);
                    break;
                default:
                    queryable = queryable.OrderByDescending(p => p.CreatedDate);
                    break;
            }

            var source = queryable.Include(p => p.Category)
                                  .Include(p => p.Brand)
                                  .Include(p => p.Images)
                                  .Include(p => p.Variants);

            var query = source.ProjectTo<ProductDto>(_mapper.ConfigurationProvider);
            return await PagedList<ProductDto>.CreateAsync(query, pageNumber, pageSize);
        }

        public async Task<IEnumerable<ProductDto>> GetFeaturedProductsAsync(int count)
        {
            var products = await _productRepository.GetFeaturedProductsAsync(count);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<ProductDto> GetProductBySlugAsync(string slug)
        {
            var product = await _productRepository.Find(p => p.Slug == slug && p.IsActive)
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Images)
                .Include(p => p.Variants)
                .FirstOrDefaultAsync();

            return _mapper.Map<ProductDto>(product);
        }
        public async Task<ProductDto> GetProductByIdAsync(int id)
        {
            var product = await _productRepository.Find(p => p.ProductId == id && p.IsActive)
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Images)
                .Include(p => p.Variants)
                .FirstOrDefaultAsync();

            return _mapper.Map<ProductDto>(product);
        }
    }
}
