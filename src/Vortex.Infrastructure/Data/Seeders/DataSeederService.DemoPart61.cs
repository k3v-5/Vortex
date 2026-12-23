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
    private async Task SeedDemoPart61Async(CancellationToken cancellationToken)
    {

        if (!await _context.TripCostParameters.AnyAsync(cancellationToken))
        {
            var param1 = new TripCostParameters
            {
                CompanyId = 1,
                CostDieselBase = 24.80m,
                CostMaintenancePerKm = 3.25m,
                CostInsurancePerKm = 1.10m,
                AdministrativeExpensesPercentage = 8.00m,
                Status = "ACTIVO",
                SystemComments = "Parámetros estándar Vortex Transportes (E1)"
            };

            var param2 = new TripCostParameters
            {
                CompanyId = 2,
                CostDieselBase = 25.40m,
                CostMaintenancePerKm = 3.80m,
                CostInsurancePerKm = 1.45m,
                AdministrativeExpensesPercentage = 6.50m,
                Status = "ACTIVO",
                SystemComments = "Parámetros Vortex Logistics Seguridad / Eficiencia (E2)"
            };

            _context.TripCostParameters.AddRange(param1, param2);
        }


        if (!await _context.TripCostMatrices.AnyAsync(cancellationToken))
        {
            var matrix1 = new TripCostMatrix
            {
                CompanyId = 1,
                VehicleConfiguration = "T3S2 Tracto Sencillo",
                OperatorCategory = "Operador Titular Foráneo",
                LoadedRatePerKm = 3.85m,
                EmptyRatePerKm = 2.45m,
                LoadedRateFullPerKm = 0m,
                EmptyRateFullPerKm = 0m,
                MinKm = 150m,
                MaxKm = 2500m,
                LocalTripFlatRate = 850m,
                Currency = "MXN",
                Status = "ACTIVO",
                SystemComments = "Ruta nacional sencilla estándar"
            };

            var matrix2 = new TripCostMatrix
            {
                CompanyId = 1,
                VehicleConfiguration = "T3S2R4 Doble Articulado Full",
                OperatorCategory = "Operador Titular Full",
                LoadedRatePerKm = 4.95m,
                EmptyRatePerKm = 3.10m,
                LoadedRateFullPerKm = 5.20m,
                EmptyRateFullPerKm = 3.35m,
                MinKm = 300m,
                MaxKm = 3200m,
                LocalTripFlatRate = 1400m,
                Currency = "MXN",
                Status = "ACTIVO",
                SystemComments = "Ruta troncal pesada Full"
            };

            var matrix3 = new TripCostMatrix
            {
                CompanyId = 2,
                VehicleConfiguration = "T3S2 HazMat Seguridad",
                OperatorCategory = "Operador Certificado FAST",
                LoadedRatePerKm = 5.60m,
                EmptyRatePerKm = 3.80m,
                LoadedRateFullPerKm = 0m,
                EmptyRateFullPerKm = 0m,
                MinKm = 200m,
                MaxKm = 2800m,
                LocalTripFlatRate = 1800m,
                Currency = "MXN",
                Status = "ACTIVO",
                SystemComments = "Ruta transfronteriza y químicos peligrosos"
            };

            _context.TripCostMatrices.AddRange(matrix1, matrix2, matrix3);
        }


        if (!await _context.TripClosureTypes.AnyAsync(cancellationToken))
        {
            var closure1 = new TripClosureType
            {
                CompanyId = 1,
                Code = "CIERRE-NORM",
                Name = "Normal Conforme a Ruta",
                Description = "Viaje entregado en destino sin discrepancias operativas",
                RequiresSupervisorApproval = false,
                DeductsOperatingBonus = false,
                IsActive = true
            };

            var closure2 = new TripClosureType
            {
                CompanyId = 1,
                Code = "CIERRE-FALLA",
                Name = "Desviado por Falla Mecánica",
                Description = "Viaje detenido por mantenimiento correctivo de motor o remolque",
                RequiresSupervisorApproval = true,
                DeductsOperatingBonus = false,
                IsActive = true
            };

            var closure3 = new TripClosureType
            {
                CompanyId = 1,
                Code = "CIERRE-SINI",
                Name = "Siniestro Vial en Carretera",
                Description = "Cierre por incidente de tránsito o daño a la carga",
                RequiresSupervisorApproval = true,
                DeductsOperatingBonus = true,
                IsActive = true
            };

            var closure4 = new TripClosureType
            {
                CompanyId = 2,
                Code = "CIERRE-NORM",
                Name = "Normal Conforme Seguridad",
                Description = "Entrega con sellos ISO 17712 intactos y tiempo en cita",
                RequiresSupervisorApproval = false,
                DeductsOperatingBonus = false,
                IsActive = true
            };

            var closure5 = new TripClosureType
            {
                CompanyId = 2,
                Code = "CIERRE-CANC",
                Name = "Cancelado en Tránsito por Cliente",
                Description = "Cancelación comercial o rechazo de rampa por causas del cliente",
                RequiresSupervisorApproval = true,
                DeductsOperatingBonus = false,
                IsActive = true
            };

            _context.TripClosureTypes.AddRange(closure1, closure2, closure3, closure4, closure5);
        }


        if (!await _context.TripProfitabilities.AnyAsync(cancellationToken))
        {
            var tripProf1 = new TripProfitabilityAnalysis
            {
                CompanyId = 1,
                TripFolio = "VIAJE-2026-00101",
                AssignmentOrderId = 1,
                FreightOrderId = 1,
                CustomerName = "Cervecería Cuauhtémoc Moctezuma",
                Origin = "Monterrey, N.L.",
                Destination = "Guadalajara, Jal.",
                TractorUnitCode = "TR-501",
                DriverFullName = "Juan Pablo Mendoza Morales",
                TotalDistanceKm = 785.00m,
                FreightRevenue = 43500.00m,
                DieselFuelCost = 11200.00m,
                TollCost = 3450.00m,
                DriverPayrollCost = 6800.00m,
                MaintenanceProjectedCost = 2551.25m,
                AdministrativeExpensesCost = 3480.00m,
                TotalOperatingCost = 27481.25m,
                ContributionMargin = 19498.75m,
                NetProfitMarginPercentage = 36.82m,
                CostPerKm = 35.01m,
                ClosureStatus = TripOperationalClosureStatus.CerradoOperativamente,
                ProfitabilityStatus = TripProfitabilityRating.ExcelenteMargen,
                ClosingDigitalSignatureSha256 = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855",
                ClosureNotes = "Viaje concluido conforme a programa. Rendimiento de diésel 2.85 km/l."
            };

            var tripProf2 = new TripProfitabilityAnalysis
            {
                CompanyId = 2,
                TripFolio = "VIAJE-2026-00102",
                AssignmentOrderId = 2,
                FreightOrderId = 2,
                CustomerName = "Petroquímica Mexicana del Norte",
                Origin = "Cadereyta, N.L.",
                Destination = "Nuevo Laredo, Tamps.",
                TractorUnitCode = "TR-802",
                DriverFullName = "Roberto Carlos Esquivel Peña",
                TotalDistanceKm = 1120.00m,
                FreightRevenue = 68500.00m,
                DieselFuelCost = 19800.00m,
                TollCost = 6800.00m,
                DriverPayrollCost = 12400.00m,
                MaintenanceProjectedCost = 4256.00m,
                AdministrativeExpensesCost = 4452.50m,
                TotalOperatingCost = 47708.50m,
                ContributionMargin = 25244.00m,
                NetProfitMarginPercentage = 30.35m,
                CostPerKm = 42.59m,
                ClosureStatus = TripOperationalClosureStatus.AbiertoEnRuta,
                ProfitabilityStatus = TripProfitabilityRating.Aceptable,
                ClosureNotes = "Unidad en tránsito con monitoreo satelital continuo."
            };

            var tripProf3 = new TripProfitabilityAnalysis
            {
                CompanyId = 1,
                TripFolio = "VIAJE-2026-00103",
                AssignmentOrderId = 3,
                FreightOrderId = null,
                CustomerName = "Distribuidora de Alimentos del Bajío",
                Origin = "Querétaro, Qro.",
                Destination = "San Luis Potosí, S.L.P.",
                TractorUnitCode = "TR-503",
                DriverFullName = "Miguel Ángel Torres Luna",
                TotalDistanceKm = 215.00m,
                FreightRevenue = 0.00m, 
                DieselFuelCost = 3100.00m,
                TollCost = 1200.00m,
                DriverPayrollCost = 1850.00m,
                MaintenanceProjectedCost = 698.75m,
                AdministrativeExpensesCost = 0.00m,
                TotalOperatingCost = 6848.75m,
                ContributionMargin = -6848.75m,
                NetProfitMarginPercentage = 0.00m,
                CostPerKm = 31.85m,
                ClosureStatus = TripOperationalClosureStatus.CompletadoPendienteTarifa,
                ProfitabilityStatus = TripProfitabilityRating.EnPerdida,
                ClosureNotes = "Pendiente de captura de tarifa comercial acordada."
            };

            _context.TripProfitabilities.AddRange(tripProf1, tripProf2, tripProf3);

            var tripAudit1 = new TripHistoricalAuditLog
            {
                CompanyId = 1,
                TripFolio = "VIAJE-2026-00101",
                EventType = "CierreOperativo",
                PreviousStatus = "AbiertoEnRuta",
                NewStatus = "CerradoOperativamente",
                Description = "Cierre formalizado con cierre normal. Margen neto: 36.82%",
                TriggeredByUser = "admin",
                ActionHashSha256 = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855"
            };

            _context.TripHistoricalAuditLogs.Add(tripAudit1);
        }
    }
}
