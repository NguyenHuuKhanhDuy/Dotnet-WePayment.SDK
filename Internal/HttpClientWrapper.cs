using System.Net.Http.Json;
using WePayment.SDK.Exceptions;

namespace WePayment.SDK.Internal;

internal class HttpClientWrapper
{
    private readonly HttpClient _httpClient;

    public HttpClientWrapper(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<TResponse> PostAsync<TRequest, TResponse>(
        string url,
        TRequest request,
        IDictionary<string, string> headers,
        CancellationToken cancellationToken)
    {
        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(request)
        };

        foreach (var header in headers)
        {
            httpRequest.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new WePaymentException(
                response.StatusCode.ToString(),
                error);
        }

        var result = await response.Content.ReadFromJsonAsync<TResponse>(
            cancellationToken: cancellationToken);

        return result!;
    }
}