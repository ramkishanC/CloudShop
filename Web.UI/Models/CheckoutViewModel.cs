using System.ComponentModel.DataAnnotations;

namespace Web.UI.Models
{
    public class CheckoutViewModel
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        public string LastName { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string EmailAddress { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string Country { get; set; } = string.Empty;
        [Required]
        public string State { get; set; } = string.Empty;
        [Required]
        public string ZipCode { get; set; } = string.Empty;

        [Required]
        public string CardName { get; set; } = string.Empty;
        [Required, CreditCard]
        public string CardNumber { get; set; } = string.Empty;
        [Required]
        public string Expiration { get; set; } = string.Empty;
        [Required, RegularExpression(@"^\d{3}$", ErrorMessage = "Invalid CVV")]
        public string CVV { get; set; } = string.Empty;
    }
}
