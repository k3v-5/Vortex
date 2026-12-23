using Vortex.Infrastructure.Data;
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

public static partial class WorkforceAttendanceCatalogSeeder
{
    public static async Task SeedAsync(VortexDbContext dbContext, int companyId, CancellationToken cancellationToken = default)
    {
        if (await dbContext.OvertimeWorkRecords.AnyAsync(x => x.CompanyId == companyId && !x.IsDeleted, cancellationToken))
            return;

        dbContext.OvertimeWorkRecords.AddRange(
            new OvertimeWorkRecord
            {
                Folio = $"OT-{companyId}-20261017-001",
                CompanyId = companyId,
                EmployeeId = 101,
                EmployeeNumber = "EMP-0101",
                EmployeeFullName = "Roberto Morales Sánchez",
                Department = "Mantenimiento Diésel",
                ShiftDate = DateTime.UtcNow.Date.AddDays(-1),
                HoursRequested = 3.0m,
                OvertimeType = "DOUBLE",
                HourlyRateMxn = 120.50m,
                TotalAmountMxn = 723.00m,
                Reason = "Reparación urgente de compresor en tractocamión T-104",
                ApprovalStatus = "PENDING"
            },
            new OvertimeWorkRecord
            {
                Folio = $"OT-{companyId}-20261017-002",
                CompanyId = companyId,
                EmployeeId = 102,
                EmployeeNumber = "EMP-0102",
                EmployeeFullName = "Carlos Eduardo Gómez",
                Department = "Tráfico y Despacho",
                ShiftDate = DateTime.UtcNow.Date.AddDays(-2),
                HoursRequested = 2.5m,
                OvertimeType = "DOUBLE",
                HourlyRateMxn = 110.00m,
                TotalAmountMxn = 550.00m,
                Reason = "Cierre de bitácora nocturna por cruce fronterizo demorado",
                ApprovalStatus = "APPROVED",
                ApprovedBy = "Mesa de Control",
                ApprovedAtUtc = DateTime.UtcNow.AddDays(-1)
            }
        );

        dbContext.TeleworkHomeOfficeRecords.AddRange(
            new TeleworkHomeOfficeRecord
            {
                Folio = $"HO-{companyId}-20261017-001",
                CompanyId = companyId,
                EmployeeId = 201,
                EmployeeNumber = "EMP-0201",
                EmployeeFullName = "Ana Patricia Mendoza",
                Department = "Contabilidad Fiscal",
                WorkDate = DateTime.UtcNow.Date,
                Reason = "Conciliación mensual de declaraciones informativas DIOT",
                ApprovalStatus = "APPROVED",
                ApprovedBy = "Gerencia de Finanzas",
                ApprovedAtUtc = DateTime.UtcNow.AddDays(-1),
                IpAddress = "192.168.10.45",
                HasSignedAgreement = true,
                DeliverablesSummary = "Papeles de trabajo de conciliación SAT listos"
            }
        );

        dbContext.TimeOffRequestRecords.AddRange(
            new TimeOffRequestRecord
            {
                Folio = $"TO-{companyId}-20261017-001",
                CompanyId = companyId,
                EmployeeId = 301,
                EmployeeNumber = "EMP-0301",
                EmployeeFullName = "Jorge Luis Hernández",
                LeaveType = "VACATION",
                StartDate = DateTime.UtcNow.Date.AddDays(5),
                EndDate = DateTime.UtcNow.Date.AddDays(8),
                TotalDays = 4,
                IsPaid = true,
                ApprovalStatus = "APPROVED",
                ApprovedBy = "Recursos Humanos",
                ApprovedAtUtc = DateTime.UtcNow.AddDays(-2),
                Reason = "Periodo vacacional anual programado"
            }
        );

        dbContext.BiometricAttendanceLogs.AddRange(
            new BiometricAttendanceLog
            {
                CompanyId = companyId,
                DeviceId = "BIO-GATE-01",
                DeviceName = "Acceso Principal Patio Monterrey",
                EmployeeId = 101,
                EmployeeNumber = "EMP-0101",
                EmployeeFullName = "Roberto Morales Sánchez",
                CheckTimestampUtc = DateTime.UtcNow.Date.AddHours(7).AddMinutes(58),
                CheckType = "IN",
                VerificationMethod = "FINGERPRINT"
            },
            new BiometricAttendanceLog
            {
                CompanyId = companyId,
                DeviceId = "BIO-GATE-01",
                DeviceName = "Acceso Principal Patio Monterrey",
                EmployeeId = 102,
                EmployeeNumber = "EMP-0102",
                EmployeeFullName = "Carlos Eduardo Gómez",
                CheckTimestampUtc = DateTime.UtcNow.Date.AddHours(8).AddMinutes(5),
                CheckType = "IN",
                VerificationMethod = "FACIAL"
            }
        );

        dbContext.PayrollCalendarWeeks.AddRange(
            new PayrollCalendarWeek
            {
                CompanyId = companyId,
                WeekNumber = 42,
                FiscalYear = 2026,
                CalendarMonth = 10,
                PeriodStartDate = DateTime.UtcNow.Date.AddDays(-6),
                PeriodEndDate = DateTime.UtcNow.Date,
                WeekType = "OPERATIVE_DRIVER",
                IsClosedForPayroll = false,
                Notes = "Semana operativa de liquidaciones de flete"
            }
        );

        dbContext.PayrollDeductionDefinitions.AddRange(
            new PayrollDeductionDefinition
            {
                CompanyId = companyId,
                Code = "DED-AHORRO",
                ConceptName = "Fondo y Caja de Ahorro",
                IsFixed = false,
                IsGlobal = true,
                IsPercentage = true,
                DefaultAmountMxn = 0,
                DefaultPercentage = 5.0m,
                AppliesToOperatorsOnly = false,
                SatDeductionCode = "004",
                Status = "ACTIVE"
            },
            new PayrollDeductionDefinition
            {
                CompanyId = companyId,
                Code = "DED-SEGURO-VIDA",
                ConceptName = "Seguro Colectivo de Vida",
                IsFixed = true,
                IsGlobal = true,
                IsPercentage = false,
                DefaultAmountMxn = 150.00m,
                DefaultPercentage = 0,
                AppliesToOperatorsOnly = false,
                SatDeductionCode = "001",
                Status = "ACTIVE"
            },
            new PayrollDeductionDefinition
            {
                CompanyId = companyId,
                Code = "DED-UNIFORME-DANADO",
                ConceptName = "Reposición de EPP y Uniforme",
                IsFixed = true,
                IsGlobal = false,
                IsPercentage = false,
                DefaultAmountMxn = 250.00m,
                DefaultPercentage = 0,
                AppliesToOperatorsOnly = true,
                SatDeductionCode = "007",
                Status = "ACTIVE"
            }
        );

        var umaDaily = await Vortex.Infrastructure.Services.StatutoryReferenceResolver.ResolveUmaDailyAsync(dbContext, companyId, DateTime.UtcNow.Year, cancellationToken);
        if (umaDaily <= 0m)
            umaDaily = PayrollFiscalCatalogSeeder.CanonicalUmaDailyAmount;

        var umiDaily = await Vortex.Infrastructure.Services.StatutoryReferenceResolver.ResolveStatutoryDailyRateAsync(dbContext, companyId, "UMI_INFONAVIT", DateTime.UtcNow.Year, cancellationToken);
        if (umiDaily <= 0m)
            umiDaily = 109.45m;

        dbContext.MinimumWageTabulators.Add(
            new MinimumWageTabulator
            {
                CompanyId = companyId,
                EffectiveDate = new DateTime(DateTime.UtcNow.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                GeneralMinimumWageMxn = 248.93m,
                NorthernBorderMinimumWageMxn = 374.89m,
                DailyUmaMxn = umaDaily,
                DailyUmiMxn = umiDaily,
                ProfessionalWageBenchmarkMxn = 415.00m,
                Status = "ACTIVE"
            }
        );

        dbContext.EmployeeSeparationReasons.AddRange(
            new EmployeeSeparationReason
            {
                CompanyId = companyId,
                Code = "BAJA-RENUNCIA-VOL",
                Description = "Renuncia Voluntaria con Finiquito",
                SeveranceCategory = "VOLUNTARY_RESIGNATION",
                RequiresBoardApproval = false,
                Status = "ACTIVE"
            },
            new EmployeeSeparationReason
            {
                CompanyId = companyId,
                Code = "BAJA-ART-47-LFT",
                Description = "Rescisión Justificada sin Responsabilidad Patronal (Art. 47 LFT)",
                SeveranceCategory = "JUSTIFIED_TERMINATION",
                RequiresBoardApproval = true,
                Status = "ACTIVE"
            },
            new EmployeeSeparationReason
            {
                CompanyId = companyId,
                Code = "BAJA-FIN-CONTRATO",
                Description = "Vencimiento Natural de Contrato por Tiempo Determinado",
                SeveranceCategory = "END_OF_CONTRACT",
                RequiresBoardApproval = false,
                Status = "ACTIVE"
            }
        );

        dbContext.OperationalIncidentRecords.Add(
            new OperationalIncidentRecord
            {
                Folio = $"INC-{companyId}-20261017-001",
                CompanyId = companyId,
                IncidentType = "TRAFFIC_DELAY",
                Severity = "MEDIUM",
                ReportedBy = "Despacho Base Saltillo",
                IncidentDate = DateTime.UtcNow.Date.AddDays(-1),
                Description = "Cierre temporal de autopista Monterrey-Saltillo por neblina severa",
                ResolutionNotes = "Rutas desviadas temporalmente por carretera libre",
                Status = "RESOLVED"
            }
        );

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
