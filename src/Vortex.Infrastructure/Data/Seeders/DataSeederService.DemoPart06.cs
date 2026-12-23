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
    private async Task SeedDemoPart06Async(CancellationToken cancellationToken)
    {

        var sin1 = new AccidentClaimRecord(1, 1, "SIN-2026-00001", "QUA-889922-26", "Quálitas Compañía de Seguros", "TR-101", "Juan Carlos Pérez", "COLISION_TRANSITO", "LEVE", DateTime.UtcNow.AddDays(-15), "Km 45 Autopista Monterrey - Saltillo")
        {
            InternalReportFolio = "REP-INT-00001",
            AssignmentOrderId = 1,
            OrderFolio = "OA-1001",
            UnitId = 1,
            Trailer1EconomicNumber = "REM-01",
            OperatorId = 1,
            Latitude = 25.4232,
            Longitude = -100.9921,
            HasInjuries = false,
            HasFatalities = false,
            IsCompanyAtFault = false,
            TowingCostMxn = 3500.0m,
            TrafficFinesCostMxn = 0m,
            MaintenanceRepairCostMxn = 12000.0m,
            InsuranceDeductibleCostMxn = 0m,
            WithOperatorCharge = false,
            OperatorChargeAmountMxn = 0m,
            Status = "CONCLUIDO_FINIQUITO",
            StatusTractorEquipment = "OPERATIVO",
            StatusTrailerEquipment = "OPERATIVO",
            AdjusterName = "Ing. Roberto Múzquiz",
            AdjusterPhone = "81-8192-3344",
            Notes = "Tercero asumió 100% de responsabilidad por alcance."
        };

        var sin2 = new AccidentClaimRecord(2, 1, "SIN-2026-00002", "QUA-992211-26", "Quálitas Compañía de Seguros", "TR-102", "Carlos Rodríguez", "VOLCADURA", "GRAVE", DateTime.UtcNow.AddDays(-5), "Km 88 Carretera Federal 45D Celaya - Salamanca")
        {
            InternalReportFolio = "REP-INT-00002",
            AssignmentOrderId = 2,
            OrderFolio = "OA-20260210-002",
            UnitId = 2,
            Trailer1EconomicNumber = "REM-02",
            OperatorId = 2,
            Latitude = 20.5739,
            Longitude = -101.1963,
            HasInjuries = true,
            HasFatalities = false,
            IsCompanyAtFault = true,
            TowingCostMxn = 18500.0m,
            TrafficFinesCostMxn = 6200.0m,
            MaintenanceRepairCostMxn = 45000.0m,
            InsuranceDeductibleCostMxn = 28000.0m,
            WithOperatorCharge = true,
            OperatorChargeAmountMxn = 2800.0m,
            Status = "EN_INVESTIGACION",
            StatusTractorEquipment = "EN_CORRALON",
            StatusTrailerEquipment = "EN_CORRALON",
            AdjusterName = "Lic. Fernando Solís",
            AdjusterPhone = "46-1122-3344",
            Notes = "Operador perdió control en curva con pavimento mojado. Unidad en corralón federal."
        };

        var sin3 = new AccidentClaimRecord(3, 2, "SIN-2026-00003", "AXA-445566-26", "Axa Seguros México", "TR-201", "Ricardo Ramos", "ROBO_MERCANCIA", "MODERADO", DateTime.UtcNow.AddDays(-2), "Km 115 Autopista Arco Norte - Caseta Calpulalpan")
        {
            InternalReportFolio = "REP-INT-00003",
            AssignmentOrderId = 3,
            OrderFolio = "OA-20260210-003",
            UnitId = 3,
            Trailer1EconomicNumber = "REM-03",
            OperatorId = 3,
            Latitude = 19.5932,
            Longitude = -98.5721,
            HasInjuries = false,
            HasFatalities = false,
            IsCompanyAtFault = false,
            TowingCostMxn = 4000.0m,
            TrafficFinesCostMxn = 0m,
            MaintenanceRepairCostMxn = 8500.0m,
            InsuranceDeductibleCostMxn = 15000.0m,
            WithOperatorCharge = false,
            OperatorChargeAmountMxn = 0m,
            Status = "DICTAMINADO_ASEGURADORA",
            StatusTractorEquipment = "OPERATIVO",
            StatusTrailerEquipment = "OPERATIVO",
            AdjusterName = "Lic. Andrea Morales",
            AdjusterPhone = "55-4433-2211",
            Notes = "Intento de asalto frustrado por activación de paro de motor y botón de pánico C2 Vortex."
        };

        var esc1 = new SecurityEscortMission(1, 2, "CUST-2026-00001", "OA-20260210-003", "Logística Automotriz Nissan", "TR-201", "CUSTODIA_SATELITAL_DEDICADA", "Arco Norte - Puebla", DateTime.UtcNow.AddHours(-4))
        {
            AssignmentOrderId = 3,
            TrailerEconomicNumber = "REM-03",
            OperatorName = "Ricardo Ramos",
            SecurityVendorName = "C2 Central de Monitoreo Vortex",
            RouteOrigin = "Planta Nissan Aguascalientes",
            RouteDestination = "Puerto de Veracruz",
            Status = "EN_RANGO_ACTIVA",
            ActualStartUtc = DateTime.UtcNow.AddHours(-3),
            CheckpointsReportedCount = 6,
            Notes = "Custodia satelital prioritaria Seguridad Nivel 4 en corredor rojo Arco Norte."
        };

        var esc2 = new SecurityEscortMission(2, 1, "CUST-2026-00002", "OA-1001", "Aceros Monterrey S.A.", "TR-101", "PATRULLA_ARMADA_FISICA", "Silao - Laredo TX", DateTime.UtcNow.AddHours(2))
        {
            AssignmentOrderId = 1,
            TrailerEconomicNumber = "REM-01",
            OperatorName = "Juan Carlos Pérez",
            SecurityVendorName = "Seguridad Privada Halcones del Norte SA",
            EscortVehiclePlates = "HH-992-TX",
            LeadOfficerName = "Cap. Arturo Domínguez",
            LeadOfficerPhone = "81-1234-5678",
            RouteOrigin = "Patio Apodaca",
            RouteDestination = "Laredo TX",
            Status = "PROGRAMADA",
            CheckpointsReportedCount = 0,
            Notes = "Patrulla armada asignada por valor de carga superior a $3,000,000 MXN."
        };

        var cut1 = new RemoteEngineCutProtocol(1, 2, "PARO-2026-00001", 3, "TR-201", "DETECCION_JAMMER_GPS", "OPERADOR_MONITOREO_C2", "INMEDIATO_VELOCIDAD_CERO", 0.0)
        {
            AuthorizedBy = "COORDINADOR_SEGURIDAD_C2",
            LatitudeAtExecution = 19.5932,
            LongitudeAtExecution = -98.5721,
            LocationDescriptionAtExecution = "Km 115 Autopista Arco Norte",
            Status = "CONFIRMADO_MOTOR_DETENIDO",
            ExecutedAtUtc = DateTime.UtcNow.AddDays(-2),
            Notes = "Corte exitoso: Inhibidor de señal bloqueado por redundancia satelital Iridium."
        };

        var cut2 = new RemoteEngineCutProtocol(2, 1, "PARO-2026-00002", 2, "TR-102", "DESVIO_RUTA_ALTO_RIESGO", "CENTRAL_MONITOREO_TN", "SEGURO_DESACELERACION_GRADUAL", 25.0)
        {
            AuthorizedBy = "JEFE_TRAFICO",
            LatitudeAtExecution = 20.5739,
            LongitudeAtExecution = -101.1963,
            LocationDescriptionAtExecution = "Entronque Salamanca",
            Status = "MOTOR_RESTABLECIDO",
            ExecutedAtUtc = DateTime.UtcNow.AddDays(-5),
            RestoredAtUtc = DateTime.UtcNow.AddDays(-5).AddHours(2),
            RestoredBy = "ING_SOPORTE_GPS",
            Notes = "Desaceleración gradual aplicada a 25 km/h. Falsa alarma de desviación por obras."
        };

        _context.AccidentClaimRecords.AddRange(sin1, sin2, sin3);
        _context.SecurityEscortMissions.AddRange(esc1, esc2);
        _context.RemoteEngineCutProtocols.AddRange(cut1, cut2);
    }
}
