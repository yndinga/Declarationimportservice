using FluentValidation;
using DeclarationImportationService.Application.Commands;

namespace DeclarationImportationService.Application.Validators
{
    public class CreateCommandeCommandValidator : AbstractValidator<CreateCommandeCommand>
    {
        public CreateCommandeCommandValidator()
        {
            RuleFor(x => x.DossierId)
                .NotEmpty().WithMessage("L'ID du dossier est requis");

            RuleFor(x => x.NoFacture)
                .NotEmpty().WithMessage("Le numéro de facture est requis")
                .MaximumLength(50).WithMessage("Le numéro de facture ne peut pas dépasser 50 caractères");

            RuleFor(x => x.Intitule)
                .NotEmpty().WithMessage("L'intitulé est requis")
                .MaximumLength(200).WithMessage("L'intitulé ne peut pas dépasser 200 caractères");

            RuleFor(x => x.Incoterm)
                .NotEmpty().WithMessage("L'Incoterm est requis");

            RuleFor(x => x.Devise)
                .NotEmpty().WithMessage("La devise est requise");

            RuleFor(x => x.PaysProvenance)
                .NotEmpty().WithMessage("Le pays de provenance est requis");

            RuleFor(x => x.PaysDebarquement)
                .NotEmpty().WithMessage("Le pays de débarquement est requis");

            RuleFor(x => x.PaysDestination)
                .NotEmpty().WithMessage("Le pays de destination est requis");

            RuleFor(x => x.DestinationFinale)
                .NotEmpty().WithMessage("La destination finale est requise")
                .MaximumLength(250).WithMessage("La destination finale ne peut pas dépasser 250 caractères");

            RuleFor(x => x.RelationsFournisseur)
                .NotEmpty().WithMessage("Les relations fournisseur sont requises");

            RuleFor(x => x.BureauDouane)
                .NotEmpty().WithMessage("Le bureau de douanes est requis");

            RuleFor(x => x.MotifTransaction)
                .NotEmpty().WithMessage("Le motif de transaction est requis")
                .MaximumLength(250).WithMessage("Le motif de transaction ne peut pas dépasser 250 caractères");

            RuleFor(x => x.ModalitesPaiement)
                .MaximumLength(250).WithMessage("Les modalités de paiement ne peuvent pas dépasser 250 caractères");

            RuleFor(x => x.EcheanceTransfert)
                .NotEmpty().WithMessage("L'échéance de transfert est requise")
                .MaximumLength(250).WithMessage("L'échéance de transfert ne peut pas dépasser 250 caractères");

            // Validation des montants
            When(x => x.FretDevise.HasValue, () =>
            {
                RuleFor(x => x.FretDevise)
                    .GreaterThan(0).WithMessage("Le fret en devise doit être supérieur à 0");
            });

            When(x => x.AssuranceDevise.HasValue, () =>
            {
                RuleFor(x => x.AssuranceDevise)
                    .GreaterThan(0).WithMessage("L'assurance en devise doit être supérieure à 0");
            });

            When(x => x.AutresChargesDevise.HasValue, () =>
            {
                RuleFor(x => x.AutresChargesDevise)
                    .GreaterThan(0).WithMessage("Les autres charges en devise doivent être supérieures à 0");
            });

            // Validation des informations de transport
            When(x => !string.IsNullOrEmpty(x.PortEmbarquement), () =>
            {
                RuleFor(x => x.PortDebarquement)
                    .NotEmpty().WithMessage("Le port de débarquement est requis pour un transport maritime");
            });

            When(x => !string.IsNullOrEmpty(x.AeroportEmbarquement), () =>
            {
                RuleFor(x => x.AeroportDebarquement)
                    .NotEmpty().WithMessage("L'aéroport de débarquement est requis pour un transport aérien");
            });

            When(x => !string.IsNullOrEmpty(x.RouteNationale), () =>
            {
                RuleFor(x => x.RouteNationale)
                    .NotEmpty().WithMessage("La route nationale est requise pour un transport routier");
            });

            When(x => !string.IsNullOrEmpty(x.FleuveEmbarquement), () =>
            {
                RuleFor(x => x.FleuveDebarquement)
                    .NotEmpty().WithMessage("Le fleuve de débarquement est requis pour un transport fluvial");
            });
        }
    }
} 
