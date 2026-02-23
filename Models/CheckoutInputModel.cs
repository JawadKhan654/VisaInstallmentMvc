using System.ComponentModel.DataAnnotations;

namespace VisaInstallmentMvc.Models;

public sealed class CheckoutInputModel
{
    [Required]
    [Range(1, 999999)]
    public decimal Amount { get; set; }

    [Required]
    [StringLength(3, MinimumLength = 3)]
    public string Currency { get; set; } = "USD";

    // DEMO ONLY (PAN). In production use token/PAR/microform.
    [Required]
    [Display(Name = "Card Number (PAN)")]
    public string CardNumber { get; set; } = "";

    // Optional in docs, but often needed in real setups.
    [Display(Name = "Merchant Category Code (optional)")]
    public int? CategoryCode { get; set; } = 1014;
}