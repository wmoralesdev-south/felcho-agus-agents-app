# Build from repository root: docker build -f src/FameAgent.Api/Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["DotnetPoc.sln", "./"]
COPY ["src/Shared.Contracts/Shared.Contracts.csproj", "src/Shared.Contracts/"]
COPY ["src/Shared.Infrastructure/Shared.Infrastructure.csproj", "src/Shared.Infrastructure/"]
COPY ["src/FameAgent.Api/FameAgent.Api.csproj", "src/FameAgent.Api/"]
RUN dotnet restore "src/FameAgent.Api/FameAgent.Api.csproj"
COPY ["src/Shared.Contracts/", "src/Shared.Contracts/"]
COPY ["src/Shared.Infrastructure/", "src/Shared.Infrastructure/"]
COPY ["src/FameAgent.Api/", "src/FameAgent.Api/"]
RUN dotnet publish "src/FameAgent.Api/FameAgent.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FameAgent.Api.dll"]
