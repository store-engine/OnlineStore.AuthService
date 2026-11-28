using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.FeatureManagement;
using OnlineStore.AuthService.Core.Abstractions;
using OnlineStore.CommonComponent.Constants;

namespace OnlineStore.AuthService.Core.Services;

public class ProduserServiceWrapper: IProduserServiceWrapper
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<ProduserServiceWrapper> _logger;
    private readonly IFeatureManager _featureManager;

    public ProduserServiceWrapper(
        IServiceScopeFactory serviceScopeFactory,
        ILogger<ProduserServiceWrapper> logger,
        IFeatureManager featureManager)
    {
        _serviceScopeFactory = serviceScopeFactory;        
        _logger = logger;
        _featureManager = featureManager;
    }

    public async Task<bool> ProduceAsync<T>(T message) where T : class
    {
        if (await _featureManager.IsEnabledAsync(FeatureFlags.Kafka))
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var publisher = scope.ServiceProvider.GetRequiredService<Silverback.Messaging.Publishing.IPublisher>();
            await publisher.PublishAsync(message);
            _logger.LogInformation("Produced {message}", message);
        }

        return true;
    }
}
