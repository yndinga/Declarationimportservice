using System.Text.Json;
using System.Text.Json.Serialization;

namespace DeclarationImportationService.API.Json;

/// <summary>
/// Convertisseur JSON qui accepte les Guid sous forme de chaîne (avec ou sans tirets, espaces, etc.).
/// Évite l'erreur "The JSON value is not in a supported Guid format" avec Swagger ou certains clients.
/// </summary>
public sealed class FlexibleGuidConverter : JsonConverter<Guid>
{
    public override Guid Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
            throw new JsonException("Le champ GUID ne peut pas être null. Exemple : \"3878b6c8-bec8-4767-7c40-08de667c622d\"");

        if (reader.TokenType == JsonTokenType.String)
        {
            var s = reader.GetString()?.Trim();
            if (string.IsNullOrEmpty(s))
                throw new JsonException("Le champ GUID ne peut pas être vide. Exemple : \"3878b6c8-bec8-4767-7c40-08de667c622d\"");
            if (Guid.TryParse(s, out var guid))
                return guid;
            var raison = GetRaisonGuidInvalide(s);
            throw new JsonException($"La valeur '{s}' n'est pas un GUID valide : {raison} Exemple attendu : 3878b6c8-bec8-4767-7c40-08de667c622d");
        }

        if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt64(out var num))
        {
            throw new JsonException("Le champ attend un GUID (chaîne), pas un nombre. Exemple : \"3878b6c8-bec8-4767-7c40-08de667c622d\"");
        }

        throw new JsonException($"Type inattendu pour un GUID : {reader.TokenType}");
    }

    public override void Write(Utf8JsonWriter writer, Guid value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }

    /// <summary>
    /// Indique pourquoi la chaîne n'est pas un GUID valide (longueur, caractères, format).
    /// </summary>
    private static string GetRaisonGuidInvalide(string s)
    {
        if (string.IsNullOrEmpty(s)) return "chaîne vide.";

        var sansTirets = s.Replace("-", "", StringComparison.Ordinal).Replace("{", "", StringComparison.Ordinal).Replace("}", "", StringComparison.Ordinal);
        if (sansTirets.Length != 32)
            return $"longueur incorrecte (32 caractères hexadécimaux attendus, sans les tirets ; reçu : {sansTirets.Length}).";

        foreach (var c in sansTirets)
        {
            if (!char.IsAsciiHexDigit(c))
                return $"caractère invalide '{c}' (seuls 0-9 et A-F sont autorisés).";
        }

        return "format invalide (attendu : xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx).";
    }
}
