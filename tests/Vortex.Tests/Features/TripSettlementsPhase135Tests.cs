using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Xunit;
using FluentAssertions;
using Vortex.Application.Features.TripSettlements.DTOs;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public class TripSettlementsPhase135Tests
{
    private static (VortexDbContext context, ITenantPolicyProvider policyProvider, TripSettlementService service) CreateService(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var context = new VortexDbContext(options);

        var serviceProvider = new SimpleServiceProvider();
        var policyProvider = new TenantPolicyProvider(serviceProvider, Vortex.Tests.Helpers.TenantTestRuleHelper.CreateStrictProfileCache(2));
        var service = new TripSettlementService(context, policyProvider);

        return (context, policyProvider, service);
    }

    [Fact]
    public async Task GetSettlementsAsync_ReturnsSeededSettlements()
    {
        var (_, _, service) = CreateService(nameof(GetSettlementsAsync_ReturnsSeededSettlements));

        var result = await service.GetSettlementsAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().HaveCountGreaterOrEqualTo(2);
        result.Value.Should().Contain(s => s.Folio == "LIQ-2026-0001");
    }

    [Fact]
    public async Task GetSettlementByIdAsync_ReturnsDetailedSettlement_WithTripsAndDeductions()
    {
        var (_, _, service) = CreateService(nameof(GetSettlementByIdAsync_ReturnsDetailedSettlement_WithTripsAndDeductions));

        var result = await service.GetSettlementByIdAsync(1, 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Details.Should().NotBeEmpty();
        result.Value.Deductions.Should().NotBeEmpty();
        result.Value.TotalFreightRevenue.Should().Be(75000.00m);
    }

    [Fact]
    public async Task CreateSettlementAsync_CalculatesCorrectNetPayableAndFolio()
    {
        var (_, _, service) = CreateService(nameof(CreateSettlementAsync_CalculatesCorrectNetPayableAndFolio));

        var request = new CreatePartnerTripSettlementRequest
        {
            PartnerId = 10,
            PartnerName = "Fletes Especializados del Norte S.A.",
            PartnerTaxId = "FEN090909AA1",
            SettlementType = "SOCIO_PERMISIONARIO",
            BankAccountClabe = "012180005555555555",
            CompanyId = 1,
            Trips = new List<CreatePartnerTripDetailItem>
            {
                new()
                {
                    TripId = 501,
                    AssignmentOrderFolio = "OA-2026-9001",
                    WaybillFolio = "CP-9001",
                    TripDate = DateTime.UtcNow,
                    EconomicNumber = "TR-888",
                    OperatorName = "Carlos Santana",
                    RouteOrigin = "Monterrey, N.L.",
                    RouteDestination = "Reynosa, Tamps.",
                    FreightAmount = 50000.00m,
                    ManeuverCharges = 2000.00m,
                    OperatorSalaryDeduction = 5000.00m,
                    PartnerCommissionRate = 0.85m
                }
            },
            Deductions = new List<CreatePartnerDeductionItem>
            {
                new()
                {
                    ExpenseConceptId = 1,
                    ExpenseConceptName = "Diésel UDL",
                    ExpenseCategory = "Combustible",
                    VoucherFolio = "VAL-8899",
                    Amount = 7500.00m,
                    IsDeductible = true,
                    TaxVoucherUuid = Guid.NewGuid().ToString()
                }
            }
        };

        var result = await service.CreateSettlementAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Folio.Should().StartWith("LIQ-");

        result.Value.TotalFreightRevenue.Should().Be(52000.00m);

        result.Value.TotalPerceptions.Should().Be(42500.00m);

        result.Value.TotalDeductions.Should().Be(12500.00m);

        result.Value.NetPayableAmount.Should().Be(30000.00m);
    }

    [Fact]
    public async Task AuthorizeSettlementAsync_AppliesDefaultPolicy_WhenAuthorized()
    {
        var (_, _, service) = CreateService(nameof(AuthorizeSettlementAsync_AppliesDefaultPolicy_WhenAuthorized));

        var authRequest = new AuthorizePartnerTripSettlementRequest
        {
            SettlementId = 2,
            UserId = 1,
            UserName = "Finanzas Central",
            UserRole = "FINANZAS",
            Decision = "AUTORIZADA",
            CompanyId = 1
        };

        var result = await service.AuthorizeSettlementAsync(authRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Status.Should().Be("AUTORIZADA");
        result.Value.AuthorizationLogs.Should().NotBeEmpty();
    }

    [Fact]
    public async Task AuthorizeSettlementAsync_AppliesSpecializedPolicy_RejectsWhenMissingSatUuid()
    {
        var (_, _, service) = CreateService(nameof(AuthorizeSettlementAsync_AppliesSpecializedPolicy_RejectsWhenMissingSatUuid));

        var createRequest = new CreatePartnerTripSettlementRequest
        {
            PartnerId = 11,
            PartnerName = "Transportes Especializados Coahuila",
            PartnerTaxId = "TRC101010BB2",
            SettlementType = "SOCIO_PERMISIONARIO",
            BankAccountClabe = "012180004444444444",
            CompanyId = 2,
            Trips = new List<CreatePartnerTripDetailItem>
            {
                new()
                {
                    TripId = 502,
                    FreightAmount = 20000.00m,
                    PartnerCommissionRate = 0.85m,
                    OperatorSalaryDeduction = 2000.00m
                }
            },
            Deductions = new List<CreatePartnerDeductionItem>
            {
                new()
                {
                    ExpenseConceptId = 2,
                    ExpenseConceptName = "Refacciones de Emergencia",
                    ExpenseCategory = "Mantenimiento",
                    VoucherFolio = "REM-001",
                    Amount = 1500.00m,
                    IsDeductible = true,
                    TaxVoucherUuid = null 
                }
            }
        };

        var createResult = await service.CreateSettlementAsync(createRequest);
        createResult.IsSuccess.Should().BeTrue();

        var authRequest = new AuthorizePartnerTripSettlementRequest
        {
            SettlementId = createResult.Value!.Id,
            UserId = 1,
            UserName = "Gerencia Coahuila",
            UserRole = "FINANZAS",
            Decision = "AUTORIZADA",
            CompanyId = 2
        };

        var authResult = await service.AuthorizeSettlementAsync(authRequest);

        authResult.IsSuccess.Should().BeFalse();
        authResult.Error.Should().Contain("UUID fiscal del SAT obligatorio");
    }

    [Fact]
    public async Task CancelSettlementAsync_ChangesStatusToCancelled()
    {
        var (_, _, service) = CreateService(nameof(CancelSettlementAsync_ChangesStatusToCancelled));

        var result = await service.CancelSettlementAsync(1, "Cancelación por corrección de tarifa", 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeTrue();

        var getResult = await service.GetSettlementByIdAsync(1, 1);
        getResult.IsSuccess.Should().BeTrue();
        getResult.Value!.Status.Should().Be("CANCELADA");
    }

    [Fact]
    public async Task GetLasherReceiptsAsync_ReturnsSeededReceipts()
    {
        var (_, _, service) = CreateService(nameof(GetLasherReceiptsAsync_ReturnsSeededReceipts));

        var result = await service.GetLasherReceiptsAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().HaveCountGreaterOrEqualTo(2);
    }

    [Fact]
    public async Task CreateLasherReceiptAsync_CalculatesWithholdingTaxCorrectly()
    {
        var (_, _, service) = CreateService(nameof(CreateLasherReceiptAsync_CalculatesWithholdingTaxCorrectly));

        var request = new CreateCargoLasherReceiptRequest
        {
            LasherWorkerId = 5,
            LasherWorkerName = "Raúl Mendoza García",
            LasherWorkerTaxId = "MEGR850101999",
            YardLocationId = 1,
            YardLocationName = "Patio Central Monterrey",
            OperationType = "AMARRE",
            VehiclePlates = "78-AB-9C",
            EconomicNumber = "TR-200",
            WaybillFolio = "CP-8810",
            GrossPayAmount = 1000.00m,
            CompanyId = 1
        };

        var result = await service.CreateLasherReceiptAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.GrossPayAmount.Should().Be(1000.00m);

        result.Value.TaxWithheld.Should().Be(12.50m);

        result.Value.NetPayAmount.Should().Be(987.50m);
    }

    [Fact]
    public async Task GroupCargoLasherReceiptsAsync_GeneratesGroupFolioAndTotals()
    {
        var (_, _, service) = CreateService(nameof(GroupCargoLasherReceiptsAsync_GeneratesGroupFolioAndTotals));

        var receipts = await service.GetLasherReceiptsAsync(1);
        var receiptIds = receipts.Value!.Take(2).Select(r => r.Id).ToList();

        var request = new GroupCargoLasherReceiptsRequest
        {
            PeriodStartDate = DateTime.UtcNow.AddDays(-7),
            PeriodEndDate = DateTime.UtcNow,
            ReceiptIds = receiptIds,
            CompanyId = 1
        };

        var result = await service.GroupLasherReceiptsAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.GroupFolio.Should().StartWith("GRP-AMARRE-");
        result.Value.TotalReceiptsCount.Should().Be(2);
        result.Value.TotalGroupAmount.Should().BeGreaterThan(0m);
    }

    [Fact]
    public async Task GenerateTreasuryLayoutAsync_CalculatesMd5HashAndDownloadToken()
    {
        var (_, _, service) = CreateService(nameof(GenerateTreasuryLayoutAsync_CalculatesMd5HashAndDownloadToken));

        var request = new GenerateTreasuryLayoutRequest
        {
            BankEntity = "BBVA",
            SettlementType = "SOCIOS",
            SourceIds = new List<int> { 1 },
            CompanyId = 1
        };

        var result = await service.GenerateTreasuryLayoutAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.LayoutFolio.Should().StartWith("LAY-BBVA-");
        result.Value.FileHashMd5.Should().NotBeNullOrEmpty();
        result.Value.DownloadToken.Should().NotBeNullOrEmpty();
        result.Value.TotalBeneficiariesCount.Should().Be(1);
        result.Value.TotalDispersedAmount.Should().Be(51300.00m);
    }

    private class SimpleServiceProvider : IServiceProvider
    {
        public object? GetService(Type serviceType)
        {
            if (serviceType == typeof(DefaultPartnerTripTreasurySettlementPolicy))
                return new DefaultPartnerTripTreasurySettlementPolicy();
            if (serviceType == typeof(StrictProfilePartnerTripTreasurySettlementPolicy))
                return new StrictProfilePartnerTripTreasurySettlementPolicy();
            return null;
        }
    }
}
