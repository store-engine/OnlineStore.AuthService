using Microsoft.Extensions.Options;
using Microsoft.FeatureManagement;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.CommonComponent.Kafka.Events;
using OnlineStore.CommonComponent.Kafka.Events.UserEvent;
using OnlineStore.CommonComponent.Kafka.Models;
using Silverback.Messaging.Configuration;

namespace OnlineStore.AuthService.Core.EventConfiguration;

    private readonly KafkaConfiguration _kafkaConfiguration;
    private readonly IFeatureManager _featureManager;

    public EndpointsConfigurator(IOptions<KafkaConfiguration> kafkaConfigurationOptions, IFeatureManager featureManager)
    {
        _kafkaConfiguration = kafkaConfigurationOptions?.Value ?? throw new ArgumentException(nameof(kafkaConfigurationOptions));
        _featureManager = featureManager;
    }

    public void Configure(IEndpointsConfigurationBuilder builder)
    {
        if (_featureManager.IsEnabledAsync(FeatureFlags.Kafka).Result)
        {
            builder
            .AddKafkaEndpoints(
                endpoints => endpoints

                    // Configure the properties needed by all consumers/producers
                    .Configure(
                        config =>
                        {
                            // The bootstrap server address is needed to connect
                            config.BootstrapServers =
                                $"PLAINTEXT://{_kafkaConfiguration.Brokers}";
                        })

                    // Produce the AvroMessage to the samples-avro topic
                    .AddOutbound<EmailConfermedEvent>(
                        endpoint => endpoint
                            .ProduceTo(CommonEventHelper<EmailConfermedEvent>.GetTopicName())
                            .SerializeAsJsonUsingNewtonsoft())
                    .AddOutbound<UserRoleUpdatedEvent>(
                        endpoint => endpoint
                            .ProduceTo(CommonEventHelper<UserRoleUpdatedEvent>.GetTopicName())
                            .SerializeAsJsonUsingNewtonsoft())
            );
        }
    }
}
