namespace OnlineStore.AuthService.Core.Abstractions;

public interface IServiceBusTopicSender
{
    public Task SendMessage<T>(T payload) where T : class;
}
