namespace Catalog.API.DTOs.Request
{
    public class UpdateReviewDto
    {
        public Guid ReviewId { get; set; }
        public Guid UserId { get; set; } // Security: Check if this user owns the review

        [System.ComponentModel.DataAnnotations.Range(1, 5)]
        public int Rating { get; set; }
        public string? Title { get; set; }
        public string Comment { get; set; } = string.Empty;
    }
}
