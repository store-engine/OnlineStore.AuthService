using HotChocolate.AspNetCore.Serialization;
using HotChocolate.Execution;
using OnlineStore.AuthService.Api.Constants;
using OnlineStore.AuthService.Api.Errors;
using OnlineStore.AuthService.Api.Formatter;
using OnlineStore.AuthService.Api.Schemas.Mutations;
using OnlineStore.AuthService.Api.Schemas.Queries;
using System.Net;

namespace OnlineStore.AuthService.Api.Extentions;

public static class GraphQLServiceExtention
{
    public static void SetGraphQL(this WebApplicationBuilder builder)
    {
        builder.Services
            .AddGraphQLServer()
            .AddQueryType(q => q.Name(ServiceConstants.CommonQueryType))
                .AddTypeExtension<AuthQuery>()
                .AddTypeExtension<UserQuery>()
            .AddMutationType(q => q.Name(ServiceConstants.CommonMutationType))
                .AddTypeExtension<AuthMutation>()
                .AddTypeExtension<UserMutation>()
            .AddAuthorization()
            .AddInMemorySubscriptions()
            .AddErrorFilter<GraphQLErrorFilter>();

        builder.Services.AddHttpResponseFormatter<CustomHttpResponseFormatter>();
    }
}