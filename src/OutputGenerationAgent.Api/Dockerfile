# Build from repository root: docker build -f src/OutputGenerationAgent.Api/Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["DotnetPoc.sln", "./"]
COPY ["src/Shared.Contracts/Shared.Contracts.csproj", "src/Shared.Contracts/"]
COPY ["src/Shared.Infrastructure/Shared.Infrastructure.csproj", "src/Shared.Infrastructure/"]
COPY ["src/OutputGenerationAgent.Api/OutputGenerationAgent.Api.csproj", "src/OutputGenerationAgent.Api/"]
RUN dotnet restore "src/OutputGenerationAgent.Api/OutputGenerationAgent.Api.csproj"
COPY ["src/Shared.Contracts/", "src/Shared.Contracts/"]
COPY ["src/Shared.Infrastructure/", "src/Shared.Infrastructure/"]
COPY ["src/OutputGenerationAgent.Api/", "src/OutputGenerationAgent.Api/"]
RUN dotnet publish "src/OutputGenerationAgent.Api/OutputGenerationAgent.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "OutputGenerationAgent.Api.dll"]
