using WePayment.SDK.Models.Requests;
using WePayment.SDK.Models.Responses;

namespace WePayment.SDK.Interfaces;

/// <summary>
/// WePayment API client abstraction.
/// </summary>
public interface IWePaymentClient
{
    /// <summary>
    /// Create a new payment order.
    /// </summary>
    /// <param name="request">Order creation request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<CreateOrderV2Response> CreateOrderAsync(
        CreateOrderV2Request request,
        CancellationToken cancellationToken = default);
}