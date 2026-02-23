using Microsoft.AspNetCore.Mvc;
using VisaInstallmentMvc.Models;
using VisaInstallmentMvc.Services;

namespace VisaInstallmentMvc.Controllers;

public sealed class InstallmentsController : Controller
{
    private readonly CyberSourceClient _cs;

    public InstallmentsController(CyberSourceClient cs) => _cs = cs;

    [HttpGet]
    public IActionResult Index() => View(new CheckoutInputModel { Amount = 58900, Currency = "QAR" });

    [HttpPost]
    public async Task<IActionResult> GetPlans(CheckoutInputModel input, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View("Index", input);

        // Required fields for PAN flow: amountDetails.currency, amountDetails.totalAmount, card.number,
        // processingInformation.installmentServiceProvider="Visa" :contentReference[oaicite:7]{index=7}
        var req = new GetPlansRequest
        {
            ProcessingInformation = new ProcessingInformation { InstallmentServiceProvider = "Visa" },
            PaymentInformation = new PaymentInformation
            {
                Card = new CardInformation { Number = input.CardNumber.Trim() }
            },
            OrderInformation = new OrderInformation
            {
                AmountDetails = new AmountDetails
                {
                    Currency = input.Currency.Trim().ToUpperInvariant(),
                    TotalAmount = input.Amount.ToString("0.##")
                }
            },
            MerchantInformation = input.CategoryCode.HasValue
                ? new MerchantInformation { CategoryCode = input.CategoryCode.Value }
                : null
        };

        try
        {
            var resp = await _cs.GetPlansAsync(req, ct);

            // Keep checkout values for next step
            ViewBag.Amount = input.Amount;
            ViewBag.Currency = input.Currency;
            ViewBag.CardNumber = input.CardNumber;

            return View("Plans", resp);
        }
        catch (Exception ex)
        {
            return View("Error", ex.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> SelectPlan(
        string planId,
        string tcVersion,
        decimal amount,
        string currency,
        string cardNumber,
        CancellationToken ct)
    {
        // Docs show select plan request with planId + tcVersion + PAN + amount fields. :contentReference[oaicite:8]{index=8}
        // NOTE: In real flow, you should do an AUTH first and include authorization code/NTID.
        // Here we send without authOptions for demo; many merchants will require authOptions.
        var req = new SelectPlanRequest
        {
            ProcessingInformation = new ProcessingInformation
            {
                InstallmentServiceProvider = "Visa",
                // If you have approvalCode / NTID from AUTH, set AuthorizationOptions here.
                AuthorizationOptions = new AuthorizationOptions { AuthorizationDateTime = DateTime.UtcNow.ToString("o") }
            },
            OrderInformation = new OrderInformation
            {
                AmountDetails = new AmountDetails
                {
                    TotalAmount = amount.ToString("0.##"),
                    Currency = currency.Trim().ToUpperInvariant()
                }
            },
            InstallmentInformation = new GetInstallmentInformation
            {
                PlanId = planId,
                TcVersion = tcVersion
            },
            PaymentInformation = new PaymentInformation
            {
                Card = new CardInformation { Number = cardNumber.Trim() }
            }
        };

        try
        {
            var resp = await _cs.SelectPlanAsync(req, ct);
            return View("Accepted", resp);
        }
        catch (Exception ex)
        {
            return View("Error", ex.Message);
        }
    }
}