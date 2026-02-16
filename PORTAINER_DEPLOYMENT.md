# Guide de déploiement sur Portainer

## Configuration de la base de données

Le `docker-compose.yml` utilise maintenant une variable d'environnement `SQL_CONNECTION_STRING` pour une configuration flexible.

### Étapes pour déployer sur Portainer :

#### 1. Accéder à Portainer
- Connectez-vous à votre instance Portainer
- Allez dans **Stacks** → **Add stack**

#### 2. Copier le docker-compose.yml
- Nom du stack : `declarationimportationservice`
- Collez le contenu du fichier `docker-compose.yml`

#### 3. Configurer les variables d'environnement

Dans la section **Environment variables** de Portainer, ajoutez :

---

### OPTION 1 : SQL Server sur la machine hôte (même machine que Portainer)

```
SQL_CONNECTION_STRING=Data Source=host.docker.internal;Database=GUOT_IMPORT_V2;User=sa;Password=yvann;TrustServerCertificate=True
```

✅ **Utilisez ceci si** : SQL Server est installé directement sur la machine qui héberge Portainer/Docker

---

### OPTION 2 : SQL Server sur une machine distante (réseau local)

```
SQL_CONNECTION_STRING=Data Source=192.168.1.100;Database=GUOT_IMPORT_V2;User=sa;Password=yvann;TrustServerCertificate=True
```

Remplacez `192.168.1.100` par l'adresse IP réelle de votre serveur SQL

✅ **Utilisez ceci si** : SQL Server est sur un autre serveur du réseau local

---

### OPTION 3 : SQL Server avec nom de domaine

```
SQL_CONNECTION_STRING=Data Source=DSI-P1;Database=GUOT_IMPORT_V2;User=sa;Password=yvann;TrustServerCertificate=True
```

ou

```
SQL_CONNECTION_STRING=Data Source=sql.votredomaine.com;Database=GUOT_IMPORT_V2;User=sa;Password=yvann;TrustServerCertificate=True
```

✅ **Utilisez ceci si** : Votre serveur SQL a un nom de domaine ou un nom réseau résolvable

---

### OPTION 4 : SQL Server avec port personnalisé

```
SQL_CONNECTION_STRING=Data Source=192.168.1.100,1433;Database=GUOT_IMPORT_V2;User=sa;Password=yvann;TrustServerCertificate=True
```

Note : Le port par défaut de SQL Server est `1433`

✅ **Utilisez ceci si** : Votre SQL Server utilise un port différent du port par défaut

---

### OPTION 5 : SQL Server dans un conteneur Docker (même réseau)

```
SQL_CONNECTION_STRING=Data Source=sqlserver;Database=GUOT_IMPORT_V2;User=sa;Password=yvann;TrustServerCertificate=True
```

✅ **Utilisez ceci si** : Vous avez SQL Server qui tourne dans un conteneur Docker nommé `sqlserver` sur le même réseau Docker

---

## Configuration dans Portainer - Procédure détaillée

### Méthode 1 : Via l'interface Portainer (RECOMMANDÉ)

1. **Créer le Stack**
   - Allez dans **Stacks** → **Add stack**
   - Nom : `dossierimportservice`
   
2. **Ajouter le docker-compose.yml**
   - Build method : **Web editor**
   - Collez le contenu du `docker-compose.yml`

3. **Ajouter les variables d'environnement**
   - Scrollez vers le bas jusqu'à la section **Environment variables**
   - Cliquez sur **Add an environment variable**
   - Name : `SQL_CONNECTION_STRING`
   - Value : (Choisissez une des options ci-dessus selon votre configuration)

4. **Déployer**
   - Cliquez sur **Deploy the stack**

### Méthode 2 : Via fichier .env (Alternative)

Créez un fichier `.env` à côté du `docker-compose.yml` :

```env
SQL_CONNECTION_STRING=Data Source=host.docker.internal;Database=GUOT_IMPORT_V2;User=sa;Password=yvann;TrustServerCertificate=True
```

Puis uploadez les deux fichiers dans Portainer.

---

## Vérification du déploiement

1. **Vérifier les logs**
   - Dans Portainer, allez dans le stack déployé
   - Cliquez sur le conteneur
   - Onglet **Logs**
   - Recherchez : `"Migrations applied successfully"` et `"Application started"`

2. **Tester l'API**
   - Accédez à : `http://ADRESSE_SERVEUR:5460/swagger/index.html`
   - Testez un endpoint (par exemple `/api/dossiers`)

3. **Vérifier la connexion à la base de données**
   - Si vous voyez : `"Opened connection to database 'GUOT_IMPORT_V2'"` dans les logs
   - ✅ La connexion fonctionne !

---

## Troubleshooting

### Erreur : "Cannot connect to SQL Server"

**Solution 1** : Vérifiez que SQL Server accepte les connexions distantes
- SQL Server Configuration Manager → SQL Server Network Configuration → TCP/IP doit être **Enabled**
- Port 1433 doit être ouvert dans le firewall

**Solution 2** : Vérifiez le nom d'utilisateur et mot de passe
- Assurez-vous que l'utilisateur `sa` est activé
- Vérifiez le mot de passe

**Solution 3** : Utilisez l'adresse IP au lieu du nom d'hôte
```
SQL_CONNECTION_STRING=Data Source=192.168.1.100;Database=GUOT_IMPORT_V2;User=sa;Password=yvann;TrustServerCertificate=True
```

### Erreur : "Login failed for user 'sa'"

- Vérifiez que SQL Server est en mode **Mixed Authentication** (Windows + SQL Server)
- Vérifiez que le compte `sa` est activé et que le mot de passe est correct

### Erreur : "Database does not exist"

- C'est normal au premier démarrage !
- L'application créera automatiquement la base de données `GUOT_IMPORT_V2`
- Assurez-vous que l'utilisateur `sa` a les droits de créer des bases de données

---

## Sécurité - Recommandations

⚠️ **IMPORTANT** : Ne mettez jamais de mots de passe en clair dans les fichiers versionnés !

### Pour la production :

1. **Utilisez les secrets Portainer**
   - Dans Portainer : **Secrets** → **Add secret**
   - Créez un secret pour votre chaîne de connexion
   - Référencez-le dans le docker-compose.yml

2. **Changez le mot de passe par défaut**
   - Remplacez `Password=yvann` par un mot de passe fort

3. **Créez un utilisateur SQL dédié** (au lieu de `sa`)
```sql
CREATE LOGIN app_user WITH PASSWORD = 'MotDePasseComplexe123!';
CREATE USER app_user FOR LOGIN app_user;
ALTER ROLE db_owner ADD MEMBER app_user;
```

Puis utilisez :
```
SQL_CONNECTION_STRING=Data Source=host.docker.internal;Database=GUOT_IMPORT_V2;User=app_user;Password=MotDePasseComplexe123!;TrustServerCertificate=True
```

---

## Résumé rapide

Pour la plupart des déploiements sur Portainer :

1. **Stack → Add stack** (Nom : `dossierimportservice`)
2. **Copier le docker-compose.yml**
3. **Ajouter la variable** :
   - Name : `SQL_CONNECTION_STRING`
   - Value : `Data Source=IP_DU_SERVEUR_SQL;Database=GUOT_IMPORT_V2;User=sa;Password=VotreMotDePasse;TrustServerCertificate=True`
4. **Deploy**
5. **Vérifier les logs**
6. **Tester : http://SERVEUR:5460/swagger**

✅ C'est tout !

