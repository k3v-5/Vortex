using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Dtos;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0145ParityTests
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

    private static IsoQualityDocumentService CreateService(VortexDbContext db)
    {
        return new IsoQualityDocumentService(
            db,
            Array.Empty<IIsoDocumentManagementPolicy>(),
            NullLogger<IsoQualityDocumentService>.Instance);
    }

    [Fact]
    public async Task FinalDispositionLegacy_ValidatesName_TransformsUppercase_And_IsolatesTenancy()
    {
        using var db = CreateInMemoryDbContext();
        var service = CreateService(db);
        var ct = CancellationToken.None;

        // 1. Validation: empty name fails
        var emptyReq = new SaveIsoFinalDispositionLegacyRequest(TenantAlpha, null, "", "Destruccion", "OPERATOR");
        var emptyRes = await service.SaveFinalDispositionLegacyAsync(emptyReq, ct);
        emptyRes.IsSuccess.Should().BeFalse();
        emptyRes.Error.Should().Be("El nombre de la disposición final es requerido.");

        // 2. Save new item - validates uppercase normalization
        var validReq = new SaveIsoFinalDispositionLegacyRequest(TenantAlpha, null, "Destruccion autorizada", "Disposicion final segura", "OPERATOR");
        var saveRes = await service.SaveFinalDispositionLegacyAsync(validReq, ct);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Id.Should().BeGreaterThan(0);
        saveRes.Value.Nombre.Should().Be("DESTRUCCION AUTORIZADA");
        saveRes.Value.Descripcion.Should().Be("DISPOSICION FINAL SEGURA");

        var itemId = saveRes.Value.Id;

        // 3. Multi-tenancy isolation: TenantBeta cannot view or delete TenantAlpha's record
        var betaGetRes = await service.GetFinalDispositionByIdLegacyAsync(TenantBeta, itemId, ct);
        betaGetRes.IsSuccess.Should().BeFalse();

        var betaDeleteRes = await service.DeleteFinalDispositionLegacyAsync(TenantBeta, itemId, "OPERATOR", ct);
        betaDeleteRes.IsSuccess.Should().BeFalse();

        // 4. Soft-delete by TenantAlpha
        var deleteRes = await service.DeleteFinalDispositionLegacyAsync(TenantAlpha, itemId, "OPERATOR", ct);
        deleteRes.IsSuccess.Should().BeTrue();
        deleteRes.Value.Should().Be($"El registro <b>{itemId}</b> fue Eliminado!.");

        // 5. Query after delete fails
        var deletedGetRes = await service.GetFinalDispositionByIdLegacyAsync(TenantAlpha, itemId, ct);
        deletedGetRes.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task HierarchyLegacy_ValidatesName_TransformsUppercase_And_SupportsUpdate()
    {
        using var db = CreateInMemoryDbContext();
        var service = CreateService(db);
        var ct = CancellationToken.None;

        // 1. Validation: empty name fails
        var emptyReq = new SaveIsoHierarchyLegacyRequest(TenantAlpha, null, "N1", "", "Nivel 1 descripcion", "OPERATOR");
        var emptyRes = await service.SaveHierarchyLegacyAsync(emptyReq, ct);
        emptyRes.IsSuccess.Should().BeFalse();
        emptyRes.Error.Should().Be("El nombre del nivel jerárquico es requerido.");

        // 2. Save new item
        var validReq = new SaveIsoHierarchyLegacyRequest(TenantAlpha, null, "N1", "Manual de Calidad", "Manual SGC", "OPERATOR");
        var saveRes = await service.SaveHierarchyLegacyAsync(validReq, ct);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Id.Should().BeGreaterThan(0);
        saveRes.Value.Codigo.Should().Be("N1");
        saveRes.Value.Nombre.Should().Be("MANUAL DE CALIDAD");
        saveRes.Value.Descripcion.Should().Be("MANUAL SGC");

        var hierarchyId = saveRes.Value.Id;

        // 3. Update existing item
        var updateReq = new SaveIsoHierarchyLegacyRequest(TenantAlpha, hierarchyId, "N1-REV", "Manual Integral SGC", "Nueva Revision", "AUDITOR");
        var updateRes = await service.SaveHierarchyLegacyAsync(updateReq, ct);
        updateRes.IsSuccess.Should().BeTrue();
        updateRes.Value.Nombre.Should().Be("MANUAL INTEGRAL SGC");

        // 4. Delete and verify canonical message
        var deleteRes = await service.DeleteHierarchyLegacyAsync(TenantAlpha, hierarchyId, "AUDITOR", ct);
        deleteRes.IsSuccess.Should().BeTrue();
        deleteRes.Value.Should().Be($"El registro <b> {hierarchyId} </b> fue actualizado!.");
    }

    [Fact]
    public async Task UncontrolledCopyCatalogLegacy_ValidatesName_And_SoftDeletes()
    {
        using var db = CreateInMemoryDbContext();
        var service = CreateService(db);
        var ct = CancellationToken.None;

        // 1. Validation: empty name fails
        var emptyReq = new SaveIsoUncontrolledCopyCatalogLegacyRequest(TenantAlpha, null, "", "Copia fisica", "OPERATOR");
        var emptyRes = await service.SaveUncontrolledCopyCatalogLegacyAsync(emptyReq, ct);
        emptyRes.IsSuccess.Should().BeFalse();
        emptyRes.Error.Should().Be("El nombre del registro de control es requerido.");

        // 2. Save valid record
        var validReq = new SaveIsoUncontrolledCopyCatalogLegacyRequest(TenantAlpha, null, "Sello Rojo No Controlada", "Registro para copias en papel", "OPERATOR");
        var saveRes = await service.SaveUncontrolledCopyCatalogLegacyAsync(validReq, ct);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Nombre.Should().Be("SELLO ROJO NO CONTROLADA");

        var controlId = saveRes.Value.Id;

        // 3. Get by ID
        var getRes = await service.GetUncontrolledCopyCatalogByIdLegacyAsync(TenantAlpha, controlId, ct);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value.Nombre.Should().Be("SELLO ROJO NO CONTROLADA");

        // 4. Soft-delete
        var deleteRes = await service.DeleteUncontrolledCopyCatalogLegacyAsync(TenantAlpha, controlId, "OPERATOR", ct);
        deleteRes.IsSuccess.Should().BeTrue();
        deleteRes.Value.Should().Be($"El registro <b> {controlId} </b> fue actualizado!.");
    }

    [Fact]
    public async Task RetentionTimeLegacy_ValidatesName_And_SoftDeletes()
    {
        using var db = CreateInMemoryDbContext();
        var service = CreateService(db);
        var ct = CancellationToken.None;

        // 1. Validation: empty name fails
        var emptyReq = new SaveIsoRetentionTimeLegacyRequest(TenantAlpha, null, "RET-01", "", "5 anos", "OPERATOR");
        var emptyRes = await service.SaveRetentionTimeLegacyAsync(emptyReq, ct);
        emptyRes.IsSuccess.Should().BeFalse();
        emptyRes.Error.Should().Be("El nombre del tiempo de retención es requerido.");

        // 2. Save valid record
        var validReq = new SaveIsoRetentionTimeLegacyRequest(TenantAlpha, null, "RET-01", "5 Anos Archivo Pasivo", "5 anos en bodega", "OPERATOR");
        var saveRes = await service.SaveRetentionTimeLegacyAsync(validReq, ct);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Nombre.Should().Be("5 ANOS ARCHIVO PASIVO");

        var policyId = saveRes.Value.Id;

        // 3. Delete
        var deleteRes = await service.DeleteRetentionTimeLegacyAsync(TenantAlpha, policyId, "OPERATOR", ct);
        deleteRes.IsSuccess.Should().BeTrue();
        deleteRes.Value.Should().Be($"El registro <b> {policyId} </b> fue actualizado!.");
    }

    [Fact]
    public async Task DocumentTypeLegacy_ValidatesName_TransformsUppercase_And_SoftDeletes()
    {
        using var db = CreateInMemoryDbContext();
        var service = CreateService(db);
        var ct = CancellationToken.None;

        // 1. Validation: empty name fails
        var emptyReq = new SaveIsoDocumentTypeLegacyRequest(TenantAlpha, null, "PRC", "", "Procedimiento", "OPERATOR");
        var emptyRes = await service.SaveDocumentTypeLegacyAsync(emptyReq, ct);
        emptyRes.IsSuccess.Should().BeFalse();
        emptyRes.Error.Should().Be("El nombre del tipo de documento es requerido.");

        // 2. Save valid record
        var validReq = new SaveIsoDocumentTypeLegacyRequest(TenantAlpha, null, "PRC", "Procedimiento Operativo", "Procedimiento de operacion", "OPERATOR");
        var saveRes = await service.SaveDocumentTypeLegacyAsync(validReq, ct);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Nombre.Should().Be("PROCEDIMIENTO OPERATIVO");

        var typeId = saveRes.Value.Id;

        // 3. Multi-tenancy check
        var crossTenantGet = await service.GetDocumentTypeByIdLegacyAsync(TenantBeta, typeId, ct);
        crossTenantGet.IsSuccess.Should().BeFalse();

        // 4. Delete
        var deleteRes = await service.DeleteDocumentTypeLegacyAsync(TenantAlpha, typeId, "OPERATOR", ct);
        deleteRes.IsSuccess.Should().BeTrue();
        deleteRes.Value.Should().Be($"El registro <b> {typeId} </b> fue actualizado!.");
    }
}
