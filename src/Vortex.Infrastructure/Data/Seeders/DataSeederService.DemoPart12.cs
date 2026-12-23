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
    private async Task SeedDemoPart12Async(CancellationToken cancellationToken)
    {
var r2 = new PayrollReceipt
        {
            Id = 2,
            CompanyId = 2,
            PayrollPeriodId = 2,
            EmployeeId = 3,
            EmployeeNumber = "EMP-0201",
            EmployeeName = "Roberto Garza Sánchez",
            JobTitle = "Operador Binacional FAST B-1",
            Department = "Cruce Fronterizo Transfer",
            Rfc = "GASR870912TC3",
            Curp = "GASR870912HTSRNL04",
            Nss = "78912345678",
            Series = "NOM",
            Folio = "NOM-SEM-2026-41-EMP-0201-01",
            ReceiptDate = DateTime.UtcNow.AddDays(-4),
            DaysWorked = 7m,
            DailySalary = 642.85m,
            IntegratedDailySalary = 680.00m,
            TotalPerceptions = 10900.00m,
            TotalDeductions = 1860.00m,
            NetPay = 9040.00m,
            Status = "TIMBRADO",
            CreatedBy = "NOMINA_ADMIN",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-4)
        };

        var r2Item1 = new PayrollReceiptItem
        {
            Id = 8,
            CompanyId = 2,
            PayrollReceiptId = 2,
            ItemType = "PERCEPCION",
            ConceptCode = "P001",
            SatCode = "001",
            Description = "Sueldo Base Garantizado",
            Amount = 4500.00m,
            TaxedAmount = 4500.00m,
            ExemptAmount = 0m
        };

        var r2Item2 = new PayrollReceiptItem
        {
            Id = 9,
            CompanyId = 2,
            PayrollReceiptId = 2,
            ItemType = "PERCEPCION",
            ConceptCode = "P038",
            SatCode = "038",
            Description = "Bono Cruces Binacionales Transfer (6 cruces)",
            Amount = 5400.00m,
            TaxedAmount = 5400.00m,
            ExemptAmount = 0m
        };

        var r2Item3 = new PayrollReceiptItem
        {
            Id = 10,
            CompanyId = 2,
            PayrollReceiptId = 2,
            ItemType = "PERCEPCION",
            ConceptCode = "P028",
            SatCode = "028",
            Description = "Bono de Excelencia Seguridad",
            Amount = 1000.00m,
            TaxedAmount = 1000.00m,
            ExemptAmount = 0m
        };

        var r2Item4 = new PayrollReceiptItem
        {
            Id = 11,
            CompanyId = 2,
            PayrollReceiptId = 2,
            ItemType = "DEDUCCION",
            ConceptCode = "D001",
            SatCode = "001",
            Description = "Retención ISR Art. 96 LISR",
            Amount = 1580.50m,
            TaxedAmount = 0m,
            ExemptAmount = 0m
        };

        var r2Item5 = new PayrollReceiptItem
        {
            Id = 12,
            CompanyId = 2,
            PayrollReceiptId = 2,
            ItemType = "DEDUCCION",
            ConceptCode = "D002",
            SatCode = "002",
            Description = "Cuota Obrera IMSS",
            Amount = 123.50m,
            TaxedAmount = 0m,
            ExemptAmount = 0m
        };

        var r2Item6 = new PayrollReceiptItem
        {
            Id = 13,
            CompanyId = 2,
            PayrollReceiptId = 2,
            ItemType = "DEDUCCION",
            ConceptCode = "D004",
            SatCode = "004",
            Description = "Amortización de Préstamo Personal",
            Amount = 156.00m,
            TaxedAmount = 0m,
            ExemptAmount = 0m
        };

        var s2 = new PayrollReceiptStamp
        {
            Id = 2,
            CompanyId = 2,
            PayrollReceiptId = 2,
            Uuid = "7D8A1092-23BC-45DF-AA12-C83E5491B102",
            StampedAtUtc = DateTime.UtcNow.AddDays(-4),
            PacRfc = "PAC090219SAT",
            EmisorRfc = "VTX180515XYZ",
            ReceptorRfc = "GASR870912TC3",
            SatCertificateNumber = "30001000000500003416",
            DigitalSealSat = "SELLO_SAT_DEMO_HASH_2",
            DigitalSealEmisor = "SELLO_EMISOR_DEMO_HASH_2",
            OriginalChain = "||1.2|7D8A1092-23BC-45DF-AA12-C83E5491B102|2026-10-10T12:00:00|PAC090219SAT|10900.00|1860.00|9040.00||",
            Status = "VIGENTE"
        };

        var loan1 = new EmployeeLoan
        {
            Id = 1,
            CompanyId = 1,
            EmployeeId = 1,
            EmployeeNumber = "EMP-0101",
            EmployeeName = "Juan Carlos Pérez Morales",
            Folio = "PRE-20260901-001-01",
            LoanType = "PERSONAL",
            RequestDate = DateTime.UtcNow.AddMonths(-1),
            PrincipalAmount = 15000.00m,
            InterestRate = 0m,
            TotalInstallments = 30,
            InstallmentAmount = 500.00m,
            TotalRepaid = 3000.00m,
            RemainingBalance = 12000.00m,
            Status = "ACTIVO",
            AuthorizedBy = "RH_SUPERVISOR",
            AuthorizedAtUtc = DateTime.UtcNow.AddMonths(-1)
        };

        var loan2 = new EmployeeLoan
        {
            Id = 2,
            CompanyId = 2,
            EmployeeId = 3,
            EmployeeNumber = "EMP-0201",
            EmployeeName = "Roberto Garza Sánchez",
            Folio = "PRE-20260915-003-01",
            LoanType = "CAJA_AHORRO",
            RequestDate = DateTime.UtcNow.AddDays(-28),
            PrincipalAmount = 20000.00m,
            InterestRate = 0m,
            TotalInstallments = 20,
            InstallmentAmount = 1000.00m,
            TotalRepaid = 4000.00m,
            RemainingBalance = 16000.00m,
            Status = "ACTIVO",
            AuthorizedBy = "DIRECTOR_FINANZAS",
            AuthorizedAtUtc = DateTime.UtcNow.AddDays(-28)
        };

        var loan3 = new EmployeeLoan
        {
            Id = 3,
            CompanyId = 1,
            EmployeeId = 2,
            EmployeeNumber = "EMP-0102",
            EmployeeName = "Miguel Ángel Torres Ramos",
            Folio = "PRE-20261001-002-01",
            LoanType = "ANTICIPO",
            RequestDate = DateTime.UtcNow.AddDays(-14),
            PrincipalAmount = 6000.00m,
            InterestRate = 0m,
            TotalInstallments = 12,
            InstallmentAmount = 500.00m,
            TotalRepaid = 1000.00m,
            RemainingBalance = 5000.00m,
            Status = "ACTIVO",
            AuthorizedBy = "GERENCIA_OPERACIONES",
            AuthorizedAtUtc = DateTime.UtcNow.AddDays(-14)
        };

        _context.PayrollReceipts.Add(r2);
        _context.PayrollReceiptItems.AddRange(r2Item1, r2Item2, r2Item3, r2Item4, r2Item5, r2Item6);
        _context.PayrollReceiptStamps.Add(s2);
        _context.EmployeeLoans.AddRange(loan1, loan2, loan3);
    }
}
