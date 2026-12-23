using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01138TreasurySatAndVouchersTests
{
    private static (VortexDbContext db, TreasuryService treasuryService) CreateHarness()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"SubLotD01138Treas_{Guid.NewGuid()}")
            .Options;

        var db = new VortexDbContext(options);
        var tenantCtxMock = new Mock<ITenantContext>();
        tenantCtxMock.Setup(c => c.CurrentCompanyId).Returns(1);
        tenantCtxMock.Setup(c => c.CurrentUser).Returns("test_admin");
        var tenantCtx = tenantCtxMock.Object;

        var treasuryService = new TreasuryService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tenantCtx,
            Mock.Of<IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(),
            Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
            Mock.Of<IValidator<CreatePaymentComplementRequest>>()
        );

        return (db, treasuryService);
    }

    [Fact]
    public async Task SatAccountCatalog_ShouldSavePreventDuplicatesAndSearchByCodeOrName()
    {
        var (_, treasuryService) = CreateHarness();

        // 1. Alta de cuenta agrupadora SAT
        var create = await treasuryService.SaveSatAccountCatalogAsync(new SaveSatAccountCatalogLegacyRequest(
            0, 1, "ACTIVO", "CIRCULANTE", "102.01", "Bancos nacionales", 2, 102, 1, "ACTIVA", "contador"));
        create.IsSuccess.Should().BeTrue();
        create.Value.GroupingCode.Should().Be("102.01");

        // 2. Validar regla de unicidad de código agrupador
        var duplicate = await treasuryService.SaveSatAccountCatalogAsync(new SaveSatAccountCatalogLegacyRequest(
            0, 1, "ACTIVO", "CIRCULANTE", "102.01", "Duplicado", 2, 102, 1, "ACTIVA", "contador"));
        duplicate.IsSuccess.Should().BeFalse();
        duplicate.ErrorCode.Should().Be("DUPLICATE_CODE");

        // 3. Consultar con filtro parcial
        var search = await treasuryService.GetSatAccountCatalogAsync(1, "Bancos", "ACTIVA");
        search.IsSuccess.Should().BeTrue();
        search.Value.Should().HaveCount(1);
        search.Value[0].AccountName.Should().Be("Bancos nacionales");
    }

    [Fact]
    public async Task ExistingJournalVoucherCatalog_ShouldSearchConciliateAndManageCfdiDocuments()
    {
        var (db, treasuryService) = CreateHarness();

        var header = new ExistingJournalVoucherCatalogRecord
        {
            CompanyId = 1,
            JournalNumber = "EG-2026-0045",
            VoucherType = "EG",
            PeriodLabel = "31/10/2026",
            FiscalYear = 2026,
            PeriodNumber = 10,
            EntryNumber = 45,
            VoucherDateUtc = new DateTime(2026, 10, 15, 0, 0, 0, DateTimeKind.Utc),
            SourceModule = "CXP",
            ClientName = "AUTOTRANSPORTES DEL NOROESTE",
            ConciliationStatus = "Pendientes",
            CreatedBy = "seed"
        };
        db.ExistingJournalVoucherCatalogRecords.Add(header);
        await db.SaveChangesAsync();

        var detail = new ExistingJournalVoucherDetailCfdiRecord
        {
            CompanyId = 1,
            HeaderVoucherId = header.Id,
            ConsecutiveLine = 1,
            AccountNumber = "2101-001",
            AccountDescription = "PROVEEDORES NACIONALES",
            DebitAmount = 0m,
            CreditAmount = 11600.0000m,
            DetailStatus = "Pendientes",
            Reference = "FAC-9001",
            Description = "Pago de factura diesel",
            CreatedBy = "seed"
        };
        db.ExistingJournalVoucherDetailCfdiRecords.Add(detail);
        await db.SaveChangesAsync();

        // 1. Consulta filtrada por tipo y módulo origen
        var list = await treasuryService.GetExistingJournalVouchersAsync(1, null, "EG", null, "CXP", "Pendientes");
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(1);

        // 2. Conciliar y luego desconciliar encabezado
        var conc = await treasuryService.ConciliateExistingJournalVoucherAsync(
            new ConciliateExistingJournalVoucherLegacyRequest(1, header.Id, true, "auditor"));
        conc.IsSuccess.Should().BeTrue();
        conc.Value.ConciliationStatus.Should().Be("Conciliada");
        conc.Value.ConciliatedBy.Should().Be("auditor");

        var deconc = await treasuryService.ConciliateExistingJournalVoucherAsync(
            new ConciliateExistingJournalVoucherLegacyRequest(1, header.Id, false, "auditor"));
        deconc.IsSuccess.Should().BeTrue();
        deconc.Value.ConciliationStatus.Should().Be("Pendientes");

        // 3. Conciliar partida
        var concDet = await treasuryService.ConciliateExistingVoucherDetailAsync(
            new ConciliateExistingVoucherDetailLegacyRequest(1, detail.Id, header.Id, "auditor"));
        concDet.IsSuccess.Should().BeTrue();
        concDet.Value.DetailStatus.Should().Be("Conciliadas");

        // 4. Búsqueda sin filtros debe retornar lista vacía (paridad L97)
        var emptySearch = await treasuryService.SearchExistingVoucherCfdiDocumentsAsync(1);
        emptySearch.IsSuccess.Should().BeTrue();
        emptySearch.Value.Should().BeEmpty();

        // 5. Adjuntar documento CFDI, buscar por RFC y luego desvincular
        var attach = await treasuryService.AttachCfdiToExistingVoucherDetailAsync(
            new AttachCfdiToExistingVoucherDetailLegacyRequest(
                1, detail.Id, 777, "A1B2C3D4-0001-0002-0003-000000000777", "PRV850101ABC", "ENERGETICOS SA DE CV", "I", 11600.0000m, "auditor"));
        attach.IsSuccess.Should().BeTrue();
        attach.Value.LinkedVendorInvoiceId.Should().Be(777);

        var rfcSearch = await treasuryService.SearchExistingVoucherCfdiDocumentsAsync(1, "PRV850101");
        rfcSearch.IsSuccess.Should().BeTrue();
        rfcSearch.Value.Should().HaveCount(1);

        var detach = await treasuryService.RemoveCfdiFromExistingVoucherDetailAsync(
            new RemoveCfdiFromExistingVoucherDetailLegacyRequest(1, detail.Id, "auditor"));
        detach.IsSuccess.Should().BeTrue();
    }
}
