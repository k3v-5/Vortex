using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using Vortex.Application.Features.VendorAccountsPayable.Dtos;
using Vortex.Application.Features.VendorAccountsPayable.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class VendorAccountsPayableTests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantPolicyProvider> _tenantPolicyProviderMock;
    private readonly VendorAccountsPayableService _service;

    public VendorAccountsPayableTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"Vortex_VendorAccountsPayableTests_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        _tenantPolicyProviderMock = new Mock<ITenantPolicyProvider>();
        _tenantPolicyProviderMock
            .Setup(p => p.GetPolicy<IVendorAccountsPayablePolicy>(1))
            .Returns(new DefaultVendorAccountsPayablePolicy());
        _tenantPolicyProviderMock
            .Setup(p => p.GetPolicy<IVendorAccountsPayablePolicy>(2))
            .Returns(new StrictProfileVendorAccountsPayablePolicy());

        _service = new VendorAccountsPayableService(
            _dbContext,
            _tenantPolicyProviderMock.Object,
            NullLogger<VendorAccountsPayableService>.Instance);
    }

    [Fact]
    public void DefaultVendorAccountsPayablePolicy_ValidatesStandardInvoice()
    {

        var policy = new DefaultVendorAccountsPayablePolicy();
        var invoice = new VendorFiscalInvoice
        {
            CompanyId = 1,
            VendorRfc = "CPE010101XYZ",
            FiscalUuid = Guid.NewGuid().ToString(),
            TotalAmount = 25000m,
            SatStatus = SatValidationStatus.ValidActive
        };

        var result = policy.ValidateVendorInvoiceForAcceptance(invoice);

        result.IsAcceptable.Should().BeTrue();
        result.ValidationErrors.Should().BeEmpty();
    }

    [Fact]
    public void StrictProfileVendorAccountsPayablePolicy_EnforcesDualApprovalOver30k()
    {

        var policy = new StrictProfileVendorAccountsPayablePolicy();
        var invoice = new VendorFiscalInvoice
        {
            CompanyId = 2,
            Folio = "FAC-DIESEL-001",
            PendingBalance = 45000m,
            SatStatus = SatValidationStatus.ValidActive
        };

        var result = policy.ValidatePaymentAuthorization(invoice, 35000m);

        result.IsAllowed.Should().BeTrue();
        result.RequiresDualApproval.Should().BeTrue();
        result.ApprovalReason.Should().Contain("AUTORIZACION_DUAL_CXP_MAYOR_30K");
    }

    [Fact]
    public void StrictProfileVendorAccountsPayablePolicy_BlocksEfosBlacklistedVendor()
    {

        var policy = new StrictProfileVendorAccountsPayablePolicy();
        var invoice = new VendorFiscalInvoice
        {
            CompanyId = 2,
            VendorRfc = "BAD990101EF0",
            FiscalUuid = Guid.NewGuid().ToString(),
            TotalAmount = 15000m,
            SatStatus = SatValidationStatus.ListedInEfosArt69B
        };

        var result = policy.ValidateVendorInvoiceForAcceptance(invoice);

        result.IsAcceptable.Should().BeFalse();
        result.ValidationErrors.Should().Contain(e => e.Contains("EFOS (Art. 69-B CFF)"));
    }

    [Fact]
    public void StrictProfileVendorAccountsPayablePolicy_RejectsNeteoWithoutSignedAgreement()
    {

        var policy = new StrictProfileVendorAccountsPayablePolicy();
        var customerInvoice = new FreightInvoice
        {
            TotalAmount = 50000m,
            Folio = "F-2026-001"
        };
        var vendorInvoice = new VendorFiscalInvoice
        {
            TotalAmount = 40000m,
            PendingBalance = 40000m,
            Folio = "PROV-881"
        };

        var result = policy.ValidateNeteoApplication(customerInvoice, vendorInvoice, 20000m, agreementReference: "");

        result.IsAllowed.Should().BeFalse();
        result.RejectionReason.Should().Contain("convenio formal de compensación");
    }

    [Fact]
    public async Task CreateVendorInvoiceAsync_CalculatesBalancesAndSecurityHash()
    {

        var cmd = new CreateVendorInvoiceCommand(
            CompanyId: 1,
            Folio: "INV-9901",
            Serie: "A",
            VendorId: 10,
            VendorName: "Refacciones y Llantas Monterrey S.A.",
            VendorRfc: "RLM850101ABC",
            FiscalUuid: "A1B2C3D4-E5F6-7890-ABCD-1234567890AB",
            InvoiceDateUtc: DateTime.UtcNow,
            DueDateUtc: DateTime.UtcNow.AddDays(30),
            Currency: "MXN",
            ExchangeRate: 1.0m,
            ExpenseCategory: "Refacciones",
            PaymentMethodSat: "PPD",
            PaymentFormSat: "03",
            VatRetentionAmount: 0m,
            IsrRetentionAmount: 0m,
            Items: new List<CreateVendorInvoiceItemCommand>
            {
                new("25172500", "H87", "Neumático 295/80R22.5 Dirección", 2m, 5000m, 0.16m, null),
                new("25172501", "H87", "Filtro de Aceite Sintético Heavy Duty", 4m, 500m, 0.16m, null)
            });

        var result = await _service.CreateVendorInvoiceAsync(cmd);

        result.IsSuccess.Should().BeTrue();
        result.Value.Invoice.Subtotal.Should().Be(12000m);
        result.Value.Invoice.VatAmount.Should().Be(1920m);
        result.Value.Invoice.TotalAmount.Should().Be(13920m);
        result.Value.Invoice.PendingBalance.Should().Be(13920m);
        result.Value.Invoice.SecurityHashSha256.Should().NotBeNullOrWhiteSpace();
        result.Value.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task ValidateSatStatusAsync_UpdatesSatValidationStatus()
    {

        var invoice = new VendorFiscalInvoice
        {
            CompanyId = 1,
            Folio = "INV-SAT-01",
            VendorRfc = "AAA010101AAA",
            FiscalUuid = Guid.NewGuid().ToString(),
            TotalAmount = 8000m,
            PendingBalance = 8000m,
            SatStatus = SatValidationStatus.Unverified
        };
        _dbContext.VendorFiscalInvoices.Add(invoice);
        await _dbContext.SaveChangesAsync();

        var result = await _service.ValidateSatStatusAsync(invoice.Id);

        result.IsSuccess.Should().BeTrue();
        result.Value.SatStatus.Should().Be(SatValidationStatus.ValidActive);
    }

    [Fact]
    public async Task AuthorizeVendorPaymentAsync_AuthorizesPaymentAndUpdatesStatus()
    {

        var invoice = new VendorFiscalInvoice
        {
            CompanyId = 1,
            Folio = "INV-AUTH-01",
            VendorRfc = "BBB010101BBB",
            FiscalUuid = Guid.NewGuid().ToString(),
            TotalAmount = 25000m,
            PendingBalance = 25000m,
            Status = VendorInvoiceStatus.Valid,
            SatStatus = SatValidationStatus.ValidActive
        };
        _dbContext.VendorFiscalInvoices.Add(invoice);
        await _dbContext.SaveChangesAsync();

        var cmd = new AuthorizeVendorPaymentCommand(
            VendorInvoiceId: invoice.Id,
            AmountToAuthorize: 25000m,
            AuthorizedByUser: "lic.tesoreria@vortex.mx",
            AuthorizationNotes: "Aprobado para dispersión bancaria Banorte");

        var result = await _service.AuthorizeVendorPaymentAsync(invoice.Id, cmd);

        result.IsSuccess.Should().BeTrue();
        result.Value.IsFullyAuthorized.Should().BeTrue();
        result.Value.AuthorizedByUser.Should().Be("lic.tesoreria@vortex.mx");

        var updated = await _dbContext.VendorFiscalInvoices.FindAsync(invoice.Id);
        updated!.Status.Should().Be(VendorInvoiceStatus.Authorized);
        updated.IsPaymentAuthorized.Should().BeTrue();
    }

    [Fact]
    public async Task ApplyNeteoAsync_AtomicallyDecrementsBalancesWithSha256Token()
    {

        var customerInvoice = new FreightInvoice
        {
            CompanyId = 1,
            CustomerId = 101,
            CustomerName = "Walmart México S. de R.L.",
            Folio = "FAC-WALMART-500",
            TotalAmount = 50000m,
            FiscalUuid = Guid.NewGuid().ToString(),
            Status = FreightInvoiceStatus.Stamped
        };
        _dbContext.FreightInvoices.Add(customerInvoice);

        var vendorInvoice = new VendorFiscalInvoice
        {
            CompanyId = 1,
            VendorId = 202,
            VendorName = "Combustibles del Norte S.A. de C.V.",
            Folio = "DIESEL-PROV-77",
            TotalAmount = 30000m,
            PendingBalance = 30000m,
            FiscalUuid = Guid.NewGuid().ToString(),
            Status = VendorInvoiceStatus.Valid
        };
        _dbContext.VendorFiscalInvoices.Add(vendorInvoice);
        await _dbContext.SaveChangesAsync();

        var cmd = new ApplyNeteoCommand(
            CompanyId: 1,
            CustomerFreightInvoiceId: customerInvoice.Id,
            VendorInvoiceId: vendorInvoice.Id,
            AmountToNeteo: 15000m,
            AgreementReference: "CONV-NETEO-2026-004",
            AppliedByUser: "auditor.fiscal@vortex.mx",
            Notes: "Compensación de fletes contra suministros de diésel");

        var result = await _service.ApplyNeteoAsync(cmd);

        result.IsSuccess.Should().BeTrue();
        result.Value.AmountNeteado.Should().Be(15000m);
        result.Value.CustomerRemainingBalance.Should().Be(35000m);
        result.Value.VendorRemainingBalance.Should().Be(15000m);
        result.Value.AuditTokenSha256.Should().NotBeNullOrWhiteSpace();

        var storedNeteos = await _dbContext.CustomerVendorNeteos.ToListAsync();
        storedNeteos.Should().HaveCount(1);
        storedNeteos[0].Folio.Should().StartWith("NETEO-");
    }

    [Fact]
    public async Task VendorAdvancePayments_CreateAndAuthorizeAdvanceFlow()
    {

        var createCmd = new CreateVendorAdvanceCommand(
            CompanyId: 1,
            VendorId: 305,
            VendorName: "Taller Mecánico Especializado El Águila",
            VendorRfc: "TME900101ZZZ",
            BankName: "BBVA Bancomer",
            AccountOrClabe: "012180001234567890",
            RequestedAmount: 20000m,
            Reason: "Anticipo para compra urgente de refacciones de motor Cummins ISX15",
            RequestedByUser: "jefe.taller@vortex.mx");

        var createResult = await _service.CreateAdvanceAsync(createCmd);

        createResult.IsSuccess.Should().BeTrue();
        createResult.Value.Status.Should().Be(VendorAdvanceStatus.Requested);
        createResult.Value.RemainingBalance.Should().Be(20000m);

        var authCmd = new AuthorizeVendorAdvanceCommand(
            AdvanceId: createResult.Value.Id,
            AuthorizedByUser: "director.finanzas@vortex.mx",
            DisbursementReference: "SPEI-BBVA-882910");

        var authResult = await _service.AuthorizeAdvanceAsync(createResult.Value.Id, authCmd);

        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be(VendorAdvanceStatus.Authorized);
        authResult.Value.DisbursementReference.Should().Be("SPEI-BBVA-882910");
    }

    [Fact]
    public async Task GetStatsAsync_AggregatesAccountsPayableMetrics()
    {

        _dbContext.VendorFiscalInvoices.Add(new VendorFiscalInvoice
        {
            CompanyId = 1,
            Folio = "INV-KPI-1",
            TotalAmount = 10000m,
            PendingBalance = 10000m,
            Status = VendorInvoiceStatus.PendingValidation
        });
        _dbContext.VendorFiscalInvoices.Add(new VendorFiscalInvoice
        {
            CompanyId = 1,
            Folio = "INV-KPI-2",
            TotalAmount = 20000m,
            PendingBalance = 20000m,
            Status = VendorInvoiceStatus.Valid,
            IsPaymentAuthorized = false
        });
        _dbContext.CustomerVendorNeteos.Add(new CustomerVendorNeteo
        {
            CompanyId = 1,
            AmountNeteado = 5000m,
            Status = NeteoStatus.Applied,
            AuditTokenSha256 = "dummytoken"
        });
        _dbContext.VendorAdvancePayments.Add(new VendorAdvancePayment
        {
            CompanyId = 1,
            RequestedAmount = 8000m,
            RemainingBalance = 8000m,
            Status = VendorAdvanceStatus.Authorized
        });
        await _dbContext.SaveChangesAsync();

        var result = await _service.GetStatsAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalInvoicesCount.Should().Be(2);
        result.Value.PendingValidationCount.Should().Be(1);
        result.Value.PendingPaymentAuthorizationCount.Should().Be(1);
        result.Value.TotalPendingAccountsPayableAmount.Should().Be(30000m);
        result.Value.NeteosCount.Should().Be(1);
        result.Value.TotalNeteadoAmount.Should().Be(5000m);
        result.Value.ActiveAdvancesCount.Should().Be(1);
        result.Value.TotalPendingAdvancesAmount.Should().Be(8000m);
    }
}
