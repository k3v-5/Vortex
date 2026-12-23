using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class GeneralLedgerService
{
    public async Task<Result<IReadOnlyList<DiotRecordDto>>> GetDiotRecordsAsync(
        int companyId,
        int fiscalYear,
        int fiscalMonth,
        CancellationToken ct = default)
    {
        var records = await _dbContext.DiotVendorOperationRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId &&
                        r.FiscalYear == fiscalYear &&
                        r.FiscalMonth == fiscalMonth)
            .OrderBy(r => r.VendorName)
            .Select(r => new DiotRecordDto(
                r.Id,
                r.CompanyId,
                r.FiscalYear,
                r.FiscalMonth,
                r.VendorId,
                r.VendorName,
                r.VendorRfc,
                r.ThirdPartyType,
                r.OperationType,
                r.BasePaidAt16Vat,
                r.BasePaidAt8VatBorder,
                r.BasePaidAt0Vat,
                r.ExemptAmount,
                r.RetainedVatAmount,
                r.TotalPaidAmount,
                r.FiscalUuid,
                r.CryptographicHash
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<DiotRecordDto>>.Success(records);
    }

    public async Task<Result<DiotLayoutResultDto>> GenerateDiotLayoutAsync(
        GenerateDiotLayoutCommand command,
        CancellationToken ct = default)
    {
        var val = await _generateDiotValidator.ValidateAsync(command, ct);
        if (!val.IsValid)
            return Result<DiotLayoutResultDto>.Failure(string.Join(" ", val.Errors.Select(e => e.ErrorMessage)));

        var records = await _dbContext.DiotVendorOperationRecords
            .Where(r => r.CompanyId == command.CompanyId &&
                        r.FiscalYear == command.FiscalYear &&
                        r.FiscalMonth == command.FiscalMonth)
            .ToListAsync(ct);

        if (!records.Any())
        {
            var paidInvoices = await _dbContext.VendorFiscalInvoices
                .Where(v => v.CompanyId == command.CompanyId &&
                            (v.Status == VendorInvoiceStatus.Authorized ||
                             v.Status == VendorInvoiceStatus.PartiallyPaid ||
                             v.Status == VendorInvoiceStatus.Paid ||
                             v.Status == VendorInvoiceStatus.Neteada))
                .ToListAsync(ct);

            foreach (var inv in paidInvoices)
            {
                decimal base16 = inv.TotalAmount > 0 ? Math.Round(inv.TotalAmount / 1.16m, 2) : 0;
                decimal retainedVat = inv.VatRetentionAmount;

                var rec = new DiotVendorOperationRecord
                {
                    CompanyId = command.CompanyId,
                    FiscalYear = command.FiscalYear,
                    FiscalMonth = command.FiscalMonth,
                    VendorId = inv.VendorId,
                    VendorName = inv.VendorName,
                    VendorRfc = inv.VendorRfc,
                    ThirdPartyType = DiotThirdPartyType.ProveedorNacional,
                    OperationType = DiotOperationType.PrestacionServiciosProfesionales,
                    BasePaidAt16Vat = base16,
                    BasePaidAt8VatBorder = 0,
                    BasePaidAt0Vat = 0,
                    ExemptAmount = 0,
                    RetainedVatAmount = retainedVat,
                    TotalPaidAmount = inv.TotalAmount,
                    FiscalUuid = inv.FiscalUuid,
                    CryptographicHash = SecurityHelper.ComputeSha256Hash($"{command.CompanyId}|{inv.VendorRfc}|{inv.TotalAmount}|{DateTime.UtcNow:O}"),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM"
                };

                _dbContext.DiotVendorOperationRecords.Add(rec);
                records.Add(rec);
            }

            if (records.Any())
            {
                await _dbContext.SaveChangesAsync(ct);
            }
        }

        var sb = new StringBuilder();
        decimal totalErogaciones = 0;

        foreach (var r in records)
        {
            totalErogaciones += r.TotalPaidAmount;

            string thirdPartyCode = ((int)r.ThirdPartyType).ToString("D2");
            string opCode = ((int)r.OperationType).ToString("D2");

            sb.AppendLine($"{thirdPartyCode}|{opCode}|{r.VendorRfc}|||||{Math.Round(r.BasePaidAt16Vat):F0}||||{Math.Round(r.BasePaidAt8VatBorder):F0}|{Math.Round(r.BasePaidAt0Vat):F0}|{Math.Round(r.ExemptAmount):F0}|{Math.Round(r.RetainedVatAmount):F0}||");
        }

        return Result<DiotLayoutResultDto>.Success(new DiotLayoutResultDto(
            command.CompanyId,
            command.FiscalYear,
            command.FiscalMonth,
            records.Count,
            totalErogaciones,
            sb.ToString()
        ));
    }
}
