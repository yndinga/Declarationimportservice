# Build et push de l'image vers GitHub Container Registry (ghcr.io)
# Prérequis: docker login ghcr.io -u yndinga -p VOTRE_TOKEN

$Version = "v1.1.1"
$Image = "ghcr.io/yndinga/declarationimportservice:$Version"

Write-Host "Build de l'image $Image ..." -ForegroundColor Cyan
docker build -t $Image .

if ($LASTEXITCODE -eq 0) {
    Write-Host "Build OK. Push vers ghcr.io ..." -ForegroundColor Green
    docker push $Image
} else {
    Write-Host "Erreur de build." -ForegroundColor Red
    exit 1
}
