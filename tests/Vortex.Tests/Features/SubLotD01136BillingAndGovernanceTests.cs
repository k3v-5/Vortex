using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01136BillingAndGovernanceTests
{
    private static (VortexDbContext db, BillingAndCfdiService billingService, CorporateGovernanceService govService) CreateHarness()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"SubLotD01136BillGov_{Guid.NewGuid()}")
            .Options;

        var db = new VortexDbContext(options);
        var tenantCtxMock = new Mock<ITenantContext>();
        tenantCtxMock.Setup(c => c.CurrentCompanyId).Returns(1);
        tenantCtxMock.Setup(c => c.CurrentUser).Returns("test_admin");
        var tenantCtx = tenantCtxMock.Object;

        var billingService = new BillingAndCfdiService(
            db,
            NullLogger<BillingAndCfdiService>.Instance,
            Mock.Of<ITenantPolicyProvider>()
        );

        var govService = new CorporateGovernanceService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tenantCtx,
            NullLogger<CorporateGovernanceService>.Instance
        );

        return (db, billingService, govService);
    }

    [Fact]
    public async Task InvoiceCancellationV2_ShouldSupportRequestLinkingAndRecalculation()
    {
        var (_, billingService, _) = CreateHarness();

        // 1. Motivo 01 sin sustituta debe fallar
        var fail01 = await billingService.RequestInvoiceCancellationV2Async(new RequestInvoiceCancellationV2LegacyRequest(
            101, 1, "FAC-5001", "A", "UUID-5001", "01", null, null, null, 15000m, "Error", "admin"));
        fail01.IsSuccess.Should().BeFalse();
        fail01.Error.Should().Contain("sustituta");

        // 2. Solicitud exitosa con motivo 02
        var req02 = await billingService.RequestInvoiceCancellationV2Async(new RequestInvoiceCancellationV2LegacyRequest(
            102, 1, "FAC-5002", "A", "UUID-5002", "02", null, null, null, 18500m, "Cancelación directa", "admin"));
        req02.IsSuccess.Should().BeTrue();
        req02.Value.Status.Should().Be("CANCELADO");

        // 3. Solicitud exitosa con motivo 01 con UUID sustituta
        var req01 = await billingService.RequestInvoiceCancellationV2Async(new RequestInvoiceCancellationV2LegacyRequest(
            103, 1, "FAC-5003", "A", "UUID-5003", "01", 104, "FAC-5004", "UUID-5004-SUST", 22000m, "Sustitución", "admin"));
        req01.IsSuccess.Should().BeTrue();
        req01.Value.Status.Should().Be("EN_PROCESO_SUSTITUCION");

        // 4. Ligar pedidos a sustituta
        var link = await billingService.LinkOrdersToSubstituteInvoiceAsync(new LinkOrdersToSubstituteInvoiceLegacyRequest(
            1, 103, 104, "FAC-5004", "UUID-5004-SUST", "admin"));
        link.IsSuccess.Should().BeTrue();

        // 5. Recalcular importes de viaje
        var recalc = await billingService.RecalculateCancellationTripAmountsAsync(new RecalculateCancellationTripAmountsRequest(
            1, 103, "admin"));
        recalc.IsSuccess.Should().BeTrue();

        // 6. Consultar listado
        var list = await billingService.GetInvoiceCancellationV2ListAsync(1, "FAC-5003");
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(1);
        list.Value[0].Status.Should().Be("SUSTITUIDO");
    }

    [Fact]
    public async Task FileMetadataVault_ShouldUploadListAndDeleteCorrectly()
    {
        var (_, _, govService) = CreateHarness();

        // 1. Archivo con extensión no permitida debe fallar
        var failExt = await govService.UploadFileMetadataVaultAsync(new UploadFileMetadataVaultLegacyRequest(
            1, "malware.exe", "malware.exe", ".exe", "application/octet-stream", 1024, "HASH1", "/vault/malware.exe", "METADATA_SAT", null, "admin"));
        failExt.IsSuccess.Should().BeFalse();
        failExt.Error.Should().Contain("Formato");

        // 2. Subida exitosa de archivo ZIP
        var okZip = await govService.UploadFileMetadataVaultAsync(new UploadFileMetadataVaultLegacyRequest(
            1, "sat_metadata_2026.zip", "sat_metadata_2026.zip", ".zip", "application/zip", 204800, "SHA256_ZIP_ABC", "/vault/sat_metadata_2026.zip", "METADATA_SAT", "Paquete SAT", "admin"));
        okZip.IsSuccess.Should().BeTrue();
        okZip.Value.Status.Should().Be("ACTIVO");

        // 3. Listado por categoría
        var list = await govService.GetFileMetadataVaultListAsync(1, "METADATA_SAT");
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().ContainSingle(x => x.FileName == "sat_metadata_2026.zip");

        // 4. Eliminación lógica
        var del = await govService.DeleteFileMetadataVaultAsync(new DeleteFileMetadataVaultLegacyRequest(
            okZip.Value.Id, 1, "Archivo duplicado", "admin"));
        del.IsSuccess.Should().BeTrue();

        // 5. Verificar que ya no aparezca en activos
        var listAfter = await govService.GetFileMetadataVaultListAsync(1, "METADATA_SAT", "ACTIVO");
        listAfter.IsSuccess.Should().BeTrue();
        listAfter.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task CartaPorteCancellation_ShouldSupportCancellationAndRegeneration()
    {
        var (_, billingService, _) = CreateHarness();

        // 1. Cancelar Carta Porte
        var cancel = await billingService.RequestCartaPorteCancellationAsync(new RequestCartaPorteCancellationLegacyRequest(
            501, 1, "T-101", "Juan Perez", "FAC-901", "UUID-CP-501", "02", null, "Cancelación operativa", "admin"));
        cancel.IsSuccess.Should().BeTrue();
        cancel.Value.CancellationStatus.Should().Be("CANCELADO");

        // 2. Consultar listado
        var list = await billingService.GetCartaPorteCancellationsAsync(1, unitCode: "T-101");
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(1);

        // 3. Regenerar lote de cartas porte
        var regen = await billingService.RegenerateCartaPorteBatchAsync(new RegenerateCartaPorteBatchLegacyRequest(
            1, new List<int> { 501 }, "admin"));
        regen.IsSuccess.Should().BeTrue();
        regen.Value.Should().Be(1);

        // 4. Verificar estatus regenerado
        var listRegen = await billingService.GetCartaPorteCancellationsAsync(1, cartaPorteId: 501);
        listRegen.IsSuccess.Should().BeTrue();
        listRegen.Value[0].CancellationStatus.Should().Be("REGENERADO");
        listRegen.Value[0].RegeneratedCartaPorteId.Should().Be(1501);
    }
}
