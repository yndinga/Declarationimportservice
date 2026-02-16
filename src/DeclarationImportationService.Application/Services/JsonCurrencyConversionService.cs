using DeclarationImportationService.Application.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace DeclarationImportationService.Application.Services
{
    /// <summary>
    /// Service de conversion de devises qui simule les appels au microservice de gestion des taux de change
    /// en lisant les données depuis un fichier JSON local.
    /// 
    /// Le fichier JSON simule les réponses des endpoints suivants du microservice de taux :
    /// - GET /api/devises (retourne la liste des devises)
    /// - GET /api/taux-de-change (retourne la liste des taux de change)
    /// 
    /// TODO: Remplacer par un appel HTTP réel au microservice de taux lorsque celui-ci sera disponible
    /// </summary>
    public class JsonCurrencyConversionService : ICurrencyConversionService
    {
        private readonly ILogger<JsonCurrencyConversionService> _logger;
        private readonly string _jsonFilePath;
        // Dictionnaire des devises indexé par CODE (EUR, USD, ...) mais chaque entrée contient aussi l'ID
        private Dictionary<string, DeviseInfo>? _devises; // Code -> DeviseInfo (avec ID)
        // Dictionnaire des taux indexé par DeviseId (comme TauxDeChange.Devise)
        private Dictionary<int, TauxInfo>? _taux; // DeviseId -> TauxInfo (taux le plus récent)
        private DateTime _lastLoadTime;
        private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(5);

        public JsonCurrencyConversionService(
            ILogger<JsonCurrencyConversionService> logger,
            string? jsonFilePath = null)
        {
            _logger = logger;
            
            // Par défaut, chercher le fichier dans le dossier data à la racine du projet
            if (string.IsNullOrEmpty(jsonFilePath))
            {
                var baseDirectory = AppContext.BaseDirectory;
                // Remonter jusqu'à la racine du projet pour trouver data/taux-conversion.json
                var projectRoot = Directory.GetParent(baseDirectory)?.Parent?.Parent?.Parent?.FullName;
                _jsonFilePath = Path.Combine(projectRoot ?? baseDirectory, "data", "taux-conversion.json");
            }
            else
            {
                _jsonFilePath = jsonFilePath;
            }

            _logger.LogInformation($"Service de conversion de devises initialisé avec le fichier: {_jsonFilePath}");
        }

        /// <summary>
        /// Charge les devises et taux depuis le fichier JSON si nécessaire
        /// Le fichier JSON simule les réponses des endpoints du microservice de taux :
        /// - GET /api/devises : retourne un tableau de devises
        /// - GET /api/taux-de-change : retourne un tableau de taux de change
        /// </summary>
        private async Task LoadRatesIfNeededAsync()
        {
            // Recharger si le cache est expiré ou si les données n'ont pas encore été chargées
            if (_devises == null || _taux == null || DateTime.UtcNow - _lastLoadTime > _cacheExpiration)
            {
                try
                {
                    if (!File.Exists(_jsonFilePath))
                    {
                        _logger.LogError($"Fichier de taux de conversion introuvable: {_jsonFilePath}");
                        throw new FileNotFoundException($"Fichier de taux de conversion introuvable: {_jsonFilePath}");
                    }

                    var jsonContent = await File.ReadAllTextAsync(_jsonFilePath);
                    var jsonDoc = JsonDocument.Parse(jsonContent);

                    _devises = new Dictionary<string, DeviseInfo>(StringComparer.OrdinalIgnoreCase);
                    var tauxTemporaires = new Dictionary<int, List<TauxInfo>>(); // DeviseId -> Liste des taux

                    // Charger les devises
                    if (jsonDoc.RootElement.TryGetProperty("devises", out var devisesElement))
                    {
                        foreach (var deviseElement in devisesElement.EnumerateArray())
                        {
                            var deviseInfo = new DeviseInfo
                            {
                                ID = deviseElement.GetProperty("id").GetInt32(),
                                Code = deviseElement.GetProperty("code").GetString() ?? string.Empty,
                                Nom = deviseElement.GetProperty("nom").GetString() ?? string.Empty,
                                ValideDe = deviseElement.TryGetProperty("valideDe", out var valideDeElement)
                                    ? DateTime.Parse(valideDeElement.GetString() ?? DateTime.UtcNow.ToString())
                                    : DateTime.UtcNow,
                                Actif = deviseElement.TryGetProperty("actif", out var actifElement)
                                    ? actifElement.GetBoolean()
                                    : true
                            };

                            // Indexer par CODE (EUR, USD, ...) mais on garde l'ID pour TauxDeChange.Devise
                            if (deviseInfo.Actif && !string.IsNullOrEmpty(deviseInfo.Code))
                            {
                                _devises[deviseInfo.Code] = deviseInfo;
                            }
                        }
                    }

                    // Charger les taux de change
                    if (jsonDoc.RootElement.TryGetProperty("tauxDeChange", out var tauxDeChangeElement))
                    {
                        var dateActuelle = DateTime.UtcNow;

                        foreach (var tauxElement in tauxDeChangeElement.EnumerateArray())
                        {
                            var deviseId = tauxElement.GetProperty("deviseId").GetInt32();
                            var tauxDeChange = tauxElement.GetProperty("tauxDeChange").GetDecimal();
                            var valideDe = tauxElement.TryGetProperty("valideDe", out var valideDeElement)
                                ? DateTime.Parse(valideDeElement.GetString() ?? dateActuelle.ToString())
                                : dateActuelle;

                            // Ne prendre que les taux valides (ValideDe <= DateActuelle)
                            if (valideDe <= dateActuelle)
                            {
                                if (!tauxTemporaires.ContainsKey(deviseId))
                                {
                                    tauxTemporaires[deviseId] = new List<TauxInfo>();
                                }

                                tauxTemporaires[deviseId].Add(new TauxInfo
                                {
                                    DeviseId = deviseId,
                                    TauxDeChange = tauxDeChange,
                                    ValideDe = valideDe
                                });
                            }
                        }
                    }

                    // Construire le dictionnaire final avec le taux le plus récent par devise (indexé par DeviseId)
                    _taux = new Dictionary<int, TauxInfo>();
                    foreach (var devise in _devises.Values)
                    {
                        if (tauxTemporaires.TryGetValue(devise.ID, out var tauxList) && tauxList.Any())
                        {
                            // Prendre le taux le plus récent (ValideDe <= DateActuelle, le plus élevé)
                            var tauxActuel = tauxList.OrderByDescending(t => t.ValideDe).First();
                            _taux[devise.ID] = tauxActuel; // Indexer par DeviseId
                        }
                    }

                    _lastLoadTime = DateTime.UtcNow;
                    _logger.LogInformation($"Taux de conversion chargés depuis {_jsonFilePath}. Nombre de devises: {_devises.Count}, Nombre de taux: {_taux.Count}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Erreur lors du chargement des taux de conversion depuis {_jsonFilePath}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Obtient le taux de conversion d'une devise source vers une devise cible (ex: FCFA)
        /// L'appelant fournit le CODE de la devise (EUR, USD, ...) et ce service le traduit en DeviseId
        /// pour aller chercher le taux le plus récent dans TauxDeChange.
        /// </summary>
        public async Task<decimal?> GetConversionRateAsync(string deviseSource, string deviseCible)
        {
            await LoadRatesIfNeededAsync();

            if (_devises == null || _taux == null)
            {
                _logger.LogError("Les taux de conversion n'ont pas pu être chargés");
                return null;
            }

            // On ne supporte pour l'instant que les conversions vers FCFA / XOF / XAF
            if (!string.Equals(deviseCible, "FCFA", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(deviseCible, "XOF", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(deviseCible, "XAF", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("Conversion non supportée: {DeviseSource} -> {DeviseCible}", deviseSource, deviseCible);
                return null;
            }

            // Vérifier que la devise existe (par code) et est active
            if (!_devises.TryGetValue(deviseSource, out var devise))
            {
                _logger.LogWarning("Devise source non trouvée: {DeviseSource}", deviseSource);
                return null;
            }

            if (!devise.Actif)
            {
                _logger.LogWarning("Devise source non active: {DeviseSource}", deviseSource);
                return null;
            }

            // Chercher le taux dans TauxDeChange via DeviseId
            if (_taux.TryGetValue(devise.ID, out var tauxInfo))
            {
                _logger.LogDebug(
                    "Taux de conversion trouvé pour Devise {Code} (DeviseId: {DeviseId}): {TauxDeChange} FCFA (valide depuis {ValideDe:yyyy-MM-dd})",
                    devise.Code,
                    devise.ID,
                    tauxInfo.TauxDeChange,
                    tauxInfo.ValideDe
                );
                return tauxInfo.TauxDeChange;
            }
            else
            {
                _logger.LogWarning("Aucun taux de change trouvé pour la devise {Code} (DeviseId: {DeviseId})", devise.Code, devise.ID);
                return null;
            }
        }

        /// <summary>
        /// Calcule la valeur en FCFA à partir d'une valeur dans une devise source
        /// Utilise le CODE de la devise pour trouver l'ID puis le taux dans TauxDeChange
        /// </summary>
        public async Task<decimal> CalculateValeurFCFAAsync(string devise, decimal valeurDevise)
        {
            var taux = await GetConversionRateAsync(devise, "FCFA");

            if (!taux.HasValue)
            {
                _logger.LogError("Taux de conversion non trouvé pour la devise: {Devise}", devise);
                throw new InvalidOperationException(
                    $"Impossible de récupérer le taux de conversion pour la devise '{devise}'. " +
                    "La devise n'est pas supportée, n'est pas active, ou aucun taux n'est disponible."
                );
            }

            var valeurFCFA = valeurDevise * taux.Value;
            _logger.LogDebug(
                "Calcul ValeurFCFA pour Devise {Devise}: {ValeurDevise} × {Taux} = {ValeurFCFA} FCFA",
                devise,
                valeurDevise,
                taux.Value,
                valeurFCFA
            );

            return valeurFCFA;
        }

        /// <summary>
        /// Classe interne pour représenter une devise
        /// Structure conforme à la réponse de l'endpoint GET /api/devises du microservice de taux
        /// </summary>
        private class DeviseInfo
        {
            public int ID { get; set; }
            public string Code { get; set; } = string.Empty;
            public string Nom { get; set; } = string.Empty;
            public DateTime ValideDe { get; set; }
            public bool Actif { get; set; }
        }

        /// <summary>
        /// Classe interne pour représenter un taux de change
        /// Structure conforme à la réponse de l'endpoint GET /api/taux-de-change du microservice de taux
        /// </summary>
        private class TauxInfo
        {
            public int DeviseId { get; set; }
            public decimal TauxDeChange { get; set; }
            public DateTime ValideDe { get; set; }
        }
    }
}
