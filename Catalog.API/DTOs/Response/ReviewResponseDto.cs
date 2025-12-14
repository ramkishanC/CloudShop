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

        // Metadata
        public bool IsVerifiedPurchase { get; set; }
        public bool IsSellerReply { get; set; } // UI needs to know to style this differently
        public int HelpfulCount { get; set; }
        public DateTime CreatedAt { get; set; }

        // ✅ The Seller Reply (if one exists)
        // We nest it here so the UI gets the review + reply in one object
        public ReviewResponseDto? SellerReply { get; set; }
    }
}
