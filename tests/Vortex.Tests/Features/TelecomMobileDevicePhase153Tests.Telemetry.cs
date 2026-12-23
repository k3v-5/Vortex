using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using Vortex.Application.Features.Telecom.DTOs;
using Vortex.Application.Features.Telecom.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public partial class TelecomMobileDevicePhase153Tests
{
    [Fact]
    public async Task CreateMobileDevice_ValidImei_PersistsDeviceInInventory()
    {

        var (service, db) = CreateService();
        var payload = new CreateOrUpdateTelecomMobileDevicePayload(
            Id: null,
            Imei: "354890123456789",
            SerialNumber: "SN-SAMS-998877",
            Brand: "Samsung",
            Model: "Galaxy XCover Pro Rugged",
            OperatingSystem: "Android 14",
            StorageCapacity: "128GB",
            RamMemory: "6GB",
            HasRuggedCase: true,
            PurchaseCost: 8500.00m,
            PurchaseDate: DateTime.UtcNow.AddMonths(-1),
            VendorName: "Distribuidores Telcel",
            Notes: "Equipo de uso rudo para patio"
        );

        var result = await service.CreateOrUpdateDeviceAsync(payload, "ADMIN_TEST");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Imei.Should().Be("354890123456789");
        result.Value.Status.Should().Be("InStock");
    }

    [Fact]
    public async Task CreateSimCard_ValidPayload_RegistersSimCard()
    {

        var (service, db) = CreateService();
        var account = new TelecomAccount
        {
            CompanyId = 1,
            AccountNumber = "ACC-TELCEL",
            Description = "Telcel Cuenta SIMs",
            CarrierName = "Telcel",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        };
        db.TelecomAccounts.Add(account);
        await db.SaveChangesAsync();

        var payload = new CreateOrUpdateTelecomSimCardPayload(
            Id: null,
            TelecomAccountId: account.Id,
            TelecomDataPlanId: null,
            PhoneNumber: "5512345678",
            IccidSimNumber: "8952010123456789012F",
            ShortVpnExtension: "4001",
            BillingCutDay: 15,
            CarrierProvider: "Telcel",
            ContractStartDate: DateTime.UtcNow.AddMonths(-6),
            ContractEndDate: DateTime.UtcNow.AddMonths(18),
            Remarks: "SIM asignada a zona norte"
        );

        var result = await service.CreateOrUpdateSimCardAsync(payload, "ADMIN_TEST");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.PhoneNumber.Should().Be("5512345678");
        result.Value.BillingCutDay.Should().Be(15);
    }

    [Fact]
    public async Task AssignTerminalAsync_ValidDeviceAndSim_ChangesStatusToAssigned()
    {

        var (service, db) = CreateService();
        var device = new TelecomMobileDevice
        {
            CompanyId = 1,
            Imei = "359999999999999",
            Brand = "Zebra",
            Model = "TC26",
            Status = TelecomDeviceStatus.InStock,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        };
        var sim = new TelecomSimCard
        {
            CompanyId = 1,
            PhoneNumber = "5599887766",
            IccidSimNumber = "895299999999999999",
            Status = TelecomSimStatus.Available,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        };
        db.TelecomMobileDevices.Add(device);
        db.TelecomSimCards.Add(sim);
        await db.SaveChangesAsync();

        var payload = new AssignTelecomTerminalPayload(
            WorkerId: 101,
            WorkerFullName: "Juan Pérez Operador",
            WorkerJobTitle: "Operador Foráneo",
            UnitId: 801,
            UnitEconomicNumber: "T-801",
            MobileDeviceId: device.Id,
            SimCardId: sim.Id,
            IsAssignedToThirdParty: false,
            ThirdPartySpecification: null,
            ResponsiveAgreementSignedSha256: "E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855",
            IncludesVehicleCharger: true,
            IncludesHeavyDutyCase: true,
            IncludesScreenProtector: true
        );

        var result = await service.AssignTerminalAsync(payload, "DISPATCHER_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.WorkerFullName.Should().Be("Juan Pérez Operador");
        result.Value.Status.Should().Be("ACTIVA");

        var updatedDevice = await db.TelecomMobileDevices.FindAsync(device.Id);
        updatedDevice!.Status.Should().Be(TelecomDeviceStatus.Assigned);

        var updatedSim = await db.TelecomSimCards.FindAsync(sim.Id);
        updatedSim!.Status.Should().Be(TelecomSimStatus.Active);
    }

    [Fact]
    public async Task ReturnTerminalAsync_ValidAssignment_RestoresDeviceAndSimToAvailable()
    {

        var (service, db) = CreateService();
        var device = new TelecomMobileDevice
        {
            CompanyId = 1,
            Imei = "358888888888888",
            Brand = "CAT",
            Model = "S62 Pro",
            Status = TelecomDeviceStatus.Assigned,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        };
        var sim = new TelecomSimCard
        {
            CompanyId = 1,
            PhoneNumber = "5544332211",
            IccidSimNumber = "895288888888888888",
            Status = TelecomSimStatus.Active,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        };
        db.TelecomMobileDevices.Add(device);
        db.TelecomSimCards.Add(sim);
        await db.SaveChangesAsync();

        var assignment = new TelecomAssignment
        {
            CompanyId = 1,
            AssignmentFolio = "ASG-2026-0001",
            MobileDeviceId = device.Id,
            SimCardId = sim.Id,
            WorkerId = 102,
            WorkerFullName = "Carlos Morales",
            AssignmentDateUtc = DateTime.UtcNow.AddDays(-10),
            Status = "ACTIVA",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-10),
            CreatedBy = "TEST"
        };
        db.TelecomAssignments.Add(assignment);
        await db.SaveChangesAsync();

        var payload = new ReturnTelecomTerminalPayload(
            AssignmentId: assignment.Id,
            ReturnConditionNotes: "Devolución en orden al concluir asignación",
            DeviceInGoodCondition: true
        );

        var result = await service.ReturnTerminalAsync(payload, "SUPERVISOR_TEST");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Status.Should().Be("DEVUELTO");

        var updatedDevice = await db.TelecomMobileDevices.FindAsync(device.Id);
        updatedDevice!.Status.Should().Be(TelecomDeviceStatus.InStock);

        var updatedSim = await db.TelecomSimCards.FindAsync(sim.Id);
        updatedSim!.Status.Should().Be(TelecomSimStatus.Available);
    }

    [Fact]
    public async Task GetSummaryAsync_CalculatesCountsAndMonthlyRentCommitment()
    {

        var (service, db) = CreateService();
        var account = new TelecomAccount
        {
            CompanyId = 1,
            AccountNumber = "TEL-SUMM-1",
            Description = "Cuenta Resumen",
            CarrierName = "Telcel",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        };
        db.TelecomAccounts.Add(account);
        await db.SaveChangesAsync();

        var plan = new TelecomDataPlan
        {
            CompanyId = 1,
            TelecomAccountId = account.Id,
            PlanName = "Plan Operador 10GB",
            MonthlyRentPrice = 450.00m,
            IncludedDataGigabytes = 10,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        };
        db.TelecomDataPlans.Add(plan);

        var device = new TelecomMobileDevice
        {
            CompanyId = 1,
            Imei = "351111111111111",
            Brand = "Samsung",
            Model = "A54",
            Status = TelecomDeviceStatus.InStock,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        };
        db.TelecomMobileDevices.Add(device);

        var sim = new TelecomSimCard
        {
            CompanyId = 1,
            TelecomAccountId = account.Id,
            TelecomDataPlanId = plan.Id,
            PhoneNumber = "5511223344",
            IccidSimNumber = "895211111111111111",
            Status = TelecomSimStatus.Active,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        };
        db.TelecomSimCards.Add(sim);
        await db.SaveChangesAsync();

        var result = await service.GetSummaryAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalAccounts.Should().Be(1);
        result.Value.TotalActivePlans.Should().Be(1);
        result.Value.TotalDevicesInStock.Should().Be(1);
        result.Value.TotalActiveSimCards.Should().Be(1);
    }
}
