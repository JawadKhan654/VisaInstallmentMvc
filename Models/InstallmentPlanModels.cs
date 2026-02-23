namespace VisaInstallmentMvc.Models;
using System.Text.Json.Serialization;
// --- Request models ---

public sealed class GetPlansRequest
{
    [JsonPropertyName("processingInformation")]
    public ProcessingInformation ProcessingInformation { get; set; } = new();

    [JsonPropertyName("merchantInformation")]
    public MerchantInformation? MerchantInformation { get; set; }

    [JsonPropertyName("paymentInformation")]
    public PaymentInformation PaymentInformation { get; set; } = new();

    [JsonPropertyName("orderInformation")]
    public OrderInformation OrderInformation { get; set; } = new();
}

public sealed class SelectPlanRequest
{
    [JsonPropertyName("processingInformation")]
    public ProcessingInformation ProcessingInformation { get; set; } = new();

    [JsonPropertyName("orderInformation")]
    public OrderInformation OrderInformation { get; set; } = new();

    [JsonPropertyName("installmentInformation")]
    public GetInstallmentInformation InstallmentInformation { get; set; } = new();

    [JsonPropertyName("paymentInformation")]
    public PaymentInformation PaymentInformation { get; set; } = new();
}

public sealed class ProcessingInformation
{
    // Must be "Visa" for Visa Installments. :contentReference[oaicite:3]{index=3}
    [JsonPropertyName("installmentServiceProvider")]
    public string InstallmentServiceProvider { get; set; } = "Visa";

    [JsonPropertyName("authorizationOptions")]
    public AuthorizationOptions? AuthorizationOptions { get; set; }
}

public sealed class AuthorizationOptions
{
    //[JsonPropertyName("authorizationCode")]
    //public string? AuthorizationCode { get; set; }

    [JsonPropertyName("authorizationDateTime")]
    public string? AuthorizationDateTime { get; set; }

    //[JsonPropertyName("networkTransactionId")]
    //public string? NetworkTransactionId { get; set; }
}

public sealed class MerchantInformation
{
    [JsonPropertyName("categoryCode")]
    public int? CategoryCode { get; set; }
}

public sealed class PaymentInformation
{
    [JsonPropertyName("card")]
    public CardInformation Card { get; set; } = new();
}

public sealed class CardInformation
{
    // DEMO ONLY. In production use token/PAR.
    [JsonPropertyName("number")]
    public string Number { get; set; } = "";
}

public sealed class OrderInformation
{
    [JsonPropertyName("amountDetails")]
    public AmountDetails AmountDetails { get; set; } = new();
}

public sealed class AmountDetails
{
    [JsonPropertyName("totalAmount")]
    public string TotalAmount { get; set; } = "0";

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = "USD";
}

public sealed class GetInstallmentInformation
{
    [JsonPropertyName("planId")]
    public string? PlanId { get; set; }

    [JsonPropertyName("tcVersion")]
    public string? TcVersion { get; set; }
}

// --- Response models (partial, enough for UI) ---

public sealed class GetPlansResponse
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }
    public ProcessorInformation ProcessorInformation { get; set; }

    [JsonPropertyName("installmentInformation")]
    public GetPlansInstallmentInformation? InstallmentInformation { get; set; }
}
public sealed class GetPlansInstallmentInformation
{
    [JsonPropertyName("planDetails")]
    public List<PlanDetails>? PlanDetails { get; set; }
}

public sealed class PlanDetails
{
    [JsonPropertyName("planId")]
    public string? PlanId { get; set; }

    [JsonPropertyName("identifier")]
    public string? Identifier { get; set; }

    [JsonPropertyName("planName")]
    public string? PlanName { get; set; }

    [JsonPropertyName("planType")]
    public string? PlanType { get; set; }

    [JsonPropertyName("totalCount")]
    public string? TotalCount { get; set; }

    [JsonPropertyName("frequency")]
    public string? Frequency { get; set; }

    [JsonPropertyName("fundedBy")]
    public List<string>? FundedBy { get; set; }

    [JsonPropertyName("amountDetails")]
    public PlanAmountDetails? AmountDetails { get; set; }

    [JsonPropertyName("termsAndConditions")]
    public List<TermsAndConditions>? TermsAndConditions { get; set; }
}

public sealed class SelectPlanResponse
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("installmentInformation")]
    public SelectPlanInstallmentInformation? InstallmentInformation { get; set; }
}

public sealed class SelectPlanInstallmentInformation
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("planId")]
    public string? PlanId { get; set; }
}


public sealed class ProcessorInformation
{
    [JsonPropertyName("responseCode")]
    public string? ResponseCode { get; set; }
}

public sealed class InstallmentInformationResponse
{
    [JsonPropertyName("planDetails")]
    public List<PlanDetail>? PlanDetails { get; set; }
}
public sealed class VisaInstallmentPlansResponse
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("processorInformation")]
    public ProcessorInformation? ProcessorInformation { get; set; }

    [JsonPropertyName("installmentInformation")]
    public InstallmentInformation? InstallmentInformation { get; set; }
}


public sealed class InstallmentInformation
{
    [JsonPropertyName("planDetails")]
    public List<PlanDetail>? PlanDetails { get; set; }
}

public sealed class PlanDetail
{
    [JsonPropertyName("planId")]
    public string? PlanId { get; set; }

    [JsonPropertyName("identifier")]
    public string? Identifier { get; set; }

    [JsonPropertyName("planName")]
    public string? PlanName { get; set; }

    [JsonPropertyName("planType")]
    public string? PlanType { get; set; }

    [JsonPropertyName("totalCount")]
    public string? TotalCount { get; set; }

    [JsonPropertyName("frequency")]
    public string? Frequency { get; set; }

    [JsonPropertyName("fundedBy")]
    public List<string>? FundedBy { get; set; }

    [JsonPropertyName("amountDetails")]
    public PlanAmountDetails? AmountDetails { get; set; }

    [JsonPropertyName("termsAndConditions")]
    public List<TermsAndConditions>? TermsAndConditions { get; set; }
}

public sealed class PlanAmountDetails
{
    [JsonPropertyName("lastInstallmentAmount")]
    public string? LastInstallmentAmount { get; set; }

    [JsonPropertyName("totalFeeAmount")]
    public string? TotalFeeAmount { get; set; }

    [JsonPropertyName("totalUpfrontFeeAmount")]
    public string? TotalUpfrontFeeAmount { get; set; }

    [JsonPropertyName("totalRecurringFeeAmount")]
    public string? TotalRecurringFeeAmount { get; set; }

    [JsonPropertyName("totalPlanAmount")]
    public string? TotalPlanAmount { get; set; }

    [JsonPropertyName("interestRate")]
    public string? InterestRate { get; set; }

    [JsonPropertyName("fees")]
    public List<Fee>? Fees { get; set; }

    [JsonPropertyName("firstInstallment")]
    public FirstInstallment? FirstInstallment { get; set; }

    [JsonPropertyName("lastInstallment")]
    public LastInstallment? LastInstallment { get; set; }

    [JsonPropertyName("currency")]
    public string? Currency { get; set; }
}

public sealed class Fee
{
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("ratePercentage")]
    public string? RatePercentage { get; set; }

    [JsonPropertyName("flatFeeAmount")]
    public string? FlatFeeAmount { get; set; }

    [JsonPropertyName("monthlyRatePercentage")]
    public string? MonthlyRatePercentage { get; set; }
}

public sealed class FirstInstallment
{
    [JsonPropertyName("feeAmount")]
    public string? FeeAmount { get; set; }

    [JsonPropertyName("amount")]
    public string? Amount { get; set; }

    [JsonPropertyName("upfrontFeeAmount")]
    public string? UpfrontFeeAmount { get; set; }

    [JsonPropertyName("totalAmountExcludingUpfrontFee")]
    public string? TotalAmountExcludingUpfrontFee { get; set; }
}

public sealed class LastInstallment
{
    [JsonPropertyName("feeAmount")]
    public string? FeeAmount { get; set; }

    [JsonPropertyName("amount")]
    public string? Amount { get; set; }
}

public sealed class TermsAndConditions
{
    [JsonPropertyName("tncUrl")]
    public string? TncUrl { get; set; }

    [JsonPropertyName("version")]
    public string? Version { get; set; }

    [JsonPropertyName("text")]
    public string? Text { get; set; }

    [JsonPropertyName("languageCode")]
    public string? LanguageCode { get; set; }
}