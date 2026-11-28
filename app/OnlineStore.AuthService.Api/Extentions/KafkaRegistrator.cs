using OnlineStore.AuthService.Core.Abstractions;
using OnlineStore.AuthService.Core.EventConfiguration;
using OnlineStore.AuthService.Core.Services;
using OnlineStore.CommonComponent.Kafka.Models;

namespace OnlineStore.AuthService.Api.Extentions;

public static class KafkaRegistrator
{
    public static void RegisterConsumerServices(this IServiceCollection service)
    {

    }

    public static void AddKafkaService(this WebApplicationBuilder builder)
    {
        var kafkaConfig = builder.Configuration.GetSection(nameof(KafkaConfiguration));

        // add Brokers value from Env Var to kafkaConfig
        kafkaConfig["Brokers"] = Environment.GetEnvironmentVariable("KAFKA_BROKERS") ?? "kafka:9092";

        builder.Services.Configure<KafkaConfiguration>(kafkaConfig);

        builder.Services
                .AddSilverback()
                // Use Apache Kafka as message broker
                .WithConnectionToMessageBroker(
                    options => options
                        .AddKafka())
                .AddEndpointsConfigurator<EndpointsConfigurator>();

        builder.Services.AddTransient<IProduserServiceWrapper, ProduserServiceWrapper>();
    }
}