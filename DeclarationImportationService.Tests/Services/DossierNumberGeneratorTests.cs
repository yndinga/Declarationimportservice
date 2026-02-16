using DeclarationImportationService.Domain.Models;
using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Utilities;
using Moq;
using System;
using System.Threading.Tasks;
using Xunit;
using DeclarationImportationService.Domain.Entities;
using DeclarationImportationService.Application.Services;

namespace DeclarationImportationService.Tests.Services
{
    public class DossierNumberGeneratorTests
    {
        private readonly Mock<IDossierRepository> _mockDossierRepository;
        private readonly DossierNumberGenerator _dossierNumberGenerator;

        public DossierNumberGeneratorTests()
        {
            _mockDossierRepository = new Mock<IDossierRepository>();
            _dossierNumberGenerator = new DossierNumberGenerator(_mockDossierRepository.Object);
        }

        [Fact]
        public async Task GenerateDossierNumber_WhenNoExistingDossier_ShouldReturnFirstNumber()
        {
            // Arrange
            _mockDossierRepository.Setup(repo => repo.GetLastDossierAsync())
                .ReturnsAsync((Dossier?)null);

            // Act
            var result = await _dossierNumberGenerator.GenerateDossierNumber(Module.MA);

            // Assert
            Assert.Equal("DI-000001-MA", result);
        }

        [Fact]
        public async Task GenerateDossierNumber_WhenExistingDossier_ShouldIncrementNumber()
        {
            // Arrange
            var existingDossier = new Dossier
            {
                Numero = "DI-000001-MA",
                Module = Module.MA,
                Transitaire = "Test Transitaire",
                Importateur = "Test Importateur",
                Exportateur = "Test Exportateur",
                Departement = "Test Departement"
            };

            _mockDossierRepository.Setup(repo => repo.GetLastDossierAsync())
                .ReturnsAsync(existingDossier);

            // Act
            var result = await _dossierNumberGenerator.GenerateDossierNumber(Module.MA);

            // Assert
            Assert.Equal("DI-000002-MA", result);
        }

        [Theory]
        [InlineData(Module.MA, "MA")]
        [InlineData(Module.NO, "NO")]
        [InlineData(Module.TR, "TR")]
        public async Task GenerateDossierNumber_ShouldUseCorrectSuffix(Module module, string expectedSuffix)
        {
            // Arrange
            var existingDossier = new Dossier
            {
                Numero = $"DI-000001-{expectedSuffix}",
                Module = module,
                Transitaire = "Test Transitaire",
                Importateur = "Test Importateur",
                Exportateur = "Test Exportateur",
                Departement = "Test Departement"
            };

            _mockDossierRepository.Setup(repo => repo.GetLastDossierAsync())
                .ReturnsAsync(existingDossier);

            // Act
            var result = await _dossierNumberGenerator.GenerateDossierNumber(module);

            // Assert
            Assert.EndsWith(expectedSuffix, result);
        }
    }
} 