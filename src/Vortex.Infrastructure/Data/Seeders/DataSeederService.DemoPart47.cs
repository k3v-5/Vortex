using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private async Task SeedDemoPart47Async(CancellationToken cancellationToken)
    {

        var f50Balance1 = new EmployeeVacationBalance
        {
            CompanyId = 1,
            EmployeeId = 1,
            EmployeeNumber = "EMP-00101",
            EmployeeFullName = "Juan Pérez González",
            JobPosition = "Operador de Tractocamión Foráneo",
            Department = "Operaciones y Tráfico",
            HireDateUtc = DateTime.UtcNow.AddYears(-3).AddMonths(-2),
            SeniorityYears = 3,
            EntitledVacationDays = 16,
            DaysEnjoyed = 4,
            DaysPendingEnjoyment = 12,
            DailyBaseSalary = 650.00m,
            VacationBonusPercentage = 25.00m,
            VacationBonusAmount = 2600.00m,
            IsActive = true,
            Notes = "Operador certificado con excelente récord de manejo."
        };

        var f50Balance2 = new EmployeeVacationBalance
        {
            CompanyId = 2,
            EmployeeId = 2,
            EmployeeNumber = "EMP-00205",
            EmployeeFullName = "Lic. Mariana Ramos Torres",
            JobPosition = "Inspectora de Seguridad Patrimonial Seguridad",
            Department = "Seguridad y Calidad",
            HireDateUtc = DateTime.UtcNow.AddYears(-2).AddMonths(-4),
            SeniorityYears = 2,
            EntitledVacationDays = 16, 
            DaysEnjoyed = 0,
            DaysPendingEnjoyment = 16,
            DailyBaseSalary = 900.00m,
            VacationBonusPercentage = 50.00m, 
            VacationBonusAmount = 7200.00m,
            IsActive = true,
            Notes = "Auditora líder certificada BASC / Seguridad."
        };

        var f50VacReq1 = new EmployeeVacationRequest
        {
            CompanyId = 1,
            VacationBalance = f50Balance1,
            EmployeeId = 1,
            EmployeeFullName = "Juan Pérez González",
            RequestFolio = "VAC-202610-00001",
            StartDateUtc = DateTime.UtcNow.AddDays(10),
            EndDateUtc = DateTime.UtcNow.AddDays(15),
            ReturnToWorkDateUtc = DateTime.UtcNow.AddDays(16),
            DaysRequested = 6,
            VacationSalaryAmount = 3900.00m,
            VacationBonusCalculated = 975.00m,
            SubstituteEmployeeId = 10,
            SubstituteEmployeeName = "Pedro Sánchez Morales (Operador Backup)",
            Status = VacationRequestStatus.AutorizadaRH,
            ApprovedByManager = "Ing. Roberto Garza",
            ApprovedByManagerAtUtc = DateTime.UtcNow.AddDays(-1),
            AuthorizedByHR = "Lic. Claudia Salinas",
            AuthorizedByHRAtUtc = DateTime.UtcNow.AddDays(-1),
            Notes = "Periodo vacacional ordinario programado con sustituto asignado."
        };

        var f50Incident1 = new EmployeeLaborIncident
        {
            CompanyId = 1,
            EmployeeId = 1,
            EmployeeNumber = "EMP-00101",
            EmployeeFullName = "Juan Pérez González",
            IncidentFolio = "INC-202610-00001",
            IncidentType = LaborIncidentType.PermisoConGoce,
            IncidentDateUtc = DateTime.UtcNow.AddDays(-5),
            TotalDays = 1,
            TotalHours = 8.00m,
            ReasonOrCause = "Renovación presencial de Licencia Federal de Conductor SCT en módulo Cancún",
            SatAbsenceCode = "02",
            ImssAbsenceCode = "INC",
            DeductionOrBonusAmount = 0m,
            Status = IncidentApprovalStatus.Autorizada,
            AuthorizedBy = "Lic. Claudia Salinas (RH)",
            AuthorizedAtUtc = DateTime.UtcNow.AddDays(-5),
            Notes = "Se anexa copia de acuse oficial de la SICT."
        };

        var f50Incident2 = new EmployeeLaborIncident
        {
            CompanyId = 1,
            EmployeeId = 10,
            EmployeeNumber = "EMP-00115",
            EmployeeFullName = "Carlos Alberto Mendoza",
            IncidentFolio = "INC-202610-00002",
            IncidentType = LaborIncidentType.FaltaInjustificada,
            IncidentDateUtc = DateTime.UtcNow.AddDays(-2),
            TotalDays = 1,
            TotalHours = 8.00m,
            ReasonOrCause = "No se presentó a patio para relevo de viaje programado sin aviso previo",
            SatAbsenceCode = "01",
            ImssAbsenceCode = "AUS",
            DeductionOrBonusAmount = 650.00m,
            Status = IncidentApprovalStatus.Autorizada,
            AuthorizedBy = "Ing. Roberto Garza (Operaciones)",
            AuthorizedAtUtc = DateTime.UtcNow.AddDays(-1),
            Notes = "Se descuenta día de salario en nómina y se levanta acta preventiva."
        };

        var f50Disability1 = new EmployeeMedicalDisability
        {
            CompanyId = 1,
            EmployeeId = 5,
            EmployeeFullName = "Manuel Gutiérrez Lara",
            NssNumber = "72980145231",
            ImssCertificateFolio = "IMSS-2026-994821",
            DisabilityType = MedicalDisabilityType.EnfermedadGeneral,
            StartDateUtc = DateTime.UtcNow.AddDays(-6),
            EndDateUtc = DateTime.UtcNow.AddDays(-2),
            DaysAuthorized = 5,
            SubsidizedPercentage = 60.00m,
            MedicalDiagnostic = "Infección respiratoria aguda superior con fiebre y cefalea",
            ClinicOrHospital = "UMF No. 28 Monterrey Centro IMSS",
            Status = MedicalDisabilityStatus.ValidadaIMSS,
            IsExtendedCertificate = false,
            ValidatedByHR = "Lic. Claudia Salinas",
            ValidatedAtUtc = DateTime.UtcNow.AddDays(-5),
            Notes = "Certificado validado en IDSE y cargado en SUA."
        };

        var f50Bonus1 = new AnnualBonusCalculation
        {
            CompanyId = 1,
            FiscalYear = 2026,
            EmployeeId = 1,
            EmployeeNumber = "EMP-00101",
            EmployeeFullName = "Juan Pérez González",
            HireDateUtc = DateTime.UtcNow.AddYears(-3),
            DaysWorkedInYear = 365,
            DailyBaseSalary = 650.00m,
            EntitledBonusDays = 15,
            GrossBonusAmount = 9750.00m,
            ExemptBonusAmount = 3257.10m, 
            TaxableBonusAmount = 6492.90m,
            IsrWithholdingAmount = 779.15m,
            NetBonusAmountToPay = 8970.85m,
            Status = "CALCULADO",
            Notes = "Cálculo preliminar para previsión de cierre anual conforme a LFT Art. 87."
        };

        var f50Ptu1 = new ProfitSharingDistribution
        {
            CompanyId = 1,
            FiscalYear = 2026,
            EmployeeId = 1,
            EmployeeFullName = "Juan Pérez González",
            DaysWorkedInYear = 365,
            AnnualWagesEarned = 237250.00m,
            AmountByDaysWorked = 6250.00m,
            AmountByWagesEarned = 7850.00m,
            TotalPtuGrossAmount = 14100.00m,
            PtuCappedAmount = 14100.00m,
            ExemptPtuAmount = 1628.55m, 
            TaxablePtuAmount = 12471.45m,
            IsrWithholdingAmount = 1870.72m,
            NetPtuAmountToPay = 12229.28m,
            Status = "CALCULADO",
            Notes = "Determinación preliminar de participación de los trabajadores en las utilidades."
        };

        _context.EmployeeVacationBalances.AddRange(f50Balance1, f50Balance2);
        _context.EmployeeVacationRequests.Add(f50VacReq1);
        _context.EmployeeLaborIncidents.AddRange(f50Incident1, f50Incident2);
        _context.EmployeeMedicalDisabilities.Add(f50Disability1);
        _context.AnnualBonusCalculations.Add(f50Bonus1);
        _context.ProfitSharingDistributions.Add(f50Ptu1);
    }
}
