using System;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;

namespace Vortex.Tests.Features;

public class HumanResourcesIncidentsAndBenefitsTests : HumanResourcesTestBase
{
    [Fact]
    public async Task RegisterLaborIncident_SucceedsAndGeneratesFolio()
    {
        var incidentDto = new RegisterLaborIncidentDto(
            CompanyId: 1,
            EmployeeId: 107,
            EmployeeNumber: "EMP-107",
            EmployeeFullName: "Pedro Infante Cruz",
            IncidentType: "FaltaInjustificada",
            IncidentDateUtc: DateTime.UtcNow.Date,
            TotalDays: 1,
            TotalHours: 8.0m,
            ReasonOrCause: "No se presentó a viaje sin aviso previo",
            SatAbsenceCode: "01",
            ImssAbsenceCode: "AUS",
            DeductionOrBonusAmount: 580.00m,
            PayrollPeriodId: 202610,
            Notes: "Acta administrativa levantada"
        );

        var result = await _service.CreateLaborIncidentAsync(incidentDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.IncidentFolio.Should().StartWith("INC-");
        result.Value.Status.Should().Be("Pendiente");
        result.Value.TotalDays.Should().Be(1);
    }

    [Fact]
    public async Task AuthorizeLaborIncident_UpdatesStatusToAuthorized()
    {
        var incidentDto = new RegisterLaborIncidentDto(
            CompanyId: 1,
            EmployeeId: 108,
            EmployeeNumber: "EMP-108",
            EmployeeFullName: "Fernando Colunga Díaz",
            IncidentType: "PermisoConGoce",
            IncidentDateUtc: DateTime.UtcNow.Date,
            TotalDays: 1,
            TotalHours: 8.0m,
            ReasonOrCause: "Trámite de renovación de licencia federal",
            SatAbsenceCode: "02",
            ImssAbsenceCode: "INC",
            DeductionOrBonusAmount: 0m,
            PayrollPeriodId: 202610,
            Notes: "Permiso autorizado por gerencia"
        );
        var incident = await _service.CreateLaborIncidentAsync(incidentDto);

        var authDto = new AuthorizeLaborIncidentDto(
            IncidentId: incident.Value.Id,
            AuthorizedBy: "Lic. Miriam RH",
            Action: "AUTORIZAR",
            Notes: "Documento oficial verificado"
        );

        var result = await _service.AuthorizeLaborIncidentAsync(authDto, 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("Autorizada");
        result.Value.AuthorizedBy.Should().Be("Lic. Miriam RH");
    }

    [Theory]
    [InlineData("RiesgoTrabajo", 100.0)]
    [InlineData("Maternidad", 100.0)]
    [InlineData("EnfermedadGeneral", 60.0)]
    public async Task RegisterMedicalDisability_AppliesCorrectSubsidyRate(string disType, double expectedSubsidy)
    {
        var disDto = new RegisterMedicalDisabilityDto(
            CompanyId: 1,
            EmployeeId: 109,
            EmployeeFullName: "Sergio Corona Lozano",
            NssNumber: "12345678901",
            ImssCertificateFolio: $"IMSS-{Guid.NewGuid().ToString("N")[..8].ToUpper()}",
            DisabilityType: disType,
            StartDateUtc: DateTime.UtcNow.Date,
            EndDateUtc: DateTime.UtcNow.Date.AddDays(7),
            DaysAuthorized: 7,
            SubsidizedPercentage: 0m,
            MedicalDiagnostic: "Diagnóstico médico oficial",
            ClinicOrHospital: "Clínica HGZ 21 IMSS",
            IsExtendedCertificate: false,
            Notes: "Certificado inicial"
        );

        var result = await _service.CreateMedicalDisabilityAsync(disDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.SubsidizedPercentage.Should().Be((decimal)expectedSubsidy);
    }

    [Fact]
    public async Task ValidateMedicalDisability_ValidatesOrRejectsCorrectly()
    {
        var disDto = new RegisterMedicalDisabilityDto(
            CompanyId: 2,
            EmployeeId: 202,
            EmployeeFullName: "Esteban Garza Sada",
            NssNumber: "98765432109",
            ImssCertificateFolio: "IMSS-VAL-123456",
            DisabilityType: "EnfermedadGeneral",
            StartDateUtc: DateTime.UtcNow.Date,
            EndDateUtc: DateTime.UtcNow.Date.AddDays(3),
            DaysAuthorized: 3,
            SubsidizedPercentage: 60.0m,
            MedicalDiagnostic: "Infección respiratoria aguda",
            ClinicOrHospital: "UMF 34 IMSS",
            IsExtendedCertificate: false,
            Notes: "Validación pendiente en IDSE"
        );
        var disability = await _service.CreateMedicalDisabilityAsync(disDto);
        disability.Value.Status.Should().Be("Registrada");

        var validateDto = new ValidateMedicalDisabilityDto(
            DisabilityId: disability.Value.Id,
            ValidatedByHR: "Ing. Auditor IMSS",
            Action: "VALIDAR",
            Notes: "Folio cotejado en portal IMSS Digital con éxito"
        );

        var result = await _service.ValidateMedicalDisabilityAsync(validateDto, 2);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("ValidadaIMSS");
        result.Value.ValidatedByHR.Should().Be("Ing. Auditor IMSS");
    }

    [Fact]
    public async Task CalculateAnnualBonus_CalculatesProportionalAmountAndExemption()
    {
        var bonusDto = new CalculateAnnualBonusDto(
            CompanyId: 1,
            FiscalYear: 2026,
            EmployeeId: 110,
            EmployeeNumber: "EMP-110",
            EmployeeFullName: "Lorenzo Meyer Coss",
            HireDateUtc: new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            DaysWorkedInYear: 365,
            DailyBaseSalary: 800.00m,
            UmaDailyValue: 108.57m,
            Notes: "Cálculo ejercicio fiscal 2026"
        );

        var result = await _service.CalculateAnnualBonusAsync(bonusDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.GrossBonusAmount.Should().Be(12000.00m);
        result.Value.ExemptBonusAmount.Should().Be(3257.10m);
        result.Value.TaxableBonusAmount.Should().Be(8742.90m);
        result.Value.IsrWithholdingAmount.Should().Be(1049.15m);
        result.Value.NetBonusAmountToPay.Should().Be(10950.85m);
        result.Value.Status.Should().Be("CALCULADO");
    }

    [Fact]
    public async Task CalculateProfitSharing_Calculates50PercentDaysAnd50PercentWagesWith15UmasExemption()
    {
        var ptuDto = new CalculateProfitSharingDto(
            CompanyId: 1,
            FiscalYear: 2026,
            EmployeeId: 111,
            EmployeeFullName: "Alejandro Encinas Rivas",
            DaysWorkedInYear: 360,
            AnnualWagesEarned: 240000.00m,
            TotalDistributablePool: 1000000.00m,
            TotalCompanyDaysWorked: 10000m,
            TotalCompanyWagesEarned: 2000000.00m,
            UmaDailyValue: 108.57m,
            Notes: "PTU ejercicio 2026"
        );

        var result = await _service.CalculateProfitSharingAsync(ptuDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.AmountByDaysWorked.Should().Be(18000.00m);
        result.Value.AmountByWagesEarned.Should().Be(60000.00m);
        result.Value.TotalPtuGrossAmount.Should().Be(78000.00m);
        result.Value.ExemptPtuAmount.Should().Be(1628.55m);
        result.Value.TaxablePtuAmount.Should().Be(76371.45m);
        result.Value.IsrWithholdingAmount.Should().Be(11455.72m);
        result.Value.NetPtuAmountToPay.Should().Be(66544.28m);
        result.Value.Status.Should().Be("CALCULADO");
    }

    [Fact]
    public async Task DisburseAnnualBonus_And_DisburseProfitSharing_UpdateStatusToDispersed()
    {
        var bonusDto = new CalculateAnnualBonusDto(
            CompanyId: 1,
            FiscalYear: 2026,
            EmployeeId: 112,
            EmployeeNumber: "EMP-112",
            EmployeeFullName: "Valeria Montero Silva",
            HireDateUtc: DateTime.UtcNow.AddYears(-1),
            DaysWorkedInYear: 365,
            DailyBaseSalary: 500.00m,
            UmaDailyValue: 108.57m,
            Notes: null
        );
        var bonus = await _service.CalculateAnnualBonusAsync(bonusDto);

        var disburseBonus = new DisburseAnnualBonusDto(
            BonusId: bonus.Value.Id,
            BankDisbursementReference: "SPEI-BBVA-20261215-001",
            Notes: "Dispersión masiva nómina aguinaldo"
        );
        var bonusDisbursed = await _service.DisburseAnnualBonusAsync(disburseBonus, 1);
        bonusDisbursed.IsSuccess.Should().BeTrue();
        bonusDisbursed.Value.Status.Should().Be("DISPERSADO");
        bonusDisbursed.Value.BankDisbursementReference.Should().Be("SPEI-BBVA-20261215-001");

        var ptuDto = new CalculateProfitSharingDto(
            CompanyId: 1,
            FiscalYear: 2026,
            EmployeeId: 112,
            EmployeeFullName: "Valeria Montero Silva",
            DaysWorkedInYear: 300,
            AnnualWagesEarned: 150000.00m,
            TotalDistributablePool: 500000.00m,
            TotalCompanyDaysWorked: 10000m,
            TotalCompanyWagesEarned: 1500000.00m,
            UmaDailyValue: 108.57m,
            Notes: null
        );
        var ptu = await _service.CalculateProfitSharingAsync(ptuDto);

        var disbursePtu = new DisburseProfitSharingDto(
            PtuId: ptu.Value.Id,
            BankDisbursementReference: "SPEI-SANTANDER-20260520-882",
            Notes: "Dispersión PTU mayo"
        );
        var ptuDisbursed = await _service.DisburseProfitSharingAsync(disbursePtu, 1);
        ptuDisbursed.IsSuccess.Should().BeTrue();
        ptuDisbursed.Value.Status.Should().Be("DISPERSADO");
        ptuDisbursed.Value.BankDisbursementReference.Should().Be("SPEI-SANTANDER-20260520-882");
    }

    [Fact]
    public async Task GetDashboardSummary_ReturnsAccurateMetricsAndAvailability()
    {
        await _service.CreateOrUpdateVacationBalanceAsync(new CreateEmployeeVacationBalanceDto(
            CompanyId: 1,
            EmployeeId: 113,
            EmployeeNumber: "EMP-113",
            EmployeeFullName: "Hugo Sánchez Guerrero",
            JobPosition: "Operador",
            Department: "Operaciones",
            HireDateUtc: DateTime.UtcNow.AddYears(-1),
            DailyBaseSalary: 700.00m,
            Notes: null
        ));

        await _service.CreateMedicalDisabilityAsync(new RegisterMedicalDisabilityDto(
            CompanyId: 1,
            EmployeeId: 113,
            EmployeeFullName: "Hugo Sánchez Guerrero",
            NssNumber: "11223344556",
            ImssCertificateFolio: "IMSS-DASH-99",
            DisabilityType: "RiesgoTrabajo",
            StartDateUtc: DateTime.UtcNow.Date,
            EndDateUtc: DateTime.UtcNow.Date.AddDays(5),
            DaysAuthorized: 5,
            SubsidizedPercentage: 100m,
            MedicalDiagnostic: "Esguince",
            ClinicOrHospital: "HGZ 4",
            IsExtendedCertificate: false,
            Notes: null
        ));

        var summary = await _service.GetDashboardSummaryAsync(1);

        summary.IsSuccess.Should().BeTrue();
        summary.Value.TotalEmployeesWithVacationBalance.Should().BeGreaterOrEqualTo(1);
        summary.Value.TotalActiveMedicalDisabilities.Should().BeGreaterOrEqualTo(1);
    }
}
