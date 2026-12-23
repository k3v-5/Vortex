using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0146ParityTests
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
    public async Task TripDocumentCatalogLegacy_ValidatesFields_TransformsUppercase_And_IsolatesTenancy()
    {
        using var db = CreateInMemoryDbContext();
        var service = new IsoQualityDocumentService(db, Array.Empty<IIsoDocumentManagementPolicy>(), NullLogger<IsoQualityDocumentService>.Instance);
        var ct = CancellationToken.None;

        // 1. Validation: empty Codigo fails
        var emptyCodeReq = new SaveTripDocumentCatalogLegacyRequest(TenantAlpha, null, "", "Documento Desc", "OPERATOR");
        var emptyCodeRes = await service.SaveTripDocumentCatalogLegacyAsync(emptyCodeReq, ct);
        emptyCodeRes.IsSuccess.Should().BeFalse();
        emptyCodeRes.Error.Should().Be("El código del documento de viaje es requerido.");

        // 2. Validation: empty Descripcion fails
        var emptyDescReq = new SaveTripDocumentCatalogLegacyRequest(TenantAlpha, null, "DOC-01", "   ", "OPERATOR");
        var emptyDescRes = await service.SaveTripDocumentCatalogLegacyAsync(emptyDescReq, ct);
        emptyDescRes.IsSuccess.Should().BeFalse();
        emptyDescRes.Error.Should().Be("La descripción del documento de viaje es requerida.");

        // 3. Save valid item
        var validReq = new SaveTripDocumentCatalogLegacyRequest(TenantAlpha, null, "doc-permiso-sct", "Permiso SCT Carta Porte", "OPERATOR");
        var saveRes = await service.SaveTripDocumentCatalogLegacyAsync(validReq, ct);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Id.Should().BeGreaterThan(0);
        saveRes.Value.Codigo.Should().Be("DOC-PERMISO-SCT");
        saveRes.Value.Descripcion.Should().Be("PERMISO SCT CARTA PORTE");

        var itemId = saveRes.Value.Id;

        // 4. Tenancy isolation
        var crossTenantGet = await service.GetTripDocumentCatalogByIdLegacyAsync(TenantBeta, itemId, ct);
        crossTenantGet.IsSuccess.Should().BeFalse();

        // 5. Soft-delete
        var deleteRes = await service.DeleteTripDocumentCatalogLegacyAsync(TenantAlpha, itemId, "OPERATOR", ct);
        deleteRes.IsSuccess.Should().BeTrue();
        deleteRes.Value.Should().Be("Eliminado Correctamente");
    }

    [Fact]
    public async Task TrailerDollyLegacy_ValidatesEconomicNumber_SavesSpecs_And_SoftDeletes()
    {
        using var db = CreateInMemoryDbContext();
        var mockTenantContext = new Mock<ITenantContext>();
        mockTenantContext.Setup(c => c.CurrentCompanyId).Returns(TenantAlpha);
        mockTenantContext.Setup(c => c.CurrentUser).Returns("OPERATOR");

        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        var service = new TrailerMaintenanceService(db, mockTenantContext.Object, mockPolicyProvider.Object, NullLogger<TrailerMaintenanceService>.Instance);
        var ct = CancellationToken.None;

        // 1. Validation: empty NoEconomico fails
        var emptyReq = new SaveTrailerDollyLegacyRequest(TenantAlpha, null, "", "Utility", 1234, "2024", "Blanco", "Dolly", "2", "295/75R22.5", "295/75R22.5", 8, "77-AA-1B", "FAC-100", 250000m, "PED-999", "Neumatica", "Neumatica", 1, "OPERATOR");
        var emptyRes = await service.SaveTrailerDollyLegacyAsync(emptyReq, ct);
        emptyRes.IsSuccess.Should().BeFalse();
        emptyRes.Error.Should().Be("El número económico del dolly/remolque es requerido.");

        // 2. Save valid item
        var validReq = emptyReq with { NoEconomico = "dly-801" };
        var saveRes = await service.SaveTrailerDollyLegacyAsync(validReq, ct);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Id.Should().BeGreaterThan(0);
        saveRes.Value.NoEconomico.Should().Be("DLY-801");
        saveRes.Value.ValorFactura.Should().Be(250000m);

        var dollyId = saveRes.Value.Id;

        // 3. Multi-tenancy check
        var crossTenantGet = await service.GetTrailerDollyByIdLegacyAsync(TenantBeta, dollyId, ct);
        crossTenantGet.IsSuccess.Should().BeFalse();

        // 4. Soft-delete
        var deleteRes = await service.DeleteTrailerDollyLegacyAsync(TenantAlpha, dollyId, "OPERATOR", ct);
        deleteRes.IsSuccess.Should().BeTrue();
        deleteRes.Value.Should().Be("Eliminado Correctamente");
    }

    [Fact]
    public async Task UniformIssuanceLegacy_ValidatesEmployee_GeneratesFolio_And_CancelsOnDelete()
    {
        using var db = CreateInMemoryDbContext();
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        var service = new EmployeeUniformService(
            db,
            mockPolicyProvider.Object,
            NullLogger<EmployeeUniformService>.Instance,
            null!, null!, null!, null!, null!);
        var ct = CancellationToken.None;

        // 1. Validation: empty employee fails
        var emptyReq = new SaveUniformIssuanceLegacyRequest(TenantAlpha, null, "", 0, "", "", DateTime.UtcNow, "PeriodicaProgramada", "Patio Norte", "Entregado", 4, 1500m, "SIG-HASH", "ADMIN", "Dotacion semestral", "OPERATOR");
        var emptyRes = await service.SaveUniformIssuanceLegacyAsync(emptyReq, ct);
        emptyRes.IsSuccess.Should().BeFalse();
        emptyRes.Error.Should().Be("El colaborador es requerido para la dotación de uniformes.");

        // 2. Save valid record
        var validReq = emptyReq with { EmployeeId = 105, EmployeeNumber = "EMP-0105", EmployeeName = "Juan Perez Lopez" };
        var saveRes = await service.SaveUniformIssuanceLegacyAsync(validReq, ct);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Id.Should().BeGreaterThan(0);
        saveRes.Value.Folio.Should().StartWith("DOT-");
        saveRes.Value.EmployeeName.Should().Be("JUAN PEREZ LOPEZ");

        var orderId = saveRes.Value.Id;

        // 3. Get by ID
        var getRes = await service.GetUniformIssuanceByIdLegacyAsync(TenantAlpha, orderId, ct);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value.EmployeeId.Should().Be(105);

        // 4. Soft-delete
        var deleteRes = await service.DeleteUniformIssuanceLegacyAsync(TenantAlpha, orderId, "OPERATOR", ct);
        deleteRes.IsSuccess.Should().BeTrue();
        deleteRes.Value.Should().Be("Dotación de uniformes eliminada correctamente.");

        var deletedOrder = await db.Set<UniformIssuanceOrder>().IgnoreQueryFilters().FirstOrDefaultAsync(o => o.Id == orderId, ct);
        deletedOrder.Should().NotBeNull();
        deletedOrder!.IsDeleted.Should().BeTrue();
        deletedOrder.Status.Should().Be(UniformOrderStatus.Cancelado);
    }

    [Fact]
    public async Task CashFlowExpenseCategoryLegacy_ValidatesName_TransformsUppercase_And_SoftDeletes()
    {
        using var db = CreateInMemoryDbContext();
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        var mockTenantContext = new Mock<ITenantContext>();
        mockTenantContext.Setup(c => c.CurrentCompanyId).Returns(TenantAlpha);
        mockTenantContext.Setup(c => c.CurrentUser).Returns("OPERATOR");
        var mockPacService = new Mock<IPacTimbradoService>();

        var service = new TreasuryService(
            db,
            mockPolicyProvider.Object,
            mockTenantContext.Object,
            mockPacService.Object,
            NullLogger<TreasuryService>.Instance,
            new Mock<IValidator<CreateBankAccountRequest>>().Object,
            new Mock<IValidator<CreateBankMovementRequest>>().Object,
            new Mock<IValidator<ReconcileBankMovementRequest>>().Object,
            new Mock<IValidator<CreatePaymentComplementRequest>>().Object);
        var ct = CancellationToken.None;

        // 1. Validation: empty name fails
        var emptyReq = new SaveCashFlowExpenseCategoryLegacyRequest(TenantAlpha, null, "", "OPERATOR");
        var emptyRes = await service.SaveCashFlowExpenseCategoryLegacyAsync(emptyReq, ct);
        emptyRes.IsSuccess.Should().BeFalse();
        emptyRes.Error.Should().Be("El nombre del egreso es requerido.");

        // 2. Save valid record
        var validReq = new SaveCashFlowExpenseCategoryLegacyRequest(TenantAlpha, null, "Mantenimiento Preventivo Unidades", "OPERATOR");
        var saveRes = await service.SaveCashFlowExpenseCategoryLegacyAsync(validReq, ct);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Id.Should().BeGreaterThan(0);
        saveRes.Value.Nombre.Should().Be("MANTENIMIENTO PREVENTIVO UNIDADES");

        var categoryId = saveRes.Value.Id;

        // 3. Multi-tenancy check
        var crossTenantGet = await service.GetCashFlowExpenseCategoryByIdLegacyAsync(TenantBeta, categoryId, ct);
        crossTenantGet.IsSuccess.Should().BeFalse();

        // 4. Soft-delete
        var deleteRes = await service.DeleteCashFlowExpenseCategoryLegacyAsync(TenantAlpha, categoryId, "OPERATOR", ct);
        deleteRes.IsSuccess.Should().BeTrue();
        deleteRes.Value.Should().Be("Egreso eliminado correctamente.");
    }

    [Fact]
    public async Task CompanyLegacy_ValidatesRequiredFields_PreventsDuplicateRfc_And_SoftDeletes()
    {
        using var db = CreateInMemoryDbContext();
        var mockTenantContext = new Mock<ITenantContext>();
        mockTenantContext.Setup(c => c.CurrentCompanyId).Returns(TenantAlpha);
        mockTenantContext.Setup(c => c.CurrentUser).Returns("ADMIN");
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();

        var service = new FleetMasterService(
            db,
            mockPolicyProvider.Object,
            mockTenantContext.Object,
            NullLogger<FleetMasterService>.Instance,
            new Mock<IValidator<CreateUnitRequest>>().Object,
            new Mock<IValidator<UpdateUnitRequest>>().Object,
            new Mock<IValidator<CreateCompanyRequest>>().Object,
            new Mock<IValidator<UpdateCompanyRequest>>().Object);
        var ct = CancellationToken.None;

        // 1. Validation: empty RazonSocial fails
        var emptyNameReq = new SaveEnterpriseCompanyLegacyRequest(null, "EMP-01", "", "Vortex", "VOR900101XYZ", "ADMIN");
        var emptyNameRes = await service.SaveCompanyLegacyAsync(emptyNameReq, ct);
        emptyNameRes.IsSuccess.Should().BeFalse();
        emptyNameRes.Error.Should().Be("La razón social es requerida.");

        // 2. Validation: empty RFC fails
        var emptyRfcReq = new SaveEnterpriseCompanyLegacyRequest(null, "EMP-01", "Vortex Logistica SA", "Vortex", "", "ADMIN");
        var emptyRfcRes = await service.SaveCompanyLegacyAsync(emptyRfcReq, ct);
        emptyRfcRes.IsSuccess.Should().BeFalse();
        emptyRfcRes.Error.Should().Be("El RFC de la empresa es requerido.");

        // 3. Save valid company
        var validReq = new SaveEnterpriseCompanyLegacyRequest(null, "vtx-log", "Transportes Vortex SA de CV", "Vortex Logistics", "tvo850101ab1", "ADMIN");
        var saveRes = await service.SaveCompanyLegacyAsync(validReq, ct);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Id.Should().BeGreaterThan(0);
        saveRes.Value.Rfc.Should().Be("TVO850101AB1");
        saveRes.Value.RazonSocial.Should().Be("TRANSPORTES VORTEX SA DE CV");

        var compId = saveRes.Value.Id;

        // 4. Duplicate RFC check
        var duplicateReq = new SaveEnterpriseCompanyLegacyRequest(null, "vtx-dup", "Otra Empresa SA", "Otra", "TVO850101AB1", "ADMIN");
        var dupRes = await service.SaveCompanyLegacyAsync(duplicateReq, ct);
        dupRes.IsSuccess.Should().BeFalse();
        dupRes.Error.Should().Contain("ya se encuentra registrado");

        // 5. Soft-delete
        var deleteRes = await service.DeleteCompanyLegacyAsync(compId, "ADMIN", ct);
        deleteRes.IsSuccess.Should().BeTrue();
        deleteRes.Value.Should().Be("Empresa eliminada correctamente.");
    }
}
