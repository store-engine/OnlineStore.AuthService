using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using OnlineStore.AuthService.Core.Abstractions;
using OnlineStore.CommonComponent.Kafka.Events;
using System.Text;

namespace OnlineStore.AuthService.Core.ServiceBusMessaging;

public class ServiceBusTopicSender : IServiceBusTopicSender
{
    private readonly ServiceBusClient _client;
    private readonly IConfiguration _configuration;
    private readonly ILogger _logger;

    public ServiceBusTopicSender(IConfiguration configuration,
        ILogger<ServiceBusTopicSender> logger)
    {
        _configuration = configuration;
        _logger = logger;

        //_client = new ServiceBusClient(_configuration["ServiceBusConnectionString"]);
        _client = new ServiceBusClient(Environment.GetEnvironmentVariable("SERVICE_BUS_CONNECTION_STRING"));
        //var connectionEnvVar = Environment.GetEnvironmentVariable("SERVICE_BUS_CONNECTION_STRING");
    }

    public async Task SendMessage<T>(T payload) where T : class
    {
        string data = JsonConvert.SerializeObject(payload);
        ServiceBusMessage message = new ServiceBusMessage(Encoding.UTF8.GetBytes(data));
        message.ApplicationProperties.Add("message-type", typeof(T).Name);

        var topicSender = _client.CreateSender(CommonEventHelper<T>.GetTopicName());

        try
        {
            await topicSender.SendMessageAsync(message);
        }
        catch (Exception e)
        {
            _logger.LogError(e.Message);
        }
    }
}
