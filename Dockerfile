# Dockerfile pour DeclarationImportationService avec la nouvelle structure src/

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copier les fichiers de projet
COPY ["src/DeclarationImportationService.API/DeclarationImportationService.API.csproj", "DeclarationImportationService.API/"]
COPY ["src/DeclarationImportationService.Application/DeclarationImportationService.Application.csproj", "DeclarationImportationService.Application/"]
COPY ["src/DeclarationImportationService.Domain/DeclarationImportationService.Domain.csproj", "DeclarationImportationService.Domain/"]
COPY ["src/DeclarationImportationService.Infrastructure/DeclarationImportationService.Infrastructure.csproj", "DeclarationImportationService.Infrastructure/"]

# Restaurer les dépendances
RUN dotnet restore "DeclarationImportationService.API/DeclarationImportationService.API.csproj"

# Copier tout le code source
COPY src/ .

# Build
WORKDIR "/src/DeclarationImportationService.API"
RUN dotnet build "DeclarationImportationService.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "DeclarationImportationService.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DeclarationImportationService.API.dll"]

ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    ASPNETCORE_ENVIRONMENT=Development \
    Logging__Console__FormatterName=Json


