using System.ComponentModel.DataAnnotations;

namespace Web.UI.DTOs
{
    public class CreateReviewRequest
    {
        public Guid ProductId { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;

        [Range(1, 5, ErrorMessage = "Please select a star rating.")]
        public int Rating { get; set; } = 5;

        public string? Title { get; set; }

        [Required(ErrorMessage = "Please write a comment.")]
        public string Comment { get; set; } = string.Empty;

        public Guid? ParentReviewId { get; set; }
        public bool IsSellerReply { get; set; }
    }
}
