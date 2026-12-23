using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class VendorContraReceiptService
{
    public async Task<PagedResult<DisbursementPaymentBeneficiaryDto>> GetBeneficiariesAsync(
        int companyId,
        string? search = null,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var cid = ResolveCompanyId(companyId);
        var query = _dbContext.DisbursementPaymentBeneficiaries
            .Where(b => b.CompanyId == cid)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(b => b.BeneficiaryCode.ToLower().Contains(s) ||
                                     b.Rfc.ToLower().Contains(s) ||
                                     b.BusinessName.ToLower().Contains(s) ||
                                     b.BankName.ToLower().Contains(s));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(b => b.BusinessName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(b => MapToBeneficiaryDto(b))
            .ToListAsync(ct);

        return new PagedResult<DisbursementPaymentBeneficiaryDto>(items, total, pageNumber, pageSize);
    }

    public async Task<Result<DisbursementPaymentBeneficiaryDto>> CreateBeneficiaryAsync(CreateDisbursementPaymentBeneficiaryDto dto, CancellationToken ct = default)
    {
        var cid = ResolveCompanyId(dto.CompanyId);

        var exists = await _dbContext.DisbursementPaymentBeneficiaries
            .AnyAsync(b => b.CompanyId == cid && b.BeneficiaryCode == dto.BeneficiaryCode, ct);
        if (exists)
            return Result<DisbursementPaymentBeneficiaryDto>.Failure($"Ya existe un beneficiario con el código '{dto.BeneficiaryCode}'.");

        var entity = new DisbursementPaymentBeneficiary
        {
            CompanyId = cid,
            BeneficiaryCode = dto.BeneficiaryCode.ToUpperInvariant(),
            Rfc = dto.Rfc.ToUpperInvariant(),
            BusinessName = dto.BusinessName,
            ContactName = dto.ContactName ?? string.Empty,
            Email = dto.Email ?? string.Empty,
            Telephone = dto.Telephone ?? string.Empty,
            BankName = dto.BankName,
            BankClabe = dto.BankClabe,
            BankAccountNumber = dto.BankAccountNumber ?? string.Empty,
            Currency = dto.Currency ?? "MXN",
            CreditDaysDefault = dto.CreditDaysDefault > 0 ? dto.CreditDaysDefault : 30,
            CreditLimitAmount = dto.CreditLimitAmount,
            IsActive = true,
            DefaultAccountingAccountCode = dto.DefaultAccountingAccountCode ?? "201-01-001",
            Notes = dto.Notes ?? string.Empty
        };

        _dbContext.DisbursementPaymentBeneficiaries.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<DisbursementPaymentBeneficiaryDto>.Success(MapToBeneficiaryDto(entity));
    }

    public async Task<PagedResult<DiotTaxTransactionRecordDto>> GetDiotRecordsAsync(
        int companyId,
        int? year = null,
        int? month = null,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var cid = ResolveCompanyId(companyId);
        var query = _dbContext.DiotTaxTransactionRecords
            .Where(d => d.CompanyId == cid)
            .AsNoTracking();

        if (year.HasValue) query = query.Where(d => d.FiscalYear == year.Value);
        if (month.HasValue) query = query.Where(d => d.FiscalMonth == month.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(d => d.PaymentDisbursedDateUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(d => MapToDiotRecordDto(d))
            .ToListAsync(ct);

        return new PagedResult<DiotTaxTransactionRecordDto>(items, total, pageNumber, pageSize);
    }

    public async Task<Result<DiotBatchPackageDto>> GenerateDiotBatchFileAsync(GenerateDiotBatchFileDto dto, CancellationToken ct = default)
    {
        var cid = ResolveCompanyId(dto.CompanyId);

        var records = await _dbContext.DiotTaxTransactionRecords
            .Where(d => d.CompanyId == cid && d.FiscalYear == dto.FiscalYear && d.FiscalMonth == dto.FiscalMonth)
            .OrderBy(d => d.VendorRfc)
            .ToListAsync(ct);

        if (!records.Any())
            return Result<DiotBatchPackageDto>.Failure($"No se encontraron operaciones registradas para el periodo fiscal {dto.FiscalYear}-{dto.FiscalMonth:D2}.");

        var sb = new StringBuilder();
        decimal totalDisbursed = 0;
        decimal totalVat16 = 0;
        decimal totalVatRet = 0;

        foreach (var r in records)
        {
            var line = $"{r.VendorType}|{(int)r.OperationType:D2}|{r.VendorRfc}|{r.ForeignTaxIdNumber ?? ""}|{r.VendorBusinessName}|{r.CountryCode}|MEX|" +
                       $"{(long)Math.Round(r.BaseAmount16Vat)}|" +
                       $"{(long)Math.Round(r.BaseAmount8VatBorder)}|" +
                       $"0|0|" + 
                       $"0|" +   
                       $"0|" +   
                       $"0|" +   
                       $"{(long)Math.Round(r.BaseAmount0Vat)}|" +
                       $"{(long)Math.Round(r.ExemptAmount)}|" +
                       $"{(long)Math.Round(r.RetainedVatAmount)}|" +
                       $"0|";    

            sb.AppendLine(line);
            totalDisbursed += r.TotalDisbursedPaymentAmount;
            totalVat16 += r.PaidVat16Amount;
            totalVatRet += r.RetainedVatAmount;
            r.IsIncludedInOfficialDeclarationFile = true;
        }

        await _dbContext.SaveChangesAsync(ct);

        var batchFolio = $"DIOT-{cid}-{dto.FiscalYear}{dto.FiscalMonth:D2}-{DateTime.UtcNow:yyyyMMddHHmmss}";
        var fileName = $"DIOT_{dto.FiscalYear}_{dto.FiscalMonth:D2}_CIA_{cid}.txt";

        var package = new DiotBatchPackageDto(
            batchFolio,
            dto.FiscalYear,
            dto.FiscalMonth,
            records.Count,
            totalDisbursed,
            totalVat16,
            totalVatRet,
            sb.ToString(),
            DateTime.UtcNow,
            fileName
        );

        _logger.LogInformation("Archivo batch DIOT SAT generado exitosamente para empresa {CompanyId}, periodo {Periodo} con {Count} registros.",
            cid, $"{dto.FiscalYear}-{dto.FiscalMonth:D2}", records.Count);

        return Result<DiotBatchPackageDto>.Success(package);
    }

    private static DisbursementPaymentBeneficiaryDto MapToBeneficiaryDto(DisbursementPaymentBeneficiary b)
    {
        return new DisbursementPaymentBeneficiaryDto(
            b.Id,
            b.CompanyId,
            b.BeneficiaryCode,
            b.Rfc,
            b.BusinessName,
            b.ContactName,
            b.Email,
            b.Telephone,
            b.BankName,
            b.BankClabe,
            b.BankAccountNumber,
            b.Currency,
            b.CreditDaysDefault,
            b.CreditLimitAmount,
            b.IsActive,
            b.DefaultAccountingAccountCode,
            b.Notes
        );
    }

    private static DiotTaxTransactionRecordDto MapToDiotRecordDto(DiotTaxTransactionRecord d)
    {
        return new DiotTaxTransactionRecordDto(
            d.Id,
            d.CompanyId,
            d.FiscalYear,
            d.FiscalMonth,
            d.BatchFolio,
            d.OperationType,
            d.VendorType,
            d.VendorRfc,
            d.VendorBusinessName,
            d.ForeignTaxIdNumber,
            d.CountryCode,
            d.InvoiceSeriesAndFolio,
            d.SatUuid,
            d.PaymentDisbursedDateUtc,
            d.ElectronicPaymentFolioOrSpei,
            d.BaseAmount16Vat,
            d.PaidVat16Amount,
            d.BaseAmount8VatBorder,
            d.PaidVat8BorderAmount,
            d.BaseAmount0Vat,
            d.ExemptAmount,
            d.RetainedVatAmount,
            d.RetainedIsrAmount,
            d.TotalDisbursedPaymentAmount,
            d.ExpenseAccountCode,
            d.ConceptNotes,
            d.IsIncludedInOfficialDeclarationFile
        );
    }
}
