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
    private async Task SeedDemoPart62Async(CancellationToken cancellationToken)
    {

        if (!_context.ExpenseConceptCatalogs.Any())
        {
            var conc1 = new ExpenseConceptCatalog { CompanyId = 1, Code = "BASC-01", Name = "Pesaje en Báscula Federal SCT", Category = "Bascula", RequiresProofFile = true, DefaultMaxLimit = 250m, IsActive = true };
            var conc2 = new ExpenseConceptCatalog { CompanyId = 1, Code = "PENS-01", Name = "Pensión y Pernocta Segura en Ruta", Category = "Pension", RequiresProofFile = true, DefaultMaxLimit = 600m, IsActive = true };
            var conc3 = new ExpenseConceptCatalog { CompanyId = 1, Code = "LAV-01", Name = "Sanitizado y Lavado Grado Alimenticio Termo", Category = "Lavado", RequiresProofFile = true, DefaultMaxLimit = 1200m, IsActive = true };
            var conc4 = new ExpenseConceptCatalog { CompanyId = 1, Code = "LLAN-01", Name = "Parchado de Emergencia en Vulcanizadora", Category = "ReparacionMenor", RequiresProofFile = false, DefaultMaxLimit = 800m, IsActive = true };
            var conc5 = new ExpenseConceptCatalog { CompanyId = 1, Code = "MAN-01", Name = "Maniobras Especiales de Descarga con Cuadrilla", Category = "Maniobras", RequiresProofFile = true, DefaultMaxLimit = 3500m, IsActive = true };

            var conc6 = new ExpenseConceptCatalog { CompanyId = 2, Code = "BASC-01", Name = "Pesaje en Báscula Federal SCT", Category = "Bascula", RequiresProofFile = true, DefaultMaxLimit = 300m, IsActive = true };
            var conc7 = new ExpenseConceptCatalog { CompanyId = 2, Code = "MAN-01", Name = "Maniobras Especiales de Descarga con Cuadrilla", Category = "Maniobras", RequiresProofFile = true, DefaultMaxLimit = 4000m, IsActive = true };

            _context.ExpenseConceptCatalogs.AddRange(conc1, conc2, conc3, conc4, conc5, conc6, conc7);

            var exp1 = new ExtraordinaryExpense
            {
                CompanyId = 1,
                Folio = "GEX-2026-00001",
                ConceptId = 1,
                ConceptName = "Pesaje en Báscula Federal SCT",
                DriverEmployeeId = 1,
                DriverFullName = "Juan Manuel Pérez Delgado",
                TractorUnitCode = "TR-101",
                TripFolio = "VIAJE-2026-00101",
                Amount = 220.00m,
                ExpenseDateUtc = DateTime.UtcNow.AddDays(-2),
                Notes = "Pesaje obligatorio en báscula SCT San Luis Potosí.",
                ExpenseType = 1,
                Status = ExtraordinaryExpenseStatus.Autorizado,
                AuthorizedBy = "SISTEMA_AUTO_APROBACION",
                AuthorizedAtUtc = DateTime.UtcNow.AddDays(-2),
                DigitalSignatureSha256 = "c8f12a34b56c78d90ef1234567890abcdef1234567890abcdef1234567890abc",
                ProofTicketReference = "TCK-SCT-88910"
            };

            var exp2 = new ExtraordinaryExpense
            {
                CompanyId = 1,
                Folio = "GEX-2026-00002",
                ConceptId = 2,
                ConceptName = "Pensión y Pernocta Segura en Ruta",
                DriverEmployeeId = 2,
                DriverFullName = "Pedro Alvarado Jiménez",
                TractorUnitCode = "TR-202",
                TripFolio = "VIAJE-2026-00102",
                Amount = 550.00m,
                ExpenseDateUtc = DateTime.UtcNow.AddDays(-1),
                Notes = "Pensión nocturna con vigilancia en Tepotzotlán Estado de México.",
                ExpenseType = 1,
                Status = ExtraordinaryExpenseStatus.PendienteAutorizar,
                ProofTicketReference = "PEN-TEPO-4412"
            };

            var exp3 = new ExtraordinaryExpense
            {
                CompanyId = 1,
                Folio = "GEX-2026-00003",
                ConceptId = 5,
                ConceptName = "Maniobras Especiales de Descarga con Cuadrilla",
                DriverEmployeeId = 1,
                DriverFullName = "Juan Manuel Pérez Delgado",
                TractorUnitCode = "TR-101",
                TripFolio = "VIAJE-2026-00101",
                Amount = 2800.00m,
                ExpenseDateUtc = DateTime.UtcNow.AddDays(-1),
                Notes = "Descarga de tarimas pesadas en CEDIS Guadalajara por demora de andén.",
                ExpenseType = 1,
                Status = ExtraordinaryExpenseStatus.Autorizado,
                AuthorizedBy = "SUPERVISOR_OPERACIONES",
                AuthorizedAtUtc = DateTime.UtcNow.AddHours(-12),
                DigitalSignatureSha256 = "d9e23f45a67b89c01de234567890abcdef1234567890abcdef1234567890def",
                ProofTicketReference = "REC-CUAD-99120"
            };

            _context.ExtraordinaryExpenses.AddRange(exp1, exp2, exp3);

            var vmn1 = new ManeuverVoucher
            {
                CompanyId = 1,
                Folio = "VMN-2026-00001",
                VendorId = 101,
                VendorName = "Maniobras y Logística del Centro S.A. de C.V.",
                RelatedToTrip = true,
                TripAssignmentOrderId = 1,
                TripFolio = "VIAJE-2026-00101",
                TractorUnitId = 1,
                TractorUnitCode = "TR-101",
                DriverEmployeeId = 1,
                DriverFullName = "Juan Manuel Pérez Delgado",
                VoucherDateUtc = DateTime.UtcNow.AddDays(-2),
                Amount = 3200.00m,
                Status = ExtraordinaryManeuverVoucherStatus.ConciliadoCXP,
                AuthorizedBy = "JEFE_TRAFICO",
                AuthorizedAtUtc = DateTime.UtcNow.AddDays(-2),
                Comments = "Maniobra autorizada para desestiba de carga en patio.",
                BaseLocationCode = "GDL",
                DigitalSignatureSha256 = "b7a65c43d21e09f87ba6543210fedcba9876543210fedcba9876543210fedcb"
            };

            var vmn2 = new ManeuverVoucher
            {
                CompanyId = 1,
                Folio = "VMN-2026-00002",
                VendorId = 102,
                VendorName = "Cuadrillas y Servicios del Bajío S. de R.L.",
                RelatedToTrip = true,
                TripAssignmentOrderId = 2,
                TripFolio = "VIAJE-2026-00102",
                TractorUnitId = 2,
                TractorUnitCode = "TR-202",
                DriverEmployeeId = 2,
                DriverFullName = "Pedro Alvarado Jiménez",
                VoucherDateUtc = DateTime.UtcNow.AddDays(-1),
                Amount = 1850.00m,
                Status = ExtraordinaryManeuverVoucherStatus.AutorizadoOperaciones,
                AuthorizedBy = "JEFE_TRAFICO",
                AuthorizedAtUtc = DateTime.UtcNow.AddHours(-18),
                Comments = "Apoyo con montacargas para carga voluminosa.",
                BaseLocationCode = "SLP",
                DigitalSignatureSha256 = "a1b2c3d4e5f678901234567890abcdef1234567890abcdef1234567890abcdef"
            };

            _context.ManeuverVouchers.AddRange(vmn1, vmn2);

            var manRec1 = new ManeuverInvoiceReconciliation
            {
                CompanyId = 1,
                VendorInvoiceId = 8801,
                InvoiceFolio = "FAC-MAN-9901",
                InvoiceFiscalUuid = "44AA88BB-22CC-44DD-99EE-112233445566",
                VendorId = 101,
                VendorName = "Maniobras y Logística del Centro S.A. de C.V.",
                ManeuverVoucherId = 1,
                ManeuverVoucherFolio = "VMN-2026-00001",
                InvoiceTotalAmount = 3200.00m,
                VoucherAmount = 3200.00m,
                ReconciledAmount = 3200.00m,
                VarianceAmount = 0.00m,
                ReconciliationDateUtc = DateTime.UtcNow.AddDays(-1),
                Status = ManeuverReconciliationStatus.ConciliadoConFactura,
                ReconciledByUser = "AUDITOR_CXP",
                Notes = "Conciliación conforme y validada contra UUID fiscal.",
                ReconciliationHashSha256 = "fa9876543210abcdef1234567890abcdef1234567890abcdef1234567890abcd"
            };

            _context.ManeuverInvoiceReconciliations.Add(manRec1);
        }
    }
}
