using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using WePayment.SDK.Interfaces;
using WePayment.SDK.Options;
using WePayment.SDK.Webhooks;

namespace WePayment.SDK.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddWePayment(
        this IServiceCollection services,
        Action<WePaymentOptions> configure)
    {
        services.Configure(configure);

        services.AddHttpClient<IWePaymentClient, WePaymentClient>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<WePaymentOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
        });

        services.AddSingleton<IWebhookVerifier, WebhookVerifier>();
        
        return services;
    }
}