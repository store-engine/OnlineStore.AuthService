using OnlineStore.AuthService.Core.Exceptions;

namespace OnlineStore.AuthService.Api.Errors;

public class GraphQLErrorFilter : IErrorFilter
{
    private readonly ILogger _logger;
    public GraphQLErrorFilter(ILogger<GraphQLErrorFilter> logger)
    {
        _logger = logger;
    }

    public IError OnError(IError error)
    {
        if (error.Exception?.GetType() != typeof(BaseErrorException))
        {
            var exception = error.Exception as BaseErrorException;
            try
            {
                return ErrorBuilder.New()
                    .SetMessage(exception?.Message ?? string.Empty)
                    .SetCode(exception?.ErrorCode)
                    .Build();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while building GraphQL error: {Message}", ex.Message);
                return error;
            }
        }
        else
        {
            return error;
        }
    }
}