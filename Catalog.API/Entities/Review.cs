using System.ComponentModel.DataAnnotations;

namespace Catalog.API.Entities
{
    public class Review
    {
        public Guid Id { get; set; }

        // Product Link
        public Guid ProductId { get; set; }

        // User Link
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;

        // Content
        [Range(1, 5)]
        public int Rating { get; set; }

        [MaxLength(100)]
        public string? Title { get; set; }

        [MaxLength(2000)]
        public string Comment { get; set; } = string.Empty;

        //  Admin Reply Support (Single Level)
        public Guid? ParentReviewId { get; set; } // Points to the user review being replied to
        public bool IsSellerReply { get; set; }

        // Trust & Moderation
        public bool IsVerifiedPurchase { get; set; }
        public bool IsApproved { get; set; } = true;
        public bool IsReported { get; set; }

        // Engagement
        public int HelpfulCount { get; set; }

        // Auditing
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
