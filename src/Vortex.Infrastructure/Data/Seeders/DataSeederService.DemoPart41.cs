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
    private async Task SeedDemoPart41Async(CancellationToken cancellationToken)
    {

        var f44Yard1 = new YardBayTerminal
        {
            CompanyId = 1,
            YardCode = "PAT-MTY-01",
            YardName = "Patio Central y Crossdock Monterrey",
            Address = "Av. Parque Industrial Milimex 120",
            City = "Apodaca",
            State = "Nuevo León",
            TotalSlotsCapacity = 85,
            TotalRampBaysCapacity = 16,
            YardType = "CROSSDOCK",
            Status = "ACTIVO",
            ManagerContactName = "Ing. Roberto Garza Sada",
            ContactPhone = "8181234567",
            Notes = "Centro neurálgico de maniobras y consolidación de carga nacional."
        };

        var f44Yard2 = new YardBayTerminal
        {
            CompanyId = 2,
            YardCode = "PAT-NLD-VTXSEC",
            YardName = "Terminal Logística y Patio Fiscalizado Nuevo Laredo Seguridad",
            Address = "Carretera Monterrey-Nuevo Laredo Km 14.5",
            City = "Nuevo Laredo",
            State = "Tamaulipas",
            TotalSlotsCapacity = 140,
            TotalRampBaysCapacity = 24,
            YardType = "CROSSDOCK",
            Status = "ACTIVO",
            ManagerContactName = "Lic. Héctor Cavazos Peña",
            ContactPhone = "8677112233",
            Notes = "Instalación blindada Seguridad Nivel Tier 3 con circuito cerrado 24/7."
        };

        var f44Slot1 = new YardBaySlot
        {
            CompanyId = 1,
            YardLocationId = 1,
            SlotNumber = "RAMPA-01",
            BlockZone = "ANDEN_CARGA_A",
            SlotType = "RAMPA_CARGA",
            OccupancyStatus = "OCUPADO",
            CurrentTrailerEconomicNumber = "R-101",
            CurrentVinOrContainer = "CAJA-53-NAL-01",
            OccupiedSinceUtc = DateTime.UtcNow.AddMinutes(-45),
            Notes = "Carga activa con destino CDMX."
        };

        var f44Slot2 = new YardBaySlot
        {
            CompanyId = 1,
            YardLocationId = 1,
            SlotNumber = "RAMPA-02",
            BlockZone = "ANDEN_CARGA_A",
            SlotType = "RAMPA_CARGA",
            OccupancyStatus = "DISPONIBLE",
            Notes = "Bahía libre para siguiente asignación."
        };

        var f44Slot3 = new YardBaySlot
        {
            CompanyId = 1,
            YardLocationId = 1,
            SlotNumber = "CAJON-ESP-01",
            BlockZone = "ZONA_ESPERA_ESTE",
            SlotType = "CAJON_ESPERA",
            OccupancyStatus = "OCUPADO",
            CurrentTrailerEconomicNumber = "R-102",
            CurrentVinOrContainer = "CAJA-53-0988",
            OccupiedSinceUtc = DateTime.UtcNow.AddHours(-2),
            Notes = "Remolque cargado esperando tractocamión asignado."
        };

        var f44Slot4 = new YardBaySlot
        {
            CompanyId = 2,
            YardLocationId = 2,
            SlotNumber = "RAMPA-JIT-01",
            BlockZone = "ANDEN_EXPORT_FAST",
            SlotType = "RAMPA_CARGA",
            OccupancyStatus = "OCUPADO",
            CurrentTrailerEconomicNumber = "R-201",
            CurrentVinOrContainer = "EXP-JIT-AUT-441",
            OccupiedSinceUtc = DateTime.UtcNow.AddMinutes(-30),
            Notes = "Crossdock expedito Just-In-Time para General Motors."
        };

        var f44Slot5 = new YardBaySlot
        {
            CompanyId = 2,
            YardLocationId = 2,
            SlotNumber = "RAMPA-JIT-02",
            BlockZone = "ANDEN_EXPORT_FAST",
            SlotType = "RAMPA_CARGA",
            OccupancyStatus = "DISPONIBLE",
            Notes = "Bahía desinfectada lista para arribo FAST."
        };

        var f44Gate1 = new YardGateAccess
        {
            CompanyId = 1,
            YardLocationId = 1,
            AccessFolio = "ACC-2026-00001",
            AccessType = "ENTRADA",
            UnitEconomicNumber = "T-101",
            Trailer1EconomicNumber = "R-101",
            DriverFullName = "Juan Carlos Morales Ramos",
            DriverLicenseNumber = "LIC-NL-881234",
            OdometerKm = 145200.5,
            FuelLevelPercentage = 85.0,
            SecuritySealNumber = "SEAL-MX-099182",
            Inspection17PointsPassed = true,
            VisitReason = "CARGA_PROGRAMADA",
            AccessDateUtc = DateTime.UtcNow.AddHours(-1),
            GateGuardUser = "CASETA_OFICIAL_1",
            Status = "EN_PATIO",
            Notes = "Unidad arriba en tiempo para carga programada."
        };

        var f44Gate2 = new YardGateAccess
        {
            CompanyId = 2,
            YardLocationId = 2,
            AccessFolio = "ACC-2026-00002",
            AccessType = "ENTRADA",
            UnitEconomicNumber = "T-201",
            Trailer1EconomicNumber = "R-201",
            DriverFullName = "Arnulfo Garza Treviño",
            DriverLicenseNumber = "LIC-FED-FAST-991",
            OdometerKm = 88400.0,
            FuelLevelPercentage = 95.0,
            SecuritySealNumber = "SEAL-VTXSEC-ISO17712-881",
            Inspection17PointsPassed = true,
            InspectionObservations = "Inspección 17 Puntos Seguridad completada y aprobada 100% sin observaciones.",
            VisitReason = "CARGA_PROGRAMADA",
            AccessDateUtc = DateTime.UtcNow.AddMinutes(-40),
            GateGuardUser = "CASETA_SEGURIDAD_VTXSEC",
            Status = "EN_PATIO",
            Notes = "Cruce internacional validado con carril FAST."
        };

        var f44Mov1 = new YardMovementOrder
        {
            CompanyId = 1,
            YardLocationId = 1,
            MovementFolio = "MAN-2026-0001",
            UnitOrTrailerIdentifier = "R-101",
            OriginSlotCode = "CAJON-ESP-01",
            DestinationSlotCode = "RAMPA-01",
            MovementReason = "POSICIONAR_RAMPA",
            YardMuleEconomicNumber = "MULA-01",
            YardOperatorFullName = "Martín Escobedo Villarreal",
            Status = "COMPLETADO",
            ScheduledAtUtc = DateTime.UtcNow.AddHours(-1),
            StartedAtUtc = DateTime.UtcNow.AddMinutes(-55),
            CompletedAtUtc = DateTime.UtcNow.AddMinutes(-45),
            CycleDurationMinutes = 10,
            CostAmount = 250.00m,
            Notes = "Posicionamiento de caja en rampa para inicio de estiba."
        };

        var f44Mov2 = new YardMovementOrder
        {
            CompanyId = 2,
            YardLocationId = 2,
            MovementFolio = "MAN-2026-0002",
            UnitOrTrailerIdentifier = "R-201",
            OriginSlotCode = "ZONA_INSPECCION",
            DestinationSlotCode = "RAMPA-JIT-01",
            MovementReason = "POSICIONAR_RAMPA",
            YardMuleEconomicNumber = "MULA-VTXSEC-02",
            YardOperatorFullName = "José Luis Mendoza",
            Status = "COMPLETADO",
            ScheduledAtUtc = DateTime.UtcNow.AddMinutes(-40),
            StartedAtUtc = DateTime.UtcNow.AddMinutes(-38),
            CompletedAtUtc = DateTime.UtcNow.AddMinutes(-30),
            CycleDurationMinutes = 8,
            CostAmount = 450.00m,
            Notes = "Movimiento expedito de exportación automotriz con tractorista certificado."
        };

        var f44Rate1 = new YardManeuverRate
        {
            CompanyId = 1,
            RateCode = "TAR-MAN-RAMPA",
            ServiceDescription = "Posicionamiento o Retiro de Caja en Rampa de Andén",
            BaseAmount = 250.00m,
            TaxVatPercentage = 16.0m,
            TaxVatAmount = 40.00m,
            TotalAmount = 290.00m,
            Currency = "MXN",
            IsCustomerBillable = false,
            Status = "ACTIVO"
        };

        var f44Rate2 = new YardManeuverRate
        {
            CompanyId = 2,
            RateCode = "TAR-MAN-VTXSEC",
            ServiceDescription = "Maniobra Especializada de Cross-Dock JIT Automotriz Seguridad",
            BaseAmount = 450.00m,
            TaxVatPercentage = 16.0m,
            TaxVatAmount = 72.00m,
            TotalAmount = 522.00m,
            Currency = "MXN",
            IsCustomerBillable = true,
            Status = "ACTIVO"
        };

        _context.YardBayTerminals.AddRange(f44Yard1, f44Yard2);
        _context.YardBaySlots.AddRange(f44Slot1, f44Slot2, f44Slot3, f44Slot4, f44Slot5);
        _context.YardGateAccesses.AddRange(f44Gate1, f44Gate2);
        _context.YardMovementOrders.AddRange(f44Mov1, f44Mov2);
        _context.YardManeuverRates.AddRange(f44Rate1, f44Rate2);
    }
}
