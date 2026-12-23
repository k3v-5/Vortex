using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

public partial class InternationalDispatchTests
{
    internal ServiceProvider BuildServiceProvider()
    {
        var services = new ServiceCollection();

        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));

        services.AddTransient<DefaultInternationalDispatchPolicy>();
        services.AddTransient<StrictProfileInternationalDispatchPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();
        services.AddScoped<IInternationalDispatchService, InternationalDispatchService>();

        return Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
    }

    [Fact]
    public async Task CreateCrossing_ShouldSucceed_ForDefaultPolicy_WithValidDoda()
    {

        var sp = BuildServiceProvider();
        var service = sp.GetRequiredService<IInternationalDispatchService>();

        var dto = new CreateTransferCrossingDto(
            CompanyId: 1,
            AssignmentOrderId: 1001,
            CustomerId: 50,
            CustomerName: "Ternium México",
            IsCompanyOwnedVehicle: true,
            TractorUnitId: 1,
            TractorUnitCode: "TR-01",
            Trailer1Id: 10,
            Trailer1Code: "REM-10",
            Trailer2Id: null,
            Trailer2Code: null,
            TransferDriverId: 1,
            TransferDriverFullName: "Juan Pérez",
            DriverGafeteUnico: "GUT-NL-01",
            DriverFastCardId: null,
            ThirdPartyCarrierId: null,
            ThirdPartyCarrierName: null,
            CrossingType: TransferCrossingType.ExportacionMexUsa,
            CustomsBridgeName: "Puente del Comercio Mundial (Nuevo Laredo / Laredo TX)",
            CustomsPortCode: "240",
            OriginLocation: "Patio Nuevo Laredo",
            DestinationLocation: "Bodega Laredo TX",
            DodaQrBarcode: "DODA|240|26|24|3456|7001234",
            MexicanCustomsPedimentoNumber: "26-24-3456-7001234",
            UsCustomsEntryNumber: "CBP-7501-11",
            SecuritySealNumber: "SEAL-001",
            CrossingCost: 250.00m,
            Currency: "USD",
            ScheduledCrossingDateUtc: DateTime.UtcNow.AddHours(2),
            Notes: "Cruce estándar"
        );

        var result = await service.CreateCrossingAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Folio.Should().StartWith("TRANS-");
        result.Value.Status.Should().Be(TransferCrossingStatus.Programado);
        result.Value.SatInspectionResult.Should().Be(SatCustomsInspectionResult.PendienteModulacion);
        result.Value.Checkpoints.Should().HaveCount(1);
    }

    [Fact]
    public async Task CreateCrossing_ShouldEnforceFastCardAndGut_ForCompany2SpecializedPolicy()
    {

        var sp = BuildServiceProvider();
        var service = sp.GetRequiredService<IInternationalDispatchService>();

        var dto = new CreateTransferCrossingDto(
            CompanyId: 2,
            AssignmentOrderId: 2001,
            CustomerId: 60,
            CustomerName: "HEB Distribution",
            IsCompanyOwnedVehicle: true,
            TractorUnitId: 21,
            TractorUnitCode: "TR-201",
            Trailer1Id: 31,
            Trailer1Code: "REEF-201",
            Trailer2Id: null,
            Trailer2Code: null,
            TransferDriverId: 11,
            TransferDriverFullName: "Roberto Sánchez",
            DriverGafeteUnico: "", 
            DriverFastCardId: "", 
            ThirdPartyCarrierId: null,
            ThirdPartyCarrierName: null,
            CrossingType: TransferCrossingType.ExportacionMexUsa,
            CustomsBridgeName: "Puente del Comercio Mundial (Nuevo Laredo / Laredo TX)",
            CustomsPortCode: "240",
            OriginLocation: "Patio Nuevo Laredo",
            DestinationLocation: "San Antonio TX",
            DodaQrBarcode: "DODA|HEB|2026",
            MexicanCustomsPedimentoNumber: "26-24-9988-8822119",
            UsCustomsEntryNumber: "CBP-7501-99",
            SecuritySealNumber: "SEAL-VTXSEC-01",
            CrossingCost: 320.00m,
            Currency: "USD",
            ScheduledCrossingDateUtc: DateTime.UtcNow.AddHours(1),
            Notes: null
        );

        var result = await service.CreateCrossingAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Gafete Único");
    }

    [Fact]
    public async Task CreateCrossing_ShouldEnforceSecuritySeal_ForCompany2Export()
    {

        var sp = BuildServiceProvider();
        var service = sp.GetRequiredService<IInternationalDispatchService>();

        var dto = new CreateTransferCrossingDto(
            CompanyId: 2,
            AssignmentOrderId: 2001,
            CustomerId: 60,
            CustomerName: "HEB Distribution",
            IsCompanyOwnedVehicle: true,
            TractorUnitId: 21,
            TractorUnitCode: "TR-201",
            Trailer1Id: 31,
            Trailer1Code: "REEF-201",
            Trailer2Id: null,
            Trailer2Code: null,
            TransferDriverId: 11,
            TransferDriverFullName: "Roberto Sánchez",
            DriverGafeteUnico: "GUT-ANAM-99",
            DriverFastCardId: "FAST-998877",
            ThirdPartyCarrierId: null,
            ThirdPartyCarrierName: null,
            CrossingType: TransferCrossingType.ExportacionMexUsa,
            CustomsBridgeName: "Puente del Comercio Mundial (Nuevo Laredo / Laredo TX)",
            CustomsPortCode: "240",
            OriginLocation: "Patio Nuevo Laredo",
            DestinationLocation: "San Antonio TX",
            DodaQrBarcode: "DODA|HEB|2026",
            MexicanCustomsPedimentoNumber: "26-24-9988-8822119",
            UsCustomsEntryNumber: "CBP-7501-99",
            SecuritySealNumber: "", 
            CrossingCost: 320.00m,
            Currency: "USD",
            ScheduledCrossingDateUtc: DateTime.UtcNow.AddHours(1),
            Notes: null
        );

        var result = await service.CreateCrossingAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("sello de alta seguridad");
    }

    [Fact]
    public async Task UpdateCrossingStatus_ShouldRecordCheckpoint_AndAdvanceStatus()
    {

        var sp = BuildServiceProvider();
        var service = sp.GetRequiredService<IInternationalDispatchService>();

        var createDto = new CreateTransferCrossingDto(
            CompanyId: 1,
            AssignmentOrderId: 1002,
            CustomerId: 51,
            CustomerName: "Caterpillar",
            IsCompanyOwnedVehicle: true,
            TractorUnitId: 2,
            TractorUnitCode: "TR-02",
            Trailer1Id: 12,
            Trailer1Code: "REM-12",
            Trailer2Id: null,
            Trailer2Code: null,
            TransferDriverId: 2,
            TransferDriverFullName: "Carlos Gómez",
            DriverGafeteUnico: "GUT-NL-02",
            DriverFastCardId: null,
            ThirdPartyCarrierId: null,
            ThirdPartyCarrierName: null,
            CrossingType: TransferCrossingType.ExportacionMexUsa,
            CustomsBridgeName: "Puente Colombia",
            CustomsPortCode: "240",
            OriginLocation: "Patio Colombia",
            DestinationLocation: "Laredo TX",
            DodaQrBarcode: "DODA|CAT|2026",
            MexicanCustomsPedimentoNumber: "26-24-3456-7001235",
            UsCustomsEntryNumber: null,
            SecuritySealNumber: "SEAL-002",
            CrossingCost: 260.00m,
            Currency: "USD",
            ScheduledCrossingDateUtc: DateTime.UtcNow,
            Notes: null
        );

        var created = await service.CreateCrossingAsync(createDto);

        var updateDto = new UpdateTransferCrossingStatusDto(
            Id: created.Value.Id,
            NewStatus: TransferCrossingStatus.EnTransitoPuente,
            SatResult: SatCustomsInspectionResult.VerdeDesaduanamientoLibre,
            CbpStatus: CbpInspectionStatus.PendienteInspeccion,
            IsDryRun: false,
            DryRunReason: null,
            CheckpointStage: "GaritaMexicanaModulacion",
            LocationName: "Aduana Colombia NL",
            BridgeWaitTimeMinutes: 25,
            Observations: "Lectura DODA exitosa, semáforo verde",
            ReportedByUser: "OPERADOR_TRANSFER"
        );

        var result = await service.UpdateCrossingStatusAsync(updateDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(TransferCrossingStatus.EnTransitoPuente);
        result.Value.SatInspectionResult.Should().Be(SatCustomsInspectionResult.VerdeDesaduanamientoLibre);
        result.Value.ActualDepartureUtc.Should().NotBeNull();
        result.Value.Checkpoints.Should().HaveCount(2);
    }

}
