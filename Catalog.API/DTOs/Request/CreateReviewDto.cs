using System.ComponentModel.DataAnnotations;

namespace Catalog.API.DTOs.Request
{
    public class CreateReviewDto
    {
        public Guid ProductId { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Rating { get; set; } // For replies, this might be ignored or set to 0
        public string? Title { get; set; }
        public string Comment { get; set; } = string.Empty;

        public Guid? ParentReviewId { get; set; }
        public bool IsSellerReply { get; set; }
    }
}
