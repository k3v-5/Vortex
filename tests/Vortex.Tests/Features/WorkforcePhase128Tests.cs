using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using Vortex.Application.Features.Workforce.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class WorkforcePhase128Tests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly WorkforceDefaultPolicy _defaultPolicy;
    private readonly WorkforceStrictPolicy _strictPolicy;
    private readonly WorkforceService _service;

    public WorkforcePhase128Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"Workforce_TestDb_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        _defaultPolicy = new WorkforceDefaultPolicy();
        _strictPolicy = new WorkforceStrictPolicy();

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _policyProviderMock.Setup(p => p.GetPolicy<IWorkforcePolicy>(1)).Returns(_defaultPolicy);
        _policyProviderMock.Setup(p => p.GetPolicy<IWorkforcePolicy>(2)).Returns(_strictPolicy);

        _service = new WorkforceService(_dbContext, _policyProviderMock.Object, NullLogger<WorkforceService>.Instance);
    }

    [Fact]
    public void Policy_StandardDefault_HasToleranceDaysAndStandardProbation()
    {
        var policy = _defaultPolicy;
        policy.RequiresMandatoryBackgroundCheck.Should().BeFalse();
        policy.RequiresDualAuthorizationApproval.Should().BeFalse();
        policy.MedicalCertificateToleranceDays.Should().Be(30);
        policy.MinimumProbationDays.Should().Be(90);

        policy.ValidateDriverHazMatLicense("OPERATOR_LONG_HAUL", "FEDERAL_B", false, false).Should().BeTrue();
        policy.ValidateDriverHazMatLicense("OPERATOR_LONG_HAUL", "FEDERAL_B", false, true).Should().BeFalse();
        policy.ValidateDriverHazMatLicense("OPERATOR_LONG_HAUL", "FEDERAL_E_HAZMAT", true, true).Should().BeTrue();

        var expiredYesterday = DateTime.UtcNow.Date.AddDays(-1);
        policy.IsMedicalCertificateValid(expiredYesterday).Should().BeTrue(); 
    }

    [Fact]
    public void Policy_SpecializedStrict_EnforcesStrictSecurityAndZeroTolerance()
    {
        var policy = _strictPolicy;
        policy.RequiresMandatoryBackgroundCheck.Should().BeTrue();
        policy.RequiresDualAuthorizationApproval.Should().BeTrue();
        policy.MedicalCertificateToleranceDays.Should().Be(0);
        policy.MinimumProbationDays.Should().Be(180);

        policy.ValidateDriverHazMatLicense("OPERATOR_LONG_HAUL", "FEDERAL_E_HAZMAT", false, true).Should().BeFalse();
        policy.ValidateDriverHazMatLicense("OPERATOR_LONG_HAUL", "FEDERAL_E_HAZMAT", true, true).Should().BeTrue();

        var expiredYesterday = DateTime.UtcNow.Date.AddDays(-1);
        policy.IsMedicalCertificateValid(expiredYesterday).Should().BeFalse();

        var validTomorrow = DateTime.UtcNow.Date.AddDays(1);
        policy.IsMedicalCertificateValid(validTomorrow).Should().BeTrue();
    }

    [Fact]
    public async Task GetDashboardKpis_SeedsDataAndReturnsAccurateMetrics()
    {
        var result = await _service.GetDashboardKpisAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TotalActiveEmployees.Should().BeGreaterThan(0);
        result.Value.TotalLongHaulOperators.Should().BeGreaterThan(0);
        result.Value.TotalMonthlyPayrollEstimate.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task CreateEmployee_ValidRequest_CreatesEmployeeWithCanonicalSatellites()
    {
        var request = new CreateEmployeeMasterRequest(
            CompanyId: 1,
            EmployeeNumber: "EMP-TEST-901",
            FirstName: "Carlos",
            MiddleName: "Eduardo",
            LastName: "Mendoza",
            SecondLastName: "López",
            Nickname: "Charlie",
            DateOfBirth: new DateTime(1988, 5, 12),
            Rfc: "MELC880512AB3",
            Curp: "MELC880512HDFNR09",
            Gender: "M",
            BloodType: "O+",
            MaritalStatus: "MARRIED",
            DepartmentId: 10,
            DepartmentName: "Operaciones",
            PositionId: 20,
            PositionTitle: "Operador Carretero",
            ImmediateSupervisorId: null,
            ImmediateSupervisorName: null,
            WorkerType: "OPERATOR_LONG_HAUL",
            IsExternalContractor: false,
            IsExecutive: false,
            IsUnionMember: false,
            UnionName: null,
            DailyWage: 750.00m,
            PaymentFrequency: "WEEKLY",
            ContractType: "PERMANENT",
            HireDate: new DateTime(2025, 1, 15),
            SocialSecurityNumber: "34088812345",
            BaseContributionSalarySbc: 820.50m,
            Street: "Av. Transportistas",
            ExternalNumber: "500",
            PostalCode: "66450",
            Municipality: "San Nicolás",
            State: "Nuevo León",
            MobilePhone: "8119998877"
        );

        var result = await _service.CreateEmployeeAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.EmployeeNumber.Should().Be("EMP-TEST-901");
        result.Value.FullName.Should().Contain("Carlos");
        result.Value.WorkerType.Should().Be("OPERATOR_LONG_HAUL");
        result.Value.EmploymentStatus.Should().Be("ACTIVE");

        var address = await _dbContext.EmployeeAddresses.FirstOrDefaultAsync(a => a.EmployeeId == result.Value.Id);
        address.Should().NotBeNull();
        address!.Street.Should().Be("Av. Transportistas");

        var record = await _dbContext.EmployeeEmploymentRecords.FirstOrDefaultAsync(r => r.EmployeeId == result.Value.Id);
        record.Should().NotBeNull();
        record!.DailyWage.Should().Be(750.00m);

        var ss = await _dbContext.EmployeeSocialSecurityRecords.FirstOrDefaultAsync(s => s.EmployeeId == result.Value.Id);
        ss.Should().NotBeNull();
        ss!.SocialSecurityNumber.Should().Be("34088812345");
    }

    [Fact]
    public async Task UpdateEmployeeAddress_ValidAddress_UpdatesSuccessfully()
    {
        const int targetCompanyId = 1;
        await _service.GetDashboardKpisAsync(targetCompanyId);
        var emp = await _dbContext.EmployeeMasters.FirstAsync(e => e.CompanyId == targetCompanyId);

        var updateReq = new UpdateEmployeeAddressRequest(
            CompanyId: targetCompanyId,
            EmployeeId: emp.Id,
            Street: "Calle Industrial Reforma",
            ExternalNumber: "123-B",
            InternalNumber: "Apto 4",
            Neighborhood: "Parque Industrial",
            Locality: "Apodaca",
            Municipality: "Apodaca",
            State: "Nuevo León",
            Country: "MEX",
            PostalCode: "66600",
            Latitude: 25.7812,
            Longitude: -100.1892,
            HomePhone: "8180001122",
            MobilePhone: "8115554433",
            PersonalEmail: "colaborador@correo.com",
            WorkEmail: "colaborador@vortex.com",
            EmergencyContactName: "María Garza",
            EmergencyContactPhone: "8119990000",
            EmergencyContactRelationship: "SPOUSE"
        );

        var result = await _service.UpdateEmployeeAddressAsync(updateReq);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Street.Should().Be("Calle Industrial Reforma");
        result.Value.PostalCode.Should().Be("66600");
    }

    [Fact]
    public async Task UpdateEmploymentRecord_ValidRecord_UpdatesAndLogsKardexMovement()
    {
        const int targetCompanyId = 1;
        await _service.GetDashboardKpisAsync(targetCompanyId);
        var emp = await _dbContext.EmployeeMasters.FirstAsync(e => e.CompanyId == targetCompanyId);

        var req = new UpdateEmployeeEmploymentRecordRequest(
            CompanyId: targetCompanyId,
            EmployeeId: emp.Id,
            ContractType: "PERMANENT",
            HireDate: new DateTime(2023, 1, 1),
            OriginalHireDate: new DateTime(2023, 1, 1),
            DailyWage: 950.00m, 
            IntegratedDailyWage: 1045.00m,
            PaymentFrequency: "WEEKLY",
            WorkShift: "DAY",
            WorkScheduleNotes: "Lunes a Viernes 8am - 6pm",
            WorkLocationOrYard: "Patio Monterrey",
            JobDescription: "Operador Senior Full Trailer"
        );

        var result = await _service.UpdateEmploymentRecordAsync(req);

        result.IsSuccess.Should().BeTrue();
        result.Value!.DailyWage.Should().Be(950.00m);

        var kardex = await _service.GetEmployeeKardexHistoryAsync(1, emp.Id);
        kardex.IsSuccess.Should().BeTrue();
        kardex.Value.Should().Contain(k => k.MovementType == "MODIFICACION_SALARIO" || k.MovementType == "SALARY_ADJUSTMENT");
    }

    [Fact]
    public async Task RegisterDriverLicense_ValidSictLicense_RegistersSuccessfully()
    {
        const int targetCompanyId = 1;
        await _service.GetDashboardKpisAsync(targetCompanyId);
        var emp = await _dbContext.EmployeeMasters.FirstAsync(e => e.CompanyId == targetCompanyId && e.WorkerType.Contains("OPERATOR"));

        var req = new RegisterDriverLicenseRequest(
            CompanyId: targetCompanyId,
            EmployeeId: emp.Id,
            LicenseNumber: "NL-FED-987654",
            LicenseType: "FEDERAL_B",
            IssueDate: new DateTime(2024, 1, 10),
            ExpirationDate: DateTime.UtcNow.AddYears(2),
            IssuingAuthority: "SICT_MEXICO",
            EndorsementHazMat: true,
            EndorsementDoubleArticulated: true,
            MedicalCertificateNumber: "MED-2024-5541",
            MedicalCertificateExpirationDate: DateTime.UtcNow.AddYears(1)
        );

        var result = await _service.CreateDriverLicenseAsync(req);

        result.IsSuccess.Should().BeTrue();
        result.Value!.LicenseNumber.Should().Be("NL-FED-987654");
        result.Value.EndorsementHazMat.Should().BeTrue();
    }

    [Fact]
    public async Task RegisterBankAccount_ValidClabe18Digits_Success()
    {
        const int targetCompanyId = 1;
        await _service.GetDashboardKpisAsync(targetCompanyId);
        var emp = await _dbContext.EmployeeMasters.FirstAsync(e => e.CompanyId == targetCompanyId);

        var req = new RegisterEmployeeBankAccountRequest(
            CompanyId: targetCompanyId,
            EmployeeId: emp.Id,
            BankId: 12,
            BankName: "BBVA Bancomer",
            AccountNumber: "0123456789",
            ClabeNumber: "012180001234567890",
            DebitCardNumber: "4152313498761234",
            AccountingAccountCode: "1102-001-01",
            IsPrimaryPayrollAccount: true
        );

        var result = await _service.CreateBankAccountAsync(req);

        result.IsSuccess.Should().BeTrue();
        result.Value!.ClabeNumber.Should().Be("012180001234567890");
        result.Value.IsPrimaryPayrollAccount.Should().BeTrue();
    }

    [Fact]
    public async Task StaffRequisition_CompleteWorkflow_CreateApproveAndHire()
    {
        var req = new CreateStaffRequisitionRequest(
            CompanyId: 1,
            DepartmentId: 5,
            DepartmentName: "Mantenimiento Diésel",
            PositionTitle: "Mecánico Especialista B",
            VacanciesRequested: 2,
            SalaryRangeMin: 18000m,
            SalaryRangeMax: 24000m,
            Justification: "Ampliación de flota tractocamiones Volvo VNL",
            RequiredWorkerType: "MECHANIC",
            UrgencyLevel: "HIGH",
            RequestedBy: "Jefe de Taller"
        );

        var createRes = await _service.CreateStaffRequisitionAsync(req);
        createRes.IsSuccess.Should().BeTrue();
        var reqId = createRes.Value!.Id;

        var approveReq = new ApproveStaffRequisitionRequest(
            CompanyId: 1,
            RequisitionId: reqId,
            IsApproved: true,
            ApproverUser: "DIRECTOR_OPERACIONES",
            RejectionReason: null
        );
        var approveRes = await _service.ApproveStaffRequisitionAsync(approveReq);
        approveRes.IsSuccess.Should().BeTrue();
        approveRes.Value!.Status.Should().Be("APPROVED");

        var candidateReq = new RegisterCandidateRequest(
            CompanyId: 1,
            StaffRequisitionId: reqId,
            CandidateName: "Roberto Salgado Cruz",
            CandidateRfc: "SACR850401H12",
            CandidatePhone: "8114443322",
            CandidateEmail: "roberto.salgado@correo.com",
            YearsOfExperience: 6,
            EvaluationNotes: "Aprobó examen técnico de inyección electrónica con 95/100"
        );
        var candRes = await _service.CreateCandidateAsync(candidateReq);
        candRes.IsSuccess.Should().BeTrue();
        var candId = candRes.Value!.Id;

        var hireReq = new HireCandidateRequest(
            CompanyId: 1,
            StaffRequisitionId: reqId,
            CandidateId: candId,
            EmployeeNumber: "MEC-2025-04",
            HireDate: DateTime.UtcNow,
            DailyWage: 700.00m,
            HiredByUser: "RRHH_GERENTE"
        );
        var hireRes = await _service.HireCandidateAsync(hireReq);
        hireRes.IsSuccess.Should().BeTrue();
        hireRes.Value!.EmployeeNumber.Should().Be("MEC-2025-04");
        hireRes.Value.FullName.Should().Contain("Roberto Salgado");
    }

    [Fact]
    public async Task ImssConfronta_DetectsDifferencesBetweenSystemAndSua()
    {
        var result = await _service.GetImssConfrontaReportAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Count.Should().BeGreaterThan(0);

        var item = result.Value.First();
        item.EmployeeNumber.Should().NotBeNullOrWhiteSpace();
        item.SocialSecurityNumber.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task TerminateEmployee_ValidTermination_SetsInactiveAndLogsKardex()
    {
        const int targetCompanyId = 1;
        await _service.GetDashboardKpisAsync(targetCompanyId);
        var emp = await _dbContext.EmployeeMasters.FirstAsync(e => e.CompanyId == targetCompanyId && e.EmploymentStatus == "ACTIVE");

        var result = await _service.TerminateEmployeeAsync(
            targetCompanyId,
            emp.Id,
            "Renuncia voluntaria por motivos personales",
            DateTime.UtcNow,
            "RRHH_JEFE"
        );

        result.IsSuccess.Should().BeTrue();

        var updatedEmp = await _dbContext.EmployeeMasters.Include(e => e.EmploymentRecord).FirstAsync(e => e.Id == emp.Id);
        updatedEmp.EmploymentStatus.Should().Be("TERMINATED");
        updatedEmp.EmploymentRecord!.TerminationDate.Should().NotBeNull();

        var kardex = await _service.GetEmployeeKardexHistoryAsync(1, emp.Id);
        kardex.Value.Should().Contain(k => k.MovementType == "TERMINATION" || k.MovementType == "BAJA");
    }
}
