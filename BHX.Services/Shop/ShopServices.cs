using BHX.Repository.Entities;
using BHX.Services.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BHX.Services.Shop
{
    public class ShopServices
    {
        private readonly CybersoftMarketplaceContext _context;

        public ShopServices(CybersoftMarketplaceContext context)
        {
            _context = context;
        }

        public async Task<PagedResponse<ShopItemResponse>> GetShopsAsync(PagingRequest request)
        {
            if (request.PageNumber <= 0) request.PageNumber = 1;
            if (request.PageSize <= 0) request.PageSize = 10;

            var query = _context.Shops
                .Include(s => s.Owner)
                .Where(s => s.Deleted != true)
                .AsQueryable();

            if (!string.IsNullOrEmpty(request.Search))
            {
                var search = request.Search.ToLower();
                query = query.Where(s =>
                    s.ShopName.ToLower().Contains(search) ||
                    (s.Owner.FullName != null && s.Owner.FullName.ToLower().Contains(search)));
            }

            var total = await query.CountAsync();

            var entities = await query
                .OrderBy(s => s.ShopName)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .AsNoTracking()
                .ToListAsync();

            var items = entities.Select(s => new ShopItemResponse
            {
                Id = s.Id,
                ShopName = s.ShopName,
                ImageUrl = s.Image,
                OwnerName = s.Owner.FullName ?? string.Empty,
                Description = s.Description
            }).ToList();

            return new PagedResponse<ShopItemResponse>
            {
                Items = items,
                TotalCount = total,
                TotalPages = (int)Math.Ceiling((double)total / request.PageSize),
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }

        public async Task<ShopDetailResponse?> GetShopDetailAsync(int shopId)
        {
            var shop = await _context.Shops
                .Include(s => s.Owner)
                .Include(s => s.Products)
                    .ThenInclude(s => s.ProductVariants)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == shopId && s.Deleted != true);

            if (shop == null) return null;

            var products = shop.Products
                .Where(p => p.Deleted != true)
                .Select(p => new ProductItemResponse
                {
                    ProductId = p.Id,
                    ProductName = p.Name,
                    ShopId = p.ShopId,
                    ShopName = shop.ShopName,
                    ImageUrl = p.Image
                })
                .ToList();

            return new ShopDetailResponse
            {
                Id = shop.Id,
                ShopName = shop.ShopName,
                ImageUrl = shop.Image,
                OwnerName = shop.Owner.FullName ?? string.Empty,
                Description = shop.Description,
                Products = products
            };
        }
    }
}