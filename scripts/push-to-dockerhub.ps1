# Build et push DeclarationImportationService vers Docker Hub
# Usage: .\scripts\push-to-dockerhub.ps1 [-Version "v1.1.0"] [-DockerHubUser "yndinga05"]

param(
    [string]$Version = "v1.1.0",
    [string]$DockerHubUser = "yndinga05"
)

$ErrorActionPreference = "Stop"
$ImageName = "declarationimportationservice"
$RepoRoot = Split-Path -Parent $PSScriptRoot

Set-Location $RepoRoot

Write-Host "=== Build de l'image ===" -ForegroundColor Cyan
docker build -t "${ImageName}:${Version}" -f Dockerfile .

if ($LASTEXITCODE -ne 0) {
    Write-Host "Echec du build." -ForegroundColor Red
    exit 1
}

Write-Host "`n=== Tag pour Docker Hub ===" -ForegroundColor Cyan
$FullImage = "${DockerHubUser}/${ImageName}:${Version}"
docker tag "${ImageName}:${Version}" $FullImage
docker tag "${ImageName}:${Version}" "${DockerHubUser}/${ImageName}:latest"

Write-Host "Image locale : ${ImageName}:${Version}"
Write-Host "Image Docker Hub : $FullImage"
Write-Host "`n=== Connexion Docker Hub ===" -ForegroundColor Cyan
Write-Host "Si ce n'est pas deja fait, connectez-vous avec : docker login"
$login = Read-Host "Etes-vous connecte a Docker Hub ? (o/n)"
if ($login -ne "o" -and $login -ne "O") {
    docker login
}

Write-Host "`n=== Push vers Docker Hub ===" -ForegroundColor Cyan
docker push $FullImage
docker push "${DockerHubUser}/${ImageName}:latest"

Write-Host "`n=== Termine ===" -ForegroundColor Green
Write-Host "Image publiee : $FullImage"
Write-Host "Latest : ${DockerHubUser}/${ImageName}:latest"
