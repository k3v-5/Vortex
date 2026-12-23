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
    public async Task<Result<bool>> AuthorizeReceiptAsync(AuthorizePayrollReceiptRequest request, CancellationToken ct = default)
    {
        var receipt = await _context.PayrollReceipts.FirstOrDefaultAsync(r => r.Id == request.Id, ct);
        if (receipt == null)
            return Result<bool>.Failure($"No se encontró el recibo de nómina con ID {request.Id}.");

        if (receipt.Status != "CALCULADO")
            return Result<bool>.Failure($"El recibo con folio '{receipt.Folio}' no puede autorizarse desde el estado '{receipt.Status}'.");

        receipt.Status = "AUTORIZADO";
        receipt.AuthorizedBy = request.AuthorizedBy;
        receipt.AuthorizedAtUtc = DateTime.UtcNow;
        receipt.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<PayrollReceiptStampDto>> StampReceiptAsync(int id, string currentUser, CancellationToken ct = default)
    {
        var receipt = await _context.PayrollReceipts
            .Include(r => r.Items)
            .Include(r => r.Stamp)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

        if (receipt == null)
            return Result<PayrollReceiptStampDto>.Failure($"No se encontró el recibo de nómina con ID {id}.");

        if (receipt.Status == "TIMBRADO")
            return Result<PayrollReceiptStampDto>.Failure($"El recibo '{receipt.Folio}' ya se encuentra timbrado ante el SAT.");

        var policy = _policyProvider.GetPolicy<IPayrollExecutionPolicy>(receipt.CompanyId);
        var eval = policy.EvaluateReceiptForStamping(receipt);

        if (!eval.CanBeStamped)
            return Result<PayrollReceiptStampDto>.Failure($"No es posible timbrar el recibo: {string.Join("; ", eval.ValidationErrors)}");

        var uuid = Guid.NewGuid().ToString().ToUpper();
        var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == receipt.CompanyId, ct);
        var emisorRfc = company?.Rfc ?? "TNO980115XX1";

        var stamp = new PayrollReceiptStamp
        {
            CompanyId = receipt.CompanyId,
            PayrollReceiptId = receipt.Id,
            Uuid = uuid,
            StampedAtUtc = DateTime.UtcNow,
            PacRfc = "PAC090219SAT",
            EmisorRfc = emisorRfc,
            ReceptorRfc = receipt.Rfc,
            DigitalSealSat = $"SELLO_SAT_{uuid[..8]}_SECURE_HASH",
            DigitalSealEmisor = $"SELLO_EMISOR_{receipt.Folio}_HASH",
            OriginalChain = $"||1.2|{uuid}|{DateTime.UtcNow:s}|PAC090219SAT|{receipt.TotalPerceptions:F2}|{receipt.TotalDeductions:F2}|{receipt.NetPay:F2}||",
            SatCertificateNumber = "30001000000500003416",
            Status = "VIGENTE",
            CreatedBy = currentUser,
            CreatedAtUtc = DateTime.UtcNow
        };

        receipt.Status = "TIMBRADO";
        receipt.Stamp = stamp;
        receipt.UpdatedAtUtc = DateTime.UtcNow;
        receipt.UpdatedBy = currentUser;

        _context.PayrollReceiptStamps.Add(stamp);
        await _context.SaveChangesAsync(ct);

        var stampDto = new PayrollReceiptStampDto(
            stamp.Id,
            stamp.PayrollReceiptId,
            stamp.Uuid,
            stamp.StampedAtUtc,
            stamp.PacRfc,
            stamp.EmisorRfc,
            stamp.ReceptorRfc,
            stamp.SatCertificateNumber,
            stamp.Status
        );

        return Result<PayrollReceiptStampDto>.Success(stampDto);
    }

    public async Task<Result<IReadOnlyList<EmployeeLoanSummaryDto>>> GetLoansAsync(int companyId, int? employeeId = null, string? status = null, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<EmployeeLoanSummaryDto>>.Failure("El identificador de empresa debe ser mayor a cero.");

        var query = _context.EmployeeLoans
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId);

        if (employeeId.HasValue)
        {
            query = query.Where(l => l.EmployeeId == employeeId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(l => l.Status == status);
        }

        var list = await query
            .OrderByDescending(l => l.RequestDate)
            .Select(l => new EmployeeLoanSummaryDto(
                l.Id,
                l.CompanyId,
                l.EmployeeId,
                l.EmployeeNumber,
                l.EmployeeName,
                l.Folio,
                l.LoanType,
                l.RequestDate,
                l.PrincipalAmount,
                l.InstallmentAmount,
                l.TotalRepaid,
                l.RemainingBalance,
                l.Status
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<EmployeeLoanSummaryDto>>.Success(list);
    }

    public async Task<Result<int>> CreateLoanAsync(CreateEmployeeLoanRequest request, string currentUser, CancellationToken ct = default)
    {
        var val = await _loanValidator.ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var installmentAmount = Math.Round(request.PrincipalAmount / request.TotalInstallments, 2, MidpointRounding.AwayFromZero);
        var loanCount = await _context.EmployeeLoans.CountAsync(l => l.CompanyId == request.CompanyId, ct);
        var folio = $"PRE-{DateTime.UtcNow:yyyyMMdd}-{request.EmployeeId:D3}-{loanCount + 1:D2}";

        var loan = new EmployeeLoan
        {
            CompanyId = request.CompanyId,
            EmployeeId = request.EmployeeId,
            EmployeeNumber = request.EmployeeNumber,
            EmployeeName = request.EmployeeName,
            Folio = folio,
            LoanType = request.LoanType.ToUpperInvariant(),
            RequestDate = DateTime.UtcNow,
            PrincipalAmount = request.PrincipalAmount,
            InterestRate = 0m,
            TotalInstallments = request.TotalInstallments,
            InstallmentAmount = installmentAmount,
            TotalRepaid = 0m,
            RemainingBalance = request.PrincipalAmount,
            Status = "ACTIVO",
            AuthorizedBy = request.AuthorizedBy,
            AuthorizedAtUtc = DateTime.UtcNow,
            CreatedBy = currentUser,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.EmployeeLoans.Add(loan);
        await _context.SaveChangesAsync(ct);

        return Result<int>.Success(loan.Id);
    }
}
