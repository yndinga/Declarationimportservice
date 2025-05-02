# Consultez https://aka.ms/customizecontainer pour savoir comment personnaliser votre conteneur de débogage et comment Visual Studio utilise ce Dockerfile pour générer vos images afin d'accélérer le débogage.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["GuotDossierImportation.API/GuotDossierImportation.API.csproj", "GuotDossierImportation.API/"]
COPY ["GuotDossierImportation.Application/GuotDossierImportation.Application.csproj", "GuotDossierImportation.Application/"]
COPY ["GuotDossierImportation.Domain/GuotDossierImportation.Domain.csproj", "GuotDossierImportation.Domain/"]
COPY ["GuotDossierImportation.Infrastructure/GuotDossierImportation.Infrastructure.csproj", "GuotDossierImportation.Infrastructure/"]
RUN dotnet restore "./GuotDossierImportation.API/GuotDossierImportation.API.csproj"
COPY . .
WORKDIR "/src/GuotDossierImportation.API"
RUN dotnet build "./GuotDossierImportation.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./GuotDossierImportation.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "GuotDossierImportation.API.dll"]

ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    ASPNETCORE_ENVIRONMENT=Development \
    Logging__Console__FormatterName=Json