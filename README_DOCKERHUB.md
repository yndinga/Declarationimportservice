# Déploiement depuis Docker Hub

## ✅ Image DeclarationImportationService

**Repository:** `yndinga05/declarationimportationservice`  
**Tag:** `v1.1.0` (ou `latest`)  
**Image complète:** `yndinga05/declarationimportationservice:v1.1.0`

🔗 **Lien Docker Hub:** https://hub.docker.com/r/yndinga05/declarationimportationservice

---

## 📤 Publier cette version vers Docker Hub

### Option 1 : Script PowerShell (recommandé)

À la racine du dépôt :

```powershell
.\scripts\push-to-dockerhub.ps1 -Version "v1.1.0" -DockerHubUser "yndinga05"
```

Vous serez invité à vous connecter si besoin (`docker login`).

### Option 2 : Commandes manuelles

```powershell
# 1. Se placer à la racine du projet
cd d:\dev_netcore\microservice\DeclarationImportationService

# 2. Se connecter à Docker Hub (une fois)
docker login

# 3. Construire l'image
docker build -t declarationimportationservice:v1.1.0 -f Dockerfile .

# 4. Tagger pour Docker Hub
docker tag declarationimportationservice:v1.1.0 yndinga05/declarationimportationservice:v1.1.0
docker tag declarationimportationservice:v1.1.0 yndinga05/declarationimportationservice:latest

# 5. Envoyer vers Docker Hub
docker push yndinga05/declarationimportationservice:v1.1.0
docker push yndinga05/declarationimportationservice:latest
```

Remplacez `yndinga05` par votre identifiant Docker Hub si besoin.

---

## 🚀 Déploiement rapide sur Portainer

### Étape 1 : Créer le Stack dans Portainer

1. Connectez-vous à **Portainer**
2. Allez dans **Stacks** → **Add stack**
3. **Name:** `declarationimportationservice`
4. **Build method:** Web editor
5. Collez le docker-compose.yml ci-dessous

### Étape 2 : Configuration Docker Compose pour Portainer

```yaml
services:
  declarationimportationservice:
    image: yndinga05/declarationimportationservice:v1.1.0
    ports:
      - "5460:8080"
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - DOTNET_CLI_TELEMETRY_OPTOUT=1
      - ASPNETCORE_URLS=http://+:8080
      # Connexion au SQL Server
      - ConnectionStrings__DossierConnect=${SQL_CONNECTION_STRING}
    extra_hosts:
      - "host.docker.internal:host-gateway"
      - "sqlserver:host-gateway"
      - "DSI-P1:host-gateway"
    restart: unless-stopped
    container_name: declarationimportationservice
```

### Étape 3 : Ajouter les variables d'environnement

Dans la section **Environment variables** de Portainer :

**Name:** `SQL_CONNECTION_STRING`

**Value (choisissez selon votre configuration) :**

#### 🏠 Si SQL Server est sur la même machine que Portainer :
```
Data Source=host.docker.internal;Database=GUOT_IMPORT_V2;User=sa;Password=yvann;TrustServerCertificate=True
```

#### 🌐 Si SQL Server est sur un serveur distant (DSI-P1) :
```
Data Source=DSI-P1;Database=GUOT_IMPORT_V2;User=sa;Password=yvann;TrustServerCertificate=True
```

#### 🔢 Si SQL Server a une adresse IP :
```
Data Source=192.168.1.100;Database=GUOT_IMPORT_V2;User=sa;Password=yvann;TrustServerCertificate=True
```

### Étape 4 : Déployer

1. Cliquez sur **Deploy the stack**
2. Attendez que le conteneur démarre (environ 10-20 secondes)
3. Vérifiez les logs pour voir : `"Migrations applied successfully"` et `"Application started"`

### Étape 5 : Tester l'API

Accédez à Swagger pour tester l'API :

```
http://VOTRE_SERVEUR:5460/swagger/index.html
```

---

## 📦 Commandes Docker (hors Portainer)

### Télécharger l'image depuis Docker Hub :
```bash
docker pull yndinga05/declarationimportationservice:v1.1.0
```

### Lancer avec docker-compose :
```bash
# Dans le dossier contenant docker-compose.yml
docker-compose up -d
```

### Lancer avec docker run :
```bash
docker run -d \
  -p 5460:8080 \
  -e ASPNETCORE_ENVIRONMENT=Development \
  -e ASPNETCORE_URLS=http://+:8080 \
  -e "ConnectionStrings__DossierConnect=Data Source=host.docker.internal;Database=GUOT_IMPORT_V2;User=sa;Password=yvann;TrustServerCertificate=True" \
  --add-host host.docker.internal:host-gateway \
  --name declarationimportationservice \
  yndinga05/declarationimportationservice:v1.1.0
```

---

## 🔄 Mise à jour de l'image

### 1. Construire une nouvelle version localement
```bash
docker build -t declarationimportationservice:v1.1.1 -f Dockerfile .
```

### 2. Tag avec votre Docker Hub ID
```bash
docker tag declarationimportationservice:v1.1.1 yndinga05/declarationimportationservice:v1.1.1
```

### 3. Push vers Docker Hub
```bash
docker push yndinga05/declarationimportationservice:v1.1.1
```

### 4. Tag comme latest (optionnel)
```bash
docker tag yndinga05/declarationimportationservice:v1.1.1 yndinga05/declarationimportationservice:latest
docker push yndinga05/declarationimportationservice:latest
```

### 5. Mettre à jour Portainer
- Dans Portainer, allez dans votre stack
- Cliquez sur **Editor**
- Changez le tag de l'image (ex. `v1.1.0` → `v1.1.1`)
- Cliquez sur **Update the stack**
- Cochez **Re-pull image and redeploy**

---

## 🛠️ Vérification et Dépannage

### Vérifier que l'image est disponible sur Docker Hub
```bash
docker search yndinga05/declarationimportationservice
```

### Vérifier les logs dans Portainer
1. Allez dans **Containers**
2. Cliquez sur votre conteneur `declarationimportationservice`
3. Onglet **Logs**
4. Recherchez :
   - ✅ `"Migrations applied successfully"`
   - ✅ `"Application started"`
   - ✅ `"Now listening on: http://[::]:8080"`

### Tester la connexion à la base de données
Dans les logs, recherchez :
```
"Opened connection to database 'GUOT_IMPORT_V2' on server 'host.docker.internal'"
```

Si vous voyez cela, la connexion fonctionne ! ✅

### Tester l'API
```bash
curl http://localhost:5460/api/dossiers
```

Ou dans votre navigateur :
```
http://VOTRE_SERVEUR:5460/swagger/index.html
```

---

## 📋 Résumé pour Portainer

```
Stack Name:      declarationimportationservice
Image:           yndinga05/declarationimportationservice:v1.1.0
Port:            5460:8080
Variable:        SQL_CONNECTION_STRING = Data Source=...;Database=GUOT_IMPORT_V2;...
Swagger URL:     http://VOTRE_SERVEUR:5460/swagger
```

---

## 🔒 Sécurité - Recommandations

⚠️ **IMPORTANT pour la production :**

1. **Ne pas utiliser le compte `sa`**
   - Créez un utilisateur SQL dédié avec des droits limités

2. **Utiliser les Secrets de Portainer**
   - Stockez la chaîne de connexion dans un Secret
   - Ne la mettez pas en clair dans le docker-compose.yml

3. **Changer le mot de passe**
   - Remplacez `Password=yvann` par un mot de passe fort

4. **Utiliser HTTPS en production**
   - Ajoutez un reverse proxy (Nginx/Traefik) avec SSL

---

## ✨ Avantages de l'image Docker Hub

- ✅ **Pas besoin de rebuild** : L'image est déjà construite
- ✅ **Déploiement rapide** : Juste `docker pull` et c'est prêt
- ✅ **Portabilité** : Déployez sur n'importe quel serveur avec Docker
- ✅ **Versioning** : Gardez plusieurs versions (v1.0.0, v1.0.1, etc.)
- ✅ **Facile à mettre à jour** : Un simple `docker pull` suffit

---

**Image créée le :** 8 novembre 2025  
**Dernière mise à jour :** v1.1.0 (DeclarationImportationService)









