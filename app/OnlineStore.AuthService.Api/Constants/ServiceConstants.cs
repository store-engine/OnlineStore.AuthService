namespace OnlineStore.AuthService.Api.Constants;

public class ServiceConstants
{
    public const string ServiceBane = "auth-service";
    public const string GraphQLPath = $"/api/{ServiceBane}/graphql";
    public const string GraphPrefix = "Auth";
    public const string CommonQueryType = $"{GraphPrefix}Query";
    public const string CommonMutationType = $"{GraphPrefix}Mutation";
}
