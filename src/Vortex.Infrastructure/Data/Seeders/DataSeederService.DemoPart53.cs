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
    private async Task SeedDemoPart53Async(CancellationToken cancellationToken)
    {

        if (!_context.ToolEquipmentCategories.Any())
        {
            var catMecanica = new ToolEquipmentCategory
            {
                CompanyId = 1,
                Code = "CAT-MEC-01",
                Name = "Herramientas Mecánicas y Especiales de Taller",
                Description = "Llaves de impacto, torquímetros, manómetros y herramientas de precisión para mecánicos de patio.",
                CategoryType = ToolEquipmentCategoryType.HerramientasTallerMecanico,
                RequiresSerialNumber = true,
                RequiresNom068Inspection = false,
                InspectionFrequencyDays = 60,
                IsActive = true,
                CreatedBy = "DATA_SEEDER"
            };

            var catCabina = new ToolEquipmentCategory
            {
                CompanyId = 1,
                Code = "CAT-CAB-01",
                Name = "Accesorios de Cabina y Seguridad Físico-Mecánica-SCT",
                Description = "Extintores, triángulos de emergencia, gatas hidráulicas y kit de seguridad física del tractocamión.",
                CategoryType = ToolEquipmentCategoryType.AccesoriosCabinaNOM068,
                RequiresSerialNumber = true,
                RequiresNom068Inspection = true,
                InspectionFrequencyDays = 30,
                IsActive = true,
                CreatedBy = "DATA_SEEDER"
            };

            var catTelefonia = new ToolEquipmentCategory
            {
                CompanyId = 2,
                Code = "CAT-TEL-01",
                Name = "Telefonía Móvil y Líneas SIM Operativas",
                Description = "Smartphones rugerizados con MDM para operadores de ruta y personal de patio.",
                CategoryType = ToolEquipmentCategoryType.TelefoniaCelularYSim,
                RequiresSerialNumber = true,
                RequiresNom068Inspection = false,
                InspectionFrequencyDays = 15,
                IsActive = true,
                CreatedBy = "DATA_SEEDER"
            };

            var catComputo = new ToolEquipmentCategory
            {
                CompanyId = 2,
                Code = "CAT-CMP-01",
                Name = "Equipos de Cómputo Portátil y Scanners OBD/J1939",
                Description = "Laptops industriales, tablets de patio y scanners de diagnóstico electrónico diésel.",
                CategoryType = ToolEquipmentCategoryType.EquipoComputoYScanners,
                RequiresSerialNumber = true,
                RequiresNom068Inspection = false,
                InspectionFrequencyDays = 30,
                IsActive = true,
                CreatedBy = "DATA_SEEDER"
            };

            _context.ToolEquipmentCategories.AddRange(catMecanica, catCabina, catTelefonia, catComputo);
            _context.SaveChanges();

            var itemTorquimetro = new ToolEquipmentItem
            {
                CompanyId = 1,
                CategoryId = catMecanica.Id,
                ItemCode = "TORQ-1001",
                Name = "Torquímetro Digital Neumático 3/4\"",
                SerialNumber = "SN-SNAP-89102",
                Brand = "Snap-on",
                Model = "CTECH3FR250",
                Description = "Torquímetro angular digital con memoria de calibración y alerta acústica para apriete de birlos.",
                CommercialValue = 14500.00m,
                ReplacementCost = 14500.00m,
                Status = ToolItemStatus.Asignado,
                CurrentCondition = ItemCondition.Bueno,
                WarehouseLocation = "Almacén Central Taller M-04",
                PurchaseDate = DateTime.UtcNow.AddMonths(-8),
                WarrantyExpirationDate = DateTime.UtcNow.AddMonths(16),
                CreatedBy = "DATA_SEEDER"
            };

            var itemExtintor = new ToolEquipmentItem
            {
                CompanyId = 1,
                CategoryId = catCabina.Id,
                ItemCode = "EXT-45-01",
                Name = "Extintor PQS 4.5kg con Manómetro Certificado",
                SerialNumber = "EXT-2026-9812",
                Brand = "Truper Safety",
                Model = "EXT-PQS-4.5",
                Description = "Extintor de polvo químico seco para fuegos tipo ABC, norma NOM-100-STPS.",
                CommercialValue = 1250.00m,
                ReplacementCost = 1250.00m,
                Status = ToolItemStatus.Asignado,
                CurrentCondition = ItemCondition.Nuevo,
                WarehouseLocation = "Caseta de Despacho Operativo",
                PurchaseDate = DateTime.UtcNow.AddMonths(-2),
                WarrantyExpirationDate = DateTime.UtcNow.AddMonths(10),
                CreatedBy = "DATA_SEEDER"
            };

            var itemTriangulos = new ToolEquipmentItem
            {
                CompanyId = 1,
                CategoryId = catCabina.Id,
                ItemCode = "TRI-NOM-01",
                Name = "Juego de 3 Triángulos Reflejantes Físico-Mecánica",
                SerialNumber = "TRI-5501-A",
                Brand = "Grote Industries",
                Model = "REF-TRI-3X",
                Description = "Estuche con 3 dispositivos triangulares fluorescentes de alta visibilidad nocturna.",
                CommercialValue = 950.00m,
                ReplacementCost = 950.00m,
                Status = ToolItemStatus.Asignado,
                CurrentCondition = ItemCondition.Bueno,
                WarehouseLocation = "Caseta de Despacho Operativo",
                PurchaseDate = DateTime.UtcNow.AddMonths(-4),
                CreatedBy = "DATA_SEEDER"
            };

            var itemCandadoGps = new ToolEquipmentItem
            {
                CompanyId = 2,
                CategoryId = catCabina.Id,
                ItemCode = "GPS-LOCK-01",
                Name = "Candado Satelital GPS Seguridad",
                SerialNumber = "GPS-TRACK-77019",
                Brand = "CandadoTrack Pro",
                Model = "VTXSEC-GPS-4G",
                Description = "Candado de seguridad con monitoreo satelital en tiempo real y sensor de corte de chicote de acero.",
                CommercialValue = 8900.00m,
                ReplacementCost = 8900.00m,
                Status = ToolItemStatus.Asignado,
                CurrentCondition = ItemCondition.Nuevo,
                WarehouseLocation = "Bóveda de Seguridad Patrimonial",
                PurchaseDate = DateTime.UtcNow.AddMonths(-1),
                WarrantyExpirationDate = DateTime.UtcNow.AddMonths(23),
                CreatedBy = "DATA_SEEDER"
            };

            var itemCelular = new ToolEquipmentItem
            {
                CompanyId = 2,
                CategoryId = catTelefonia.Id,
                ItemCode = "CEL-SAM-01",
                Name = "Smartphone Rugerizado Samsung XCover Pro MDM",
                SerialNumber = "R58M902148X",
                Brand = "Samsung",
                Model = "Galaxy XCover Pro",
                ImeiNumber = "358941091234567",
                SimCardNumber = "89520102918273645",
                PhoneNumber = "8180123456",
                MacAddress = "CC:65:AD:88:91:20",
                CommercialValue = 11200.00m,
                ReplacementCost = 11200.00m,
                Status = ToolItemStatus.Disponible,
                CurrentCondition = ItemCondition.Nuevo,
                WarehouseLocation = "TI / Soporte Móvil",
                PurchaseDate = DateTime.UtcNow.AddMonths(-3),
                WarrantyExpirationDate = DateTime.UtcNow.AddMonths(9),
                CreatedBy = "DATA_SEEDER"
            };

            var itemScanner = new ToolEquipmentItem
            {
                CompanyId = 2,
                CategoryId = catComputo.Id,
                ItemCode = "SCN-NEX-01",
                Name = "Scanner de Diagnóstico Diésel Nexiq USB-Link 2",
                SerialNumber = "NEX-2025-4491",
                Brand = "Nexiq Technologies",
                Model = "USB-Link 2 Bluetooth",
                Description = "Interface de comunicación vehicular multimarca con protocolos J1939 y OBD-II para diagnósticos Cummins y Detroit.",
                CommercialValue = 24800.00m,
                ReplacementCost = 24800.00m,
                Status = ToolItemStatus.Disponible,
                CurrentCondition = ItemCondition.Bueno,
                WarehouseLocation = "Laboratorio Electrónico Patio Vortex",
                PurchaseDate = DateTime.UtcNow.AddMonths(-6),
                WarrantyExpirationDate = DateTime.UtcNow.AddMonths(6),
                CreatedBy = "DATA_SEEDER"
            };

            _context.ToolEquipmentItems.AddRange(itemTorquimetro, itemExtintor, itemTriangulos, itemCandadoGps, itemCelular, itemScanner);
            _context.SaveChanges();

            var resp1 = new ToolEquipmentAssignment
            {
                CompanyId = 1,
                Folio = "RESP-2026-00001",
                AssignmentType = AssignmentType.MixtoColaboradorYUnidad,
                EmployeeId = 101,
                EmployeeFullName = "Juan Pérez García",
                EmployeePosition = "Operador de Tractocamión Quinta Rueda",
                UnitId = 1,
                UnitPlateOrEco = "T-101",
                AssignmentDate = DateTime.UtcNow.AddDays(-20),
                ExpectedReturnDate = DateTime.UtcNow.AddDays(70),
                Status = AssignmentStatus.Vigente,
                Notes = "Dotación reglamentaria de cabina conforme a Físico-Mecánica-SCT para ruta Monterrey - Laredo.",
                DigitalSignatureHash = "D8F42E7A9C01B563E12D8A7490F16C5A283B47029514FCEB78129845D40F0812",
                ResponsibleSignerName = "Juan Pérez García",
                SignedAtUtc = DateTime.UtcNow.AddDays(-20),
                CreatedBy = "DATA_SEEDER"
            };

            resp1.Details.Add(new ToolEquipmentAssignmentItem
            {
                CompanyId = 1,
                ToolEquipmentItemId = itemExtintor.Id,
                QuantityAssigned = 1m,
                UnitCost = itemExtintor.ReplacementCost,
                ConditionAtDelivery = ItemCondition.Nuevo,
                Status = "ASIGNADO",
                Observations = "Extintor sellado con perno de seguridad intacto."
            });

            resp1.Details.Add(new ToolEquipmentAssignmentItem
            {
                CompanyId = 1,
                ToolEquipmentItemId = itemTriangulos.Id,
                QuantityAssigned = 1m,
                UnitCost = itemTriangulos.ReplacementCost,
                ConditionAtDelivery = ItemCondition.Bueno,
                Status = "ASIGNADO",
                Observations = "Estuche completo con 3 triángulos reflejantes."
            });

            var resp2 = new ToolEquipmentAssignment
            {
                CompanyId = 2,
                Folio = "RESP-2026-00002",
                AssignmentType = AssignmentType.Colaborador,
                EmployeeId = 202,
                EmployeeFullName = "Guillermo Lozano Benavides",
                EmployeePosition = "Operador B1 Cruce Internacional",
                UnitId = 2,
                UnitPlateOrEco = "T-202",
                AssignmentDate = DateTime.UtcNow.AddDays(-10),
                ExpectedReturnDate = DateTime.UtcNow.AddDays(5),
                Status = AssignmentStatus.Vigente,
                Notes = "Custodia de candado satelital GPS con precinto de alta seguridad para cruce Seguridad / FAST.",
                DigitalSignatureHash = "91A7B543C08E12F8760B4912D85E397F240A18B6327CD4510948F678AE401235",
                ResponsibleSignerName = "Guillermo Lozano Benavides",
                SignedAtUtc = DateTime.UtcNow.AddDays(-10),
                CreatedBy = "DATA_SEEDER"
            };

            resp2.Details.Add(new ToolEquipmentAssignmentItem
            {
                CompanyId = 2,
                ToolEquipmentItemId = itemCandadoGps.Id,
                QuantityAssigned = 1m,
                UnitCost = itemCandadoGps.ReplacementCost,
                ConditionAtDelivery = ItemCondition.Nuevo,
                Status = "ASIGNADO",
                Observations = "Batería al 100%, enlace satelital activo en plataforma."
            });

            _context.ToolEquipmentAssignments.AddRange(resp1, resp2);
            _context.SaveChanges();

            var f56Audit1 = new VehicleAccessoryAuditRecord
            {
                CompanyId = 1,
                UnitId = 1,
                UnitEco = "T-101",
                OperatorEmployeeId = 101,
                OperatorFullName = "Juan Pérez García",
                InspectorEmployeeId = 10,
                InspectorFullName = "Roberto Morales Serna",
                AuditDate = DateTime.UtcNow.AddDays(-5),
                HasExtinguisherValid = true,
                ExtinguisherExpirationDate = DateTime.UtcNow.AddMonths(10),
                HasReflectiveTriangles = true,
                ReflectiveTrianglesCount = 3,
                HasJumperCables = true,
                HasHydraulicJack = true,
                HasSatellitePadlockGps = false,
                HasHazmatSpillKit = false,
                MissingItemsCount = 0,
                TotalMissingCost = 0m,
                CalculatedPayrollDeduction = 0m,
                ResultStatus = AuditResultStatus.Conforme,
                CorrectiveActionNotes = "Unidad aprobada para viaje en carretera conforme a Físico-Mecánica-SCT.",
                CreatedBy = "DATA_SEEDER"
            };

            _context.VehicleAccessoryAuditRecords.Add(f56Audit1);
        }
    }
}
