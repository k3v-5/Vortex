using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.PayrollExecution.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class PayrollExecutionService
{
    public async Task<Result<IReadOnlyList<PayrollReceiptSummaryDto>>> GetReceiptsAsync(int companyId, int? periodId = null, string? status = null, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollReceiptSummaryDto>>.Failure("El identificador de empresa debe ser mayor a cero.");

        var query = _context.PayrollReceipts
            .AsNoTracking()
            .Include(r => r.PayrollPeriod)
            .Include(r => r.Stamp)
            .Where(r => r.CompanyId == companyId);

        if (periodId.HasValue)
        {
            query = query.Where(r => r.PayrollPeriodId == periodId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(r => r.Status == status);
        }

        var list = await query
            .OrderByDescending(r => r.ReceiptDate)
            .Select(r => new PayrollReceiptSummaryDto(
                r.Id,
                r.CompanyId,
                r.PayrollPeriodId,
                r.PayrollPeriod != null ? r.PayrollPeriod.Code : string.Empty,
                r.EmployeeId,
                r.EmployeeNumber,
                r.EmployeeName,
                r.JobTitle,
                r.Department,
                r.Folio,
                r.DaysWorked,
                r.TotalPerceptions,
                r.TotalDeductions,
                r.NetPay,
                r.Status,
                r.Stamp != null ? r.Stamp.Uuid : null,
                r.Stamp != null ? r.Stamp.StampedAtUtc : null
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollReceiptSummaryDto>>.Success(list);
    }

    public async Task<Result<PayrollReceiptDetailsDto>> GetReceiptByIdAsync(int id, CancellationToken ct = default)
    {
        var receipt = await _context.PayrollReceipts
            .AsNoTracking()
            .Include(r => r.PayrollPeriod)
            .Include(r => r.Items)
            .Include(r => r.Stamp)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

        if (receipt == null)
            return Result<PayrollReceiptDetailsDto>.Failure($"No se encontró el recibo de nómina con ID {id}.");

        var itemsDto = receipt.Items.Select(i => new PayrollReceiptItemDto(
            i.Id,
            i.PayrollReceiptId,
            i.ItemType,
            i.ConceptCode,
            i.SatCode,
            i.Description,
            i.Amount,
            i.TaxedAmount,
            i.ExemptAmount
        )).ToList();

        PayrollReceiptStampDto? stampDto = null;
        if (receipt.Stamp != null)
        {
            stampDto = new PayrollReceiptStampDto(
                receipt.Stamp.Id,
                receipt.Stamp.PayrollReceiptId,
                receipt.Stamp.Uuid,
                receipt.Stamp.StampedAtUtc,
                receipt.Stamp.PacRfc,
                receipt.Stamp.EmisorRfc,
                receipt.Stamp.ReceptorRfc,
                receipt.Stamp.SatCertificateNumber,
                receipt.Stamp.Status
            );
        }

        var dto = new PayrollReceiptDetailsDto(
            receipt.Id,
            receipt.CompanyId,
            receipt.PayrollPeriodId,
            receipt.PayrollPeriod?.Code ?? string.Empty,
            receipt.EmployeeId,
            receipt.EmployeeNumber,
            receipt.EmployeeName,
            receipt.JobTitle,
            receipt.Department,
            receipt.Rfc,
            receipt.Curp,
            receipt.Nss,
            receipt.Folio,
            receipt.ReceiptDate,
            receipt.DaysWorked,
            receipt.DailySalary,
            receipt.IntegratedDailySalary,
            receipt.TotalPerceptions,
            receipt.TotalDeductions,
            receipt.NetPay,
            receipt.Status,
            itemsDto,
            stampDto
        );

        return Result<PayrollReceiptDetailsDto>.Success(dto);
    }

    public async Task<Result<int>> CalculateReceiptAsync(CalculatePayrollReceiptRequest request, string currentUser, CancellationToken ct = default)
    {
        var val = await _receiptValidator.ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var period = await _context.PayrollPeriods.FirstOrDefaultAsync(p => p.Id == request.PayrollPeriodId, ct);
        if (period == null)
            return Result<int>.Failure($"No se encontró el periodo de nómina con ID {request.PayrollPeriodId}.");

        var employee = await _context.Employees
            .Include(e => e.Employment)
            .Include(e => e.SocialSecurity)
            .FirstOrDefaultAsync(e => e.Id == request.EmployeeId, ct);

        string empNum = employee?.EmployeeNumber ?? $"EMP-{request.EmployeeId:D4}";
        string empName = employee != null ? $"{employee.FirstName} {employee.LastName}" : $"Operador #{request.EmployeeId}";
        string jobTitle = employee?.Employment?.Position ?? "Operador Tractocamión Quinta Rueda";
        string department = employee?.Employment?.Department ?? "Operaciones de Tráfico";
        string rfc = employee?.Rfc ?? "OPTR850312HN8";
        string curp = employee?.Curp ?? "OPTR850312HNLPR01";
        string nss = employee?.SocialSecurity?.Nss ?? "12984578901";
        decimal dailySalary = employee?.Employment?.DailySalary ?? 380.00m;
        decimal integratedSdi = employee?.SocialSecurity?.Sdi ?? 400.00m;

        var policy = _policyProvider.GetPolicy<IPayrollExecutionPolicy>(request.CompanyId);

        var earnings = policy.CalculateDriverEarnings(
            dailySalary * request.DaysWorked,
            request.KilometersTraveled,
            request.CompletedTrips,
            request.SafetyInspectionPassed
        );

        var items = new List<PayrollReceiptItem>();

        items.Add(new PayrollReceiptItem
        {
            CompanyId = request.CompanyId,
            ItemType = "PERCEPCION",
            ConceptCode = "P001",
            SatCode = "001",
            Description = "Sueldo Base Garantizado",
            Amount = earnings.BasePay,
            TaxedAmount = earnings.BasePay,
            ExemptAmount = 0m,
            CreatedBy = currentUser
        });

        if (earnings.KilometerPay > 0)
        {
            items.Add(new PayrollReceiptItem
            {
                CompanyId = request.CompanyId,
                ItemType = "PERCEPCION",
                ConceptCode = "P049",
                SatCode = "049",
                Description = $"Compensación por Distancia ({request.KilometersTraveled:N0} Km)",
                Amount = earnings.KilometerPay,
                TaxedAmount = earnings.KilometerPay,
                ExemptAmount = 0m,
                CreatedBy = currentUser
            });
        }

        if (earnings.TripBonus > 0)
        {
            items.Add(new PayrollReceiptItem
            {
                CompanyId = request.CompanyId,
                ItemType = "PERCEPCION",
                ConceptCode = "P038",
                SatCode = "038",
                Description = $"Bono por Viajes/Cruces Completados ({request.CompletedTrips})",
                Amount = earnings.TripBonus,
                TaxedAmount = earnings.TripBonus,
                ExemptAmount = 0m,
                CreatedBy = currentUser
            });
        }

        if (earnings.SafetyBonus > 0)
        {
            items.Add(new PayrollReceiptItem
            {
                CompanyId = request.CompanyId,
                ItemType = "PERCEPCION",
                ConceptCode = "P028",
                SatCode = "028",
                Description = "Bono de Excelencia y Seguridad Vial",
                Amount = earnings.SafetyBonus,
                TaxedAmount = earnings.SafetyBonus,
                ExemptAmount = 0m,
                CreatedBy = currentUser
            });
        }

        var statutory = policy.CalculateStatutoryDeductions(earnings.GrossTotal, integratedSdi);

        items.Add(new PayrollReceiptItem
        {
            CompanyId = request.CompanyId,
            ItemType = "DEDUCCION",
            ConceptCode = "D001",
            SatCode = "001",
            Description = "Retención ISR Art. 96 LISR",
            Amount = statutory.IsrWithholding,
            TaxedAmount = 0m,
            ExemptAmount = 0m,
            CreatedBy = currentUser
        });

        items.Add(new PayrollReceiptItem
        {
            CompanyId = request.CompanyId,
            ItemType = "DEDUCCION",
            ConceptCode = "D002",
            SatCode = "002",
            Description = "Cuota Obrera IMSS",
            Amount = statutory.ImssWorkerContribution,
            TaxedAmount = 0m,
            ExemptAmount = 0m,
            CreatedBy = currentUser
        });

        decimal totalLoanDeduction = 0m;
        if (request.RequestedLoanDeduction > 0)
        {
            var netBeforeLoans = earnings.GrossTotal - statutory.TotalStatutoryDeductions;
            var loanValidation = policy.ValidateLoanDeduction(netBeforeLoans, request.RequestedLoanDeduction);
            totalLoanDeduction = loanValidation.AdjustedDeduction;

            items.Add(new PayrollReceiptItem
            {
                CompanyId = request.CompanyId,
                ItemType = "DEDUCCION",
                ConceptCode = "D004",
                SatCode = "004",
                Description = "Amortización de Préstamo / Caja de Ahorro",
                Amount = totalLoanDeduction,
                TaxedAmount = 0m,
                ExemptAmount = 0m,
                CreatedBy = currentUser
            });
        }

        var totalPerceptions = items.Where(i => i.ItemType == "PERCEPCION").Sum(i => i.Amount);
        var totalDeductions = items.Where(i => i.ItemType == "DEDUCCION").Sum(i => i.Amount);
        var netPay = totalPerceptions - totalDeductions;

        var receiptCount = await _context.PayrollReceipts.CountAsync(r => r.PayrollPeriodId == period.Id, ct);
        var folio = $"NOM-{period.Code}-{empNum}-{receiptCount + 1:D2}";

        var receipt = new PayrollReceipt
        {
            CompanyId = request.CompanyId,
            PayrollPeriodId = period.Id,
            EmployeeId = request.EmployeeId,
            EmployeeNumber = empNum,
            EmployeeName = empName,
            JobTitle = jobTitle,
            Department = department,
            Rfc = rfc,
            Curp = curp,
            Nss = nss,
            Series = "NOM",
            Folio = folio,
            ReceiptDate = DateTime.UtcNow,
            DaysWorked = request.DaysWorked,
            DailySalary = dailySalary,
            IntegratedDailySalary = integratedSdi,
            TotalPerceptions = totalPerceptions,
            TotalDeductions = totalDeductions,
            NetPay = netPay,
            Status = "CALCULADO",
            CreatedBy = currentUser,
            CreatedAtUtc = DateTime.UtcNow,
            Items = items
        };

        _context.PayrollReceipts.Add(receipt);

        period.TotalEmployees = await _context.PayrollReceipts.CountAsync(r => r.PayrollPeriodId == period.Id, ct) + 1;
        period.TotalGrossPay += totalPerceptions;
        period.TotalDeductions += totalDeductions;
        period.TotalNetPay += netPay;
        period.Status = "EN_CALCULO";

        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(receipt.Id);
    }
}
