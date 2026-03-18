using BHX.Repository.Entities;
using BHX.Services.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BHX.Services.Auth
{
    public class AuthServices
    {
        private readonly CybersoftMarketplaceContext _context;
        public AuthServices(CybersoftMarketplaceContext context) {
            _context = context;
        }

        public async Task<object> LoginAsync(LoginDTO models)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == models.UserName);
            if (user == null) return null!;
            if(user.PasswordHash != models.Password) return null!;
            return user;
        }
    }
}
