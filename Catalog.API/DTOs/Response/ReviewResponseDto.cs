namespace Catalog.API.DTOs.Response
{
    public class ReviewResponseDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string? Title { get; set; }
        public string Comment { get; set; } = string.Empty;

        public bool IsVerifiedPurchase { get; set; }
        public bool IsSellerReply { get; set; }
        public int HelpfulCount { get; set; }
        public DateTime CreatedAt { get; set; }

        public ReviewResponseDto? SellerReply { get; set; }
    }
}
