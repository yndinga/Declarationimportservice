# 💱 Analyse : Calcul de ValeurFCFA

## 🎯 **Contexte**

- **Données d'entrée** : 
  - `Devise` (dans `Commande`) : devise sélectionnée par le client
  - `ValeurDevise` (dans `LignesCommande`) : valeur saisie par le client

- **Données de calcul** :
  - **Taux de conversion** : fourni par un microservice externe

- **Résultat attendu** :
  - `ValeurFCFA` = `ValeurDevise * TauxDeConversion(Devise → FCFA)`

- **Question** : Où calculer `ValeurFCFA` ?

---

## 📊 **Comparaison des Options**

### **Option 1 : Calcul dans Angular (Client)** 

#### **Comment ça marche :**
```typescript
// Dans Angular
onValeurDeviseChange(valeurDevise: number, devise: string) {
  // Appeler le microservice pour obtenir le taux
  this.currencyService.getConversionRate(devise, 'FCFA').subscribe(taux => {
    this.ligneCommande.valeurFCFA = valeurDevise * taux;
  });
}
```

#### **✅ Avantages :**
1. **Réactivité immédiate** : L'utilisateur voit le résultat instantanément
2. **Expérience utilisateur fluide** : Pas d'attente lors de la saisie
3. **Moins de charge serveur** : Calculs faits côté client
4. **Feedback visuel** : L'utilisateur voit la conversion en temps réel

#### **❌ Inconvénients :**
1. **Sécurité** : Le client peut être manipulé (dev tools, requêtes HTTP)
2. **Cohérence** : Le taux peut changer entre le calcul client et l'enregistrement serveur
3. **Validation** : Pas de garantie que `ValeurFCFA` envoyé au serveur est correct
4. **Dépendance réseau** : Le client doit appeler le microservice de taux
5. **Complexité** : Logique métier dupliquée (client + serveur)
6. **Taux obsolètes** : Le client peut avoir des taux en cache obsolètes
7. **Pas de traçabilité** : Impossible de savoir quel taux a été utilisé pour le calcul

---

### **Option 2 : Calcul dans le Service C# (Backend)** ⭐ **RECOMMANDÉ**

#### **Comment ça marche :**
```csharp
// Dans le service C#
public async Task<LignesCommandeDto> CreateLigneCommandeAsync(CreateLignesCommandeDto ligneDto)
{
    // Récupérer la commande pour obtenir la devise
    var commande = await _repository.GetByIdAsync(ligneDto.CommandeId);
    
    // Appeler le microservice pour obtenir le taux
    var taux = await _currencyService.GetConversionRateAsync(commande.Devise, "FCFA");
    
    // Calculer ValeurFCFA
    if (ligneDto.ValeurDevise.HasValue && taux.HasValue)
    {
        ligneDto.ValeurFCFA = ligneDto.ValeurDevise.Value * taux.Value;
    }
    
    // Continuer avec la création...
}
```

#### **✅ Avantages :**
1. **Sécurité** : Calcul côté serveur, non manipulable
2. **Cohérence garantie** : Le taux est récupéré au moment de l'enregistrement
3. **Validation** : Le serveur garantit que `ValeurFCFA` est correct
4. **Traçabilité** : On peut loguer le taux utilisé pour audit
5. **Cache** : Possibilité de mettre en cache les taux côté serveur
6. **Architecture** : Respecte l'architecture microservices (le client ne connaît pas les microservices internes)
7. **Tests** : Facile à tester unitairement
8. **Gestion d'erreurs** : Gestion centralisée des erreurs (microservice indisponible, taux invalide, etc.)
9. **Historique des taux** : Possibilité de stocker le taux utilisé avec la ligne pour audit

#### **❌ Inconvénients :**
1. **Latence réseau** : Appel au microservice à chaque création/modification
2. **Expérience utilisateur** : L'utilisateur ne voit pas `ValeurFCFA` immédiatement
3. **Charge serveur** : Calculs effectués côté serveur

#### **⚠️ Solutions aux Inconvénients :**

**Solution 1 : Calcul préliminaire dans Angular (pour UX) + Validation dans le service**
- Angular calcule `ValeurFCFA` pour affichage immédiat
- Le service recalcule et valide lors de l'enregistrement
- Meilleur compromis : UX + Sécurité

**Solution 2 : Cache des taux côté serveur**
- Mettre en cache les taux avec expiration (ex: 5 minutes)
- Réduit les appels au microservice
- Améliore les performances

**Solution 3 : Endpoint de calcul pour Angular**
- Créer un endpoint `/api/calculate-valeur-fcfa?devise=USD&valeur=100`
- Angular appelle cet endpoint pour calculer (à des fins d'affichage)
- Le service valide lors de l'enregistrement

---

### **Option 3 : Calcul dans la Base de Données (SQL Server)**

#### **Comment ça marche :**
```sql
-- Option 3a : Trigger avec table de taux
CREATE TRIGGER trg_CalculateValeurFCFA
ON LignesCommandes
AFTER INSERT, UPDATE
AS
BEGIN
    UPDATE LignesCommandes
    SET ValeurFCFA = ValeurDevise * (
        SELECT TauxConversion
        FROM TauxConversion
        WHERE DeviseSource = (SELECT Devise FROM Commandes WHERE ID = inserted.CommandeId)
        AND DeviseCible = 'FCFA'
        AND DateEffective <= GETDATE()
        ORDER BY DateEffective DESC
    )
    WHERE ID IN (SELECT ID FROM inserted);
END;
```

```sql
-- Option 3b : Colonne calculée (impossible car besoin d'appel externe)
-- IMPOSSIBLE car SQL Server ne peut pas appeler un microservice externe
```

#### **✅ Avantages :**
1. **Performance** : Calcul très rapide si les taux sont en base
2. **Cohérence** : Toujours calculé, même lors d'accès direct à la base
3. **Automatique** : Pas besoin de rappeler le calcul

#### **❌ Inconvénients :**
1. **Microservice externe** : SQL Server ne peut pas appeler un microservice HTTP directement
2. **Synchronisation** : Nécessite une synchronisation périodique des taux (job, scheduled task)
3. **Complexité** : Gestion de la synchronisation, des erreurs, des taux obsolètes
4. **Maintenabilité** : Logique métier dans la base de données (pas idéal en Clean Architecture)
5. **Délai de synchronisation** : Les taux peuvent être obsolètes entre deux synchronisations
6. **Pas de traçabilité** : Difficile de savoir quel taux a été utilisé à quel moment

---

## 🎯 **Recommandation : Option 2 (Service C#) avec UX Optionnelle**

### **Approche Recommandée : Hybride**

#### **1. Calcul Principal : Dans le Service C# (Backend)**

**Pourquoi ?**
- ✅ **Sécurité** : Le calcul est validé côté serveur
- ✅ **Cohérence** : Le taux est toujours à jour
- ✅ **Architecture** : Respecte les principes microservices
- ✅ **Traçabilité** : On peut stocker le taux utilisé pour audit

#### **2. Calcul Préliminaire : Dans Angular (pour UX)** (Optionnel)

**Pourquoi ?**
- ✅ **Expérience utilisateur** : L'utilisateur voit `ValeurFCFA` immédiatement
- ⚠️ **À noter** : Ce calcul est uniquement à des fins d'affichage
- ⚠️ **Important** : Le serveur recalcule toujours lors de l'enregistrement

### **Architecture Recommandée :**

```
┌─────────────────┐
│  Angular Client │
│  (Saisie UX)    │
└────────┬────────┘
         │
         │ 1. Calcule ValeurFCFA (pour affichage)
         │    (Optionnel : via endpoint /api/calculate-valeur-fcfa)
         │
         │ 2. Envoie CreateLigneCommandeDto
         │    { ValeurDevise, ... }
         │    (Sans ValeurFCFA)
         ▼
┌─────────────────────────────────────┐
│  DeclarationImportationService      │
│  (Backend C#)                       │
│                                     │
│  1. Récupère la Commande            │
│     → Obtient la Devise             │
│                                     │
│  2. Appelle CurrencyService         │
│     → Obtient le taux de conversion │
│     (avec cache si disponible)      │
│                                     │
│  3. Calcule ValeurFCFA              │
│     = ValeurDevise * Taux           │
│                                     │
│  4. Enregistre la ligne             │
│     (avec ValeurFCFA calculé)       │
└─────────────────────────────────────┘
         │
         │ Appel HTTP
         ▼
┌─────────────────────────────┐
│  CurrencyService            │
│  (Microservice externe)     │
│                             │
│  GET /api/rates/{devise}    │
│  → Retourne le taux         │
└─────────────────────────────┘
```

---

## 📋 **Tableau Comparatif**

| Critère | Angular | Service C# | Base de Données |
|---------|---------|------------|-----------------|
| **Sécurité** | ❌ Manipulable | ✅ Sécurisé | ✅ Sécurisé |
| **Cohérence** | ⚠️ Taux peut changer | ✅ Toujours à jour | ⚠️ Délai de sync |
| **UX (Réactivité)** | ✅ Immédiat | ⚠️ Nécessite appel API | ✅ Immédiat |
| **Performance** | ✅ Rapide (local) | ⚠️ Appel microservice | ✅ Rapide |
| **Architecture** | ❌ Logique client | ✅ Microservices | ❌ Logique DB |
| **Traçabilité** | ❌ Pas de log | ✅ Log possible | ⚠️ Limité |
| **Maintenabilité** | ❌ Dupliqué | ✅ Centralisé | ⚠️ Complexe |
| **Tests** | ⚠️ Tests E2E | ✅ Tests unitaires | ❌ Tests DB |
| **Gestion d'erreurs** | ⚠️ Client-side | ✅ Centralisée | ⚠️ Limité |
| **Cache** | ⚠️ Possible | ✅ Optimisé | ✅ Possible |

---

## ✅ **Solution Recommandée : Calcul dans le Service C#**

### **Raisons :**

1. ✅ **Sécurité** : Le calcul est validé côté serveur
2. ✅ **Cohérence** : Le taux est toujours récupéré au moment de l'enregistrement
3. ✅ **Architecture** : Respecte les principes microservices
4. ✅ **Traçabilité** : Possibilité de loguer/stocker le taux utilisé
5. ✅ **Gestion d'erreurs** : Gestion centralisée des erreurs (microservice indisponible, taux invalide)
6. ✅ **Tests** : Facile à tester unitairement
7. ✅ **Maintenabilité** : Code centralisé et maintenable

### **Optimisations Recommandées :**

#### **1. Cache des Taux Côté Serveur**
```csharp
// Mise en cache des taux avec expiration (ex: 5 minutes)
private readonly IMemoryCache _cache;
private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(5);

public async Task<decimal> GetConversionRateAsync(string deviseSource, string deviseCible)
{
    var cacheKey = $"rate_{deviseSource}_{deviseCible}";
    
    if (_cache.TryGetValue(cacheKey, out decimal cachedRate))
    {
        return cachedRate;
    }
    
    var rate = await _currencyService.GetConversionRateAsync(deviseSource, deviseCible);
    _cache.Set(cacheKey, rate, _cacheExpiration);
    
    return rate;
}
```

#### **2. Endpoint de Calcul pour Angular (Optionnel)**
```csharp
// Endpoint pour calculer ValeurFCFA (à des fins d'affichage)
[HttpGet("calculate-valeur-fcfa")]
public async Task<IActionResult> CalculateValeurFCFA(
    [FromQuery] string devise,
    [FromQuery] decimal valeurDevise)
{
    var taux = await _currencyService.GetConversionRateAsync(devise, "FCFA");
    var valeurFCFA = valeurDevise * taux;
    
    return Ok(new { valeurFCFA, taux, devise });
}
```

**Angular utilise cet endpoint pour afficher `ValeurFCFA` en temps réel.**

#### **3. Stockage du Taux Utilisé (Audit)**
```csharp
// Optionnel : Stocker le taux utilisé pour audit
public class LignesCommande
{
    public decimal? ValeurDevise { get; set; }
    public decimal? ValeurFCFA { get; set; }
    public decimal? TauxConversionUtilise { get; set; } // Nouveau champ
    public DateTime? DateCalculFCFA { get; set; } // Nouveau champ
}
```

---

## 🚀 **Implémentation Recommandée**

### **Étape 1 : Créer le Service de Conversion**

```csharp
// ICurrencyConversionService.cs
public interface ICurrencyConversionService
{
    Task<decimal?> GetConversionRateAsync(string deviseSource, string deviseCible);
    Task<decimal> CalculateValeurFCFAAsync(string devise, decimal valeurDevise);
}

// CurrencyConversionService.cs
public class CurrencyConversionService : ICurrencyConversionService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IMemoryCache _cache;
    private readonly ILogger<CurrencyConversionService> _logger;
    
    public async Task<decimal?> GetConversionRateAsync(string deviseSource, string deviseCible)
    {
        // Cache key
        var cacheKey = $"rate_{deviseSource}_{deviseCible}";
        
        // Vérifier le cache
        if (_cache.TryGetValue(cacheKey, out decimal cachedRate))
        {
            _logger.LogDebug($"Taux récupéré du cache: {deviseSource} -> {deviseCible} = {cachedRate}");
            return cachedRate;
        }
        
        // Appeler le microservice
        var httpClient = _httpClientFactory.CreateClient("CurrencyService");
        var response = await httpClient.GetAsync($"/api/rates/{deviseSource}?target={deviseCible}");
        
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError($"Erreur lors de la récupération du taux: {response.StatusCode}");
            return null;
        }
        
        var rate = await response.Content.ReadFromJsonAsync<decimal>();
        
        // Mettre en cache (expiration: 5 minutes)
        _cache.Set(cacheKey, rate, TimeSpan.FromMinutes(5));
        
        _logger.LogInformation($"Taux récupéré du microservice: {deviseSource} -> {deviseCible} = {rate}");
        return rate;
    }
    
    public async Task<decimal> CalculateValeurFCFAAsync(string devise, decimal valeurDevise)
    {
        var taux = await GetConversionRateAsync(devise, "FCFA");
        
        if (!taux.HasValue)
        {
            throw new InvalidOperationException($"Impossible de récupérer le taux de conversion pour {devise}");
        }
        
        return valeurDevise * taux.Value;
    }
}
```

### **Étape 2 : Utiliser le Service dans CreateLigneCommandeCommandHandler**

```csharp
public class CreateLignesCommandeCommandHandler : ICommandHandler<CreateLignesCommandeCommand, Guid>
{
    private readonly ICommandeRepository _repository;
    private readonly ICurrencyConversionService _currencyService;
    // ... autres dépendances
    
    public async Task<Guid> Handle(CreateLignesCommandeCommand command, CancellationToken cancellationToken)
    {
        // Récupérer la commande pour obtenir la devise
        var commande = await _repository.GetByIdAsync(command.CommandeId);
        if (commande == null)
        {
            throw new NotFoundException("Commande", command.CommandeId);
        }
        
        // Calculer ValeurFCFA si ValeurDevise est fourni
        decimal? valeurFCFA = null;
        if (command.ValeurDevise.HasValue)
        {
            try
            {
                valeurFCFA = await _currencyService.CalculateValeurFCFAAsync(
                    commande.Devise,
                    command.ValeurDevise.Value
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors du calcul de ValeurFCFA pour la devise {commande.Devise}");
                // Décision : continuer sans ValeurFCFA ou lever une exception ?
                // Ici, on continue sans ValeurFCFA
            }
        }
        
        // Créer la ligne avec ValeurFCFA calculé
        var ligneCommande = _mapper.Map<LignesCommande>(command);
        ligneCommande.ValeurFCFA = valeurFCFA;
        
        // ... reste du code
    }
}
```

### **Étape 3 : Endpoint Optionnel pour Angular**

```csharp
[ApiController]
[Route("api/[controller]")]
public class LignesCommandeController : ControllerBase
{
    private readonly ICurrencyConversionService _currencyService;
    
    [HttpGet("calculate-valeur-fcfa")]
    public async Task<IActionResult> CalculateValeurFCFA(
        [FromQuery] string devise,
        [FromQuery] decimal valeurDevise)
    {
        try
        {
            var valeurFCFA = await _currencyService.CalculateValeurFCFAAsync(devise, valeurDevise);
            var taux = await _currencyService.GetConversionRateAsync(devise, "FCFA");
            
            return Ok(new
            {
                valeurFCFA,
                taux,
                devise,
                valeurDevise
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
```

---

## ✅ **Conclusion**

**Recommandation : Calculer `ValeurFCFA` dans le Service C# (Backend)**

### **Avantages :**
- ✅ Sécurité et validation côté serveur
- ✅ Cohérence garantie (taux toujours à jour)
- ✅ Architecture microservices respectée
- ✅ Traçabilité possible
- ✅ Gestion d'erreurs centralisée

### **Optimisations :**
- ✅ Cache des taux côté serveur (améliore les performances)
- ✅ Endpoint optionnel pour Angular (améliore l'UX)

### **Angular (Optionnel) :**
- Utilise l'endpoint `/api/calculate-valeur-fcfa` pour afficher `ValeurFCFA` en temps réel
- Le serveur recalcule toujours lors de l'enregistrement (sécurité)

---

**Souhaitez-vous que j'implémente cette solution ?** 🚀



## 🎯 **Contexte**

- **Données d'entrée** : 
  - `Devise` (dans `Commande`) : devise sélectionnée par le client
  - `ValeurDevise` (dans `LignesCommande`) : valeur saisie par le client

- **Données de calcul** :
  - **Taux de conversion** : fourni par un microservice externe

- **Résultat attendu** :
  - `ValeurFCFA` = `ValeurDevise * TauxDeConversion(Devise → FCFA)`

- **Question** : Où calculer `ValeurFCFA` ?

---

## 📊 **Comparaison des Options**

### **Option 1 : Calcul dans Angular (Client)** 

#### **Comment ça marche :**
```typescript
// Dans Angular
onValeurDeviseChange(valeurDevise: number, devise: string) {
  // Appeler le microservice pour obtenir le taux
  this.currencyService.getConversionRate(devise, 'FCFA').subscribe(taux => {
    this.ligneCommande.valeurFCFA = valeurDevise * taux;
  });
}
```

#### **✅ Avantages :**
1. **Réactivité immédiate** : L'utilisateur voit le résultat instantanément
2. **Expérience utilisateur fluide** : Pas d'attente lors de la saisie
3. **Moins de charge serveur** : Calculs faits côté client
4. **Feedback visuel** : L'utilisateur voit la conversion en temps réel

#### **❌ Inconvénients :**
1. **Sécurité** : Le client peut être manipulé (dev tools, requêtes HTTP)
2. **Cohérence** : Le taux peut changer entre le calcul client et l'enregistrement serveur
3. **Validation** : Pas de garantie que `ValeurFCFA` envoyé au serveur est correct
4. **Dépendance réseau** : Le client doit appeler le microservice de taux
5. **Complexité** : Logique métier dupliquée (client + serveur)
6. **Taux obsolètes** : Le client peut avoir des taux en cache obsolètes
7. **Pas de traçabilité** : Impossible de savoir quel taux a été utilisé pour le calcul

---

### **Option 2 : Calcul dans le Service C# (Backend)** ⭐ **RECOMMANDÉ**

#### **Comment ça marche :**
```csharp
// Dans le service C#
public async Task<LignesCommandeDto> CreateLigneCommandeAsync(CreateLignesCommandeDto ligneDto)
{
    // Récupérer la commande pour obtenir la devise
    var commande = await _repository.GetByIdAsync(ligneDto.CommandeId);
    
    // Appeler le microservice pour obtenir le taux
    var taux = await _currencyService.GetConversionRateAsync(commande.Devise, "FCFA");
    
    // Calculer ValeurFCFA
    if (ligneDto.ValeurDevise.HasValue && taux.HasValue)
    {
        ligneDto.ValeurFCFA = ligneDto.ValeurDevise.Value * taux.Value;
    }
    
    // Continuer avec la création...
}
```

#### **✅ Avantages :**
1. **Sécurité** : Calcul côté serveur, non manipulable
2. **Cohérence garantie** : Le taux est récupéré au moment de l'enregistrement
3. **Validation** : Le serveur garantit que `ValeurFCFA` est correct
4. **Traçabilité** : On peut loguer le taux utilisé pour audit
5. **Cache** : Possibilité de mettre en cache les taux côté serveur
6. **Architecture** : Respecte l'architecture microservices (le client ne connaît pas les microservices internes)
7. **Tests** : Facile à tester unitairement
8. **Gestion d'erreurs** : Gestion centralisée des erreurs (microservice indisponible, taux invalide, etc.)
9. **Historique des taux** : Possibilité de stocker le taux utilisé avec la ligne pour audit

#### **❌ Inconvénients :**
1. **Latence réseau** : Appel au microservice à chaque création/modification
2. **Expérience utilisateur** : L'utilisateur ne voit pas `ValeurFCFA` immédiatement
3. **Charge serveur** : Calculs effectués côté serveur

#### **⚠️ Solutions aux Inconvénients :**

**Solution 1 : Calcul préliminaire dans Angular (pour UX) + Validation dans le service**
- Angular calcule `ValeurFCFA` pour affichage immédiat
- Le service recalcule et valide lors de l'enregistrement
- Meilleur compromis : UX + Sécurité

**Solution 2 : Cache des taux côté serveur**
- Mettre en cache les taux avec expiration (ex: 5 minutes)
- Réduit les appels au microservice
- Améliore les performances

**Solution 3 : Endpoint de calcul pour Angular**
- Créer un endpoint `/api/calculate-valeur-fcfa?devise=USD&valeur=100`
- Angular appelle cet endpoint pour calculer (à des fins d'affichage)
- Le service valide lors de l'enregistrement

---

### **Option 3 : Calcul dans la Base de Données (SQL Server)**

#### **Comment ça marche :**
```sql
-- Option 3a : Trigger avec table de taux
CREATE TRIGGER trg_CalculateValeurFCFA
ON LignesCommandes
AFTER INSERT, UPDATE
AS
BEGIN
    UPDATE LignesCommandes
    SET ValeurFCFA = ValeurDevise * (
        SELECT TauxConversion
        FROM TauxConversion
        WHERE DeviseSource = (SELECT Devise FROM Commandes WHERE ID = inserted.CommandeId)
        AND DeviseCible = 'FCFA'
        AND DateEffective <= GETDATE()
        ORDER BY DateEffective DESC
    )
    WHERE ID IN (SELECT ID FROM inserted);
END;
```

```sql
-- Option 3b : Colonne calculée (impossible car besoin d'appel externe)
-- IMPOSSIBLE car SQL Server ne peut pas appeler un microservice externe
```

#### **✅ Avantages :**
1. **Performance** : Calcul très rapide si les taux sont en base
2. **Cohérence** : Toujours calculé, même lors d'accès direct à la base
3. **Automatique** : Pas besoin de rappeler le calcul

#### **❌ Inconvénients :**
1. **Microservice externe** : SQL Server ne peut pas appeler un microservice HTTP directement
2. **Synchronisation** : Nécessite une synchronisation périodique des taux (job, scheduled task)
3. **Complexité** : Gestion de la synchronisation, des erreurs, des taux obsolètes
4. **Maintenabilité** : Logique métier dans la base de données (pas idéal en Clean Architecture)
5. **Délai de synchronisation** : Les taux peuvent être obsolètes entre deux synchronisations
6. **Pas de traçabilité** : Difficile de savoir quel taux a été utilisé à quel moment

---

## 🎯 **Recommandation : Option 2 (Service C#) avec UX Optionnelle**

### **Approche Recommandée : Hybride**

#### **1. Calcul Principal : Dans le Service C# (Backend)**

**Pourquoi ?**
- ✅ **Sécurité** : Le calcul est validé côté serveur
- ✅ **Cohérence** : Le taux est toujours à jour
- ✅ **Architecture** : Respecte les principes microservices
- ✅ **Traçabilité** : On peut stocker le taux utilisé pour audit

#### **2. Calcul Préliminaire : Dans Angular (pour UX)** (Optionnel)

**Pourquoi ?**
- ✅ **Expérience utilisateur** : L'utilisateur voit `ValeurFCFA` immédiatement
- ⚠️ **À noter** : Ce calcul est uniquement à des fins d'affichage
- ⚠️ **Important** : Le serveur recalcule toujours lors de l'enregistrement

### **Architecture Recommandée :**

```
┌─────────────────┐
│  Angular Client │
│  (Saisie UX)    │
└────────┬────────┘
         │
         │ 1. Calcule ValeurFCFA (pour affichage)
         │    (Optionnel : via endpoint /api/calculate-valeur-fcfa)
         │
         │ 2. Envoie CreateLigneCommandeDto
         │    { ValeurDevise, ... }
         │    (Sans ValeurFCFA)
         ▼
┌─────────────────────────────────────┐
│  DeclarationImportationService      │
│  (Backend C#)                       │
│                                     │
│  1. Récupère la Commande            │
│     → Obtient la Devise             │
│                                     │
│  2. Appelle CurrencyService         │
│     → Obtient le taux de conversion │
│     (avec cache si disponible)      │
│                                     │
│  3. Calcule ValeurFCFA              │
│     = ValeurDevise * Taux           │
│                                     │
│  4. Enregistre la ligne             │
│     (avec ValeurFCFA calculé)       │
└─────────────────────────────────────┘
         │
         │ Appel HTTP
         ▼
┌─────────────────────────────┐
│  CurrencyService            │
│  (Microservice externe)     │
│                             │
│  GET /api/rates/{devise}    │
│  → Retourne le taux         │
└─────────────────────────────┘
```

---

## 📋 **Tableau Comparatif**

| Critère | Angular | Service C# | Base de Données |
|---------|---------|------------|-----------------|
| **Sécurité** | ❌ Manipulable | ✅ Sécurisé | ✅ Sécurisé |
| **Cohérence** | ⚠️ Taux peut changer | ✅ Toujours à jour | ⚠️ Délai de sync |
| **UX (Réactivité)** | ✅ Immédiat | ⚠️ Nécessite appel API | ✅ Immédiat |
| **Performance** | ✅ Rapide (local) | ⚠️ Appel microservice | ✅ Rapide |
| **Architecture** | ❌ Logique client | ✅ Microservices | ❌ Logique DB |
| **Traçabilité** | ❌ Pas de log | ✅ Log possible | ⚠️ Limité |
| **Maintenabilité** | ❌ Dupliqué | ✅ Centralisé | ⚠️ Complexe |
| **Tests** | ⚠️ Tests E2E | ✅ Tests unitaires | ❌ Tests DB |
| **Gestion d'erreurs** | ⚠️ Client-side | ✅ Centralisée | ⚠️ Limité |
| **Cache** | ⚠️ Possible | ✅ Optimisé | ✅ Possible |

---

## ✅ **Solution Recommandée : Calcul dans le Service C#**

### **Raisons :**

1. ✅ **Sécurité** : Le calcul est validé côté serveur
2. ✅ **Cohérence** : Le taux est toujours récupéré au moment de l'enregistrement
3. ✅ **Architecture** : Respecte les principes microservices
4. ✅ **Traçabilité** : Possibilité de loguer/stocker le taux utilisé
5. ✅ **Gestion d'erreurs** : Gestion centralisée des erreurs (microservice indisponible, taux invalide)
6. ✅ **Tests** : Facile à tester unitairement
7. ✅ **Maintenabilité** : Code centralisé et maintenable

### **Optimisations Recommandées :**

#### **1. Cache des Taux Côté Serveur**
```csharp
// Mise en cache des taux avec expiration (ex: 5 minutes)
private readonly IMemoryCache _cache;
private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(5);

public async Task<decimal> GetConversionRateAsync(string deviseSource, string deviseCible)
{
    var cacheKey = $"rate_{deviseSource}_{deviseCible}";
    
    if (_cache.TryGetValue(cacheKey, out decimal cachedRate))
    {
        return cachedRate;
    }
    
    var rate = await _currencyService.GetConversionRateAsync(deviseSource, deviseCible);
    _cache.Set(cacheKey, rate, _cacheExpiration);
    
    return rate;
}
```

#### **2. Endpoint de Calcul pour Angular (Optionnel)**
```csharp
// Endpoint pour calculer ValeurFCFA (à des fins d'affichage)
[HttpGet("calculate-valeur-fcfa")]
public async Task<IActionResult> CalculateValeurFCFA(
    [FromQuery] string devise,
    [FromQuery] decimal valeurDevise)
{
    var taux = await _currencyService.GetConversionRateAsync(devise, "FCFA");
    var valeurFCFA = valeurDevise * taux;
    
    return Ok(new { valeurFCFA, taux, devise });
}
```

**Angular utilise cet endpoint pour afficher `ValeurFCFA` en temps réel.**

#### **3. Stockage du Taux Utilisé (Audit)**
```csharp
// Optionnel : Stocker le taux utilisé pour audit
public class LignesCommande
{
    public decimal? ValeurDevise { get; set; }
    public decimal? ValeurFCFA { get; set; }
    public decimal? TauxConversionUtilise { get; set; } // Nouveau champ
    public DateTime? DateCalculFCFA { get; set; } // Nouveau champ
}
```

---

## 🚀 **Implémentation Recommandée**

### **Étape 1 : Créer le Service de Conversion**

```csharp
// ICurrencyConversionService.cs
public interface ICurrencyConversionService
{
    Task<decimal?> GetConversionRateAsync(string deviseSource, string deviseCible);
    Task<decimal> CalculateValeurFCFAAsync(string devise, decimal valeurDevise);
}

// CurrencyConversionService.cs
public class CurrencyConversionService : ICurrencyConversionService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IMemoryCache _cache;
    private readonly ILogger<CurrencyConversionService> _logger;
    
    public async Task<decimal?> GetConversionRateAsync(string deviseSource, string deviseCible)
    {
        // Cache key
        var cacheKey = $"rate_{deviseSource}_{deviseCible}";
        
        // Vérifier le cache
        if (_cache.TryGetValue(cacheKey, out decimal cachedRate))
        {
            _logger.LogDebug($"Taux récupéré du cache: {deviseSource} -> {deviseCible} = {cachedRate}");
            return cachedRate;
        }
        
        // Appeler le microservice
        var httpClient = _httpClientFactory.CreateClient("CurrencyService");
        var response = await httpClient.GetAsync($"/api/rates/{deviseSource}?target={deviseCible}");
        
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError($"Erreur lors de la récupération du taux: {response.StatusCode}");
            return null;
        }
        
        var rate = await response.Content.ReadFromJsonAsync<decimal>();
        
        // Mettre en cache (expiration: 5 minutes)
        _cache.Set(cacheKey, rate, TimeSpan.FromMinutes(5));
        
        _logger.LogInformation($"Taux récupéré du microservice: {deviseSource} -> {deviseCible} = {rate}");
        return rate;
    }
    
    public async Task<decimal> CalculateValeurFCFAAsync(string devise, decimal valeurDevise)
    {
        var taux = await GetConversionRateAsync(devise, "FCFA");
        
        if (!taux.HasValue)
        {
            throw new InvalidOperationException($"Impossible de récupérer le taux de conversion pour {devise}");
        }
        
        return valeurDevise * taux.Value;
    }
}
```

### **Étape 2 : Utiliser le Service dans CreateLigneCommandeCommandHandler**

```csharp
public class CreateLignesCommandeCommandHandler : ICommandHandler<CreateLignesCommandeCommand, Guid>
{
    private readonly ICommandeRepository _repository;
    private readonly ICurrencyConversionService _currencyService;
    // ... autres dépendances
    
    public async Task<Guid> Handle(CreateLignesCommandeCommand command, CancellationToken cancellationToken)
    {
        // Récupérer la commande pour obtenir la devise
        var commande = await _repository.GetByIdAsync(command.CommandeId);
        if (commande == null)
        {
            throw new NotFoundException("Commande", command.CommandeId);
        }
        
        // Calculer ValeurFCFA si ValeurDevise est fourni
        decimal? valeurFCFA = null;
        if (command.ValeurDevise.HasValue)
        {
            try
            {
                valeurFCFA = await _currencyService.CalculateValeurFCFAAsync(
                    commande.Devise,
                    command.ValeurDevise.Value
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors du calcul de ValeurFCFA pour la devise {commande.Devise}");
                // Décision : continuer sans ValeurFCFA ou lever une exception ?
                // Ici, on continue sans ValeurFCFA
            }
        }
        
        // Créer la ligne avec ValeurFCFA calculé
        var ligneCommande = _mapper.Map<LignesCommande>(command);
        ligneCommande.ValeurFCFA = valeurFCFA;
        
        // ... reste du code
    }
}
```

### **Étape 3 : Endpoint Optionnel pour Angular**

```csharp
[ApiController]
[Route("api/[controller]")]
public class LignesCommandeController : ControllerBase
{
    private readonly ICurrencyConversionService _currencyService;
    
    [HttpGet("calculate-valeur-fcfa")]
    public async Task<IActionResult> CalculateValeurFCFA(
        [FromQuery] string devise,
        [FromQuery] decimal valeurDevise)
    {
        try
        {
            var valeurFCFA = await _currencyService.CalculateValeurFCFAAsync(devise, valeurDevise);
            var taux = await _currencyService.GetConversionRateAsync(devise, "FCFA");
            
            return Ok(new
            {
                valeurFCFA,
                taux,
                devise,
                valeurDevise
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
```

---

## ✅ **Conclusion**

**Recommandation : Calculer `ValeurFCFA` dans le Service C# (Backend)**

### **Avantages :**
- ✅ Sécurité et validation côté serveur
- ✅ Cohérence garantie (taux toujours à jour)
- ✅ Architecture microservices respectée
- ✅ Traçabilité possible
- ✅ Gestion d'erreurs centralisée

### **Optimisations :**
- ✅ Cache des taux côté serveur (améliore les performances)
- ✅ Endpoint optionnel pour Angular (améliore l'UX)

### **Angular (Optionnel) :**
- Utilise l'endpoint `/api/calculate-valeur-fcfa` pour afficher `ValeurFCFA` en temps réel
- Le serveur recalcule toujours lors de l'enregistrement (sécurité)

---

**Souhaitez-vous que j'implémente cette solution ?** 🚀



