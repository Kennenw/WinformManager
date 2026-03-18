using BHX.Repository.Entities;
using BHX.Services.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BHX.Services.Product
{
    public class ProductServices
    {
        private readonly CybersoftMarketplaceContext _context;
        public ProductServices(CybersoftMarketplaceContext context)
        {
            _context = context;
        }


        public async Task<PagedResponse<ProductItemResponse>> GetProductAsync(PagingRequest request)
        {
            if (request.PageNumber <= 0)
                request.PageNumber = 1;

            if (request.PageSize <= 0)
                request.PageSize = 10;

            var query = _context.VGetAllProductsDetails.AsQueryable();

            if(!string.IsNullOrEmpty(request.Search))
                query = query.Where(p => p.ProductName.ToLower().Contains(request.Search.ToLower()));

            var total = await query.CountAsync();

            var entities = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .AsNoTracking()
                .ToListAsync();

            var variantIds = entities.Select(e => e.ProductVariantId).Distinct().ToList();

            var variantImages = await _context.ProductVariants
                .Where(v => variantIds.Contains(v.Id))
                .Select(v => new { v.Id, v.Image })
                .ToListAsync();

            var items = entities.Select(p =>
            {
                var image = variantImages.FirstOrDefault(v => v.Id == p.ProductVariantId)?.Image;

                return new ProductItemResponse
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    ShopId = p.ShopId,
                    ShopName = p.ShopName,
                    ImageUrl = image
                };
            }).ToList();

            return new PagedResponse<ProductItemResponse>
            {
                Items = items,
                TotalCount = total,
                TotalPages = (int)Math.Ceiling((double)total / request.PageSize),
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
