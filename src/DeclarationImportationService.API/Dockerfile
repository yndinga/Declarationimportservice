# Consultez https://aka.ms/customizecontainer pour savoir comment personnaliser votre conteneur de débogage et comment Visual Studio utilise ce Dockerfile pour générer vos images afin d'accélérer le débogage.

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/DeclarationImportationService.API/DeclarationImportationService.API.csproj", "src/DeclarationImportationService.API/"]
COPY ["src/DeclarationImportationService.Application/DeclarationImportationService.Application.csproj", "src/DeclarationImportationService.Application/"]
COPY ["src/DeclarationImportationService.Domain/DeclarationImportationService.Domain.csproj", "src/DeclarationImportationService.Domain/"]
COPY ["src/DeclarationImportationService.Infrastructure/DeclarationImportationService.Infrastructure.csproj", "src/DeclarationImportationService.Infrastructure/"]
RUN dotnet restore "./src/DeclarationImportationService.API/DeclarationImportationService.API.csproj"
COPY . .
WORKDIR "/src/src/DeclarationImportationService.API"
RUN dotnet build "./DeclarationImportationService.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./DeclarationImportationService.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DeclarationImportationService.API.dll"]

ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    ASPNETCORE_ENVIRONMENT=Development \
    Logging__Console__FormatterName=Json
