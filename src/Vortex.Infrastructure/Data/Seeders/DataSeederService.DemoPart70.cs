using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private async Task SeedDemoPart70Async(CancellationToken cancellationToken)
    {
        if (!await _context.MechanicalSystemCatalogs.AnyAsync(cancellationToken))
        {
            var systems = new[]
            {
                new MechanicalSystemCatalog { CompanyId = 1, SystemCode = "SYS-ENG", Name = "Motor Diésel Cummins X15 / Detroit DD15", Description = "Bloque de motor, turbocompresor, inyección common rail y postratamiento SCR", SubsystemCategory = "MECANICO", DisplayOrder = 1, IsActive = true, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new MechanicalSystemCatalog { CompanyId = 1, SystemCode = "SYS-BRK", Name = "Frenos de Aire Bendix y Sistema ABS", Description = "Compresor de aire, secador, válvulas relevadoras, cámaras de freno y tambores", SubsystemCategory = "NEUMATICO", DisplayOrder = 2, IsActive = true, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new MechanicalSystemCatalog { CompanyId = 1, SystemCode = "SYS-TRN", Name = "Transmisión y Diferenciales Eaton / Meritor", Description = "Caja automatizada Ultrashift, flecha cardán, yugo y tandem diferencial", SubsystemCategory = "MECANICO", DisplayOrder = 3, IsActive = true, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new MechanicalSystemCatalog { CompanyId = 1, SystemCode = "SYS-SUS", Name = "Suspensión Neumática Hendrickson / Neway", Description = "Bolsas de aire, amortiguadores de alta resistencia, barras estabilizadoras y bujes", SubsystemCategory = "MECANICO", DisplayOrder = 4, IsActive = true, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new MechanicalSystemCatalog { CompanyId = 1, SystemCode = "SYS-ELE", Name = "Sistema Eléctrico, ECM y Baterías AGM", Description = "Alternador 160A, marcha Delco Remy, módulos electrónicos ECM y cableado multiplexado", SubsystemCategory = "ELECTRICO", DisplayOrder = 5, IsActive = true, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new MechanicalSystemCatalog { CompanyId = 1, SystemCode = "SYS-REF", Name = "Refrigeración Termógrafo Carrier / Thermo King", Description = "Unidad autónoma de refrigeración diésel/eléctrica 440V para remolques reefer", SubsystemCategory = "REEFER", DisplayOrder = 6, IsActive = true, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow }
            };
            await _context.MechanicalSystemCatalogs.AddRangeAsync(systems, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        if (!await _context.PreventiveServiceClassifications.AnyAsync(cancellationToken))
        {
            var classifications = new[]
            {
                new PreventiveServiceClassification { CompanyId = 1, ClassificationCode = "PREV-A", Name = "Servicio A - Menor / Lubricación", Description = "Cambio de aceite de motor 15W40, filtros de aceite y combustible, engrase general y revisión de niveles", EstimatedDurationHours = 3.5m, StandardLaborCost = 1600.0m, RequiresDockPit = true, IsActive = true, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new PreventiveServiceClassification { CompanyId = 1, ClassificationCode = "PREV-B", Name = "Servicio B - Preventivo 50k km", Description = "Incluye Servicio A más calibración de balatas de frenos, filtro de aire secundario y filtro secador de aire", EstimatedDurationHours = 6.0m, StandardLaborCost = 3200.0m, RequiresDockPit = true, IsActive = true, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new PreventiveServiceClassification { CompanyId = 1, ClassificationCode = "PREV-C", Name = "Servicio C - Mayor 100k km", Description = "Incluye Servicio B más cambio de aceite de transmisión y diferenciales, lavado de circuito refrigerante y kit de bandas", EstimatedDurationHours = 10.0m, StandardLaborCost = 5800.0m, RequiresDockPit = true, IsActive = true, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new PreventiveServiceClassification { CompanyId = 1, ClassificationCode = "PREV-D", Name = "Servicio D - Overhaul y Rodamientos", Description = "Desarme e inspección mayor de mazas, retenes de aceite, calibración de válvulas e inyectores e inspección Físico-Mecánica", EstimatedDurationHours = 16.0m, StandardLaborCost = 9500.0m, RequiresDockPit = true, IsActive = true, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow }
            };
            await _context.PreventiveServiceClassifications.AddRangeAsync(classifications, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        if (!await _context.PreventiveMaintenancePlans.AnyAsync(cancellationToken))
        {
            var classMap = await _context.PreventiveServiceClassifications
                .ToDictionaryAsync(c => c.ClassificationCode, c => c.Id, cancellationToken);
            int prevAId = classMap["PREV-A"];
            int prevBId = classMap["PREV-B"];

            var plans = new[]
            {
                new PreventiveMaintenancePlan { CompanyId = 1, ClassificationId = prevAId, PlanCode = "PLAN-TRACTO-CUMMINS-25K", PlanTitle = "Plan Preventivo Tractocamiones Cummins X15 (25,000 km)", TargetVehicleType = "TRACTOCAMION", IntervalKilometers = 25000, IntervalDays = 90, ToleranceKilometers = 2500, ToleranceDays = 10, EstimatedTotalCost = 6800.0m, IsActive = true, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new PreventiveMaintenancePlan { CompanyId = 1, ClassificationId = prevBId, PlanCode = "PLAN-TRACTO-DETROIT-50K", PlanTitle = "Plan Intermedio Freightliner Detroit DD15 (50,000 km)", TargetVehicleType = "TRACTOCAMION", IntervalKilometers = 50000, IntervalDays = 180, ToleranceKilometers = 3000, ToleranceDays = 15, EstimatedTotalCost = 12500.0m, IsActive = true, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new PreventiveMaintenancePlan { CompanyId = 1, ClassificationId = prevAId, PlanCode = "PLAN-REMOLQUE-SUSP-30K", PlanTitle = "Plan Preventivo Semirremolques Caja Seca (30,000 km)", TargetVehicleType = "REMOLQUE", IntervalKilometers = 30000, IntervalDays = 120, ToleranceKilometers = 3000, ToleranceDays = 15, EstimatedTotalCost = 4200.0m, IsActive = true, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new PreventiveMaintenancePlan { CompanyId = 1, ClassificationId = prevBId, PlanCode = "PLAN-REEFER-CARRIER-500H", PlanTitle = "Plan Mantenimiento Termógrafos Carrier Vector (500 Horas)", TargetVehicleType = "REEFER", IntervalKilometers = 15000, IntervalDays = 60, ToleranceKilometers = 1500, ToleranceDays = 7, EstimatedTotalCost = 8900.0m, IsActive = true, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow }
            };
            await _context.PreventiveMaintenancePlans.AddRangeAsync(plans, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        var planMap = await _context.PreventiveMaintenancePlans
            .ToDictionaryAsync(p => p.PlanCode, p => p.Id, cancellationToken);
        var sysMap = await _context.MechanicalSystemCatalogs
            .ToDictionaryAsync(s => s.SystemCode, s => s.Id, cancellationToken);

        if (!await _context.PreventivePlanTasks.AnyAsync(cancellationToken))
        {
            int plan1 = planMap["PLAN-TRACTO-CUMMINS-25K"];
            int sysEng = sysMap["SYS-ENG"];
            int sysBrk = sysMap["SYS-BRK"];
            int sysSus = sysMap["SYS-SUS"];

            var tasks = new[]
            {
                new PreventivePlanTask { CompanyId = 1, PlanId = plan1, SystemId = sysEng, TaskCode = "TSK-01", TaskName = "Drenado y carga de 40L aceite 15W40 API CK-4", ActionType = "REPLACE", StandardHours = 1.0m, IsCriticalSafetyItem = false, DisplaySequence = 1, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new PreventivePlanTask { CompanyId = 1, PlanId = plan1, SystemId = sysEng, TaskCode = "TSK-02", TaskName = "Reemplazo de filtro de aceite Fleetguard LF14000NN", ActionType = "REPLACE", StandardHours = 0.5m, IsCriticalSafetyItem = false, DisplaySequence = 2, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new PreventivePlanTask { CompanyId = 1, PlanId = plan1, SystemId = sysEng, TaskCode = "TSK-03", TaskName = "Reemplazo de filtros de combustible primario y secundario", ActionType = "REPLACE", StandardHours = 0.8m, IsCriticalSafetyItem = false, DisplaySequence = 3, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new PreventivePlanTask { CompanyId = 1, PlanId = plan1, SystemId = sysBrk, TaskCode = "TSK-04", TaskName = "Inspección milimétrica de balatas y ajuste de matracas", ActionType = "INSPECT", StandardHours = 1.0m, IsCriticalSafetyItem = true, DisplaySequence = 4, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new PreventivePlanTask { CompanyId = 1, PlanId = plan1, SystemId = sysSus, TaskCode = "TSK-05", TaskName = "Engrase general de quinta rueda, crucetas y pernos", ActionType = "LUBRICATE", StandardHours = 0.7m, IsCriticalSafetyItem = true, DisplaySequence = 5, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow }
            };
            await _context.PreventivePlanTasks.AddRangeAsync(tasks, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        int pCummins = planMap["PLAN-TRACTO-CUMMINS-25K"];
        int pDetroit = planMap["PLAN-TRACTO-DETROIT-50K"];
        int pReefer = planMap["PLAN-REEFER-CARRIER-500H"];

        if (!await _context.VehiclePreventiveAssignments.AnyAsync(cancellationToken))
        {
            var assignments = new[]
            {
                new VehiclePreventiveAssignment { CompanyId = 1, PlanId = pCummins, VehicleId = 101, EconomicNumber = "TR-101", VehicleModel = "Kenworth T680 2024", StartingOdometerKms = 120000, AssignedDateUtc = DateTime.UtcNow.AddMonths(-6), IsActive = true, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new VehiclePreventiveAssignment { CompanyId = 1, PlanId = pCummins, VehicleId = 102, EconomicNumber = "TR-102", VehicleModel = "Kenworth T680 2024", StartingOdometerKms = 145000, AssignedDateUtc = DateTime.UtcNow.AddMonths(-6), IsActive = true, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new VehiclePreventiveAssignment { CompanyId = 1, PlanId = pDetroit, VehicleId = 103, EconomicNumber = "TR-103", VehicleModel = "Freightliner Cascadia 2023", StartingOdometerKms = 210000, AssignedDateUtc = DateTime.UtcNow.AddMonths(-4), IsActive = true, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new VehiclePreventiveAssignment { CompanyId = 1, PlanId = pReefer, VehicleId = 201, EconomicNumber = "REF-201", VehicleModel = "Utility Reefer 53ft Carrier", StartingOdometerKms = 85000, AssignedDateUtc = DateTime.UtcNow.AddMonths(-3), IsActive = true, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow }
            };
            await _context.VehiclePreventiveAssignments.AddRangeAsync(assignments, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        if (!await _context.PreventiveWorkshopAppointments.AnyAsync(cancellationToken))
        {
            var appointments = new[]
            {
                new PreventiveWorkshopAppointment { CompanyId = 1, AppointmentFolio = "CITA-2026-0081", VehicleId = 102, EconomicNumber = "TR-102", PlanId = pCummins, WorkshopFacilityName = "Taller Central Monterrey", AssignedBaySlot = "FOSA-02", ScheduledStartUtc = DateTime.UtcNow.AddHours(4), ScheduledEndUtc = DateTime.UtcNow.AddHours(8), AssignedLeadMechanic = "Juan Antonio Morales", AppointmentStatus = "CONFIRMED", Remarks = "Ingreso programado para Servicio A urgente por sobrekilometraje.", CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new PreventiveWorkshopAppointment { CompanyId = 1, AppointmentFolio = "CITA-2026-0082", VehicleId = 201, EconomicNumber = "REF-201", PlanId = pReefer, WorkshopFacilityName = "Taller Escobedo Reefers", AssignedBaySlot = "ANDEN-R01", ScheduledStartUtc = DateTime.UtcNow.AddDays(2), ScheduledEndUtc = DateTime.UtcNow.AddDays(2).AddHours(5), AssignedLeadMechanic = "Roberto Garza Salinas", AppointmentStatus = "SCHEDULED", Remarks = "Mantenimiento 500 horas unidad Carrier Vector.", CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow }
            };
            await _context.PreventiveWorkshopAppointments.AddRangeAsync(appointments, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        if (!await _context.PreventiveServiceForecasts.AnyAsync(cancellationToken))
        {
            var appt1Id = await _context.PreventiveWorkshopAppointments
                .Where(a => a.AppointmentFolio == "CITA-2026-0081")
                .Select(a => (int?)a.Id)
                .FirstOrDefaultAsync(cancellationToken);

            var forecasts = new[]
            {
                new PreventiveServiceForecast { CompanyId = 1, VehicleId = 101, EconomicNumber = "TR-101", PlanId = pCummins, LastServiceOdometerKms = 120000, LastServiceDateUtc = DateTime.UtcNow.AddDays(-75), CurrentOdometerKms = 143800, CurrentOdometerDateUtc = DateTime.UtcNow, NextServiceTargetKms = 145000, NextServiceTargetDateUtc = DateTime.UtcNow.AddDays(15), RemainingKilometers = 1200, RemainingDays = 15, AlertStatus = "PROXIMO", UrgencyLevel = "ATENCION", IsServiceScheduled = false, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new PreventiveServiceForecast { CompanyId = 1, VehicleId = 102, EconomicNumber = "TR-102", PlanId = pCummins, LastServiceOdometerKms = 145000, LastServiceDateUtc = DateTime.UtcNow.AddDays(-100), CurrentOdometerKms = 171200, CurrentOdometerDateUtc = DateTime.UtcNow, NextServiceTargetKms = 170000, NextServiceTargetDateUtc = DateTime.UtcNow.AddDays(-10), RemainingKilometers = -1200, RemainingDays = -10, AlertStatus = "VENCIDO", UrgencyLevel = "CRITICO", IsServiceScheduled = appt1Id.HasValue, ScheduledAppointmentId = appt1Id, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new PreventiveServiceForecast { CompanyId = 1, VehicleId = 103, EconomicNumber = "TR-103", PlanId = pDetroit, LastServiceOdometerKms = 210000, LastServiceDateUtc = DateTime.UtcNow.AddDays(-30), CurrentOdometerKms = 222500, CurrentOdometerDateUtc = DateTime.UtcNow, NextServiceTargetKms = 260000, NextServiceTargetDateUtc = DateTime.UtcNow.AddDays(150), RemainingKilometers = 37500, RemainingDays = 150, AlertStatus = "OK", UrgencyLevel = "NORMAL", IsServiceScheduled = false, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new PreventiveServiceForecast { CompanyId = 1, VehicleId = 201, EconomicNumber = "REF-201", PlanId = pReefer, LastServiceOdometerKms = 85000, LastServiceDateUtc = DateTime.UtcNow.AddDays(-55), CurrentOdometerKms = 99200, CurrentOdometerDateUtc = DateTime.UtcNow, NextServiceTargetKms = 100000, NextServiceTargetDateUtc = DateTime.UtcNow.AddDays(5), RemainingKilometers = 800, RemainingDays = 5, AlertStatus = "PROXIMO", UrgencyLevel = "ATENCION", IsServiceScheduled = false, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow }
            };
            await _context.PreventiveServiceForecasts.AddRangeAsync(forecasts, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        if (!await _context.WorkshopNoticeOfFaults.AnyAsync(cancellationToken))
        {
            var faults = new[]
            {
                new WorkshopNoticeOfFault { CompanyId = 1, NoticeFolio = "AVP-2026-0155", VehicleId = 102, EconomicNumber = "TR-102", OperatorWorkerId = 501, OperatorName = "Héctor Valenzuela Castro", SystemId = sysMap["SYS-BRK"], Severity = "ALTA", ReportedLocationDesc = "Km 84 Carretera Federal 57 Matehuala-Saltillo", Latitude = 24.1284m, Longitude = -100.8241m, DiagnosticTroubleCodes = "SPN 790 FMI 7 (Rear Axle Brake Stroke Too Long)", OperatorComments = "El pedal de freno tiene un recorrido más largo y vibra al frenar con carga completa.", Status = "EN_REVISION_TALLER", RequiresRoadRescue = false, ResultingWorkOrderId = 891, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow.AddDays(-1) },
                new WorkshopNoticeOfFault { CompanyId = 1, NoticeFolio = "AVP-2026-0156", VehicleId = 101, EconomicNumber = "TR-101", OperatorWorkerId = 502, OperatorName = "Mauricio Estrada Cantú", SystemId = sysMap["SYS-ELE"], Severity = "MEDIA", ReportedLocationDesc = "Libramiento Noreste Monterrey Km 18", Latitude = 25.7921m, Longitude = -100.3125m, DiagnosticTroubleCodes = "SPN 168 FMI 1 (Electrical Potential Low - Battery 11.8V)", OperatorComments = "Alarma intermitente de bajo voltaje en tablero durante ralentí nocturno.", Status = "PENDIENTE", RequiresRoadRescue = false, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow.AddHours(-6) }
            };
            await _context.WorkshopNoticeOfFaults.AddRangeAsync(faults, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        if (!await _context.MaintenanceBillableOrders.AnyAsync(cancellationToken))
        {
            var order = new MaintenanceBillableOrder
            {
                CompanyId = 1,
                WorkOrderFolio = "OT-2026-0891",
                VehicleId = 991,
                EconomicNumber = "EXT-881",
                IsExternalClientVehicle = true,
                ClientBeneficiaryId = 301,
                ClientName = "Logística Internacional del Norte S.A. de C.V.",
                ClientTaxId = "LIN980421AB1",
                QuotedLaborHours = 6.5m,
                LaborHourlyRate = 650.0m,
                LaborSubtotal = 4225.0m,
                PartsSubtotal = 5450.0m,
                SubtotalAmount = 9675.0m,
                TaxIvaAmount = 1548.0m,
                TotalAmount = 11223.0m,
                BillingStatus = "PENDIENTE",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
                CreatedBy = "SYSTEM"
            };
            await _context.MaintenanceBillableOrders.AddAsync(order, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var parts = new[]
            {
                new MaintenanceAssociatedPart { CompanyId = 1, BillableOrderId = order.Id, PartNumber = "LF14000NN", PartDescription = "Filtro de Aceite Lubricante Lube Filter", Brand = "Fleetguard Cummins", Quantity = 1.0m, UnitOfMeasure = "PZA", UnitCost = 680.0m, UnitPriceCharged = 920.0m, LineSubtotal = 920.0m, WarehouseLocationCode = "ALM-MTY-ESTANTE-02", IsOemCertified = true, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new MaintenanceAssociatedPart { CompanyId = 1, BillableOrderId = order.Id, PartNumber = "FF5776", PartDescription = "Filtro de Combustible Secundario Stage 2", Brand = "Fleetguard Cummins", Quantity = 2.0m, UnitOfMeasure = "PZA", UnitCost = 750.0m, UnitPriceCharged = 1015.0m, LineSubtotal = 2030.0m, WarehouseLocationCode = "ALM-MTY-ESTANTE-03", IsOemCertified = true, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow },
                new MaintenanceAssociatedPart { CompanyId = 1, BillableOrderId = order.Id, PartNumber = "DELVAC-15W40", PartDescription = "Aceite Sintético Mobil Delvac 15W-40 CK-4 (Cubeta 19L)", Brand = "Mobil", Quantity = 2.0m, UnitOfMeasure = "CUB", UnitCost = 1850.0m, UnitPriceCharged = 2500.0m, LineSubtotal = 2500.0m, WarehouseLocationCode = "ALM-MTY-TAMBOS-01", IsOemCertified = true, CreatedBy = "SYSTEM", CreatedAtUtc = DateTime.UtcNow }
            };
            await _context.MaintenanceAssociatedParts.AddRangeAsync(parts, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
