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
    private async Task SeedDemoPart50Async(CancellationToken cancellationToken)
    {

        var f53Item1 = new UniformPpeItemCatalog
        {
            CompanyId = 1,
            ItemCode = "UNI-CAM-01",
            Name = "Camisola de Mezclilla Industrial Manga Larga",
            Category = UniformItemCategory.Camisa,
            StandardNorm = "NOM-017-STPS-2008",
            UnitCost = 450.00m,
            ReplacementCycleMonths = 6,
            IsMandatoryReturnOnSeparation = true,
            StockQuantity = 80,
            ReorderPoint = 15,
            YardLocation = "Patio Central Monterrey",
            IsActive = true
        };

        var f53Item2 = new UniformPpeItemCatalog
        {
            CompanyId = 1,
            ItemCode = "UNI-PAN-01",
            Name = "Pantalón de Trabajo Reforzado Cargo Diésel",
            Category = UniformItemCategory.Pantalon,
            StandardNorm = "NOM-017-STPS-2008",
            UnitCost = 520.00m,
            ReplacementCycleMonths = 6,
            IsMandatoryReturnOnSeparation = true,
            StockQuantity = 75,
            ReorderPoint = 15,
            YardLocation = "Patio Central Monterrey",
            IsActive = true
        };

        var f53Item3 = new UniformPpeItemCatalog
        {
            CompanyId = 1,
            ItemCode = "EPP-BOT-01",
            Name = "Botas de Seguridad con Casquillo Dieléctrico NOM-113",
            Category = UniformItemCategory.Calzado,
            StandardNorm = "NOM-113-STPS-2009",
            UnitCost = 1250.00m,
            ReplacementCycleMonths = 12,
            IsMandatoryReturnOnSeparation = false,
            StockQuantity = 40,
            ReorderPoint = 10,
            YardLocation = "Patio Central Monterrey",
            IsActive = true
        };

        var f53Item4 = new UniformPpeItemCatalog
        {
            CompanyId = 1,
            ItemCode = "EPP-CHA-01",
            Name = "Chaleco Reflejante Alta Visibilidad Clase 2",
            Category = UniformItemCategory.ChalecoReflejante,
            StandardNorm = "Horas de Servicio-SCT-2017",
            UnitCost = 280.00m,
            ReplacementCycleMonths = 6,
            IsMandatoryReturnOnSeparation = true,
            StockQuantity = 120,
            ReorderPoint = 20,
            YardLocation = "Patio Central Monterrey",
            IsActive = true
        };

        var f53Item5 = new UniformPpeItemCatalog
        {
            CompanyId = 2,
            ItemCode = "UNI-CAM-02",
            Name = "Camisola Seguridad Antifalsificación con Parche QR y Holograma",
            Category = UniformItemCategory.Camisa,
            StandardNorm = "Seguridad-HighSecurity",
            UnitCost = 650.00m,
            ReplacementCycleMonths = 4,
            IsMandatoryReturnOnSeparation = true,
            StockQuantity = 50,
            ReorderPoint = 12,
            YardLocation = "Patio Cruces Nuevo Laredo",
            IsActive = true
        };

        var f53Item6 = new UniformPpeItemCatalog
        {
            CompanyId = 2,
            ItemCode = "EPP-CHA-02",
            Name = "Chaleco de Alta Visibilidad Nocturno Clase 3 con Bandas Prismáticas",
            Category = UniformItemCategory.ChalecoReflejante,
            StandardNorm = "Seguridad / Horas de Servicio-SCT",
            UnitCost = 420.00m,
            ReplacementCycleMonths = 4,
            IsMandatoryReturnOnSeparation = true,
            StockQuantity = 60,
            ReorderPoint = 15,
            YardLocation = "Patio Cruces Nuevo Laredo",
            IsActive = true
        };

        var f53Item7 = new UniformPpeItemCatalog
        {
            CompanyId = 2,
            ItemCode = "EPP-CHA-03",
            Name = "Chamarra Térmica Extrema Reefer -25°C Grado Alimentario",
            Category = UniformItemCategory.ChamarraTermica,
            StandardNorm = "NOM-017-STPS / Reefer Cold Chain",
            UnitCost = 2400.00m,
            ReplacementCycleMonths = 12,
            IsMandatoryReturnOnSeparation = true,
            StockQuantity = 25,
            ReorderPoint = 5,
            YardLocation = "Patio Cruces Nuevo Laredo",
            IsActive = true
        };

        var f53Profile1 = new EmployeeUniformProfile
        {
            CompanyId = 1,
            EmployeeId = 101,
            EmployeeNumber = "EMP-0101",
            EmployeeName = "Juan Carlos Pérez Ramos",
            Department = "Operaciones Foráneas",
            ShirtSize = "G",
            PantsSize = "34",
            ShoeSize = "27.5",
            ReflectiveVestSize = "G",
            JacketSize = "XL",
            LastIssuanceDate = DateTime.UtcNow.AddMonths(-3),
            NextScheduledIssuanceDate = DateTime.UtcNow.AddMonths(3),
            Remarks = "Talla de calzado ancho especial.",
            IsActive = true
        };

        var f53Profile2 = new EmployeeUniformProfile
        {
            CompanyId = 2,
            EmployeeId = 201,
            EmployeeNumber = "EMP-0201",
            EmployeeName = "Carlos Mendoza Valdés",
            Department = "Transfer Fronterizo Seguridad",
            ShirtSize = "M",
            PantsSize = "32",
            ShoeSize = "26.5",
            ReflectiveVestSize = "L",
            JacketSize = "L",
            LastIssuanceDate = DateTime.UtcNow.AddMonths(-1),
            NextScheduledIssuanceDate = DateTime.UtcNow.AddMonths(3),
            Remarks = "Asignación con uniforme Seguridad certificado.",
            IsActive = true
        };

        var f53Order1 = new UniformIssuanceOrder
        {
            CompanyId = 1,
            Folio = "DOT-2026-0001",
            EmployeeId = 101,
            EmployeeNumber = "EMP-0101",
            EmployeeName = "Juan Carlos Pérez Ramos",
            IssuanceDate = DateTime.UtcNow.AddMonths(-3),
            IssuanceType = UniformIssuanceType.PeriodicaProgramada,
            DeliveryYard = "Patio Central Monterrey",
            Status = UniformOrderStatus.Entregado,
            TotalPieces = 5,
            TotalValue = 3170.00m,
            EmployeeSignatureAcuse = "ACUSE-F53-A01-SIGNED",
            DeliveredByUserId = "ALMACEN_MONTERREY",
            Remarks = "Dotación semestral correspondiente a ciclo regular."
        };

        f53Order1.Items.Add(new UniformIssuanceItem
        {
            CompanyId = 1,
            UniformPpeItemId = 1,
            ItemCode = "UNI-CAM-01",
            ItemName = "Camisola de Mezclilla Industrial Manga Larga",
            Category = UniformItemCategory.Camisa,
            StandardNorm = "NOM-017-STPS-2008",
            Size = "G",
            Quantity = 2,
            UnitCost = 450.00m,
            TotalCost = 900.00m,
            LifecycleExpiryDate = DateTime.UtcNow.AddMonths(3),
            Status = UniformItemStatus.Entregado
        });

        f53Order1.Items.Add(new UniformIssuanceItem
        {
            CompanyId = 1,
            UniformPpeItemId = 2,
            ItemCode = "UNI-PAN-01",
            ItemName = "Pantalón de Trabajo Reforzado Cargo Diésel",
            Category = UniformItemCategory.Pantalon,
            StandardNorm = "NOM-017-STPS-2008",
            Size = "34",
            Quantity = 2,
            UnitCost = 520.00m,
            TotalCost = 1040.00m,
            LifecycleExpiryDate = DateTime.UtcNow.AddMonths(3),
            Status = UniformItemStatus.Entregado
        });

        f53Order1.Items.Add(new UniformIssuanceItem
        {
            CompanyId = 1,
            UniformPpeItemId = 3,
            ItemCode = "EPP-BOT-01",
            ItemName = "Botas de Seguridad con Casquillo Dieléctrico NOM-113",
            Category = UniformItemCategory.Calzado,
            StandardNorm = "NOM-113-STPS-2009",
            Size = "27.5",
            Quantity = 1,
            UnitCost = 1250.00m,
            TotalCost = 1250.00m,
            LifecycleExpiryDate = DateTime.UtcNow.AddMonths(9),
            Status = UniformItemStatus.Entregado
        });

        var f53Return1 = new UniformReturnRecord
        {
            CompanyId = 1,
            Folio = "DEV-2026-0001",
            EmployeeId = 104,
            EmployeeNumber = "EMP-0104",
            EmployeeName = "Fernando Garza Treviño",
            ReturnDate = DateTime.UtcNow.AddDays(-10),
            Reason = UniformReturnReason.BajaLaboralFiniquito,
            TotalItemsExpected = 4,
            TotalItemsReturned = 2,
            TotalItemsMissingOrDamaged = 2,
            PenaltyDeductionAmount = 450.00m, 
            IsPayrollDeductionAuthorized = true,
            InspectorUserId = "INSPECTOR_PATIO_MTY",
            SecurityDisposition = UniformSecurityDisposition.DestruccionInsignias,
            Remarks = "Baja voluntaria. Faltaron 2 camisas con logos de la empresa; se aplicó descuento del 50% al finiquito."
        };

        _context.UniformPpeItems.AddRange(f53Item1, f53Item2, f53Item3, f53Item4, f53Item5, f53Item6, f53Item7);
        _context.EmployeeUniformProfiles.AddRange(f53Profile1, f53Profile2);
        _context.UniformIssuanceOrders.Add(f53Order1);
        _context.UniformReturnRecords.Add(f53Return1);
    }
}
