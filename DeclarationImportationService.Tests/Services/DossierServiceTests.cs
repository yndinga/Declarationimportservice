using System;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using DeclarationImportationService.Application.DTOs;
using DeclarationImportationService.Application.Services;
using DeclarationImportationService.Application.Commands;
using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Utilities;
using MediatR;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace DeclarationImportationService.Tests.Services
{
    public class DossierServiceTests
    {
        [Fact]
        public async Task CreateDossierAsync_ShouldReturnCreatedDossierDto()
        {
            // Arrange
            var mockRepo = new Mock<IDossierRepository>();
            var mockMapper = new Mock<IMapper>();
            var mockNumberGenerator = new Mock<DossierNumberGenerator>(mockRepo.Object);
            var mockLogger = new Mock<ILogger<DossierService>>();
            var mockMediator = new Mock<IMediator>();

            var createDto = new CreateDossierDto
            {
                Transitaire = Guid.NewGuid(),
                ImportateurNom = "Importateur Test",
                ImportateurAdresse = "Adresse Test",
                ImportateurPays = "Pays Test",
                ExportateurNom = "Exportateur Test",
                ExportateurAdresse = "Adresse Exportateur",
                ExportateurPays = "Pays Exportateur",
                Departement = "Département Test",
                Module = "IMPORT"
            };

            var command = new CreateDossierCommand
            {
                Transitaire = createDto.Transitaire,
                ImportateurNom = createDto.ImportateurNom,
                ImportateurAdresse = createDto.ImportateurAdresse,
                ImportateurPays = createDto.ImportateurPays,
                ExportateurNom = createDto.ExportateurNom,
                ExportateurAdresse = createDto.ExportateurAdresse,
                ExportateurPays = createDto.ExportateurPays,
                Departement = createDto.Departement,
                Module = createDto.Module,
                Etat = 42
            };

            var dossierId = Guid.NewGuid();
            var expectedDossier = new DossierDto
            {
                ID = dossierId,
                Transitaire = createDto.Transitaire,
                ImportateurNom = createDto.ImportateurNom,
                ImportateurAdresse = createDto.ImportateurAdresse,
                ImportateurPays = createDto.ImportateurPays,
                ExportateurNom = createDto.ExportateurNom,
                ExportateurAdresse = createDto.ExportateurAdresse,
                ExportateurPays = createDto.ExportateurPays,
                Departement = createDto.Departement,
                Module = createDto.Module,
                Etat = 42
            };

            mockMapper.Setup(m => m.Map<CreateDossierCommand>(It.IsAny<CreateDossierDto>())).Returns(command);
            mockMediator.Setup(m => m.Send(It.IsAny<CreateDossierCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(dossierId);
            mockMediator.Setup(m => m.Send(It.IsAny<GetDossierByIdQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(expectedDossier);

            var service = new DossierService(
                mockRepo.Object,
                mockMapper.Object,
                mockNumberGenerator.Object,
                mockLogger.Object,
                mockMediator.Object
            );

            // Act
            var result = await service.CreateDossierAsync(createDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedDossier.ID, result.ID);
            Assert.Equal(expectedDossier.Transitaire, result.Transitaire);
            Assert.Equal(expectedDossier.ImportateurNom, result.ImportateurNom);
            Assert.Equal(expectedDossier.Module, result.Module);
            mockMediator.Verify(m => m.Send(It.IsAny<CreateDossierCommand>(), It.IsAny<CancellationToken>()), Times.Once);
            mockMediator.Verify(m => m.Send(It.IsAny<GetDossierByIdQuery>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CreateDossierAsync_ShouldThrowArgumentException_WhenImportateurNomIsMissing()
        {
            // Arrange
            var mockRepo = new Mock<IDossierRepository>();
            var mockMapper = new Mock<IMapper>();
            var mockNumberGenerator = new Mock<DossierNumberGenerator>(mockRepo.Object);
            var mockLogger = new Mock<ILogger<DossierService>>();
            var mockMediator = new Mock<IMediator>();

            var createDto = new CreateDossierDto
            {
                Transitaire = Guid.NewGuid(),
                ImportateurNom = "", // Champ obligatoire vide
                ImportateurAdresse = "Adresse Test",
                ImportateurPays = "Pays Test",
                ExportateurNom = "Exportateur Test",
                ExportateurAdresse = "Adresse Exportateur",
                ExportateurPays = "Pays Exportateur",
                Departement = "Département Test",
                Module = "IMPORT"
            };

            var service = new DossierService(
                mockRepo.Object,
                mockMapper.Object,
                mockNumberGenerator.Object,
                mockLogger.Object,
                mockMediator.Object
            );

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateDossierAsync(createDto));
            Assert.Contains("ImportateurNom", ex.Message);
            mockMediator.Verify(m => m.Send(It.IsAny<CreateDossierCommand>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
} 