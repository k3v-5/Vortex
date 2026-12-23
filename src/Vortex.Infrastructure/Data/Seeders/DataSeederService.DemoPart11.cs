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
    private async Task SeedDemoPart11Async(CancellationToken cancellationToken)
    {
var p1 = new PayrollPeriod
        {
            Id = 1,
            CompanyId = 1,
            Code = "SEM-2026-41",
            PeriodType = "SEMANAL",
            FiscalYear = 2026,
            PeriodNumber = 41,
            StartDate = DateTime.UtcNow.AddDays(-10).Date,
            EndDate = DateTime.UtcNow.AddDays(-4).Date,
            PaymentDate = DateTime.UtcNow.AddDays(-4).Date,
            Status = "CERRADO",
            TotalEmployees = 1,
            TotalGrossPay = 9870.00m,
            TotalDeductions = 1530.00m,
            TotalNetPay = 8340.00m,
            CreatedBy = "NOMINA_ADMIN"
        };

        var p2 = new PayrollPeriod
        {
            Id = 2,
            CompanyId = 2,
            Code = "SEM-2026-41",
            PeriodType = "SEMANAL",
            FiscalYear = 2026,
            PeriodNumber = 41,
            StartDate = DateTime.UtcNow.AddDays(-10).Date,
            EndDate = DateTime.UtcNow.AddDays(-4).Date,
            PaymentDate = DateTime.UtcNow.AddDays(-4).Date,
            Status = "CERRADO",
            TotalEmployees = 1,
            TotalGrossPay = 10900.00m,
            TotalDeductions = 1860.00m,
            TotalNetPay = 9040.00m,
            CreatedBy = "NOMINA_ADMIN"
        };

        var p3 = new PayrollPeriod
        {
            Id = 3,
            CompanyId = 1,
            Code = "SEM-2026-42",
            PeriodType = "SEMANAL",
            FiscalYear = 2026,
            PeriodNumber = 42,
            StartDate = DateTime.UtcNow.AddDays(-3).Date,
            EndDate = DateTime.UtcNow.AddDays(3).Date,
            PaymentDate = DateTime.UtcNow.AddDays(3).Date,
            Status = "EN_CALCULO",
            TotalEmployees = 0,
            TotalGrossPay = 0m,
            TotalDeductions = 0m,
            TotalNetPay = 0m,
            CreatedBy = "NOMINA_ADMIN"
        };

        var r1 = new PayrollReceipt
        {
            Id = 1,
            CompanyId = 1,
            PayrollPeriodId = 1,
            EmployeeId = 1,
            EmployeeNumber = "EMP-0101",
            EmployeeName = "Juan Carlos Pérez Morales",
            JobTitle = "Operador Foráneo Quinta Rueda",
            Department = "Tráfico Nacional",
            Rfc = "PEMJ820415HN8",
            Curp = "PEMJ820415HNLRRN02",
            Nss = "12984578901",
            Series = "NOM",
            Folio = "NOM-SEM-2026-41-EMP-0101-01",
            ReceiptDate = DateTime.UtcNow.AddDays(-4),
            DaysWorked = 7m,
            DailySalary = 420.00m,
            IntegratedDailySalary = 445.00m,
            TotalPerceptions = 9870.00m,
            TotalDeductions = 1530.00m,
            NetPay = 8340.00m,
            Status = "TIMBRADO",
            CreatedBy = "NOMINA_ADMIN",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-4)
        };

        var r1Item1 = new PayrollReceiptItem
        {
            Id = 1,
            CompanyId = 1,
            PayrollReceiptId = 1,
            ItemType = "PERCEPCION",
            ConceptCode = "P001",
            SatCode = "001",
            Description = "Sueldo Base Garantizado",
            Amount = 2500.00m,
            TaxedAmount = 2500.00m,
            ExemptAmount = 0m
        };

        var r1Item2 = new PayrollReceiptItem
        {
            Id = 2,
            CompanyId = 1,
            PayrollReceiptId = 1,
            ItemType = "PERCEPCION",
            ConceptCode = "P049",
            SatCode = "049",
            Description = "Compensación por Distancia (2,400 Km)",
            Amount = 3960.00m,
            TaxedAmount = 3960.00m,
            ExemptAmount = 0m
        };

        var r1Item3 = new PayrollReceiptItem
        {
            Id = 3,
            CompanyId = 1,
            PayrollReceiptId = 1,
            ItemType = "PERCEPCION",
            ConceptCode = "P038",
            SatCode = "038",
            Description = "Bono por Viajes a Tiempo (4 viajes)",
            Amount = 2000.00m,
            TaxedAmount = 2000.00m,
            ExemptAmount = 0m
        };

        var r1Item4 = new PayrollReceiptItem
        {
            Id = 4,
            CompanyId = 1,
            PayrollReceiptId = 1,
            ItemType = "PERCEPCION",
            ConceptCode = "P028",
            SatCode = "028",
            Description = "Bono de Seguridad y Físico-Mecánica",
            Amount = 300.00m,
            TaxedAmount = 300.00m,
            ExemptAmount = 0m
        };

        var r1Item5 = new PayrollReceiptItem
        {
            Id = 5,
            CompanyId = 1,
            PayrollReceiptId = 1,
            ItemType = "DEDUCCION",
            ConceptCode = "D001",
            SatCode = "001",
            Description = "Retención ISR Art. 96 LISR",
            Amount = 956.00m,
            TaxedAmount = 0m,
            ExemptAmount = 0m
        };

        var r1Item6 = new PayrollReceiptItem
        {
            Id = 6,
            CompanyId = 1,
            PayrollReceiptId = 1,
            ItemType = "DEDUCCION",
            ConceptCode = "D002",
            SatCode = "002",
            Description = "Cuota Obrera IMSS",
            Amount = 74.00m,
            TaxedAmount = 0m,
            ExemptAmount = 0m
        };

        var r1Item7 = new PayrollReceiptItem
        {
            Id = 7,
            CompanyId = 1,
            PayrollReceiptId = 1,
            ItemType = "DEDUCCION",
            ConceptCode = "D004",
            SatCode = "004",
            Description = "Amortización de Préstamo Personal",
            Amount = 500.00m,
            TaxedAmount = 0m,
            ExemptAmount = 0m
        };

        var s1 = new PayrollReceiptStamp
        {
            Id = 1,
            CompanyId = 1,
            PayrollReceiptId = 1,
            Uuid = "E5C23041-3F4A-4A7B-9E39-9A0B879C0011",
            StampedAtUtc = DateTime.UtcNow.AddDays(-4),
            PacRfc = "PAC090219SAT",
            EmisorRfc = "TNO980115XX1",
            ReceptorRfc = "PEMJ820415HN8",
            SatCertificateNumber = "30001000000500003416",
            DigitalSealSat = "SELLO_SAT_DEMO_HASH_1",
            DigitalSealEmisor = "SELLO_EMISOR_DEMO_HASH_1",
            OriginalChain = "||1.2|E5C23041-3F4A-4A7B-9E39-9A0B879C0011|2026-10-10T12:00:00|PAC090219SAT|9870.00|1530.00|8340.00||",
            Status = "VIGENTE"
        };
        _context.PayrollReceipts.Add(r1);
        _context.PayrollReceiptItems.AddRange(r1Item1, r1Item2, r1Item3, r1Item4, r1Item5, r1Item6, r1Item7);
        _context.PayrollPeriods.AddRange(p1, p2, p3);
        _context.PayrollReceiptStamps.Add(s1);
    }
}
