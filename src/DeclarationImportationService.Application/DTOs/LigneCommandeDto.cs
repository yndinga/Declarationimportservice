using System;

namespace DeclarationImportationService.Application.DTOs
{
    public class LignesCommandeDto
    {
        public Guid ID { get; set; }
        public Guid CommandeId { get; set; }
        public int NoLigne { get; set; }
        public string PositionTarifaire { get; set; } = string.Empty;
        public string Designation { get; set; } = null!;
        public string Marque { get; set; } = null!;
        public string Colisage { get; set; } = null!;
        public decimal? MasseBrute { get; set; }
        public decimal? MasseNette { get; set; }
        public decimal? Volume { get; set; }
        public decimal? Quantite { get; set; }
        public decimal? PrixUnitaire { get; set; }
        public decimal? ValeurDevise { get; set; }
        public decimal? ValeurFCFA { get; set; }
        public string? UniteStatistique { get; set; }
        public string? PaysOrigine { get; set; }
    }
}
