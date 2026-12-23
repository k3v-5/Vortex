using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EmployeePersonalLoanService
{
    public async Task<Result<List<PersonalLoanSettlementDto>>> GetSettlementsAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var items = await _dbContext.PersonalLoanSettlements
                .Where(s => s.CompanyId == companyId)
                .OrderByDescending(s => s.SettlementDateUtc)
                .Select(s => new PersonalLoanSettlementDto(
                    s.Id,
                    s.CompanyId,
                    s.Folio,
                    s.EmployeePersonalLoanId,
                    s.EmployeeId,
                    s.EmployeeFullName,
                    s.SettlementDateUtc,
                    s.OriginalPrincipal,
                    s.TotalInterests,
                    s.TotalRepaidPrior,
                    s.RemainingBalanceAtSettlement,
                    s.DiscountOrForgivenAmount,
                    s.FinalAmountPaid,
                    s.PaymentMethod,
                    s.BankReference,
                    s.SettlementNotes,
                    s.ReceiptSignedHash
                ))
                .ToListAsync(ct);

            return Result<List<PersonalLoanSettlementDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar finiquitos de préstamos para la empresa {CompanyId}", companyId);
            return Result<List<PersonalLoanSettlementDto>>.Failure($"Error al consultar finiquitos: {ex.Message}");
        }
    }

    public async Task<Result<PersonalLoanSettlementDto>> ProcessSettlementAsync(ExecuteLoanSettlementDto dto, CancellationToken ct = default)
    {
        try
        {
            var loan = await _dbContext.EmployeePersonalLoans.FindAsync(new object[] { dto.LoanId }, ct);
            if (loan == null)
                return Result<PersonalLoanSettlementDto>.Failure($"No se encontró el préstamo con ID {dto.LoanId}.");

            if (loan.Status == PersonalLoanStatus.Liquidado)
                return Result<PersonalLoanSettlementDto>.Failure("El préstamo ya se encuentra completamente liquidado.");

            decimal remaining = loan.OutstandingBalance;
            decimal finalPaid = Math.Max(0.0m, remaining - dto.DiscountOrForgivenAmount);

            int year = DateTime.UtcNow.Year;
            int nextNumber = await _dbContext.PersonalLoanSettlements
                .CountAsync(s => s.CompanyId == loan.CompanyId && s.SettlementDateUtc.Year == year, ct) + 1;
            string folio = $"LIQ-PREST-{year}-{nextNumber:D5}";

            string receiptHash = GenerateHash(
                $"{folio}|{loan.Folio}|{loan.EmployeeId}|{loan.OutstandingBalance}|{finalPaid}|{DateTime.UtcNow:O}|{dto.ExecutedBy}");

            var settlement = new PersonalLoanSettlement
            {
                CompanyId = loan.CompanyId,
                Folio = folio,
                EmployeePersonalLoanId = loan.Id,
                EmployeeId = loan.EmployeeId,
                EmployeeFullName = loan.EmployeeFullName,
                SettlementDateUtc = DateTime.UtcNow,
                OriginalPrincipal = loan.PrincipalAmount,
                TotalInterests = loan.TotalInterestAmount,
                TotalRepaidPrior = loan.TotalAmountRepaid,
                RemainingBalanceAtSettlement = remaining,
                DiscountOrForgivenAmount = dto.DiscountOrForgivenAmount,
                FinalAmountPaid = finalPaid,
                PaymentMethod = dto.PaymentMethod.Trim(),
                BankReference = dto.BankReference?.Trim(),
                SettlementNotes = dto.SettlementNotes?.Trim(),
                ReceiptSignedHash = receiptHash,
                CreatedBy = dto.ExecutedBy
            };

            _dbContext.PersonalLoanSettlements.Add(settlement);

            loan.TotalAmountRepaid += finalPaid + dto.DiscountOrForgivenAmount;
            loan.OutstandingBalance = 0.0m;
            loan.Status = PersonalLoanStatus.Liquidado;
            loan.UpdatedAtUtc = DateTime.UtcNow;
            loan.UpdatedBy = dto.ExecutedBy;

            var pendingInstallments = await _dbContext.PersonalLoanInstallments
                .Where(i => i.EmployeePersonalLoanId == loan.Id && i.Status == InstallmentStatus.Pendiente)
                .ToListAsync(ct);

            foreach (var inst in pendingInstallments)
            {
                inst.AmountPaid = inst.TotalInstallmentAmount;
                inst.RemainingBalance = 0.0m;
                inst.PaymentDateUtc = DateTime.UtcNow;
                inst.Status = dto.DiscountOrForgivenAmount > 0 ? InstallmentStatus.Condonado : InstallmentStatus.Pagado;
                inst.Notes = $"Liquidado en finiquito mercantil {folio}";
            }

            await _dbContext.SaveChangesAsync(ct);

            return Result<PersonalLoanSettlementDto>.Success(new PersonalLoanSettlementDto(
                settlement.Id,
                settlement.CompanyId,
                settlement.Folio,
                settlement.EmployeePersonalLoanId,
                settlement.EmployeeId,
                settlement.EmployeeFullName,
                settlement.SettlementDateUtc,
                settlement.OriginalPrincipal,
                settlement.TotalInterests,
                settlement.TotalRepaidPrior,
                settlement.RemainingBalanceAtSettlement,
                settlement.DiscountOrForgivenAmount,
                settlement.FinalAmountPaid,
                settlement.PaymentMethod,
                settlement.BankReference,
                settlement.SettlementNotes,
                settlement.ReceiptSignedHash
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al ejecutar finiquito del préstamo {LoanId}", dto.LoanId);
            return Result<PersonalLoanSettlementDto>.Failure($"Error al ejecutar finiquito: {ex.Message}");
        }
    }

    private static string GenerateHash(string input)
    {
        var bytes = Encoding.UTF8.GetBytes(input);
                return Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(bytes);
    }
}
