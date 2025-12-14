namespace Web.UI.DTOs
{
    public class ReviewSummary
    {
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public int FiveStarCount { get; set; }
        public int OneStarCount { get; set; }
    }
}
