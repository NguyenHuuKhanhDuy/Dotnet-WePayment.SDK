using WePayment.SDK.Enums;

namespace WePayment.SDK.Models.Responses;

public class CreateOrderV2Response : BaseResponse<CreateOrderData>
{
}

public class CreateOrderData
{
    public Guid Id { get; set; }
    public string PaymentUrl { get; set; } = default!;
    public string ReferenceId { get; set; } = default!;
    public string UserId { get; set; } = default!;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = default!;
    public PaymentStatus Status { get; set; }
    public string CallbackUrl { get; set; } = default!;
    public string ReturnUrl { get; set; } = default!;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
}