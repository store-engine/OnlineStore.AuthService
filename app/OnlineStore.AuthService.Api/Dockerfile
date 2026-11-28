FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

RUN apt-get update && apt-get install -y ca-certificates

COPY publish/ .
ENTRYPOINT ["dotnet", "OnlineStore.AuthService.Api.dll"]