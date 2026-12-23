using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public class FuelAndDieselReconciliationTests
{
    private (VortexDbContext dbContext, FuelAndDieselService service) CreateContextAndService(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var dbContext = new VortexDbContext(options);

        var serviceProviderMock = new ServiceCollection()
            .AddTransient<DefaultFuelAndDieselPolicy>()
            .AddTransient<StrictProfileFuelAndDieselPolicy>()
            .BuildServiceProvider();

        var policyProvider = new TenantPolicyProvider(serviceProviderMock, Vortex.Tests.Helpers.TenantTestRuleHelper.CreateStrictProfileCache(2));
        var service = new FuelAndDieselService(dbContext, policyProvider, NullLogger<FuelAndDieselService>.Instance);

        return (dbContext, service);
    }

    [Fact]
    public async Task RegisterFuelCharge_DirectCharge_CreatesRecordWithCorrectTaxBreakdown()
    {
        var (context, service) = CreateContextAndService(nameof(RegisterFuelCharge_DirectCharge_CreatesRecordWithCorrectTaxBreakdown));

        var dto = new RegisterFuelChargeDto(
            CompanyId: 1,
            FuelVoucherId: null,
            UnitId: 10,
            UnitCode: "T-101",
            DriverId: 3,
            DriverFullName: "Roberto González",
            TripId: null,
            TripFolio: null,
            StationId: 1,
            StationName: "Gasolinera Monterrey",
            TicketNumber: "TKT-884920",
            CardNumber: null,
            FuelType: "Diesel",
            LitersCharged: 400m,
            UnitPrice: 23.50m,
            Odometer: 165000m,
            DispatchedAtUtc: DateTime.UtcNow,
            Notes: "Carga directa en ruta"
        );

        var result = await service.CreateFuelChargeAsync(dto, "BOMBERO_01");

        result.IsSuccess.Should().BeTrue();
        result.Value.SubtotalAmount.Should().Be(400m * 23.50m);
        result.Value.IepsAmount.Should().Be(400m * 0.65m);
        result.Value.TotalAmount.Should().Be(result.Value.SubtotalAmount + result.Value.IepsAmount + result.Value.IvaAmount);
        result.Value.Status.Should().Be(FuelChargeStatus.Pendiente);
    }

    [Fact]
    public async Task ImportFuelLayoutBatch_MatchesExistingVouchers_AndMarksThemSurtido()
    {
        var (context, service) = CreateContextAndService(nameof(ImportFuelLayoutBatch_MatchesExistingVouchers_AndMarksThemSurtido));

        var voucher = new DieselFuelVoucher
        {
            CompanyId = 2,
            Folio = "VAL-LAYOUT-01",
            UnitId = 5,
            UnitCode = "T-500",
            DriverId = 9,
            DriverFullName = "Operador Layout",
            StationId = 2,
            StationName = "Petro Seven",
            AuthorizedLiters = 450m,
            UnitPrice = 23.10m,
            Status = FuelVoucherStatus.Emitido
        };
        context.DieselFuelVouchers.Add(voucher);
        await context.SaveChangesAsync();

        var records = new List<RegisterFuelChargeDto>
        {
            new(
                CompanyId: 2,
                FuelVoucherId: null,
                UnitId: 5,
                UnitCode: "T-500",
                DriverId: 9,
                DriverFullName: "Operador Layout",
                TripId: null,
                TripFolio: null,
                StationId: 2,
                StationName: "Petro Seven",
                TicketNumber: "EDN-001",
                CardNumber: "7004-1234",
                FuelType: "Diesel",
                LitersCharged: 450m,
                UnitPrice: 23.10m,
                Odometer: 230000m,
                DispatchedAtUtc: DateTime.UtcNow,
                Notes: null
            ),
            new(
                CompanyId: 2,
                FuelVoucherId: null,
                UnitId: 6,
                UnitCode: "T-501",
                DriverId: 10,
                DriverFullName: "Otro Chofer",
                TripId: null,
                TripFolio: null,
                StationId: 2,
                StationName: "Petro Seven",
                TicketNumber: "EDN-002",
                CardNumber: "7004-5678",
                FuelType: "Diesel",
                LitersCharged: 300m,
                UnitPrice: 23.10m,
                Odometer: 190000m,
                DispatchedAtUtc: DateTime.UtcNow,
                Notes: null
            )
        };

        var batchDto = new ImportFuelLayoutBatchDto(
            CompanyId: 2,
            ProviderType: FuelProviderType.Edenred,
            OriginalFileName: "Layout_Edenred_Oct2026.xlsx",
            Records: records,
            ProcessedBy: "ADMIN_COMBUSTIBLE"
        );

        var result = await service.ImportFuelLayoutBatchAsync(batchDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalRecords.Should().Be(2);
        result.Value.MatchedRecords.Should().Be(1);
        result.Value.UnmatchedRecords.Should().Be(1);

        var updatedVoucher = await context.DieselFuelVouchers.FindAsync(voucher.Id);
        updatedVoucher!.Status.Should().Be(FuelVoucherStatus.Surtido);
    }

    [Fact]
    public async Task ReconcileFuelCharge_Company1_ToleratesVarianceUnder50Liters()
    {
        var (context, service) = CreateContextAndService(nameof(ReconcileFuelCharge_Company1_ToleratesVarianceUnder50Liters));

        var voucher = new DieselFuelVoucher
        {
            CompanyId = 1,
            Folio = "VAL-REC-01",
            UnitId = 1,
            UnitCode = "T-101",
            DriverId = 1,
            DriverFullName = "Chofer E1",
            StationId = 1,
            StationName = "Estación 1",
            AuthorizedLiters = 400m,
            UnitPrice = 23.50m,
            EstimatedTotalAmount = 10904.00m,
            Status = FuelVoucherStatus.Surtido
        };

        var charge = new FuelCharge
        {
            CompanyId = 1,
            Folio = "CRG-REC-01",
            UnitId = 1,
            UnitCode = "T-101",
            DriverId = 1,
            DriverFullName = "Chofer E1",
            StationId = 1,
            StationName = "Estación 1",
            TicketNumber = "TK-99",
            LitersCharged = 430m,
            UnitPrice = 23.50m,
            TotalAmount = 11721.80m,
            Status = FuelChargeStatus.Pendiente
        };

        context.DieselFuelVouchers.Add(voucher);
        context.FuelCharges.Add(charge);
        await context.SaveChangesAsync();

        var reconDto = new ReconcileFuelChargeDto(
            CompanyId: 1,
            FuelVoucherId: voucher.Id,
            FuelChargeId: charge.Id,
            ChargeExcessToDriver: false,
            DiscrepancyReason: null,
            EvaluatedBy: "AUDITOR"
        );

        var result = await service.ReconcileFuelChargeAsync(reconDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(FuelReconciliationStatus.ConDiferenciaTolerada);
        result.Value.LiterVariance.Should().Be(30.0m);
        charge.Status.Should().Be(FuelChargeStatus.ConciliadoTotal);
    }

    [Fact]
    public async Task ReconcileFuelCharge_Company2_ZeroTolerance_BlocksUnapprovedExcess_AndChargesDriver()
    {
        var (context, service) = CreateContextAndService(nameof(ReconcileFuelCharge_Company2_ZeroTolerance_BlocksUnapprovedExcess_AndChargesDriver));

        var voucher = new DieselFuelVoucher
        {
            CompanyId = 2,
            Folio = "VAL-REC-02",
            UnitId = 2,
            UnitCode = "T-202",
            DriverId = 2,
            DriverFullName = "Chofer E2",
            StationId = 2,
            StationName = "Estación 2",
            AuthorizedLiters = 500m,
            UnitPrice = 23.10m,
            EstimatedTotalAmount = 13398.00m,
            Status = FuelVoucherStatus.Surtido
        };

        var charge = new FuelCharge
        {
            CompanyId = 2,
            Folio = "CRG-REC-02",
            UnitId = 2,
            UnitCode = "T-202",
            DriverId = 2,
            DriverFullName = "Chofer E2",
            StationId = 2,
            StationName = "Estación 2",
            TicketNumber = "TK-100",
            LitersCharged = 525m,
            UnitPrice = 23.10m,
            TotalAmount = 14067.90m,
            Status = FuelChargeStatus.Pendiente
        };

        context.DieselFuelVouchers.Add(voucher);
        context.FuelCharges.Add(charge);
        await context.SaveChangesAsync();

        var reconDto = new ReconcileFuelChargeDto(
            CompanyId: 2,
            FuelVoucherId: voucher.Id,
            FuelChargeId: charge.Id,
            ChargeExcessToDriver: true,
            DiscrepancyReason: "Excedente de 25 litros no justificado en ruta",
            EvaluatedBy: "GERENTE_OPERACIONES"
        );

        var result = await service.ReconcileFuelChargeAsync(reconDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(FuelReconciliationStatus.ExcedenteNoAutorizado);
        result.Value.ChargeToDriver.Should().BeTrue();
        result.Value.AmountChargedToDriver.Should().Be(14067.90m - 13398.00m);
        charge.Status.Should().Be(FuelChargeStatus.Observado);
    }
}
