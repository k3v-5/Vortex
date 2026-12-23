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
    private async Task SeedDemoPart13Async(CancellationToken cancellationToken)
    {
var yard1 = new YardLocation
        {
            Id = 1,
            CompanyId = 1,
            Code = "PAT-NLD-01",
            Name = "Terminal Fronteriza Nuevo Laredo",
            Address = "Blvd. Luis Donaldo Colosio Km 12.5",
            City = "Nuevo Laredo",
            State = "Tamaulipas",
            YardType = "PROPIO",
            TotalCapacitySlots = 60,
            OccupiedSlots = 2,
            AvailableSlots = 58,
            ContactName = "Ing. Manuel Rivas",
            Phone = "867-712-4090",
            IsActive = true
        };

        var yard2 = new YardLocation
        {
            Id = 2,
            CompanyId = 1,
            Code = "PAT-MTY-01",
            Name = "Hub Logístico Monterrey Escobedo",
            Address = "Carretera a Colombia Km 6",
            City = "General Escobedo",
            State = "Nuevo León",
            YardType = "PROPIO",
            TotalCapacitySlots = 80,
            OccupiedSlots = 1,
            AvailableSlots = 79,
            ContactName = "Lic. Gerardo Lozano",
            Phone = "818-384-9000",
            IsActive = true
        };

        var yard3 = new YardLocation
        {
            Id = 3,
            CompanyId = 2,
            Code = "PAT-LAR-02",
            Name = "Terminal Binacional Vortex Laredo TX",
            Address = "14200 Mines Road, Industrial Park",
            City = "Laredo",
            State = "Texas",
            YardType = "TERMINAL_TRANSFER",
            TotalCapacitySlots = 50,
            OccupiedSlots = 2,
            AvailableSlots = 48,
            ContactName = "Mr. David Miller",
            Phone = "+1 956-724-1100",
            IsActive = true
        };

        var spot1 = new YardSpot
        {
            Id = 1,
            CompanyId = 1,
            YardLocationId = 1,
            SpotCode = "A-01",
            Zone = "RAMPAS",
            SpotType = "TRACTOR",
            Status = "OCUPADO",
            OccupyingUnitCode = "T-101",
            OccupiedAtUtc = DateTime.UtcNow.AddHours(-6)
        };

        var spot2 = new YardSpot
        {
            Id = 2,
            CompanyId = 1,
            YardLocationId = 1,
            SpotCode = "B-05",
            Zone = "PATIO_GENERAL",
            SpotType = "REMOLQUE",
            Status = "OCUPADO",
            OccupyingUnitCode = "R-501",
            OccupiedAtUtc = DateTime.UtcNow.AddHours(-8)
        };

        var spot3 = new YardSpot
        {
            Id = 3,
            CompanyId = 1,
            YardLocationId = 1,
            SpotCode = "T-01",
            Zone = "TALLER",
            SpotType = "TRACTOR",
            Status = "DISPONIBLE"
        };

        var spot4 = new YardSpot
        {
            Id = 4,
            CompanyId = 2,
            YardLocationId = 3,
            SpotCode = "EXP-01",
            Zone = "INSPECCION",
            SpotType = "REMOLQUE",
            Status = "OCUPADO",
            OccupyingUnitCode = "C-802",
            OccupiedAtUtc = DateTime.UtcNow.AddHours(-2)
        };

        var nom1 = new PhysicalInspectionRecord
        {
            Id = 1,
            CompanyId = 1,
            YardLocationId = 1,
            Folio = "INSP-068-20261012-001",
            InspectionDateUtc = DateTime.UtcNow.AddHours(-10),
            TractorCode = "T-101",
            TrailerCode = "R-501",
            DriverName = "Juan Carlos Pérez Morales",
            InspectorName = "Ing. Esteban Morales",
            Odometer = 145200m,
            TotalPointsInspected = 6,
            PassedPoints = 6,
            FailedPoints = 0,
            HasCriticalFailures = false,
            ResultStatus = "APROBADO",
            PassedNom068 = true,
            Remarks = "Inspección físico-mecánica 100% conforme para viaje foráneo.",
            AuthorizedBy = "Ing. Esteban Morales"
        };

        nom1.Items.Add(new PhysicalInspectionItem { Id = 1, CompanyId = 1, PhysicalInspectionRecordId = 1, Category = "FRENOS", PointDescription = "Balatas y tambores sin desgaste excesivo (12 mm)", IsCritical = true, Passed = true, ObservedValue = "12 mm", DefectSeverity = "NINGUNO" });
        nom1.Items.Add(new PhysicalInspectionItem { Id = 2, CompanyId = 1, PhysicalInspectionRecordId = 1, Category = "FRENOS", PointDescription = "Líneas neumáticas sin fugas audibles (120 PSI)", IsCritical = true, Passed = true, ObservedValue = "120 PSI", DefectSeverity = "NINGUNO" });
        nom1.Items.Add(new PhysicalInspectionItem { Id = 3, CompanyId = 1, PhysicalInspectionRecordId = 1, Category = "DIRECCION", PointDescription = "Caja de dirección y rótulas sin juego anormal", IsCritical = true, Passed = true, ObservedValue = "Sin juego", DefectSeverity = "NINGUNO" });
        nom1.Items.Add(new PhysicalInspectionItem { Id = 4, CompanyId = 1, PhysicalInspectionRecordId = 1, Category = "LLANTAS", PointDescription = "Profundidad de dibujo dirección >= 3.0 mm", IsCritical = true, Passed = true, ObservedValue = "15.5 mm", DefectSeverity = "NINGUNO" });
        nom1.Items.Add(new PhysicalInspectionItem { Id = 5, CompanyId = 1, PhysicalInspectionRecordId = 1, Category = "LUCES", PointDescription = "Faros principales, cuartos, direccionales y calaveras", IsCritical = false, Passed = true, ObservedValue = "Operativas 100%", DefectSeverity = "NINGUNO" });
        nom1.Items.Add(new PhysicalInspectionItem { Id = 6, CompanyId = 1, PhysicalInspectionRecordId = 1, Category = "EMERGENCIA", PointDescription = "Extintor tipo ABC vigente y triángulos reflejantes", IsCritical = false, Passed = true, ObservedValue = "Vigente 2027", DefectSeverity = "NINGUNO" });

        var nom2 = new PhysicalInspectionRecord
        {
            Id = 2,
            CompanyId = 1,
            YardLocationId = 1,
            Folio = "INSP-068-20261013-002",
            InspectionDateUtc = DateTime.UtcNow.AddHours(-3),
            TractorCode = "T-102",
            TrailerCode = "R-502",
            DriverName = "Miguel Ángel Torres Ramos",
            InspectorName = "Ing. Esteban Morales",
            Odometer = 198400m,
            TotalPointsInspected = 6,
            PassedPoints = 5,
            FailedPoints = 1,
            HasCriticalFailures = false,
            ResultStatus = "CONDICIONADO_TALLER",
            PassedNom068 = true,
            Remarks = "Lámpara de cuarto posterior derecho fundida. Pase inmediato a taller eléctrico menor.",
            AuthorizedBy = "Ing. Esteban Morales"
        };

        nom2.Items.Add(new PhysicalInspectionItem { Id = 7, CompanyId = 1, PhysicalInspectionRecordId = 2, Category = "FRENOS", PointDescription = "Balatas y tambores sin desgaste excesivo (10 mm)", IsCritical = true, Passed = true, ObservedValue = "10 mm", DefectSeverity = "NINGUNO" });
        nom2.Items.Add(new PhysicalInspectionItem { Id = 8, CompanyId = 1, PhysicalInspectionRecordId = 2, Category = "FRENOS", PointDescription = "Líneas neumáticas sin fugas audibles (115 PSI)", IsCritical = true, Passed = true, ObservedValue = "115 PSI", DefectSeverity = "NINGUNO" });
        nom2.Items.Add(new PhysicalInspectionItem { Id = 9, CompanyId = 1, PhysicalInspectionRecordId = 2, Category = "DIRECCION", PointDescription = "Caja de dirección y rótulas sin juego anormal", IsCritical = true, Passed = true, ObservedValue = "Conforme", DefectSeverity = "NINGUNO" });
        nom2.Items.Add(new PhysicalInspectionItem { Id = 10, CompanyId = 1, PhysicalInspectionRecordId = 2, Category = "LLANTAS", PointDescription = "Profundidad de dibujo dirección >= 3.0 mm", IsCritical = true, Passed = true, ObservedValue = "8.0 mm", DefectSeverity = "NINGUNO" });
        nom2.Items.Add(new PhysicalInspectionItem { Id = 11, CompanyId = 1, PhysicalInspectionRecordId = 2, Category = "LUCES", PointDescription = "Faros principales, cuartos, direccionales y calaveras", IsCritical = false, Passed = false, ObservedValue = "Foco cuarto derecho fundido", DefectSeverity = "MENOR", CorrectiveAction = "Reemplazo de bombillo LED en taller" });
        nom2.Items.Add(new PhysicalInspectionItem { Id = 12, CompanyId = 1, PhysicalInspectionRecordId = 2, Category = "EMERGENCIA", PointDescription = "Extintor tipo ABC vigente y triángulos reflejantes", IsCritical = false, Passed = true, ObservedValue = "Vigente", DefectSeverity = "NINGUNO" });
            _context.YardLocations.AddRange(yard1, yard2, yard3);
        _context.YardSpots.AddRange(spot1, spot2, spot3, spot4);
        _context.PhysicalInspectionRecords.AddRange(nom1, nom2);
    }
}
