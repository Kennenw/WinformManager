namespace BHX.Services.DTOs
{
    public record class PagingRequest
    {
        public string Search {  get; set; } = string.Empty;
        public int PageNumber { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 5;
    }
}
