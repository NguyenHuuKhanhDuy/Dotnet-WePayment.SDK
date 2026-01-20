using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using WePayment.SDK.Interfaces;
using WePayment.SDK.Internal;
using WePayment.SDK.Models.Requests;
using WePayment.SDK.Models.Responses;
using WePayment.SDK.Options;

namespace WePayment.SDK;

internal class WePaymentClient : IWePaymentClient
{
    private readonly HttpClient _httpClient;
    private readonly WePaymentOptions _options;

    public WePaymentClient(
        HttpClient httpClient,
        IOptions<WePaymentOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<CreateOrderV2Response> CreateOrderAsync(
        CreateOrderV2Request request,
        CancellationToken cancellationToken = default)
    {
        request.Nonce = NonceGenerator.Generate();
        request.Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var parameters = request.ToDictionary();
        var signature = SignatureHelper.CreateSignature(parameters, _options.SecretKey);

        using var httpRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/Orders/Create")
        {
            Content = JsonContent.Create(request)
        };

        httpRequest.Headers.Add("X-API-KEY", _options.ApiKey);
        httpRequest.Headers.Add("X-Signature", signature);

        using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);

        return await response.Content.ReadFromJsonAsync<CreateOrderV2Response>(
                   cancellationToken: cancellationToken)
               ?? throw new InvalidOperationException("Empty response");
    }
}