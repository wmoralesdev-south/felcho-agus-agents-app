# Build from repository root: docker build -f src/IngestionAgent.Api/Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["DotnetPoc.sln", "./"]
COPY ["src/Shared.Contracts/Shared.Contracts.csproj", "src/Shared.Contracts/"]
COPY ["src/Shared.Infrastructure/Shared.Infrastructure.csproj", "src/Shared.Infrastructure/"]
COPY ["src/IngestionAgent.Api/IngestionAgent.Api.csproj", "src/IngestionAgent.Api/"]
RUN dotnet restore "src/IngestionAgent.Api/IngestionAgent.Api.csproj"
COPY ["src/Shared.Contracts/", "src/Shared.Contracts/"]
COPY ["src/Shared.Infrastructure/", "src/Shared.Infrastructure/"]
COPY ["src/IngestionAgent.Api/", "src/IngestionAgent.Api/"]
RUN dotnet publish "src/IngestionAgent.Api/IngestionAgent.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "IngestionAgent.Api.dll"]
