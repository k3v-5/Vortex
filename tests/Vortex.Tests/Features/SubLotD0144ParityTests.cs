using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0144ParityTests
{
    private const int TenantAlpha = 1;
    private const int TenantBeta = 2;

    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new VortexDbContext(options);
    }

    [Fact]
    public async Task DealerLegacy_ValidatesRfc_And_BlocksDeleteWhenTiedToAgreements()
    {
        using var db = CreateInMemoryDbContext();
        var mockTenantPolicy = new Mock<ITenantPolicyProvider>();
        var service = new FleetWarrantiesAndDealersService(db, mockTenantPolicy.Object, NullLogger<FleetWarrantiesAndDealersService>.Instance);

        // 1. Validates required RFC
        var emptyRfcReq = new SaveAuthorizedDealerLegacyRequest(
            TenantAlpha, null, "DLR-01", "Agencia Kenworth Norte SA", "Kenworth Norte", "", "KENWORTH", "NL", "Monterrey", "Av Carranza 100"
        );
        var rfcRequiredRes = await service.SaveDealerLegacyAsync(emptyRfcReq);
        rfcRequiredRes.IsSuccess.Should().BeFalse();
        rfcRequiredRes.Error.Should().Be("El RFC es requerido");

        // 2. Validates RFC length
        var invalidRfcReq = emptyRfcReq with { RFC = "INVALID_RFC_TOOLONG" };
        var rfcLengthRes = await service.SaveDealerLegacyAsync(invalidRfcReq);
        rfcLengthRes.IsSuccess.Should().BeFalse();
        rfcLengthRes.Error.Should().Be("El RFC no corresponde a una persona moral o física.");

        // 3. Save valid dealer
        var validReq = emptyRfcReq with { RFC = "AKN900101XYZ" };
        var saveRes = await service.SaveDealerLegacyAsync(validReq);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Id.Should().BeGreaterThan(0);
        saveRes.Value.BrandOem.Should().Be("KENWORTH");

        var dealerId = saveRes.Value.Id;

        // 4. Link an agreement to simulate tied dealer
        db.DealerServiceAgreements.Add(new DealerServiceAgreement
        {
            CompanyId = TenantAlpha,
            DealerAgencyId = dealerId,
            AgreementFolio = "AGR-KW-01",
            BrandOem = "KENWORTH",
            Status = "ACTIVE"
        });
        await db.SaveChangesAsync();

        // 5. Delete should be blocked
        var deleteBlockedRes = await service.DeleteDealerLegacyAsync(TenantAlpha, dealerId, "OPERATOR");
        deleteBlockedRes.IsSuccess.Should().BeFalse();
        deleteBlockedRes.Error.Should().Be("No se puede eliminar un distribuidor que esta relacionado a un pedido");

        // 6. Remove agreement and verify soft-delete
        var agr = await db.DealerServiceAgreements.FirstAsync();
        agr.IsDeleted = true;
        await db.SaveChangesAsync();

        var deleteOkRes = await service.DeleteDealerLegacyAsync(TenantAlpha, dealerId, "OPERATOR");
        deleteOkRes.IsSuccess.Should().BeTrue();
        deleteOkRes.Value.Should().Be($"¡Distribuidor <b>{dealerId} eliminado </b> correctamente!");
    }

    [Fact]
    public async Task ModuleDocumentationLegacy_ValidatesReferenciaAndOrden_And_SavesAndDeletes()
    {
        using var db = CreateInMemoryDbContext();
        var mockTenantPolicy = new Mock<ITenantPolicyProvider>();
        var service = new SystemAdministrationService(db, mockTenantPolicy.Object);

        // 1. Validates required Referencia or Orden <= 0
        var invalidReq = new SaveTechnicalModuleDocLegacyRequest(
            TenantAlpha, null, "", "texto", null, null, "Contenido", 0
        );
        var invalidRes = await service.SaveModuleDocumentationLegacyAsync(invalidReq);
        invalidRes.IsSuccess.Should().BeFalse();
        invalidRes.Error.Should().Be("¡Error al agregar la sección!. Revise que este capturado un modulo y un número de orden");

        // 2. Saves valid module documentation section
        var validReq = new SaveTechnicalModuleDocLegacyRequest(
            TenantAlpha, null, "abcUnidades.aspx", "texto", "diagrama.png", "/docs/img", "Documentación del catálogo de unidades", 1
        );
        var saveRes = await service.SaveModuleDocumentationLegacyAsync(validReq);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Id.Should().BeGreaterThan(0);
        saveRes.Value.Referencia.Should().Be("abcUnidades.aspx");

        var docId = saveRes.Value.Id;

        // 3. Soft deletes returning legacy message
        var deleteRes = await service.DeleteModuleDocumentationLegacyAsync(TenantAlpha, docId, "TESTER");
        deleteRes.IsSuccess.Should().BeTrue();
        deleteRes.Value.Should().Be(" ¡Sección Eliminada!.");

        var deletedEntity = await db.TechnicalModuleDocumentations.IgnoreQueryFilters().FirstOrDefaultAsync(d => d.Id == docId);
        deletedEntity.Should().NotBeNull();
        deletedEntity!.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public async Task CustomerDocumentLegacy_SavesPpeAndDamageFlags_And_Deletes()
    {
        using var db = CreateInMemoryDbContext();
        var mockTenantPolicy = new Mock<ITenantPolicyProvider>();
        var mockTenantContext = new Mock<ITenantContext>();
        mockTenantContext.Setup(t => t.CurrentCompanyId).Returns(TenantAlpha);

        var service = new CustomerAgreementService(
            db,
            mockTenantPolicy.Object,
            mockTenantContext.Object,
            NullLogger<CustomerAgreementService>.Instance,
            null!, null!, null!, null!, null!, null!, null!
        );

        // 1. Validation of required fields
        var emptyCodeReq = new SaveCustomerDocumentLegacyRequest(TenantAlpha, null, "", "Documento sin código", false, false);
        var emptyCodeRes = await service.SaveCustomerDocumentLegacyAsync(emptyCodeReq);
        emptyCodeRes.IsSuccess.Should().BeFalse();
        emptyCodeRes.Error.Should().Be("El código del documento es requerido.");

        // 2. Save valid customer required document
        var validReq = new SaveCustomerDocumentLegacyRequest(TenantAlpha, null, "DOC-PPE-01", "Equipo de Protección Obligatorio", true, true, 2);
        var saveRes = await service.SaveCustomerDocumentLegacyAsync(validReq);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.PPE.Should().BeTrue();
        saveRes.Value.GenerateDamage.Should().BeTrue();

        var docId = saveRes.Value.Id;

        // 3. Retrieve by ID
        var getRes = await service.GetCustomerDocumentByIdLegacyAsync(TenantAlpha, docId);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value.Codigo.Should().Be("DOC-PPE-01");

        // 4. Delete
        var deleteRes = await service.DeleteCustomerDocumentLegacyAsync(TenantAlpha, docId, "OPERATOR");
        deleteRes.IsSuccess.Should().BeTrue();
        deleteRes.Value.Should().Be("Eliminado Correctamente");
    }

    [Fact]
    public async Task IsoQualityDocumentLegacy_PersistsAndSoftDeletes()
    {
        using var db = CreateInMemoryDbContext();
        var service = new IsoQualityDocumentService(db, Enumerable.Empty<IIsoDocumentManagementPolicy>(), NullLogger<IsoQualityDocumentService>.Instance);

        var validReq = new SaveIsoDocumentLegacyRequest(
            TenantAlpha, null, "ISO-SGC-001", "Control de Calidad en Patio", "Nivel 2 - Procedimiento",
            1, "Procedimiento Operativo", 10, "Calidad", "Ing. Pérez", "Ing. López", "Dir. General", 1, DateTime.UtcNow
        );

        var saveRes = await service.SaveIsoDocumentLegacyAsync(validReq);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Id.Should().BeGreaterThan(0);
        saveRes.Value.DocumentCode.Should().Be("ISO-SGC-001");

        var docId = saveRes.Value.Id;

        var deleteRes = await service.DeleteIsoDocumentLegacyAsync(TenantAlpha, docId, "AUDITOR");
        deleteRes.IsSuccess.Should().BeTrue();
        deleteRes.Value.Should().Be($"El registro {docId} fue eliminado correctamente.");
    }

    [Fact]
    public async Task IsoArchiveLocationLegacy_PersistsAndFormatsMessagesCorrectly()
    {
        using var db = CreateInMemoryDbContext();
        var service = new IsoQualityDocumentService(db, Enumerable.Empty<IIsoDocumentManagementPolicy>(), NullLogger<IsoQualityDocumentService>.Instance);

        // 1. Validation
        var emptyReq = new SaveIsoArchiveLocationLegacyRequest(TenantAlpha, null, "", "Sin nombre");
        var emptyRes = await service.SaveArchiveLocationLegacyAsync(emptyReq);
        emptyRes.IsSuccess.Should().BeFalse();
        emptyRes.Error.Should().Be("El nombre de la ubicación de archivo es requerido.");

        // 2. Save location
        var validReq = new SaveIsoArchiveLocationLegacyRequest(TenantAlpha, null, "Bóveda Central Archivo Muerto", "Gaveta 4 Estante 2");
        var saveRes = await service.SaveArchiveLocationLegacyAsync(validReq);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.LocationName.Should().Be("BÓVEDA CENTRAL ARCHIVO MUERTO");

        var locId = saveRes.Value.Id;

        // 3. Delete location
        var deleteRes = await service.DeleteArchiveLocationLegacyAsync(TenantAlpha, locId, "AUDITOR");
        deleteRes.IsSuccess.Should().BeTrue();
        deleteRes.Value.Should().Be($"El registro <b>{locId}</b> fue Eliminado!.");
    }
}
