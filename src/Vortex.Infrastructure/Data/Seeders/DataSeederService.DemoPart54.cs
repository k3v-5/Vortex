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
    private async Task SeedDemoPart54Async(CancellationToken cancellationToken)
    {

        if (!_context.VacationLeaveBalances.Any())
        {
            var balE1_1 = new VacationLeaveBalance
            {
                CompanyId = 1,
                EmployeeId = 101,
                EmployeeNumber = "EMP-101",
                EmployeeFullName = "Juan Pérez García",
                JobPosition = "Operador de Tractocamión Full",
                HireDate = DateTime.UtcNow.AddYears(-3),
                SeniorityYears = 3,
                AnniversaryDate = DateTime.UtcNow.AddYears(-3).AddYears(3),
                TotalEarnedDays = 16,
                DaysTaken = 4,
                DaysPending = 0,
                RemainingDaysBalance = 12,
                DailySalary = 650.00m,
                VacationBonusRate = 0.25m,
                VacationBonusAmount = 2600.00m,
                IsActive = true,
                CreatedBy = "DATA_SEEDER"
            };

            var balE1_2 = new VacationLeaveBalance
            {
                CompanyId = 1,
                EmployeeId = 102,
                EmployeeNumber = "EMP-102",
                EmployeeFullName = "Carlos Rodríguez López",
                JobPosition = "Mecánico Diésel Master",
                HireDate = DateTime.UtcNow.AddYears(-1),
                SeniorityYears = 1,
                AnniversaryDate = DateTime.UtcNow.AddYears(-1).AddYears(1),
                TotalEarnedDays = 12,
                DaysTaken = 0,
                DaysPending = 6,
                RemainingDaysBalance = 6,
                DailySalary = 500.00m,
                VacationBonusRate = 0.25m,
                VacationBonusAmount = 1500.00m,
                IsActive = true,
                CreatedBy = "DATA_SEEDER"
            };

            var balE2_1 = new VacationLeaveBalance
            {
                CompanyId = 2,
                EmployeeId = 201,
                EmployeeNumber = "EMP-201",
                EmployeeFullName = "Miguel Ángel Sánchez",
                JobPosition = "Operador Transfronterizo FAST / Seguridad",
                HireDate = DateTime.UtcNow.AddYears(-2),
                SeniorityYears = 2,
                AnniversaryDate = DateTime.UtcNow.AddYears(-2).AddYears(2),
                TotalEarnedDays = 16, 
                DaysTaken = 0,
                DaysPending = 0,
                RemainingDaysBalance = 16,
                DailySalary = 850.00m,
                VacationBonusRate = 0.50m,
                VacationBonusAmount = 6800.00m,
                IsActive = true,
                CreatedBy = "DATA_SEEDER"
            };

            _context.VacationLeaveBalances.AddRange(balE1_1, balE1_2, balE2_1);

            var req1 = new VacationLeaveRequest
            {
                CompanyId = 1,
                Folio = "VAC-2026-00001",
                EmployeeId = 101,
                EmployeeNumber = "EMP-101",
                EmployeeFullName = "Juan Pérez García",
                EmployeePosition = "Operador de Tractocamión Full",
                RequestDate = DateTime.UtcNow.AddDays(-30),
                StartDate = DateTime.UtcNow.AddDays(15),
                EndDate = DateTime.UtcNow.AddDays(21),
                ReturnToWorkDate = DateTime.UtcNow.AddDays(22),
                RequestedDays = 6,
                Status = VacationLeaveStatus.AprobadoRH,
                ImmediateSupervisorId = 10,
                ImmediateSupervisorName = "Ing. Ramiro Garza",
                ApprovedBySupervisorDate = DateTime.UtcNow.AddDays(-28),
                HrApproverId = 5,
                HrApproverName = "Lic. Patricia Mendoza",
                ApprovedByHrDate = DateTime.UtcNow.AddDays(-27),
                IncludeVacationBonusPayment = true,
                VacationBonusPaymentAmount = 975.00m,
                DigitalSignatureHash = "E5A3BC89F01234D",
                Notes = "Primer periodo vacacional 2026 debidamente cubierto.",
                CreatedBy = "DATA_SEEDER"
            };

            var req2 = new VacationLeaveRequest
            {
                CompanyId = 2,
                Folio = "VAC-2026-00002",
                EmployeeId = 201,
                EmployeeNumber = "EMP-201",
                EmployeeFullName = "Miguel Ángel Sánchez",
                EmployeePosition = "Operador Transfronterizo FAST / Seguridad",
                RequestDate = DateTime.UtcNow.AddDays(-2),
                StartDate = DateTime.UtcNow.AddDays(20),
                EndDate = DateTime.UtcNow.AddDays(26),
                ReturnToWorkDate = DateTime.UtcNow.AddDays(27),
                RequestedDays = 6,
                Status = VacationLeaveStatus.PendienteJefe,
                IncludeVacationBonusPayment = true,
                VacationBonusPaymentAmount = 2550.00m,
                DigitalSignatureHash = "D847BC12FE4456A",
                Notes = "Programación con cobertura de rol FAST.",
                CreatedBy = "DATA_SEEDER"
            };

            _context.VacationLeaveRequests.AddRange(req1, req2);

            var f57Fin1 = new VacationNonTakenSettlement
            {
                CompanyId = 1,
                SettlementFolio = "VNT-2026-00001",
                EmployeeId = 103,
                EmployeeNumber = "EMP-103",
                EmployeeFullName = "Luis Fernando Soto",
                DaysSettledCount = 8,
                DailySalaryRate = 600.00m,
                TotalCompensationAmount = 4800.00m,
                VacationBonusCompensationAmount = 1200.00m,
                GrandTotalSettlement = 6000.00m,
                SettlementDate = DateTime.UtcNow.AddDays(-10),
                Reason = "Finiquito Laboral por Renuncia Voluntaria conforme a LFT Art. 79",
                PaymentStatus = "PAGADO",
                Notes = "Dispersión bancaria liquidada vía nómina extraordinaria.",
                CreatedBy = "DATA_SEEDER"
            };

            _context.VacationNonTakenSettlements.Add(f57Fin1);

            var incTipos = new[]
            {
                new WorkIncidentType { CompanyId = 1, Code = "PERM-CG", Name = "Permiso con Goce de Sueldo", Category = IncidentCategory.PermisoConGoce, AffectsPayrollAttendance = false, RequiresJustificationFile = true, CreatedBy = "DATA_SEEDER" },
                new WorkIncidentType { CompanyId = 1, Code = "PERM-SG", Name = "Permiso sin Goce de Sueldo", Category = IncidentCategory.PermisoSinGoce, AffectsPayrollAttendance = true, RequiresJustificationFile = false, CreatedBy = "DATA_SEEDER" },
                new WorkIncidentType { CompanyId = 1, Code = "FALTA-INJ", Name = "Falta Injustificada de Operador", Category = IncidentCategory.FaltaInjustificada, AffectsPayrollAttendance = true, RequiresJustificationFile = false, CreatedBy = "DATA_SEEDER" },
                new WorkIncidentType { CompanyId = 1, Code = "SUSP-DISC", Name = "Suspensión Disciplinaria por Reglamento", Category = IncidentCategory.SuspensionDisciplinaria, AffectsPayrollAttendance = true, RequiresJustificationFile = true, CreatedBy = "DATA_SEEDER" },
                new WorkIncidentType { CompanyId = 2, Code = "PERM-CG", Name = "Permiso con Goce de Sueldo", Category = IncidentCategory.PermisoConGoce, AffectsPayrollAttendance = false, RequiresJustificationFile = true, CreatedBy = "DATA_SEEDER" },
                new WorkIncidentType { CompanyId = 2, Code = "PERM-SG", Name = "Permiso sin Goce de Sueldo", Category = IncidentCategory.PermisoSinGoce, AffectsPayrollAttendance = true, RequiresJustificationFile = false, CreatedBy = "DATA_SEEDER" },
                new WorkIncidentType { CompanyId = 2, Code = "FALTA-INJ", Name = "Falta Injustificada de Operador", Category = IncidentCategory.FaltaInjustificada, AffectsPayrollAttendance = true, RequiresJustificationFile = false, CreatedBy = "DATA_SEEDER" }
            };

            _context.WorkIncidentTypes.AddRange(incTipos);
            await _context.SaveChangesAsync(cancellationToken);

            var f57Inc1 = new EmployeeWorkIncident
            {
                CompanyId = 1,
                Folio = "INC-2026-00001",
                EmployeeId = 101,
                EmployeeNumber = "EMP-101",
                EmployeeFullName = "Juan Pérez García",
                EmployeePosition = "Operador de Tractocamión Full",
                IncidentTypeId = incTipos[0].Id,
                IncidentTypeCode = "PERM-CG",
                IncidentTypeName = "Permiso con Goce de Sueldo",
                IncidentDate = DateTime.UtcNow.AddDays(-15),
                DaysCount = 1,
                SupervisorNotes = "Permiso de paternidad conforme a LFT.",
                Status = IncidentStatus.Aprobada,
                AuthorizedBy = "Lic. Patricia Mendoza",
                AuthorizedAtUtc = DateTime.UtcNow.AddDays(-14),
                CreatedBy = "DATA_SEEDER"
            };

            var f57Inc2 = new EmployeeWorkIncident
            {
                CompanyId = 2,
                Folio = "INC-2026-00002",
                EmployeeId = 201,
                EmployeeNumber = "EMP-201",
                EmployeeFullName = "Miguel Ángel Sánchez",
                EmployeePosition = "Operador Transfronterizo FAST / Seguridad",
                IncidentTypeId = incTipos[6].Id,
                IncidentTypeCode = "FALTA-INJ",
                IncidentTypeName = "Falta Injustificada de Operador",
                IncidentDate = DateTime.UtcNow.AddDays(-3),
                DaysCount = 1,
                SupervisorNotes = "No se presentó a rol de guardia en patio frontera.",
                Status = IncidentStatus.Registrada,
                CreatedBy = "DATA_SEEDER"
            };

            _context.EmployeeWorkIncidents.AddRange(f57Inc1, f57Inc2);

            var festivos = new[]
            {
                new OfficialHolidayCalendar { CompanyId = 1, FiscalYear = 2026, HolidayDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), Name = "Año Nuevo", Description = "Descanso obligatorio LFT Art. 74 Fracc. I", IsMandatoryLftArt74 = true, OvertimePremiumMultiplier = 2.0m, CreatedBy = "DATA_SEEDER" },
                new OfficialHolidayCalendar { CompanyId = 1, FiscalYear = 2026, HolidayDate = new DateTime(2026, 2, 2, 0, 0, 0, DateTimeKind.Utc), Name = "Día de la Constitución Mexicana", Description = "Primer lunes de febrero en conmemoración del 5 de febrero", IsMandatoryLftArt74 = true, OvertimePremiumMultiplier = 2.0m, CreatedBy = "DATA_SEEDER" },
                new OfficialHolidayCalendar { CompanyId = 1, FiscalYear = 2026, HolidayDate = new DateTime(2026, 3, 16, 0, 0, 0, DateTimeKind.Utc), Name = "Natalicio de Benito Juárez", Description = "Tercer lunes de marzo en conmemoración del 21 de marzo", IsMandatoryLftArt74 = true, OvertimePremiumMultiplier = 2.0m, CreatedBy = "DATA_SEEDER" },
                new OfficialHolidayCalendar { CompanyId = 1, FiscalYear = 2026, HolidayDate = new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc), Name = "Día Internacional del Trabajo", Description = "Descanso obligatorio LFT Art. 74 Fracc. IV", IsMandatoryLftArt74 = true, OvertimePremiumMultiplier = 2.0m, CreatedBy = "DATA_SEEDER" },
                new OfficialHolidayCalendar { CompanyId = 1, FiscalYear = 2026, HolidayDate = new DateTime(2026, 9, 16, 0, 0, 0, DateTimeKind.Utc), Name = "Día de la Independencia de México", Description = "Descanso obligatorio LFT Art. 74 Fracc. V", IsMandatoryLftArt74 = true, OvertimePremiumMultiplier = 2.0m, CreatedBy = "DATA_SEEDER" },
                new OfficialHolidayCalendar { CompanyId = 1, FiscalYear = 2026, HolidayDate = new DateTime(2026, 11, 16, 0, 0, 0, DateTimeKind.Utc), Name = "Revolución Mexicana", Description = "Tercer lunes de noviembre en conmemoración del 20 de noviembre", IsMandatoryLftArt74 = true, OvertimePremiumMultiplier = 2.0m, CreatedBy = "DATA_SEEDER" },
                new OfficialHolidayCalendar { CompanyId = 1, FiscalYear = 2026, HolidayDate = new DateTime(2026, 12, 25, 0, 0, 0, DateTimeKind.Utc), Name = "Navidad", Description = "Descanso obligatorio LFT Art. 74 Fracc. VIII", IsMandatoryLftArt74 = true, OvertimePremiumMultiplier = 2.0m, CreatedBy = "DATA_SEEDER" },

                new OfficialHolidayCalendar { CompanyId = 2, FiscalYear = 2026, HolidayDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), Name = "Año Nuevo", Description = "Descanso obligatorio LFT Art. 74 Fracc. I", IsMandatoryLftArt74 = true, OvertimePremiumMultiplier = 2.5m, CreatedBy = "DATA_SEEDER" },
                new OfficialHolidayCalendar { CompanyId = 2, FiscalYear = 2026, HolidayDate = new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc), Name = "Día Internacional del Trabajo", Description = "Descanso obligatorio LFT Art. 74 Fracc. IV", IsMandatoryLftArt74 = true, OvertimePremiumMultiplier = 2.5m, CreatedBy = "DATA_SEEDER" },
                new OfficialHolidayCalendar { CompanyId = 2, FiscalYear = 2026, HolidayDate = new DateTime(2026, 9, 16, 0, 0, 0, DateTimeKind.Utc), Name = "Día de la Independencia de México", Description = "Descanso obligatorio LFT Art. 74 Fracc. V", IsMandatoryLftArt74 = true, OvertimePremiumMultiplier = 2.5m, CreatedBy = "DATA_SEEDER" },
                new OfficialHolidayCalendar { CompanyId = 2, FiscalYear = 2026, HolidayDate = new DateTime(2026, 12, 25, 0, 0, 0, DateTimeKind.Utc), Name = "Navidad", Description = "Descanso obligatorio LFT Art. 74 Fracc. VIII", IsMandatoryLftArt74 = true, OvertimePremiumMultiplier = 2.5m, CreatedBy = "DATA_SEEDER" }
            };

            _context.OfficialHolidayCalendars.AddRange(festivos);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
