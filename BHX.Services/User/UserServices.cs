using BHX.Repository.Entities;
using BHX.Services.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BHX.Services.User
{
    public class UserServices
    {
        private readonly CybersoftMarketplaceContext _context;

        public UserServices(CybersoftMarketplaceContext context)
        {
            _context = context;
        }

        public async Task<PagedResponse<UserItemResponse>> GetUsersAsync(PagingRequest request)
        {
            if (request.PageNumber <= 0)
                request.PageNumber = 1;
            if (request.PageSize <= 0)
                request.PageSize = 10;

            var query = _context.Users.AsNoTracking().Where(u => u.Deleted != true);

            if (!string.IsNullOrEmpty(request.Search))
            {
                var search = request.Search.ToLower();
                query = query.Where(u =>
                    (u.Username != null && u.Username.ToLower().Contains(search)) ||
                    (u.FullName != null && u.FullName.ToLower().Contains(search)) ||
                    (u.Email != null && u.Email.ToLower().Contains(search)));
            }

            var total = await query.CountAsync();

            var entities = await query
                .OrderBy(u => u.Username)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            var items = entities.Select(u => new UserItemResponse
            {
                Id = u.Id,
                Username = u.Username ?? string.Empty,
                FullName = u.FullName ?? string.Empty,
                Email = u.Email ?? string.Empty,
                Phone = u.Phone,
                AvatarUrl = u.Avatar,
                CreatedAt = u.CreatedAt
            }).ToList();

            return new PagedResponse<UserItemResponse>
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
