using BHX.Services.DTOs;

namespace BHX.Services.DTOs
{
    public class ShopItemResponse
    {
        public int Id { get; set; }
        public string ShopName { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class ShopDetailResponse
    {
        public int Id { get; set; }
        public string ShopName { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public IReadOnlyList<ProductItemResponse> Products { get; set; } = Array.Empty<ProductItemResponse>();
    }
}