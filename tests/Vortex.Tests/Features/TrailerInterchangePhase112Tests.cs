using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class TrailerInterchangePhase112Tests
{
    private readonly VortexDbContext _context;
    private readonly Mock<ITenantPolicyProvider> _mockPolicyProvider;
    private readonly TrailerInterchangeService _service;

    public TrailerInterchangePhase112Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TrailerInterchangeTestDb_{Guid.NewGuid()}")
            .Options;

        _context = new VortexDbContext(options);
        _mockPolicyProvider = new Mock<ITenantPolicyProvider>();

        _mockPolicyProvider.Setup(p => p.GetPolicy<ITrailerInterchangePolicy>(1))
            .Returns(new DefaultTrailerInterchangePolicy());
        _mockPolicyProvider.Setup(p => p.GetPolicy<ITrailerInterchangePolicy>(2))
            .Returns(new StrictProfileTrailerInterchangePolicy());

        var createInterchangeValidator = new CreateTrailerInterchangeValidator();
        var addDamageValidator = new AddTrailerDamageValidator();
        var createLineValidator = new CreateTrailerLineOwnerValidator();
        var registerMovementValidator = new RegisterYardMovementValidator();
        var registerTractorValidator = new RegisterAuthorizedTractorValidator();

        _service = new TrailerInterchangeService(
            _context,
            _mockPolicyProvider.Object,
            createInterchangeValidator,
            addDamageValidator,
            createLineValidator,
            registerMovementValidator,
            registerTractorValidator
        );
    }

    [Fact]
    public async Task CreateTrailerLine_WithValidData_ReturnsSuccess()
    {
        var dto = new CreateTrailerLineOwnerDto(
            CompanyId: 1,
            LineCode: "SWFT",
            LineName: "Swift Transportation Inc.",
            ScacCode: "SWFT",
            Country: "US",
            ContactEmail: "interchange@swift.com",
            ContactPhone: "+1-800-555-1234",
            FreeDaysAllowed: 5,
            DefaultDailyPerDiemUsd: 50.00m
        );

        var result = await _service.CreateTrailerLineAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.LineCode.Should().Be("SWFT");
        result.Value.ScacCode.Should().Be("SWFT");
        result.Value.FreeDaysAllowed.Should().Be(5);
        result.Value.DefaultDailyPerDiemUsd.Should().Be(50.00m);
    }

    [Fact]
    public async Task CreateTrailerInterchange_WithDamages_GeneratesFolioAndSignature()
    {

        var lineRes = await _service.CreateTrailerLineAsync(new CreateTrailerLineOwnerDto(
            1, "WERN", "Werner Enterprises", "WERN", "US", null, null, 5, 45.00m));

        var damages = new List<AddTrailerDamageDto>
        {
            new AddTrailerDamageDto(
                CompanyId: 1,
                TrailerInterchangeRecordId: 0,
                DamageClassificationId: null,
                DamageSeverity: "MODERADO",
                DamageLocation: "LATERAL_DERECHO",
                SpecificComponent: "Panel de aluminio perforado por montacargas",
                ResponsibleParty: "CLIENTE_CARGADOR",
                EstimatedRepairCostUsd: 250.00m,
                RequiresImmediateRepair: false,
                HasPhotographicEvidence: true,
                PhotographicEvidenceUrl: "/storage/damages/panel_right_01.jpg",
                InspectorComments: "Orificio de 10 cm"
            )
        };

        var dto = new CreateTrailerInterchangeDto(
            CompanyId: 1,
            InterchangeType: "ENTRADA_PATIO",
            TrailerNumber: "TR-53901",
            TrailerLineOwnerId: lineRes.Value!.Id,
            PlateNumber: "R88291",
            PlateState: "TX",
            TrailerType: "CAJA_SECA_53",
            TractorId: 10,
            TractorEconomicNumber: "T-204",
            DriverId: 5,
            DriverFullName: "Juan Pérez Sánchez",
            TransferCarrierName: "Transfer Express S.A.",
            YardLocationCode: "PATIO-NUEVO-LAREDO",
            InspectionBay: "BAHIA-EIR-02",
            SealNumber1: "SEAL-US-994821",
            SealNumber2: null,
            SealStatus: "INTACTO",
            InspectorName: "Ing. Carlos Mendoza (Inspector EIR)",
            DriverSignatureToken: "SIG-DRIVER-TOKEN-OK",
            InspectorSignatureToken: "SIG-INSPECTOR-TOKEN-OK",
            Notes: "Ingreso regular de cruce internacional",
            InitialDamages: damages
        );

        var result = await _service.CreateInterchangeAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.InterchangeFolio.Should().StartWith("EIR-");
        result.Value.TrailerNumber.Should().Be("TR-53901");
        result.Value.TotalDamagesCount.Should().Be(1);
        result.Value.TotalEstimatedRepairCostUsd.Should().Be(250.00m);
        result.Value.EirDigitalSignatureSha256.Should().NotBeNullOrWhiteSpace();
        result.Value.Damages.Should().HaveCount(1);
    }

    [Fact]
    public async Task CloseInterchange_UpdatesStatusToClosed()
    {
        var lineRes = await _service.CreateTrailerLineAsync(new CreateTrailerLineOwnerDto(
            1, "SCHN", "Schneider National", "SNLU", "US", null, null, 4, 60.00m));

        var createRes = await _service.CreateInterchangeAsync(new CreateTrailerInterchangeDto(
            CompanyId: 1,
            InterchangeType: "ENTRADA_PATIO",
            TrailerNumber: "SNLU-53011",
            TrailerLineOwnerId: lineRes.Value!.Id,
            PlateNumber: "P-44910",
            PlateState: "IL",
            TrailerType: "CAJA_SECA_53",
            TractorId: null,
            TractorEconomicNumber: "T-101",
            DriverId: null,
            DriverFullName: "Mario Estrada",
            TransferCarrierName: "Schneider México",
            YardLocationCode: "PATIO-CENTRAL",
            InspectionBay: "BAHIA-01",
            SealNumber1: "SEAL-9001",
            SealNumber2: null,
            SealStatus: "INTACTO",
            InspectorName: "Inspector General",
            DriverSignatureToken: "SIG-1",
            InspectorSignatureToken: "SIG-2",
            Notes: null,
            InitialDamages: null
        ));

        var closeDto = new CloseTrailerInterchangeDto(
            CompanyId: 1,
            InterchangeId: createRes.Value!.Id,
            ClosedBy: "Supervisor Patio",
            FinalNotes: "Remolque descargado e inspeccionado sin novedades"
        );

        var closeRes = await _service.CloseInterchangeAsync(closeDto);

        closeRes.IsSuccess.Should().BeTrue();
        closeRes.Value!.Status.Should().Be("CERRADO");
        closeRes.Value.Notes.Should().Contain("Cierre: Remolque descargado");
    }

    [Fact]
    public async Task AddDamage_ToExistingInterchange_RecalculatesTotals()
    {
        var lineRes = await _service.CreateTrailerLineAsync(new CreateTrailerLineOwnerDto(
            1, "KNIG", "Knight Transportation", "KNIG", "US", null, null, 5, 50.00m));

        var interchangeRes = await _service.CreateInterchangeAsync(new CreateTrailerInterchangeDto(
            CompanyId: 1,
            InterchangeType: "ENTRADA_PATIO",
            TrailerNumber: "KNIG-44921",
            TrailerLineOwnerId: lineRes.Value!.Id,
            PlateNumber: "KN-9912",
            PlateState: "AZ",
            TrailerType: "CAJA_SECA_53",
            TractorId: null,
            TractorEconomicNumber: "T-303",
            DriverId: null,
            DriverFullName: "Raúl Vázquez",
            TransferCarrierName: "Knight Transfer",
            YardLocationCode: "PATIO-NUEVO-LAREDO",
            InspectionBay: "BAHIA-03",
            SealNumber1: "SEAL-KN-1",
            SealNumber2: null,
            SealStatus: "INTACTO",
            InspectorName: "Inspector Patio",
            DriverSignatureToken: "SIG-OK",
            InspectorSignatureToken: "SIG-OK",
            Notes: null,
            InitialDamages: null
        ));

        var addDamageDto = new AddTrailerDamageDto(
            CompanyId: 1,
            TrailerInterchangeRecordId: interchangeRes.Value!.Id,
            DamageClassificationId: null,
            DamageSeverity: "ESTRUCTURAL",
            DamageLocation: "TRASERO_PUERTAS",
            SpecificComponent: "Bisagra inferior de puerta derecha zafada",
            ResponsibleParty: "TRANSPORTISTA_TRANSFER",
            EstimatedRepairCostUsd: 450.00m,
            RequiresImmediateRepair: true,
            HasPhotographicEvidence: true,
            PhotographicEvidenceUrl: "/storage/damages/door_hinge.jpg",
            InspectorComments: "No cierra herméticamente"
        );

        var addDamageRes = await _service.CreateDamageAsync(addDamageDto);

        addDamageRes.IsSuccess.Should().BeTrue();
        addDamageRes.Value!.EstimatedRepairCostUsd.Should().Be(450.00m);

        var updatedInterchange = await _service.GetInterchangeByIdAsync(interchangeRes.Value!.Id, 1);
        updatedInterchange.Value!.TotalDamagesCount.Should().Be(1);
        updatedInterchange.Value.TotalEstimatedRepairCostUsd.Should().Be(450.00m);
        updatedInterchange.Value.HasPreExistingDamage.Should().BeTrue();
    }

    [Fact]
    public async Task RegisterYardMovement_AndCalculateDemurrage_ComputesCorrectly()
    {
        var lineRes = await _service.CreateTrailerLineAsync(new CreateTrailerLineOwnerDto(
            1, "JBHT", "J.B. Hunt Transport Services", "JBHT", "US", null, null, 5, 50.00m));

        var movementRes = await _service.CreateYardMovementAsync(new RegisterYardMovementDto(
            CompanyId: 1,
            TrailerNumber: "JBHT-538190",
            TrailerLineOwnerId: lineRes.Value!.Id,
            MovementType: "INGRESO_PATIO",
            SourceYardLocation: "ACCESO_SUR",
            DestinationYardLocation: "PATIO_CENTRAL",
            SourceBayNumber: "BAHIA-01",
            DestinationBayNumber: "BAHIA-15",
            TractorEconomicNumber: "T-501",
            DriverFullName: "Héctor Gómez",
            RelatedOrderId: null,
            RelatedOrderFolio: "ORD-9912",
            Observations: "Caja en estadía para carga posterior"
        ));

        movementRes.IsSuccess.Should().BeTrue();

        var movementEntity = await _context.ForeignTrailerYardMovements.FindAsync(movementRes.Value!.Id);
        movementEntity!.EntryDateUtc = DateTime.UtcNow.AddDays(-10);
        await _context.SaveChangesAsync();

        var demurrageRes = await _service.CalculateDemurrageAsync(new CalculateTrailerDemurrageDto(
            MovementId: movementRes.Value!.Id,
            CompanyId: 1,
            CalculationAsOfDateUtc: DateTime.UtcNow
        ));

        demurrageRes.IsSuccess.Should().BeTrue();
        demurrageRes.Value!.DaysInYard.Should().Be(10);
        demurrageRes.Value.FreeDaysGranted.Should().Be(5);
        demurrageRes.Value.BillableDemurrageDays.Should().Be(5); 
        demurrageRes.Value.DailyPerDiemRateUsd.Should().Be(50.00m);
        demurrageRes.Value.TotalDemurrageUsd.Should().Be(250.00m); 
        demurrageRes.Value.Status.Should().Be("EN_DEMORAS");
        demurrageRes.Value.CalculationTokenSha256.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task MultiTenantPolicy_Standard_vs_Specialized_AppliesDifferentRules()
    {
        var tcuPolicy = _mockPolicyProvider.Object.GetPolicy<ITrailerInterchangePolicy>(1);
        var rloPolicy = _mockPolicyProvider.Object.GetPolicy<ITrailerInterchangePolicy>(2);

        tcuPolicy.GetFreeDaysAllowed("US").Should().Be(5);
        tcuPolicy.GetDefaultDailyPerDiemUsd("US").Should().Be(45.00m);
        tcuPolicy.RequiresHighSecurityCtpatInspection().Should().BeFalse();
        tcuPolicy.GetMinimumInspectionQuadrants().Should().Be(4);

        rloPolicy.GetFreeDaysAllowed("US").Should().Be(3);
        rloPolicy.GetDefaultDailyPerDiemUsd("US").Should().Be(75.00m);
        rloPolicy.RequiresHighSecurityCtpatInspection().Should().BeTrue();
        rloPolicy.RequiresPhotographicEvidenceForAllDamages().Should().BeTrue();
        rloPolicy.GetMinimumInspectionQuadrants().Should().Be(7);
    }

    [Fact]
    public async Task RegisterAuthorizedTractor_WithValidVin_Succeeds()
    {
        var dto = new RegisterAuthorizedTractorDto(
            CompanyId: 1,
            UnitEconomicNumber: "TR-881",
            VinNumber: "3AKJHHDR5LS994821", 
            PlateNumber: "44-AA-9K",
            DotNumber: "USDOT-1049281",
            McNumber: "MC-884102",
            HasCtpatCertification: true,
            HasFastApprovedPermit: true,
            AxleCount: 3,
            Notes: "Tractocamión certificado para transfer internacional"
        );

        var result = await _service.CreateAuthorizedTractorAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.UnitEconomicNumber.Should().Be("TR-881");
        result.Value.VinNumber.Should().Be("3AKJHHDR5LS994821");
        result.Value.HasCtpatCertification.Should().BeTrue();
    }
}
