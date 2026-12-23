using System;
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

public class FuelAndDieselTests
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
    public async Task CreateFuelVoucher_Company1_AllowsFullTankVoucher_WithinMaxCapacity()
    {
        var (context, service) = CreateContextAndService(nameof(CreateFuelVoucher_Company1_AllowsFullTankVoucher_WithinMaxCapacity));

        var dto = new CreateFuelVoucherDto(
            CompanyId: 1,
            UnitId: 10,
            UnitCode: "T-101",
            DriverId: 5,
            DriverFullName: "Carlos Mendoza Rivera",
            TripId: 1,
            TripFolio: "TRIP-2026-001",
            StationId: 1,
            StationName: "Gasolinera El Crucero MTY",
            FuelType: "Diesel",
            AuthorizedLiters: 500m,
            UnitPrice: 23.50m,
            Odometer: 150000m,
            IsFullTankAllowed: true,
            Notes: "Ruta Monterrey - Laredo"
        );

        var result = await service.CreateFuelVoucherAsync(dto, "TEST_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Folio.Should().StartWith("VAL-");
        result.Value.IsFullTankAllowed.Should().BeTrue();
        result.Value.Status.Should().Be(FuelVoucherStatus.Emitido);
        result.Value.DigitalSecurityHashSha256.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task CreateFuelVoucher_Company2_RejectsFullTankVoucher_DueToNoPermitirTanqueRule()
    {
        var (context, service) = CreateContextAndService(nameof(CreateFuelVoucher_Company2_RejectsFullTankVoucher_DueToNoPermitirTanqueRule));

        var dto = new CreateFuelVoucherDto(
            CompanyId: 2,
            UnitId: 20,
            UnitCode: "T-201",
            DriverId: 8,
            DriverFullName: "Miguel Ángel Torres",
            TripId: 2,
            TripFolio: "TRIP-2026-002",
            StationId: 2,
            StationName: "Petro Seven Saltillo",
            FuelType: "Diesel",
            AuthorizedLiters: 600m,
            UnitPrice: 23.10m,
            Odometer: 220000m,
            IsFullTankAllowed: true,
            Notes: "Intento de tanque lleno en Seguridad"
        );

        var result = await service.CreateFuelVoucherAsync(dto, "TEST_USER");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("NO_PERMITIR_COLOCAR_TANQUE");
    }

    [Fact]
    public async Task CreateFuelVoucher_Company2_RequiresPositiveOdometerProgression()
    {
        var (context, service) = CreateContextAndService(nameof(CreateFuelVoucher_Company2_RequiresPositiveOdometerProgression));

        context.FuelCharges.Add(new FuelCharge
        {
            CompanyId = 2,
            Folio = "CRG-PREV-01",
            UnitId = 25,
            UnitCode = "T-205",
            DriverId = 12,
            DriverFullName = "Juan Manuel Pérez",
            StationId = 2,
            StationName = "Petro Seven",
            TicketNumber = "T-01",
            LitersCharged = 200m,
            UnitPrice = 23.10m,
            Odometer = 250000m,
            Status = FuelChargeStatus.ConciliadoTotal
        });
        await context.SaveChangesAsync();

        var dto = new CreateFuelVoucherDto(
            CompanyId: 2,
            UnitId: 25,
            UnitCode: "T-205",
            DriverId: 12,
            DriverFullName: "Juan Manuel Pérez",
            TripId: null,
            TripFolio: null,
            StationId: 2,
            StationName: "Petro Seven",
            FuelType: "Diesel",
            AuthorizedLiters: 400m,
            UnitPrice: 23.10m,
            Odometer: 249000m,
            IsFullTankAllowed: false,
            Notes: "Retroceso de odómetro"
        );

        var result = await service.CreateFuelVoucherAsync(dto, "TEST_USER");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("odómetro");
    }

    [Fact]
    public async Task CreateFuelVoucher_Company2_RejectsZeroUnitPrice()
    {
        var (context, service) = CreateContextAndService(nameof(CreateFuelVoucher_Company2_RejectsZeroUnitPrice));

        var dto = new CreateFuelVoucherDto(
            CompanyId: 2,
            UnitId: 30,
            UnitCode: "T-208",
            DriverId: 15,
            DriverFullName: "Pedro Hernández",
            TripId: null,
            TripFolio: null,
            StationId: 2,
            StationName: "Petro Seven",
            FuelType: "Diesel",
            AuthorizedLiters: 400m,
            UnitPrice: 0.0m,
            Odometer: 180000m,
            IsFullTankAllowed: false,
            Notes: "Sin precio"
        );

        var result = await service.CreateFuelVoucherAsync(dto, "TEST_USER");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Costo_Unitario_Diesel_Obligatorio");
    }

    [Fact]
    public async Task AuthorizeFuelVoucher_ShouldUpdateStatusAndApprover()
    {
        var (context, service) = CreateContextAndService(nameof(AuthorizeFuelVoucher_ShouldUpdateStatusAndApprover));

        var voucher = new DieselFuelVoucher
        {
            CompanyId = 1,
            Folio = "VAL-TEST-001",
            UnitId = 1,
            UnitCode = "T-101",
            DriverId = 1,
            DriverFullName = "Operador Prueba",
            StationId = 1,
            StationName = "Estacion 1",
            AuthorizedLiters = 800m,
            UnitPrice = 23.50m,
            Odometer = 120000m,
            RequiresApproval = true,
            ApprovalReason = "Exceso de kilometraje",
            Status = FuelVoucherStatus.Emitido
        };
        context.DieselFuelVouchers.Add(voucher);
        await context.SaveChangesAsync();

        var authDto = new AuthorizeFuelVoucherDto(
            VoucherId: voucher.Id,
            Approved: true,
            AuthorizedBy: "SUPERVISOR_DIESEL",
            Reason: "Aprobado por desvío carretero oficial"
        );

        var result = await service.AuthorizeFuelVoucherAsync(authDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(FuelVoucherStatus.Autorizado);
        result.Value.ApprovedBy.Should().Be("SUPERVISOR_DIESEL");
        result.Value.RequiresApproval.Should().BeFalse();
    }

    [Fact]
    public async Task CancelFuelVoucher_ShouldRejectCancellation_IfVoucherAlreadySurtido()
    {
        var (context, service) = CreateContextAndService(nameof(CancelFuelVoucher_ShouldRejectCancellation_IfVoucherAlreadySurtido));

        var voucher = new DieselFuelVoucher
        {
            CompanyId = 1,
            Folio = "VAL-SURT-001",
            UnitId = 1,
            UnitCode = "T-101",
            DriverId = 1,
            DriverFullName = "Operador Prueba",
            StationId = 1,
            StationName = "Estacion 1",
            AuthorizedLiters = 400m,
            UnitPrice = 23.50m,
            Status = FuelVoucherStatus.Surtido
        };
        context.DieselFuelVouchers.Add(voucher);
        await context.SaveChangesAsync();

        var cancelDto = new CancelFuelVoucherDto(
            VoucherId: voucher.Id,
            CancellationReason: "Error en asignación",
            User: "DESPACHADOR"
        );

        var result = await service.CancelFuelVoucherAsync(cancelDto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("ya ha sido surtido");
    }
}
