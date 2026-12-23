using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class VendorContraReceiptTests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<Vortex.Application.Tenancy.ITenantPolicyProvider> _policyProviderMock;
    private readonly Mock<Vortex.Application.Tenancy.ITenantContext> _tenantContextMock;
    private readonly IVendorContraReceiptService _service;

    public VendorContraReceiptTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"VendorContraReceiptTestsDb_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        _policyProviderMock = new Mock<Vortex.Application.Tenancy.ITenantPolicyProvider>();
        _policyProviderMock.Setup(p => p.GetPolicy<IVendorContraReceiptPolicy>(It.IsAny<int>()))
            .Returns(new DefaultVendorContraReceiptPolicy());

        _tenantContextMock = new Mock<Vortex.Application.Tenancy.ITenantContext>();
        _tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(1);

        _service = new VendorContraReceiptService(
            _dbContext,
            _policyProviderMock.Object,
            _tenantContextMock.Object,
            NullLogger<VendorContraReceiptService>.Instance
        );
    }

    [Fact]
    public async Task GetDashboardSummary_ReturnsValidKpis()
    {

        var cr = new VendorContraReceipt
        {
            Id = 1,
            CompanyId = 1,
            ContraReceiptFolio = "CR-TEST-001",
            VendorRfc = "KIM901012AB1",
            VendorBusinessName = "Kenworth Mexicana",
            ReceptionDateUtc = DateTime.UtcNow,
            ScheduledPaymentDateUtc = DateTime.UtcNow.AddDays(30),
            Status = ContraReceiptStatus.ApprovedForPayment,
            TotalAmount = 50000m,
            BalanceRemainingAmount = 50000m
        };
        _dbContext.VendorContraReceipts.Add(cr);
        await _dbContext.SaveChangesAsync();

        var result = await _service.GetDashboardSummaryAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TotalActiveContraReceipts.Should().Be(1);
        result.Value.TotalPayableBalanceAmount.Should().Be(50000m);
    }

    [Fact]
    public async Task GetContraReceipts_ReturnsPagedList()
    {

        var cr = new VendorContraReceipt
        {
            Id = 2,
            CompanyId = 1,
            ContraReceiptFolio = "CR-PAGED-001",
            VendorRfc = "DDR850612KL9",
            VendorBusinessName = "Distribuidora Diésel",
            ReceptionDateUtc = DateTime.UtcNow,
            ScheduledPaymentDateUtc = DateTime.UtcNow.AddDays(15),
            Status = ContraReceiptStatus.PendingReview,
            TotalAmount = 25000m,
            BalanceRemainingAmount = 25000m
        };
        _dbContext.VendorContraReceipts.Add(cr);
        await _dbContext.SaveChangesAsync();

        var result = await _service.GetContraReceiptsAsync(1, null, "CR-PAGED", 1, 10);

        result.Should().NotBeNull();
        result.Items.Should().HaveCount(1);
        result.Items.First().ContraReceiptFolio.Should().Be("CR-PAGED-001");
    }

    [Fact]
    public async Task CreateContraReceipt_WithValidInvoices_CalculatesTotalsAndAssociatesInvoices()
    {

        var dto = new CreateVendorContraReceiptDto(
            1,
            "CR-NEW-2026-001",
            10,
            "KIM901012AB1",
            "Kenworth Mexicana S.A. de C.V.",
            DateTime.UtcNow.AddDays(30),
            "MXN",
            1.0m,
            "PPD",
            "30 días",
            "Recepción refacciones",
            "Recepcionista A",
            new List<AddInvoiceItemToContraReceiptDto>
            {
                new AddInvoiceItemToContraReceiptDto(
                    1, "OC-100", "KW", "9910", "A1B2C3D4-E5F6-7890-ABCD-EF1234567890",
                    DateTime.UtcNow, DateTime.UtcNow.AddDays(30),
                    10000m, 1600m, 0m, 0m, "601-01-001", "Balatas"
                ),
                new AddInvoiceItemToContraReceiptDto(
                    1, "OC-100", "KW", "9911", "B2C3D4E5-F6A1-8901-BCDE-F12345678901",
                    DateTime.UtcNow, DateTime.UtcNow.AddDays(30),
                    20000m, 3200m, 0m, 0m, "601-01-001", "Filtros"
                )
            }
        );

        var result = await _service.CreateContraReceiptAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.ContraReceiptFolio.Should().Be("CR-NEW-2026-001");
        result.Value.SubtotalAmount.Should().Be(30000m);
        result.Value.VatTransferred16Amount.Should().Be(4800m);
        result.Value.TotalAmount.Should().Be(34800m);
        result.Value.BalanceRemainingAmount.Should().Be(34800m);
        result.Value.Invoices.Should().HaveCount(2);
        result.Value.Status.Should().Be(ContraReceiptStatus.PendingReview);
    }

    [Fact]
    public async Task CreateContraReceipt_DuplicateFolio_ReturnsFailure()
    {

        var cr = new VendorContraReceipt
        {
            Id = 3,
            CompanyId = 1,
            ContraReceiptFolio = "CR-DUPLICATE-01",
            VendorRfc = "KIM901012AB1",
            VendorBusinessName = "Kenworth Mexicana",
            TotalAmount = 10000m
        };
        _dbContext.VendorContraReceipts.Add(cr);
        await _dbContext.SaveChangesAsync();

        var dto = new CreateVendorContraReceiptDto(
            1, "CR-DUPLICATE-01", 10, "KIM901012AB1", "Kenworth", DateTime.UtcNow, "MXN", 1m, "PPD", "30d", "", "User",
            new List<AddInvoiceItemToContraReceiptDto>
            {
                new AddInvoiceItemToContraReceiptDto(null, null, "A", "1", "UUID-1", DateTime.UtcNow, DateTime.UtcNow, 1000m, 160m, 0m, 0m, "601", "Gasto")
            }
        );

        var result = await _service.CreateContraReceiptAsync(dto);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("Ya existe un contra-recibo con el folio");
    }

    [Fact]
    public async Task ApproveContraReceipt_UpdatesStatusAndGeneratesDiotEntry()
    {

        var cr = new VendorContraReceipt
        {
            Id = 4,
            CompanyId = 1,
            ContraReceiptFolio = "CR-APPROVE-01",
            VendorRfc = "KIM901012AB1",
            VendorBusinessName = "Kenworth Mexicana",
            ReceptionDateUtc = DateTime.UtcNow,
            ScheduledPaymentDateUtc = DateTime.UtcNow.AddDays(30),
            Status = ContraReceiptStatus.PendingReview,
            TotalAmount = 11600m,
            Invoices = new List<VendorContraReceiptInvoiceItem>
            {
                new VendorContraReceiptInvoiceItem
                {
                    Id = 10,
                    InvoiceSeries = "KW",
                    InvoiceFolio = "505",
                    SatUuid = "UUID-APPROVE-505",
                    Subtotal = 10000m,
                    VatAmount = 1600m,
                    TotalAmount = 11600m
                }
            }
        };
        _dbContext.VendorContraReceipts.Add(cr);
        await _dbContext.SaveChangesAsync();

        var result = await _service.ApproveContraReceiptAsync(4, 1, "supervisor.finanzas");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be(ContraReceiptStatus.ApprovedForPayment);
        result.Value.ApprovedBySupervisorName.Should().Be("supervisor.finanzas");

        var diot = await _dbContext.DiotTaxTransactionRecords.FirstOrDefaultAsync(d => d.SatUuid == "UUID-APPROVE-505");
        diot.Should().NotBeNull();
        diot!.BaseAmount16Vat.Should().Be(10000m);
        diot.PaidVat16Amount.Should().Be(1600m);
    }

    [Fact]
    public async Task CancelContraReceipt_ReleasesAssignedInvoices()
    {

        var taxInv = new VendorTaxInvoiceValidation
        {
            Id = 50,
            CompanyId = 1,
            SatUuid = "UUID-TO-RELEASE-01",
            Series = "KW",
            Folio = "999",
            IssuerRfc = "KIM901012AB1",
            IssuerBusinessName = "Kenworth",
            ReceiverRfc = "TNO950101AAA",
            Total = 11600m,
            IsAssignedToContraReceipt = true,
            AssignedContraReceiptId = 5
        };
        _dbContext.VendorTaxInvoiceValidations.Add(taxInv);

        var cr = new VendorContraReceipt
        {
            Id = 5,
            CompanyId = 1,
            ContraReceiptFolio = "CR-CANCEL-01",
            VendorRfc = "KIM901012AB1",
            VendorBusinessName = "Kenworth Mexicana",
            Status = ContraReceiptStatus.PendingReview,
            TotalAmount = 11600m,
            TotalPaidAmount = 0m,
            Invoices = new List<VendorContraReceiptInvoiceItem>
            {
                new VendorContraReceiptInvoiceItem
                {
                    Id = 20,
                    SatUuid = "UUID-TO-RELEASE-01",
                    InvoiceFolio = "999",
                    TotalAmount = 11600m
                }
            }
        };
        _dbContext.VendorContraReceipts.Add(cr);
        await _dbContext.SaveChangesAsync();

        var result = await _service.CancelContraReceiptAsync(5, 1, "gerente.cxp", "Factura duplicada por error");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be(ContraReceiptStatus.Cancelled);

        var updatedInvoice = await _dbContext.VendorTaxInvoiceValidations.FindAsync(50);
        updatedInvoice!.IsAssignedToContraReceipt.Should().BeFalse();
    }

    [Fact]
    public async Task RegisterTaxInvoice_WithEfosRfc_MarksAsBlacklisted()
    {

        var dto = new RegisterVendorTaxInvoiceDto(
            1,
            "EFOS-UUID-69B-TEST-000000000001",
            "EFO",
            "1001",
            DateTime.UtcNow,
            "EFO190101AB1",
            "Servicios Fantasma del Centro",
            "TNO950101AAA",
            "I",
            "MXN",
            1.0m,
            50000m,
            8000m,
            0m,
            0m,
            0m,
            58000m,
            "PPD",
            "99",
            "<cfdi:Comprobante />"
        );

        var result = await _service.CreateTaxInvoiceAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value!.IsEfosBlacklisted.Should().BeTrue();
        result.Value.EfosStatusDescription.Should().Contain("lista 69-B");
    }

    [Fact]
    public async Task GenerateDiotBatchFile_ValidPeriod_GeneratesSatPipeDelimitedFormat()
    {

        var currentYear = 2026;
        var currentMonth = 5;

        var diotRecord = new DiotTaxTransactionRecord
        {
            Id = 60,
            CompanyId = 1,
            FiscalYear = currentYear,
            FiscalMonth = currentMonth,
            BatchFolio = "DIOT-TEST-BATCH",
            OperationType = DiotVendorOperationType.GoodsAcquisition,
            VendorType = "04",
            VendorRfc = "KIM901012AB1",
            VendorBusinessName = "Kenworth Mexicana",
            CountryCode = "MEX",
            BaseAmount16Vat = 100000m,
            PaidVat16Amount = 16000m,
            BaseAmount8VatBorder = 0m,
            PaidVat8BorderAmount = 0m,
            BaseAmount0Vat = 0m,
            ExemptAmount = 0m,
            RetainedVatAmount = 0m,
            RetainedIsrAmount = 0m,
            TotalDisbursedPaymentAmount = 116000m
        };
        _dbContext.DiotTaxTransactionRecords.Add(diotRecord);
        await _dbContext.SaveChangesAsync();

        var dto = new GenerateDiotBatchFileDto(1, currentYear, currentMonth, "auditor.fiscal");

        var result = await _service.GenerateDiotBatchFileAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TotalRecordsCount.Should().Be(1);
        result.Value.TotalDisbursedAmount.Should().Be(116000m);
        result.Value.TotalVatPaid16.Should().Be(16000m);
        result.Value.OfficialTxtContent.Should().Contain("04|03|KIM901012AB1||Kenworth Mexicana|MEX|MEX|100000|0|0|0|0|0|0|0|0|0|0|");
    }
}
