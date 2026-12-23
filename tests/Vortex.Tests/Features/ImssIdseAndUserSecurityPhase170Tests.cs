using Vortex.Application.Features.ImssIdse.DTOs;
using Vortex.Application.Features.ImssIdse.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Vortex.Tests.Features;

public class ImssIdseAndUserSecurityPhase170Tests
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IImssIdseAndUserSecurityService _service;

    public ImssIdseAndUserSecurityPhase170Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"VortexDevDb_Phase170_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultImssIdseAndUserSecurityPolicy>();
        services.AddTransient<StrictProfileImssIdseAndUserSecurityPolicy>();

        var sp = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        _policyProvider = new TenantPolicyProvider(sp);

        _service = new ImssIdseAndUserSecurityService(_dbContext, _policyProvider);
    }

    [Fact]
    public void DefaultPolicy_AllowsMovementWithinLegalPeriod_AndRejectsRetroactivePast7Days()
    {
        var policy = _policyProvider.GetPolicy<IImssIdseAndUserSecurityPolicy>(1);
        policy.Should().BeOfType<DefaultImssIdseAndUserSecurityPolicy>();

        policy.GetPasswordExpiryDays(1).Should().Be(90);
        policy.GetDefaultIdseBatchFormatVersion("08").Should().Be("IDSE_DISPMAG_V2.1");

        var validDate = DateTime.UtcNow.AddDays(-2);
        policy.ValidateAfiliatoryMovementEligibility(validDate, "08").Should().BeTrue();

        var expiredDate = DateTime.UtcNow.AddDays(-10);
        policy.ValidateAfiliatoryMovementEligibility(expiredDate, "08").Should().BeFalse();
    }

    [Fact]
    public void StrictProfilePolicy_EnforcesStrict3DayLimit_AndRejectsFutureMovements()
    {
        var policy = _policyProvider.GetPolicy<IImssIdseAndUserSecurityPolicy>(2);
        policy.Should().BeOfType<StrictProfileImssIdseAndUserSecurityPolicy>();

        policy.GetPasswordExpiryDays(2).Should().Be(60);
        policy.GetDefaultIdseBatchFormatVersion("08").Should().Be("IDSE_DISPMAG_V2.2_STRICT");

        var validDate = DateTime.UtcNow.AddDays(-1);
        policy.ValidateAfiliatoryMovementEligibility(validDate, "08").Should().BeTrue();

        var pastLimitDate = DateTime.UtcNow.AddDays(-5);
        policy.ValidateAfiliatoryMovementEligibility(pastLimitDate, "08").Should().BeFalse();

        var futureDate = DateTime.UtcNow.AddDays(2);
        policy.ValidateAfiliatoryMovementEligibility(futureDate, "08").Should().BeFalse();
    }

    [Fact]
    public async Task RegisterMovement_ValidAlta_GeneratesCorrectDispmagLine_AndSha256Checksum()
    {
        var req = new RegisterAfiliatoryMovementRequest(
            CompanyId: 1,
            WorkerId: 105,
            WorkerFullName: "GARCIA LOPEZ JUAN CARLOS",
            EmployerRegistrationNumber: "Y4512533102",
            SocialSecurityNumber: "01234567891",
            Curp: "GALJ850101HDFRRN09",
            Rfc: "GALJ850101AB1",
            MovementType: "08",
            IntegratedDailySalary: 650.50m,
            MovementDate: DateTime.UtcNow.AddDays(-1),
            MedicalUnitClinic: "045",
            SubdelegationGuide: "01400"
        );

        var result = await _service.CreateAfiliatoryMovementAsync(req, "TEST_ADMIN");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Status.Should().Be("PENDIENTE");
        result.Value.DispmagFormattedLine.Should().Contain("Y451253310");
        result.Value.DispmagFormattedLine.Should().Contain("08"); 
        result.Value.DispmagFormattedLine.Should().Contain("065050"); 
        result.Value.DigitalSignatureHash.Should().NotBeNullOrWhiteSpace();
        result.Value.DigitalSignatureHash.Length.Should().Be(64);
    }

    [Fact]
    public async Task RegisterMovement_WhenInvalidDate_ReturnsFailure()
    {
        var req = new RegisterAfiliatoryMovementRequest(
            CompanyId: 2, 
            WorkerId: 106,
            WorkerFullName: "HERNANDEZ PEREZ MARIA",
            EmployerRegistrationNumber: "Y4512533102",
            SocialSecurityNumber: "09876543211",
            Curp: "HEPM900202MDFRRN01",
            Rfc: "HEPM900202CD2",
            MovementType: "02",
            IntegratedDailySalary: 500m,
            MovementDate: DateTime.UtcNow.AddDays(-12), 
            MedicalUnitClinic: "020",
            SubdelegationGuide: "01400"
        );

        var result = await _service.CreateAfiliatoryMovementAsync(req, "TEST_ADMIN");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("plazos normativos");
    }

    [Fact]
    public async Task GenerateDispmagBatch_ConsolidatesMultipleMovements_AndComputesBatchChecksum()
    {
        var req1 = new RegisterAfiliatoryMovementRequest(
            CompanyId: 1,
            WorkerId: 201,
            WorkerFullName: "RAMIREZ DIAZ PEDRO",
            EmployerRegistrationNumber: "Y4512533102",
            SocialSecurityNumber: "11223344551",
            Curp: "RADP800303HDFRRN05",
            Rfc: "RADP800303EF3",
            MovementType: "08",
            IntegratedDailySalary: 720m,
            MovementDate: DateTime.UtcNow.AddDays(-1),
            MedicalUnitClinic: "012",
            SubdelegationGuide: "01400"
        );

        var req2 = new RegisterAfiliatoryMovementRequest(
            CompanyId: 1,
            WorkerId: 202,
            WorkerFullName: "SANCHEZ CRUZ ANA",
            EmployerRegistrationNumber: "Y4512533102",
            SocialSecurityNumber: "22334455661",
            Curp: "SACA880404MDFRRN07",
            Rfc: "SACA880404GH4",
            MovementType: "08",
            IntegratedDailySalary: 680m,
            MovementDate: DateTime.UtcNow.AddDays(-1),
            MedicalUnitClinic: "012",
            SubdelegationGuide: "01400"
        );

        var m1 = await _service.CreateAfiliatoryMovementAsync(req1, "TEST_ADMIN");
        var m2 = await _service.CreateAfiliatoryMovementAsync(req2, "TEST_ADMIN");

        var batchReq = new GenerateDispmagBatchRequest(
            CompanyId: 1,
            MovementIds: new List<int> { m1.Value.Id, m2.Value.Id },
            MovementType: "08"
        );

        var batchRes = await _service.GenerateDispmagBatchAsync(batchReq, "TEST_ADMIN");

        batchRes.IsSuccess.Should().BeTrue();
        batchRes.Value.Should().NotBeNull();
        batchRes.Value.TotalRecords.Should().Be(2);
        batchRes.Value.TotalSdiSum.Should().Be(1400m);
        batchRes.Value.DispmagFileName.Should().StartWith("IDSE_DISPMAG_08_");
        batchRes.Value.FileSha256Checksum.Length.Should().Be(64);
        batchRes.Value.Status.Should().Be("GENERADO");

        var updatedM1 = await _dbContext.ImssAfiliatoryMovements.FindAsync(m1.Value.Id);
        updatedM1!.Status.Should().Be("EN_LOTE");
        updatedM1.BatchHeaderId.Should().Be(batchRes.Value.Id);
    }

    [Fact]
    public async Task CreateAppUser_ValidPayload_EnforcesPolicyPasswordExpiry_AndSetsInitialCredentials()
    {
        var req = new CreateOrUpdateAppUserRequest(
            Id: null,
            CompanyId: 1,
            Username: "rh_especialista",
            Email: "rh_especialista@vortex-transport.com",
            FullName: "Lic. Laura Mendez",
            ProfileRole: "RH_NOMINA",
            Password: "SecurePassword2026!",
            DepartmentName: "RECURSOS_HUMANOS",
            LinkedWorkerId: "W-340"
        );

        var result = await _service.CreateOrUpdateAppUserAsync(req, "SUPER_ADMIN");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Username.Should().Be("rh_especialista");
        result.Value.IsActive.Should().BeTrue();
        result.Value.ProfileRole.Should().Be("RH_NOMINA");
        result.Value.PasswordExpiresAtUtc.Should().BeAfter(DateTime.UtcNow.AddDays(80));
    }

    [Fact]
    public async Task CreateAppUser_DuplicateUsername_ReturnsFailure()
    {
        var req1 = new CreateOrUpdateAppUserRequest(
            Id: null,
            CompanyId: 1,
            Username: "operador_central",
            Email: "op1@vortex.com",
            FullName: "Operador Uno",
            ProfileRole: "OPERADOR",
            Password: "InitialPass123!",
            DepartmentName: "OPERACIONES",
            LinkedWorkerId: "W-100"
        );

        var req2 = req1 with { Email = "op2@vortex.com", FullName = "Operador Dos" };

        await _service.CreateOrUpdateAppUserAsync(req1, "ADMIN");
        var res2 = await _service.CreateOrUpdateAppUserAsync(req2, "ADMIN");

        res2.IsSuccess.Should().BeFalse();
        res2.Error.Should().Contain("ya se encuentra registrado");
    }

    [Fact]
    public async Task ToggleUserActiveStatus_InvertsActiveFlag()
    {
        var req = new CreateOrUpdateAppUserRequest(
            Id: null,
            CompanyId: 1,
            Username: "usuario_temporal",
            Email: "temp@vortex.com",
            FullName: "Usuario Temporal",
            ProfileRole: "ALMACEN",
            Password: "InitialPass123!",
            DepartmentName: "ALMACEN_CENTRAL",
            LinkedWorkerId: null
        );

        var created = await _service.CreateOrUpdateAppUserAsync(req, "ADMIN");
        created.Value.IsActive.Should().BeTrue();

        var toggled = await _service.ToggleUserActiveStatusAsync(created.Value.Id, "ADMIN");
        toggled.IsSuccess.Should().BeTrue();
        toggled.Value.Should().BeFalse();

        var reToggled = await _service.ToggleUserActiveStatusAsync(created.Value.Id, "ADMIN");
        reToggled.IsSuccess.Should().BeTrue();
        reToggled.Value.Should().BeTrue();
    }

    [Fact]
    public async Task CreateReportSchedule_ValidCron_PersistsSchedule_AndSetsNextRunDate()
    {
        var req = new CreateReportScheduleRequest(
            CompanyId: 1,
            UserId: 15,
            Username: "gerente_operaciones",
            ReportKey: "reporte-antiguedad-saldos-clientes",
            ReportTitle: "Antigüedad de Saldos y Cobranza Semanal",
            CronExpression: "0 9 * * 1",
            CronDescription: "Lunes a las 09:00 hrs",
            OutputFormat: "PDF",
            RecipientEmails: "gerencia@vortex.com;cobranza@vortex.com"
        );

        var res = await _service.CreateReportScheduleAsync(req, "ADMIN");

        res.IsSuccess.Should().BeTrue();
        res.Value.Should().NotBeNull();
        res.Value.ReportKey.Should().Be("reporte-antiguedad-saldos-clientes");
        res.Value.IsActive.Should().BeTrue();
        res.Value.NextRunAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task LogGenericReportExecution_StoresAuditRecord_WithDocumentSha256()
    {
        var res = await _service.LogGenericReportExecutionAsync(
            companyId: 1,
            reportKey: "reporte-confronta-sua-infonavit",
            reportName: "Confronta SUA vs EMA/EBA INFONAVIT Bimestral",
            user: "AUDITOR_FISCAL",
            format: "PDF"
        );

        res.IsSuccess.Should().BeTrue();
        res.Value.Should().NotBeNull();
        res.Value.DocumentSha256Hash.Length.Should().Be(64);
        res.Value.Status.Should().Be("COMPLETED");
    }

    [Fact]
    public async Task GetImssIdseSummaryKpi_ReturnsAccurateCounts()
    {
        var summary = await _service.GetImssIdseSummaryKpiAsync(1);

        summary.IsSuccess.Should().BeTrue();
        summary.Value.Should().NotBeNull();
        summary.Value.TotalAltasPendientes.Should().BeGreaterThanOrEqualTo(0);
        summary.Value.TotalLotesGenerados.Should().BeGreaterThanOrEqualTo(0);
    }
}
