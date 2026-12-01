# Contexte de build : racine microservice (D:\dev_netcore\microservice)
#   docker build -f DeclarationImportationService/Dockerfile -t ... .

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["ReferentielService/src/Contracts/ReferentielService.Contracts.csproj", "ReferentielService/src/Contracts/"]
COPY ["ReferentielService/src/Contracts/Events.cs", "ReferentielService/src/Contracts/"]
COPY ["ReferentielService/src/Contracts/Events/", "ReferentielService/src/Contracts/Events/"]

COPY ["DeclarationImportationService/src/DeclarationImportationService.API/DeclarationImportationService.API.csproj", "DeclarationImportationService/src/DeclarationImportationService.API/"]
COPY ["DeclarationImportationService/src/DeclarationImportationService.Application/DeclarationImportationService.Application.csproj", "DeclarationImportationService/src/DeclarationImportationService.Application/"]
COPY ["DeclarationImportationService/src/DeclarationImportationService.Domain/DeclarationImportationService.Domain.csproj", "DeclarationImportationService/src/DeclarationImportationService.Domain/"]
COPY ["DeclarationImportationService/src/DeclarationImportationService.Infrastructure/DeclarationImportationService.Infrastructure.csproj", "DeclarationImportationService/src/DeclarationImportationService.Infrastructure/"]

WORKDIR /src/DeclarationImportationService/src/DeclarationImportationService.API
RUN dotnet restore "DeclarationImportationService.API.csproj"

COPY DeclarationImportationService/src/ ../
RUN dotnet publish "DeclarationImportationService.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false
RUN grep -aq "AddRelationsFournisseurReferentiel" /app/publish/DeclarationImportationService.Infrastructure.dll

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
COPY DeclarationImportationService/.deploy/20261106085945_AddDiModeSecondaire.sql /app/migrations/20261106085945_AddDiModeSecondaire.sql
ENTRYPOINT ["dotnet", "DeclarationImportationService.API.dll"]

ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    ASPNETCORE_ENVIRONMENT=Development \
    DOTNET_DISABLE_LAUNCH_PROFILE=true \
    Logging__Console__FormatterName=Json
