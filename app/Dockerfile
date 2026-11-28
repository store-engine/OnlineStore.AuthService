#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["OnlineStore.AuthService.Api/OnlineStore.AuthService.Api.csproj", "OnlineStore.AuthService.Api/"]
COPY ["OnlineStore.AuthService.Core/OnlineStore.AuthService.Core.csproj", "OnlineStore.AuthService.Core/"]
COPY ["OnlineStore.AuthService.DataAccess/OnlineStore.AuthService.DataAccess.csproj", "OnlineStore.AuthService.DataAccess/"]
COPY ["OnlineStore.AuthService.Models/OnlineStore.AuthService.Models.csproj", "OnlineStore.AuthService.Models/"]
COPY NuGet.config .
RUN dotnet restore "./OnlineStore.AuthService.Api/OnlineStore.AuthService.Api.csproj"
COPY . .
WORKDIR "/src/OnlineStore.AuthService.Api"
RUN dotnet build "./OnlineStore.AuthService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./OnlineStore.AuthService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

expose 8080
ENTRYPOINT ["dotnet", "OnlineStore.AuthService.Api.dll"]