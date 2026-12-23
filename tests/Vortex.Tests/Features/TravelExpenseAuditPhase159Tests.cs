using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;
using FluentAssertions;
using Vortex.Application.Features.TravelExpenseAudit.DTOs;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Vortex.Application.Tenancy;

namespace Vortex.Tests.Features;

public class TravelExpenseAuditPhase159Tests
{
    private static VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    private class TestTenantPolicyProvider : ITenantPolicyProvider
    {
        private readonly int _companyId;

        public TestTenantPolicyProvider(int companyId)
        {
            _companyId = companyId;
        }

        public TPolicy GetPolicy<TPolicy>(int companyId) where TPolicy : class
        {
            var targetCompany = companyId > 0 ? companyId : _companyId;
            if (typeof(TPolicy) == typeof(IExpenseVoucherAuditPolicy))
            {
                if (targetCompany == 2)
                    return (new StrictProfileExpenseVoucherAuditPolicy() as TPolicy)!;
                return (new DefaultExpenseVoucherAuditPolicy() as TPolicy)!;
            }
            throw new NotSupportedException();
        }
    }

    private class TestTenantContext : ITenantContext
    {
        public int CurrentCompanyId { get; set; } = 1;
        public string CurrentUser { get; set; } = "TEST_USER";

        public void SetTenant(int companyId, string user)
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }
    }

    [Fact]
    public void Policy_Company1_AllowsNonFiscalUnder2000_RejectsOverWithoutUuid()
    {
        var policy = new DefaultExpenseVoucherAuditPolicy();

        var valid = policy.ValidateVoucherDeductibility(1500.00m, "TICKET_ALIMENTOS", "", "", out var err1);
        valid.Should().BeTrue();
        err1.Should().BeEmpty();

        var invalid = policy.ValidateVoucherDeductibility(2500.00m, "TICKET_HOSPEDAJE", "", "", out var err2);
        invalid.Should().BeFalse();
        err2.Should().Contain("UUID");
    }

    [Fact]
    public void Policy_Company2_RejectsNonFiscalOver500_AndRequiresFuelUuid()
    {
        var policy = new StrictProfileExpenseVoucherAuditPolicy();

        var invalidOver500 = policy.ValidateVoucherDeductibility(600.00m, "CONSUMO_RESTAURANTE", "", "", out var err1);
        invalidOver500.Should().BeFalse();
        err1.Should().Contain("UUID SAT");

        var fuelNoUuid = policy.ValidateVoucherDeductibility(300.00m, "TICKET_COMBUSTIBLE", "", "", out var err2);
        fuelNoUuid.Should().BeFalse();
        err2.Should().Contain("Seguridad");
    }

    [Fact]
    public void Policy_TimeWindow_EnforcesCorrectLimitPerCompany()
    {
        var policy1 = new DefaultExpenseVoucherAuditPolicy();
        var policy2 = new StrictProfileExpenseVoucherAuditPolicy();

        var returnDate = DateTime.UtcNow.AddDays(-5);
        var submissionDate = DateTime.UtcNow;

        policy1.ValidateVerificationTimeWindow(returnDate, submissionDate, out var err1).Should().BeTrue();
        policy2.ValidateVerificationTimeWindow(returnDate, submissionDate, out var err2).Should().BeFalse();
        err2.Should().Contain("Seguridad");
    }

    [Fact]
    public void Policy_OverdraftTolerance_EnforcesZeroToleranceInCompany2()
    {
        var policy1 = new DefaultExpenseVoucherAuditPolicy();
        var policy2 = new StrictProfileExpenseVoucherAuditPolicy();

        policy1.ValidateExpenseOverdraftLimit(5000.00m, 5400.00m, out var allowed1, out var err1).Should().BeTrue();
        allowed1.Should().Be(500.00m);

        policy2.ValidateExpenseOverdraftLimit(5000.00m, 5050.00m, out var allowed2, out var err2).Should().BeFalse();
        allowed2.Should().Be(0.00m);
        err2.Should().Contain("tolerancia de sobregiro es $0.00 MXN");
    }

    [Fact]
    public async Task Service_CreateAndAuthorizeExpenseVoucher_Success()
    {
        var db = CreateInMemoryDbContext("Db_CreateAuthVoucher");
        var policyProvider = new TestTenantPolicyProvider(1);
        var tenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        var service = new TravelExpenseAuditService(db, policyProvider, tenantContext, NullLogger<TravelExpenseAuditService>.Instance);

        var req = new CreateExpenseVoucherRequest(
            EmployeeId: 101,
            EmployeeCode: "OP-450",
            EmployeeFullName: "Carlos Mendoza Tráfico",
            Purpose: "Ruta Monterrey - Nuevo Laredo",
            Destination: "Nuevo Laredo, Tamps.",
            VehicleCode: "TR-102",
            TripFolio: "VIAJE-2026-901",
            RequestedAmount: 4500.00m,
            ReturnDate: DateTime.UtcNow.AddDays(3),
            Comments: "Viáticos para cruce y maniobra"
        );

        var created = await service.CreateExpenseVoucherAsync(req);
        created.IsSuccess.Should().BeTrue();
        created.Value.Folio.Should().StartWith("VIAT-");
        created.Value.Status.Should().Be("REGISTRADA");

        var authorized = await service.AuthorizeExpenseVoucherAsync(created.Value.Id, 20, "Gerente Operaciones", 4500.00m);
        authorized.IsSuccess.Should().BeTrue();
        authorized.Value.Status.Should().Be("AUTORIZADA");
        authorized.Value.DisbursedAmount.Should().Be(4500.00m);
    }

    [Fact]
    public async Task Service_FinalizeVerification_CalculatesRefundAndReleases()
    {
        var db = CreateInMemoryDbContext("Db_FinalizeVerif");
        var policyProvider = new TestTenantPolicyProvider(1);
        var tenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        var service = new TravelExpenseAuditService(db, policyProvider, tenantContext, NullLogger<TravelExpenseAuditService>.Instance);

        var v = await service.CreateExpenseVoucherAsync(new CreateExpenseVoucherRequest(
            EmployeeId: 104,
            EmployeeCode: "OP-453",
            EmployeeFullName: "Mario Delgado",
            Purpose: "Ruta Guadalajara",
            Destination: "Guadalajara, Jal.",
            VehicleCode: "TR-107",
            TripFolio: "VIAJE-2026-904",
            RequestedAmount: 3000.00m,
            ReturnDate: DateTime.UtcNow.AddDays(-1),
            Comments: "Viáticos"
        ));

        await service.AuthorizeExpenseVoucherAsync(v.Value.Id, 1, "Tesorero", 3000.00m);

        await service.CreateVoucherDetailAsync(new AddExpenseVoucherDetailRequest(
            ExpenseHeaderId: v.Value.Id,
            DocumentType: "FACTURA_CFDI",
            DocumentFolio: "F-101",
            DocumentSeries: "A",
            FiscalUuid: "660E8400-E29B-41D4-A716-446655440001",
            SupplierRfc: "HOT900101ABC",
            SupplierName: "Hotel Ejecutivo Guadalajara",
            DocumentDate: DateTime.UtcNow.AddDays(-1),
            ExpenseCategory: "HOSPEDAJE",
            IsTaxDeductible: true,
            SubtotalAmount: 2155.17m,
            VatPercentage: 16.0m,
            VatAmount: 344.83m,
            VatRetainedAmount: 0m,
            OtherTaxesAmount: 0m,
            NetTotalAmount: 2500.00m,
            Notes: "Hospedaje 2 noches"
        ));

        var finalizeRes = await service.FinalizeVerificationAsync(new FinalizeExpenseVerificationRequest(
            ExpenseHeaderId: v.Value.Id,
            FinalNotes: "Comprobación cerrada sin contratiempos",
            ClosedBy: "Auditor Contable"
        ));

        finalizeRes.IsSuccess.Should().BeTrue();
        finalizeRes.Value.Status.Should().Be("LIBERADA");
        finalizeRes.Value.BalanceRefundAmount.Should().Be(500.00m);
    }

    [Fact]
    public async Task Service_GetSummaryKpis_ReturnsAggregatedMetrics()
    {
        var db = CreateInMemoryDbContext("Db_Kpis");
        var policyProvider = new TestTenantPolicyProvider(1);
        var tenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        var service = new TravelExpenseAuditService(db, policyProvider, tenantContext, NullLogger<TravelExpenseAuditService>.Instance);

        await service.CreateExpenseVoucherAsync(new CreateExpenseVoucherRequest(
            EmployeeId: 108,
            EmployeeCode: "OP-456",
            EmployeeFullName: "Hugo Sánchez",
            Purpose: "Ruta Veracruz",
            Destination: "Veracruz, Ver.",
            VehicleCode: "TR-115",
            TripFolio: "VIAJE-2026-911",
            RequestedAmount: 5000.00m,
            ReturnDate: null,
            Comments: "Viáticos"
        ));

        var kpis = await service.GetSummaryKpisAsync();
        kpis.TotalActiveRequests.Should().Be(1);
        kpis.PendingVerificationCount.Should().Be(0);
    }
}
