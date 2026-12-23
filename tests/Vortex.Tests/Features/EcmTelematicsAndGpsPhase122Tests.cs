using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Xunit;
using static Vortex.Tests.Features.EcmTelematicsAndGpsTestHelper;

namespace Vortex.Tests.Features;

public class EcmTelematicsAndGpsPhase122Tests
{
    [Fact]
    public void Policy_Standard_Should_Allow_3_Point_5_Percent_Tolerance()
    {
        var policy = new EcmTelematicsAndGpsDefaultPolicy();
        policy.CompanyId.Should().Be(1);
        policy.MaxAllowedOdometerDeviationPercentage.Should().Be(3.5m);

        var result = policy.CalculateEcmAuditMetrics(1000m, 1020m, 400m, 405m, 24.50m, true);
        result.ExceedsTolerance.Should().BeFalse();
        result.RecommendedAuditStatus.Should().Be("Conciliated");
        result.CalculatedDeductionAmount.Should().Be(0m);
    }

    [Fact]
    public void Policy_Specialized_Should_Enforce_Strict_1_Point_5_Percent_Tolerance_And_Deductions()
    {
        var policy = new EcmTelematicsAndGpsSpecializedPolicy();
        policy.CompanyId.Should().Be(2);
        policy.MaxAllowedOdometerDeviationPercentage.Should().Be(1.5m);

        var result = policy.CalculateEcmAuditMetrics(1000m, 1020m, 400m, 420m, 25.00m, true);
        result.ExceedsTolerance.Should().BeTrue();
        result.ExcessFuelConsumedLiters.Should().Be(20m);
        result.CalculatedDeductionAmount.Should().Be(500m); 
        result.RecommendedAuditStatus.Should().Be("AuthorizedDeduction");
    }

    [Fact]
    public void Policy_Severity_Should_Differentiate_Speed_And_Braking()
    {
        var defaultPolicy = new EcmTelematicsAndGpsDefaultPolicy();
        var specializedPolicy = new EcmTelematicsAndGpsSpecializedPolicy();

        defaultPolicy.EvaluateEngineEventSeverity("ExcessiveSpeed", 85m, 10).Should().Be("Medium");
        specializedPolicy.EvaluateEngineEventSeverity("ExcessiveSpeed", 85m, 10).Should().Be("Critical");

        defaultPolicy.EvaluateEngineEventSeverity("PanicButton", 1m, 1).Should().Be("Critical");
        specializedPolicy.EvaluateEngineEventSeverity("PanicButton", 1m, 1).Should().Be("Critical");
    }

    [Fact]
    public void Policy_Hmac_Token_Should_Generate_Valid_Hex_String()
    {
        var defaultPolicy = new EcmTelematicsAndGpsDefaultPolicy();
        var token = defaultPolicy.GenerateSecurityHmacToken(10, 1, 9500m, "SUPERVISOR_VTX");

        token.Should().NotBeNullOrWhiteSpace();
        token.Length.Should().Be(64); 
    }

    [Fact]
    public async Task Validator_RegisterEcmDownload_Should_Fail_When_Values_Are_Invalid()
    {
        var validator = new RegisterEcmDownloadRequestValidator();
        var request = new RegisterEcmDownloadRequest(
            UnitId: 0,
            DriverId: 0,
            EngineBrand: "",
            EcmOdometrosKm: -10m,
            GpsOdometrosKm: -5m,
            EngineTotalHours: 0,
            IdleHours: 0,
            TotalFuelConsumedLiters: -1m,
            IdleFuelConsumedLiters: 0,
            FuelPumpDispensedLiters: 0,
            UnitCostPerLiter: 0,
            ExtractionCost: -50m,
            DriverResponsible: false,
            Notes: null
        );

        var result = await validator.ValidateAsync(request);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCountGreaterOrEqualTo(5);
    }

    [Fact]
    public async Task Validator_RegisterExternalGpsHardware_Should_Validate_Imei_And_Carrier()
    {
        var validator = new RegisterExternalGpsHardwareRequestValidator();
        var request = new RegisterExternalGpsHardwareRequest(
            UnitId: 1,
            ProviderName: "SAMSARA",
            DeviceType: "TractorModem",
            SerialNumber: "SN-987654",
            Imei: "123", 
            SimCardIccid: "",
            Carrier: "",
            PhoneNumber: null,
            MonthlyServiceCost: -100m,
            Notes: null
        );

        var result = await validator.ValidateAsync(request);
        result.IsValid.Should().BeFalse();
        result.Errors.Any(e => e.PropertyName == "Imei").Should().BeTrue();
        result.Errors.Any(e => e.PropertyName == "Carrier").Should().BeTrue();
    }

    [Fact]
    public async Task Service_RegisterEcmDownload_Should_Create_Record_And_Calculate_Metrics()
    {
        using var db = CreateInMemoryDbContext();
        var tenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        var service = CreateService(db, tenantContext);

        var request = new RegisterEcmDownloadRequest(
            UnitId: 1,
            DriverId: 1,
            EngineBrand: "CUMMINS_INSITE",
            EcmOdometrosKm: 150000m,
            GpsOdometrosKm: 149500m,
            EngineTotalHours: 3500m,
            IdleHours: 320m,
            TotalFuelConsumedLiters: 48000m,
            IdleFuelConsumedLiters: 1200m,
            FuelPumpDispensedLiters: 48200m,
            UnitCostPerLiter: 24.50m,
            ExtractionCost: 450m,
            DriverResponsible: true,
            Notes: "Lectura preventiva de taller central"
        );

        var result = await service.CreateEcmDownloadAsync(request);
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.DownloadFolio.Should().StartWith("ECM-");
        result.Value.UnitEconomicNumber.Should().Be("T-101");
        result.Value.DriverFullName.Should().Be("Juan Pérez");
        result.Value.FuelEfficiencyKmPerLiter.Should().BeGreaterThan(0);
        result.Value.ExtractionCostStatus.Should().Be("PendingAuth");

        var recordInDb = await db.EcmDownloadAuditRecords.FirstOrDefaultAsync(r => r.Id == result.Value.Id);
        recordInDb.Should().NotBeNull();
    }

    [Fact]
    public async Task Service_ReviewEcmAudit_Should_Update_Decision_And_Deduction()
    {
        using var db = CreateInMemoryDbContext();
        var tenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        var service = CreateService(db, tenantContext);

        var initial = await service.CreateEcmDownloadAsync(new RegisterEcmDownloadRequest(
            UnitId: 1,
            DriverId: 1,
            EngineBrand: "DETROIT_DDEC",
            EcmOdometrosKm: 120000m,
            GpsOdometrosKm: 125000m, 
            EngineTotalHours: 2800m,
            IdleHours: 200m,
            TotalFuelConsumedLiters: 38000m,
            IdleFuelConsumedLiters: 800m,
            FuelPumpDispensedLiters: 38400m,
            UnitCostPerLiter: 24.50m,
            ExtractionCost: 0m,
            DriverResponsible: true,
            Notes: null
        ));

        var reviewRequest = new ReviewEcmAuditRequest(
            RecordId: initial.Value.Id,
            DecisionStatus: "AuthorizedDeduction",
            FinalDeductionAmount: 980m,
            ReviewNotes: "Aprobada deducción parcial por litros no aclarados en ruta."
        );

        var reviewResult = await service.ReviewEcmAuditAsync(reviewRequest);
        reviewResult.IsSuccess.Should().BeTrue();
        reviewResult.Value.AuditStatus.Should().Be("AuthorizedDeduction");
        reviewResult.Value.DeductionAmountToDriver.Should().Be(980m);
        reviewResult.Value.ReviewedBy.Should().Be("USER_TEST");
    }

    [Fact]
    public async Task Service_AuthorizeExtractionCost_Should_Update_Status()
    {
        using var db = CreateInMemoryDbContext();
        var tenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        var service = CreateService(db, tenantContext);

        var initial = await service.CreateEcmDownloadAsync(new RegisterEcmDownloadRequest(
            UnitId: 1,
            DriverId: 1,
            EngineBrand: "VOLVO_VCF",
            EcmOdometrosKm: 100000m,
            GpsOdometrosKm: 100100m,
            EngineTotalHours: 2500m,
            IdleHours: 150m,
            TotalFuelConsumedLiters: 31000m,
            IdleFuelConsumedLiters: 500m,
            FuelPumpDispensedLiters: 31050m,
            UnitCostPerLiter: 24.50m,
            ExtractionCost: 600m,
            DriverResponsible: false,
            Notes: "Extracción foránea por falla mecánica"
        ));

        var authRequest = new AuthorizeExtractionCostRequest(
            RecordId: initial.Value.Id,
            IsAuthorized: true,
            AuthorizationNotes: "VoBo de Gerencia de Mantenimiento para viático"
        );

        var authResult = await service.AuthorizeExtractionCostAsync(authRequest);
        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.ExtractionCostStatus.Should().Be("Authorized");
    }

    [Fact]
    public async Task Service_LogCriticalEngineEvent_And_Resolve_Should_Succeed()
    {
        using var db = CreateInMemoryDbContext();
        var tenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        var service = CreateService(db, tenantContext);

        var eventReq = new LogCriticalEngineEventRequest(
            UnitId: 1,
            DriverId: 1,
            DownloadRecordId: null,
            EventType: "HardBraking",
            MetricValue: 14.5m,
            MetricUnit: "km/h",
            ThresholdLimit: 12.0m,
            DurationSeconds: 2,
            Latitude: 25.6866,
            Longitude: -100.3161,
            GeographicReference: "Libramiento Noreste Km 18",
            ResolutionComments: null
        );

        var logResult = await service.LogCriticalEngineEventAsync(eventReq);
        logResult.IsSuccess.Should().BeTrue();
        logResult.Value.Severity.Should().Be("High");
        logResult.Value.IsResolved.Should().BeFalse();

        var resolveResult = await service.ResolveCriticalEventAsync(new ResolveCriticalEventRequest(
            EventId: logResult.Value.Id,
            ResolutionComments: "Se capacitó al operador en manejo defensivo y distancia de frenado."
        ));

        resolveResult.IsSuccess.Should().BeTrue();
        resolveResult.Value.IsResolved.Should().BeTrue();
        resolveResult.Value.ResolutionComments.Should().Contain("manejo defensivo");
    }

    [Fact]
    public async Task Service_RegisterExternalGpsHardware_And_StatusUpdate_Should_Work()
    {
        using var db = CreateInMemoryDbContext();
        var tenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        var service = CreateService(db, tenantContext);

        var hardwareReq = new RegisterExternalGpsHardwareRequest(
            UnitId: 1,
            ProviderName: "SAMSARA",
            DeviceType: "TractorModem",
            SerialNumber: "SAM-887766",
            Imei: "354890123456789",
            SimCardIccid: "8952012345678901234F",
            Carrier: "Telcel",
            PhoneNumber: "8112345678",
            MonthlyServiceCost: 450m,
            Notes: "Instalado en tablero principal con arnés CAN"
        );

        var regResult = await service.CreateExternalGpsHardwareAsync(hardwareReq);
        regResult.IsSuccess.Should().BeTrue();
        regResult.Value.HardwareStatus.Should().Be("Active");

        var updateResult = await service.UpdateHardwareStatusAsync(new UpdateHardwareStatusRequest(
            HardwareId: regResult.Value.Id,
            NewStatus: "Maintenance",
            Notes: "Revisión por pérdida intermitente de señal celular"
        ));

        updateResult.IsSuccess.Should().BeTrue();
        updateResult.Value.HardwareStatus.Should().Be("Maintenance");
    }

    [Fact]
    public async Task Service_ReplacementRequest_Authorize_And_ConfirmInstallation_Workflow()
    {
        var tenantContext = new TestTenantContext { CurrentCompanyId = 2 }; 
        using var db = CreateInMemoryDbContext(tenantContext);
        var service = CreateService(db, tenantContext);

        var hw = await service.CreateExternalGpsHardwareAsync(new RegisterExternalGpsHardwareRequest(
            UnitId: 3,
            ProviderName: "OMNITRACS",
            DeviceType: "TractorModem",
            SerialNumber: "OMNI-1001",
            Imei: "867543210987654",
            SimCardIccid: "8952111122223333444F",
            Carrier: "AT&T",
            PhoneNumber: "8187654321",
            MonthlyServiceCost: 550m,
            Notes: "Tractor HazMat Especializado"
        ));

        var reqResult = await service.RequestHardwareReplacementAsync(new RequestHardwareReplacementRequest(
            UnitId: 3,
            OriginalHardwareId: hw.Value.Id,
            FailureReason: "AccidentDamage",
            EstimatedReplacementCost: 4200m,
            ChargeToDriver: false,
            ResponsibleDriverId: 2,
            WorkshopDiagnosisNotes: "Impacto frontal dañó el gabinete del módem y arnés satelital."
        ));

        reqResult.IsSuccess.Should().BeTrue();
        reqResult.Value.ApprovalStatus.Should().Be("PendingReview");
        reqResult.Value.ReplacementFolio.Should().StartWith("REP-GPS-");

        var authResult = await service.AuthorizeHardwareReplacementAsync(new AuthorizeHardwareReplacementRequest(
            RequestId: reqResult.Value.Id,
            IsApproved: true,
            RejectionOrApprovalNotes: "Aprobada sustitución inmediata por protocolo de seguridad HazMat."
        ));

        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.ApprovalStatus.Should().Be("Approved");
        authResult.Value.SecurityHmacToken.Should().NotBeNullOrWhiteSpace();

        var confirmResult = await service.ConfirmHardwareInstallationAsync(new ConfirmHardwareInstallationRequest(
            RequestId: reqResult.Value.Id,
            NewSerialNumber: "OMNI-NEW-2002",
            NewImei: "867999999999999",
            InstallationNotes: "Módem instalado y verificado reporte en tiempo real con 12 satélites."
        ));

        confirmResult.IsSuccess.Should().BeTrue();
        confirmResult.Value.ApprovalStatus.Should().Be("HardwareInstalled");
        confirmResult.Value.NewSerialNumber.Should().Be("OMNI-NEW-2002");

        var newHwInDb = await db.GpsExternalDeviceHardwares
            .FirstOrDefaultAsync(h => h.SerialNumber == "OMNI-NEW-2002");
        newHwInDb.Should().NotBeNull();
        newHwInDb!.HardwareStatus.Should().Be("Active");
    }

    [Fact]
    public async Task Service_GetDashboardMetrics_Should_Return_Aggregates()
    {
        using var db = CreateInMemoryDbContext();
        var tenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        var service = CreateService(db, tenantContext);

        var dash = await service.GetDashboardMetricsAsync();
        dash.IsSuccess.Should().BeTrue();
        dash.Value.Should().NotBeNull();
        dash.Value.LatestPositions.Should().NotBeEmpty();
    }
}
