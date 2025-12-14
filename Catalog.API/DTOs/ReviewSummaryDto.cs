namespace Catalog.API.DTOs
{
    public class ReviewSummaryDto
    {
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public int FiveStarCount { get; set; }
        public int OneStarCount { get; set; }
    }
}
