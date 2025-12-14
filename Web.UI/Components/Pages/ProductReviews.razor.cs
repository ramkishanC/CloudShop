using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.DTOs;
using Web.UI.Interfaces;
using Web.UI.Models;
using Web.UI.Services;

namespace Web.UI.Components.Pages
{
    public partial class ProductReviews
    {
        [Parameter] public Guid ProductId { get; set; }

        [Inject] protected IReviewService ReviewService { get; set; } = default!;
        [Inject] protected NotificationService Notify { get; set; } = default!;

        private List<ReviewResponse> reviews = new();
        private ReviewSummary summary = new();

        private CreateReviewRequest newReview = new();
        private bool showForm = false;
        private bool isSubmitting = false;

        protected override async Task OnInitializedAsync()
        {
            await LoadData();
        }

        private async Task LoadData()
        {
            var t1 = ReviewService.GetReviewsAsync(ProductId);
            var t2 = ReviewService.GetSummaryAsync(ProductId);

            await Task.WhenAll(t1, t2);

            reviews = t1.Result;
            summary = t2.Result;
        }

        private async Task HandleSubmit(CreateReviewRequest args)
        {
            if (!UserState.IsLoggedIn)
            {
                Notify.Notify(NotificationSeverity.Warning, "Login Required", "Please login to write a review.");
                return;
            }

            isSubmitting = true;

            args.ProductId = ProductId;
            args.UserName = UserState.CurrentUser;
            args.UserId = Guid.NewGuid(); // Or fetch from real user state

            try
            {
                bool success = await ReviewService.AddReviewAsync(args);

                if (success)
                {
                    Notify.Notify(NotificationSeverity.Success, "Success", "Review submitted successfully!");
                    showForm = false;
                    newReview = new();
                    await LoadData();
                }
                else
                {
                    Notify.Notify(NotificationSeverity.Error, "Error", "Could not submit review.");
                }
            }
            catch (Exception ex)
            {
                Notify.Notify(NotificationSeverity.Error, "Error", ex.Message);
            }
            finally
            {
                isSubmitting = false;
            }
        }
    }
}