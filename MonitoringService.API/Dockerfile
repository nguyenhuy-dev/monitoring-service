<<<<<<< HEAD
# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
=======
# Optimized for Google Kubernetes Engine (GKE)
# Using Ubuntu Chiseled images for better GCP compatibility and security

# Runtime stage - Ubuntu Chiseled is smaller and more secure
FROM mcr.microsoft.com/dotnet/aspnet:9.0-noble-chiseled AS base
>>>>>>> 8b99d5e7a7c3b1fae49d3eeda34a1f2ea841f03d
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

<<<<<<< HEAD

# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["MonitoringService.API/MonitoringService.API.csproj", "MonitoringService.API/"]
COPY ["MonitoringService.Infrastructure/MonitoringService.Infrastructure.csproj", "MonitoringService.Infrastructure/"]
COPY ["MonitoringService.Application/MonitoringService.Application.csproj", "MonitoringService.Application/"]
COPY ["MonitoringService.Domain/MonitoringService.Domain.csproj", "MonitoringService.Domain/"]
RUN dotnet restore "./MonitoringService.API/MonitoringService.API.csproj"
COPY . .
WORKDIR "/src/MonitoringService.API"
RUN dotnet build "./MonitoringService.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./MonitoringService.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
=======
# Build stage - using standard Ubuntu for build tools
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy only project files first for better layer caching
COPY ["MonitoringService.Domain/MonitoringService.Domain.csproj", "MonitoringService.Domain/"]
COPY ["MonitoringService.Application/MonitoringService.Application.csproj", "MonitoringService.Application/"]
COPY ["MonitoringService.Infrastructure/MonitoringService.Infrastructure.csproj", "MonitoringService.Infrastructure/"]
COPY ["MonitoringService.API/MonitoringService.API.csproj", "MonitoringService.API/"]

# Restore dependencies - this layer is cached unless project files change
RUN dotnet restore "./MonitoringService.API/MonitoringService.API.csproj" --ignore-failed-sources

# Copy the rest of the source code
COPY . .

# Build and publish with optimizations for production
WORKDIR "/src/MonitoringService.API"
RUN dotnet publish "./MonitoringService.API.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false 

# Final stage - using Ubuntu Chiseled for minimal attack surface
FROM base AS final
WORKDIR /app

# Copy published files from build stage
COPY --from=build /app/publish .

>>>>>>> 8b99d5e7a7c3b1fae49d3eeda34a1f2ea841f03d
ENTRYPOINT ["dotnet", "MonitoringService.API.dll"]