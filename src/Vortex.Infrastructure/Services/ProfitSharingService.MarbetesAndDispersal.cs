using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Features.ProfitSharing.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ProfitSharingService
{
    public async Task<Result<List<ProfitSharingMarbeteDto>>> GetMarbetesAsync(int companyId, int fiscalYear, CancellationToken cancellationToken = default)
    {
        await EnsureInitialSeedDataAsync(companyId, fiscalYear, cancellationToken);

        var list = await _dbContext.ProfitSharingMarbetes
            .Where(m => m.CompanyId == companyId && m.FiscalYear == fiscalYear)
            .OrderByDescending(m => m.Id)
            .ToListAsync(cancellationToken);

        return Result<List<ProfitSharingMarbeteDto>>.Success(list.Select(m => new ProfitSharingMarbeteDto(
            m.Id,
            m.CompanyId,
            m.FiscalYear,
            m.MarbeteFolio,
            m.EmployeeId,
            m.EmployeeNumber,
            m.EmployeeFullName,
            m.AmountPaid,
            m.PaymentMethod,
            m.PhysicalReceiptBatchCode,
            m.BoxArchiveLocation,
            m.IsSigned,
            m.SignedAtUtc,
            m.SignedByWitness,
            m.DigitalFingerprintSha256,
            m.Notes
        )).ToList());
    }

    public async Task<Result<ProfitSharingMarbeteDto>> CreateMarbeteAsync(RegisterMarbeteCaptureRequest request, CancellationToken cancellationToken = default)
    {
        var nextFolio = (await _dbContext.ProfitSharingMarbetes
            .Where(m => m.CompanyId == request.CompanyId && m.FiscalYear == request.FiscalYear)
            .MaxAsync(m => (int?)m.Id, cancellationToken) ?? 0) + 1;

        var folioStr = $"MAR-PTU-{request.FiscalYear}-{nextFolio:D4}";

                var hash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper($"{request.CompanyId}:{request.EmployeeNumber}:{request.AmountPaid}:{DateTime.UtcNow:O}");

        var marbete = new ProfitSharingMarbeteRecord
        {
            CompanyId = request.CompanyId,
            FiscalYear = request.FiscalYear,
            MarbeteFolio = folioStr,
            EmployeeId = request.EmployeeId,
            EmployeeNumber = request.EmployeeNumber,
            EmployeeFullName = request.EmployeeFullName,
            AmountPaid = request.AmountPaid,
            PaymentMethod = request.PaymentMethod,
            PhysicalReceiptBatchCode = request.PhysicalReceiptBatchCode,
            BoxArchiveLocation = request.BoxArchiveLocation,
            IsSigned = true,
            SignedAtUtc = DateTime.UtcNow,
            SignedByWitness = request.SignedByWitness,
            DigitalFingerprintSha256 = hash,
            Notes = request.Notes,
            CreatedBy = "API_USER"
        };

        _dbContext.ProfitSharingMarbetes.Add(marbete);

        var receipt = await _dbContext.ProfitSharingReceipts
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.FiscalYear == request.FiscalYear && r.EmployeeId == request.EmployeeId, cancellationToken);
        if (receipt != null)
        {
            receipt.HasSignedPhysicalReceipt = true;
            receipt.MarbeteFolio = folioStr;
            receipt.MarbeteSignedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<ProfitSharingMarbeteDto>.Success(new ProfitSharingMarbeteDto(
            marbete.Id,
            marbete.CompanyId,
            marbete.FiscalYear,
            marbete.MarbeteFolio,
            marbete.EmployeeId,
            marbete.EmployeeNumber,
            marbete.EmployeeFullName,
            marbete.AmountPaid,
            marbete.PaymentMethod,
            marbete.PhysicalReceiptBatchCode,
            marbete.BoxArchiveLocation,
            marbete.IsSigned,
            marbete.SignedAtUtc,
            marbete.SignedByWitness,
            marbete.DigitalFingerprintSha256,
            marbete.Notes
        ));
    }

    public async Task<Result<DispersePtuTreasuryLayoutResult>> DispersePtuTreasuryLayoutAsync(DispersePtuTreasuryLayoutRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureInitialSeedDataAsync(request.CompanyId, request.FiscalYear, cancellationToken);

        var authorizedReceipts = await _dbContext.ProfitSharingReceipts
            .Where(r => r.CompanyId == request.CompanyId && r.FiscalYear == request.FiscalYear && r.Status == "AUTHORIZED")
            .ToListAsync(cancellationToken);

        if (!authorizedReceipts.Any())
            return Result<DispersePtuTreasuryLayoutResult>.Failure("No existen recibos de PTU con estatus AUTORIZADO para dispersar.");

        var policy = _policyProvider.GetPolicy<IProfitSharingPolicy>(request.CompanyId);

        var layoutFolio = $"SPEI-PTU-{request.FiscalYear}-{DateTime.UtcNow:MMddHHmm}";
        var totalAmount = authorizedReceipts.Sum(r => r.NetPtuToPay);

        var sb = new StringBuilder();
        sb.AppendLine($"H|PTU|{request.CompanyId}|{request.FiscalYear}|{layoutFolio}|{authorizedReceipts.Count}|{totalAmount:F2}|{DateTime.UtcNow:yyyyMMddHHmmss}");

        foreach (var r in authorizedReceipts)
        {
            r.Status = "DISPERSED";
            r.SubStatus = "DISPERSADO_SPEI";
            r.BankLayoutFolio = layoutFolio;
            r.DispersedAtUtc = DateTime.UtcNow;
            r.BankDispersalReference = $"PTU-{r.FolioNumber}";

            sb.AppendLine($"D|{r.EmployeeNumber}|{r.EmployeeFullName}|{r.NetPtuToPay:F2}|{r.BankDispersalReference}");
        }

        var hmacToken = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(sb.ToString());

        await _dbContext.SaveChangesAsync(cancellationToken);

        var base64Content = Convert.ToBase64String(Encoding.UTF8.GetBytes(sb.ToString()));
        var fileName = $"Layout_PTU_{request.BankCode}_{request.FiscalYear}_{layoutFolio}.txt";

        return Result<DispersePtuTreasuryLayoutResult>.Success(new DispersePtuTreasuryLayoutResult(
            layoutFolio,
            authorizedReceipts.Count,
            totalAmount,
            request.BankCode,
            base64Content,
            fileName,
            hmacToken
        ));
    }
}
