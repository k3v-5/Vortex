using System;
using System.Threading.Tasks;
using FluentAssertions;
using Vortex.Application.Dtos;
using Xunit;

namespace Vortex.Tests.Features;

public class CargoInsuranceTests : CargoInsuranceTestBase
{
    [Fact]
    public async Task CargoInsuranceService_CreatePolicyAndGetById_Succeeds()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var dto = new CreateVehicleCargoInsurancePolicyDto(
            PolicyFolio: "POL-TEST-2026-001",
            InsuranceCarrierName: "Quálitas Compañía de Seguros",
            PolicyType: "VEHICULO_AMPLIA",
            UnitId: 10,
            UnitEconomicNumber: "T-900",
            TrailerId: 5,
            TrailerEconomicNumber: "R-500",
            PolicyStartUtc: DateTime.UtcNow,
            PolicyExpirationUtc: DateTime.UtcNow.AddYears(1),
            InsuredSumAmount: 4000000m,
            AnnualPremiumAmount: 75000m,
            DeductiveMaterialDamagePercent: 5.0m,
            DeductiveTotalTheftPercent: 10.0m,
            DeductiveCargoPercent: 10.0m,
            Currency: "MXN",
            ContactPhoneEmergency: "800-800-2880",
            AgentBrokerName: "Broker Monterrey",
            Notes: "Póliza de prueba unitaria");

        var createResult = await service.CreatePolicyAsync(dto, 1, "TEST_USER");
        createResult.IsSuccess.Should().BeTrue();
        createResult.Value.PolicyFolio.Should().Be("POL-TEST-2026-001");
        createResult.Value.PolicyStatus.Should().Be("VIGENTE");

        var getResult = await service.GetPolicyByIdAsync(createResult.Value.Id, 1);
        getResult.IsSuccess.Should().BeTrue();
        getResult.Value.InsuranceCarrierName.Should().Be("Quálitas Compañía de Seguros");
    }

    [Fact]
    public async Task CargoInsuranceService_ReportSiniestroAndRegisterAdjusterAssessment_Succeeds()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var siniestroDto = new CreateAccidentSiniestroRecordDto(
            InsuranceReportNumber: "REP-CABINA-449102",
            InsurancePolicyId: null,
            AssignmentOrderId: 101,
            AssignmentOrderFolio: "OA-2026-901",
            UnitId: 1,
            UnitEconomicNumber: "T-101",
            TrailerEconomicNumber: "R-5301",
            OperatorEmployeeId: 10,
            OperatorName: "Gerardo Almaguer",
            IncidentDateUtc: DateTime.UtcNow.AddHours(-3),
            HighwayLocationDescription: "Carretera Saltillo - Monterrey Km 24",
            Latitude: 25.4200m,
            Longitude: -100.9800m,
            SiniestroType: "COLISION",
            SiniestroSeverity: "MODERADO",
            HasInjuries: false,
            InjuredPersonsCount: 0,
            HasFatalities: false,
            FatalitiesCount: 0,
            IsCompanyAtFault: false,
            RequiresCraneTowTruck: false,
            TowYardLocation: string.Empty,
            DriverDeclarationStatement: "Frenado de emergencia por objeto en carril.",
            LegalRepresentativeAssigned: "Lic. Treviño",
            Notes: "Reportado a cabina de Quálitas");

        var siniestroResult = await service.CreateSiniestroAsync(siniestroDto, 1, "OPERADOR_RADIO");
        siniestroResult.IsSuccess.Should().BeTrue();
        siniestroResult.Value.SiniestroFolio.Should().StartWith("SIN-");
        siniestroResult.Value.SiniestroStatus.Should().Be("REPORTADO");

        var assessmentDto = new RegisterAdjusterAssessmentDto(
            AccidentSiniestroRecordId: siniestroResult.Value.Id,
            AdjusterFullName: "Ing. Roberto Cantú",
            InsuranceCompanyName: "Quálitas",
            AdjusterLicenseNumber: "CNSF-88219",
            AdjusterContactPhone: "818-999-0011",
            ResponsibilityVerdict: "NO_RESPONSABLE_TERCERO_PAGA",
            TractorDamageVerdict: "REPARABLE_TALLER",
            TrailerDamageVerdict: "SIN_DANO",
            CargoDamageVerdict: "SIN_DANO",
            EstimatedTractorRepairCost: 65000m,
            EstimatedTrailerRepairCost: 0m,
            EstimatedCargoLossCost: 0m,
            EstimatedThirdPartyDamageCost: 0m,
            DeductiblePayableAmount: 0m,
            AssignedWorkshopName: "Taller Camiones del Norte",
            SettlementAgreementNumber: "CONV-QUAL-9812",
            AssessmentNotes: "El tercero aceptó culpa en el acta.");

        var assessmentResult = await service.CreateAdjusterAssessmentAsync(assessmentDto, 1, "PERITO_SEGUROS");
        assessmentResult.IsSuccess.Should().BeTrue();
        assessmentResult.Value.ResponsibilityVerdict.Should().Be("NO_RESPONSABLE_TERCERO_PAGA");

        var updatedSiniestro = await service.GetSiniestroByIdAsync(siniestroResult.Value.Id, 1);
        updatedSiniestro.Value.SiniestroStatus.Should().Be("DICTAMINADO");
    }

    [Fact]
    public async Task CargoInsuranceService_CreateAndResolveCargoDamageClaim_DistributesLiabilityCorrectly()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var claimDto = new CreateCargoDamageClaimRecordDto(
            AccidentSiniestroRecordId: null,
            AssignmentOrderId: 202,
            AssignmentOrderFolio: "OA-2026-202",
            CustomerId: 50,
            CustomerBusinessName: "Nemak México S.A.",
            GoodsDescription: "Monoblocks de Aluminio para Motor",
            SerialOrVinNumber: "LOT-NEMAK-9921",
            DamageOrigin: "FRENADO_EMERGENCIA",
            DamageExternalPart: "PE (Embalaje Tarima)",
            DamageType: "TD (Fisura Mecánica)",
            DamageSeverity: "SD (Leve)",
            ClaimedDamageAmount: 50000m,
            IsOperatorNegligent: true,
            OperatorMonthlySalary: 15000m,
            ResolutionNotes: "Reclamación presentada en descarga de planta García.");

        var createResult = await service.CreateCargoDamageClaimAsync(claimDto, 1, "ATN_CLIENTES");
        createResult.IsSuccess.Should().BeTrue();
        createResult.Value.ClaimFolio.Should().StartWith("CLM-");
        createResult.Value.ClaimStatus.Should().Be("ABIERTO");
        createResult.Value.AssessedDamageAmount.Should().Be(50000m);

        createResult.Value.DeductibleApplicableAmount.Should().Be(5000m);
        createResult.Value.CompanyAbsorbedAmount.Should().Be(2500m);
        createResult.Value.OperatorLiabilityAmount.Should().Be(2500m);

        var resolveResult = await service.ResolveCargoDamageClaimAsync(
            createResult.Value.Id,
            "INDEMNIZADO_ASEGURADORA",
            "Aseguradora autorizó indemnización directa a Nemak.",
            1,
            "JURIDICO");

        resolveResult.IsSuccess.Should().BeTrue();
        resolveResult.Value.ClaimStatus.Should().Be("FINIQUITADO");
        resolveResult.Value.ResolutionType.Should().Be("INDEMNIZADO_ASEGURADORA");
    }

    [Fact]
    public async Task CargoInsuranceService_RegisterIndemnificationRecovery_UpdatesTotalsAndResolvesSiniestro()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var siniestroDto = new CreateAccidentSiniestroRecordDto(
            InsuranceReportNumber: "REP-INIC-9921",
            InsurancePolicyId: null,
            AssignmentOrderId: null,
            AssignmentOrderFolio: null,
            UnitId: 2,
            UnitEconomicNumber: "T-202",
            TrailerEconomicNumber: null,
            OperatorEmployeeId: 1,
            OperatorName: "Juan Pérez",
            IncidentDateUtc: DateTime.UtcNow.AddDays(-2),
            HighwayLocationDescription: "Carretera Federal 57 Km 100",
            Latitude: null,
            Longitude: null,
            SiniestroType: "ROBO_CARGA",
            SiniestroSeverity: "GRAVE",
            HasInjuries: false,
            InjuredPersonsCount: 0,
            HasFatalities: false,
            FatalitiesCount: 0,
            IsCompanyAtFault: false,
            RequiresCraneTowTruck: false,
            TowYardLocation: string.Empty,
            DriverDeclarationStatement: "Asalto a mano armada.",
            LegalRepresentativeAssigned: "Lic. Treviño",
            Notes: string.Empty);

        var siniestro = await service.CreateSiniestroAsync(siniestroDto, 1, "RADIO");

        var recoveryDto = new RegisterIndemnificationRecoveryDto(
            AccidentSiniestroRecordId: siniestro.Value.Id,
            CargoDamageClaimRecordId: null,
            InsuranceCarrierName: "GNP Seguros",
            PaymentConcept: "INDEMNIZACION_CARGA",
            IndemnifiedGrossAmount: 250000m,
            DeductibleSubtractedAmount: 25000m,
            Currency: "MXN",
            PaymentMethod: "TRANSFERENCIA_SPEI",
            BankReferenceTrackingNumber: "SPEI-GNP-99821038",
            BankAccountId: 1,
            Notes: "Finiquito total de aseguradora por robo de carga");

        var recoveryResult = await service.CreateIndemnificationRecoveryAsync(recoveryDto, 1, "TESORERIA");
        recoveryResult.IsSuccess.Should().BeTrue();
        recoveryResult.Value.RecoveryFolio.Should().StartWith("REC-");
        recoveryResult.Value.NetSettlementPaidAmount.Should().Be(225000m);
        recoveryResult.Value.RecoveryStatus.Should().Be("RECUPERADO");

        var pagedRecoveries = await service.GetIndemnificationsAsync(1, 1, 10);
        pagedRecoveries.TotalCount.Should().Be(1);
    }

    [Fact]
    public async Task CargoInsuranceService_GetDashboardSummary_ReturnsAccurateMetrics()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        await service.CreatePolicyAsync(new CreateVehicleCargoInsurancePolicyDto(
            PolicyFolio: "POL-DASH-1",
            InsuranceCarrierName: "GNP",
            PolicyType: "AMPLIA",
            UnitId: 1,
            UnitEconomicNumber: "T-100",
            TrailerId: null,
            TrailerEconomicNumber: null,
            PolicyStartUtc: DateTime.UtcNow.AddMonths(-1),
            PolicyExpirationUtc: DateTime.UtcNow.AddMonths(11),
            InsuredSumAmount: 2000000m,
            AnnualPremiumAmount: 50000m,
            DeductiveMaterialDamagePercent: 5m,
            DeductiveTotalTheftPercent: 10m,
            DeductiveCargoPercent: 10m,
            Currency: "MXN",
            ContactPhoneEmergency: null,
            AgentBrokerName: null,
            Notes: string.Empty), 1, "USER");

        var siniestro = await service.CreateSiniestroAsync(new CreateAccidentSiniestroRecordDto(
            InsuranceReportNumber: "REP-DASH-1",
            InsurancePolicyId: null,
            AssignmentOrderId: null,
            AssignmentOrderFolio: null,
            UnitId: 1,
            UnitEconomicNumber: "T-100",
            TrailerEconomicNumber: null,
            OperatorEmployeeId: 1,
            OperatorName: "Operador Test",
            IncidentDateUtc: DateTime.UtcNow,
            HighwayLocationDescription: "Carretera 57",
            Latitude: null,
            Longitude: null,
            SiniestroType: "COLISION",
            SiniestroSeverity: "LEVE",
            HasInjuries: false,
            InjuredPersonsCount: 0,
            HasFatalities: false,
            FatalitiesCount: 0,
            IsCompanyAtFault: false,
            RequiresCraneTowTruck: false,
            TowYardLocation: string.Empty,
            DriverDeclarationStatement: string.Empty,
            LegalRepresentativeAssigned: string.Empty,
            Notes: string.Empty), 1, "USER");

        await service.CreateCargoDamageClaimAsync(new CreateCargoDamageClaimRecordDto(
            AccidentSiniestroRecordId: siniestro.Value.Id,
            AssignmentOrderId: 100,
            AssignmentOrderFolio: "OA-100",
            CustomerId: 1,
            CustomerBusinessName: "Cliente Test",
            GoodsDescription: "Carga Test",
            SerialOrVinNumber: null,
            DamageOrigin: "ACCIDENTE_VIAL",
            DamageExternalPart: "Caja",
            DamageType: "Golpe",
            DamageSeverity: "Leve",
            ClaimedDamageAmount: 20000m,
            IsOperatorNegligent: false,
            OperatorMonthlySalary: 0m,
            ResolutionNotes: string.Empty), 1, "USER");

        var summaryResult = await service.GetDashboardSummaryAsync(1);
        summaryResult.IsSuccess.Should().BeTrue();
        var summary = summaryResult.Value;
        summary.ActivePoliciesCount.Should().Be(1);
        summary.ActiveSiniestrosCount.Should().Be(1);
        summary.PendingClaimsCount.Should().Be(1);
        summary.TotalClaimedAmount.Should().Be(20000m);
    }
}
