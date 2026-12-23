using System.Xml.Linq;
using Vortex.Application.Features.ElectronicAccounting.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class ElectronicAccountingService
{
    public async Task<Result<TrialBalanceReportDto>> GetTrialBalanceAsync(int companyId, int fiscalYear, int periodNumber, CancellationToken ct = default)
    {
        await EnsureDefaultAccountsAndCodesAsync(companyId, ct);

        var accounts = await _context.AccountingAccounts
            .Where(a => a.CompanyId == companyId)
            .OrderBy(a => a.AccountNumber)
            .ToListAsync(ct);

        var voucherItems = await _context.JournalVoucherItems
            .Include(i => i.JournalVoucher)
            .Where(i => i.JournalVoucher != null &&
                        i.JournalVoucher.CompanyId == companyId &&
                        i.JournalVoucher.FiscalYear == fiscalYear &&
                        i.JournalVoucher.PeriodNumber == periodNumber &&
                        i.JournalVoucher.Status == "APLICADA")
            .ToListAsync(ct);

        var entries = new List<TrialBalanceEntryDto>();
        decimal sumInitDebits = 0m, sumInitCredits = 0m;
        decimal sumTotalDebits = 0m, sumTotalCredits = 0m;
        decimal sumFinalDebits = 0m, sumFinalCredits = 0m;

        foreach (var acc in accounts)
        {
            var accItems = voucherItems.Where(i => i.AccountId == acc.Id).ToList();
            var periodDebits = accItems.Sum(i => i.DebitAmount);
            var periodCredits = accItems.Sum(i => i.CreditAmount);

            var initialBalance = acc.CurrentBalance - (acc.Nature == "DEUDORA" ? (periodDebits - periodCredits) : (periodCredits - periodDebits));
            var finalBalance = acc.CurrentBalance;

            if (acc.Nature == "DEUDORA")
            {
                sumInitDebits += initialBalance;
                sumFinalDebits += finalBalance;
            }
            else
            {
                sumInitCredits += initialBalance;
                sumFinalCredits += finalBalance;
            }

            sumTotalDebits += periodDebits;
            sumTotalCredits += periodCredits;

            entries.Add(new TrialBalanceEntryDto(
                acc.Id,
                acc.AccountNumber,
                acc.AccountName,
                acc.SatGroupingCode,
                acc.Level,
                acc.Nature,
                initialBalance,
                periodDebits,
                periodCredits,
                finalBalance
            ));
        }

        var isBalanced = Math.Abs(sumTotalDebits - sumTotalCredits) <= 0.01m;

        var report = new TrialBalanceReportDto(
            companyId,
            fiscalYear,
            periodNumber,
            sumInitDebits,
            sumInitCredits,
            sumTotalDebits,
            sumTotalCredits,
            sumFinalDebits,
            sumFinalCredits,
            isBalanced,
            entries
        );

        return Result<TrialBalanceReportDto>.Success(report);
    }

    public async Task<Result<SatXmlBatchDto>> GenerateSatXmlAsync(GenerateSatXmlRequest request, CancellationToken ct = default)
    {
        await EnsureDefaultAccountsAndCodesAsync(request.CompanyId, ct);

        var accounts = await _context.AccountingAccounts
            .Where(a => a.CompanyId == request.CompanyId)
            .OrderBy(a => a.AccountNumber)
            .ToListAsync(ct);

        var vouchers = await _context.JournalVouchers
            .Include(v => v.Items)
            .Where(v => v.CompanyId == request.CompanyId &&
                        v.FiscalYear == request.FiscalYear &&
                        v.PeriodNumber == request.PeriodNumber &&
                        v.Status == "APLICADA")
            .ToListAsync(ct);

        string xmlContent;
        int count;
        decimal totalDebits = 0m, totalCredits = 0m;

        if (request.XmlType == "CATALOGO_CUENTAS")
        {
            var doc = new XDocument(
                new XDeclaration("1.0", "UTF-8", "yes"),
                new XElement(XName.Get("Catalogo", "www.sat.gob.mx/esquemas/ContabilidadE/1_3/CatalogoCuentas"),
                    new XAttribute("Version", "1.3"),
                    new XAttribute("RFC", request.Rfc.ToUpperInvariant()),
                    new XAttribute("Mes", request.PeriodNumber.ToString("D2")),
                    new XAttribute("Anio", request.FiscalYear),
                    accounts.Select(a => new XElement(XName.Get("Ctas", "www.sat.gob.mx/esquemas/ContabilidadE/1_3/CatalogoCuentas"),
                        new XAttribute("CodAgrup", string.IsNullOrWhiteSpace(a.SatGroupingCode) ? "101.01" : a.SatGroupingCode),
                        new XAttribute("NumCta", a.AccountNumber),
                        new XAttribute("Desc", a.AccountName),
                        new XAttribute("Nivel", a.Level),
                        new XAttribute("Natur", a.Nature == "DEUDORA" ? "D" : "A")
                    ))
                )
            );
            xmlContent = doc.ToString();
            count = accounts.Count;
        }
        else if (request.XmlType == "BALANZA_COMPROBACION")
        {
            var trial = await GetTrialBalanceAsync(request.CompanyId, request.FiscalYear, request.PeriodNumber, ct);
            var entries = trial.Value?.Entries ?? new List<TrialBalanceEntryDto>();

            var doc = new XDocument(
                new XDeclaration("1.0", "UTF-8", "yes"),
                new XElement(XName.Get("Balanza", "www.sat.gob.mx/esquemas/ContabilidadE/1_3/BalanzaComprobacion"),
                    new XAttribute("Version", "1.3"),
                    new XAttribute("RFC", request.Rfc.ToUpperInvariant()),
                    new XAttribute("Mes", request.PeriodNumber.ToString("D2")),
                    new XAttribute("Anio", request.FiscalYear),
                    new XAttribute("TipoEnvio", "N"),
                    entries.Select(e => new XElement(XName.Get("Ctas", "www.sat.gob.mx/esquemas/ContabilidadE/1_3/BalanzaComprobacion"),
                        new XAttribute("NumCta", e.AccountNumber),
                        new XAttribute("SaldoIni", e.InitialBalance.ToString("F2")),
                        new XAttribute("Debe", e.TotalDebits.ToString("F2")),
                        new XAttribute("Haber", e.TotalCredits.ToString("F2")),
                        new XAttribute("SaldoFin", e.FinalBalance.ToString("F2"))
                    ))
                )
            );
            xmlContent = doc.ToString();
            count = entries.Count;
            totalDebits = trial.Value?.SumTotalDebits ?? 0m;
            totalCredits = trial.Value?.SumTotalCredits ?? 0m;
        }
        else
        {
            totalDebits = vouchers.Sum(v => v.TotalDebits);
            totalCredits = vouchers.Sum(v => v.TotalCredits);

            var doc = new XDocument(
                new XDeclaration("1.0", "UTF-8", "yes"),
                new XElement(XName.Get("Polizas", "www.sat.gob.mx/esquemas/ContabilidadE/1_3/PolizasPeriodo"),
                    new XAttribute("Version", "1.3"),
                    new XAttribute("RFC", request.Rfc.ToUpperInvariant()),
                    new XAttribute("Mes", request.PeriodNumber.ToString("D2")),
                    new XAttribute("Anio", request.FiscalYear),
                    new XAttribute("TipoSolicitud", "AF"),
                    vouchers.Select(v => new XElement(XName.Get("Poliza", "www.sat.gob.mx/esquemas/ContabilidadE/1_3/PolizasPeriodo"),
                        new XAttribute("NumUnico", $"{v.Series}-{v.Folio}"),
                        new XAttribute("Fecha", v.VoucherDateUtc.ToString("yyyy-MM-dd")),
                        new XAttribute("Concepto", v.Concept),
                        v.Items.Select(item => new XElement(XName.Get("Transaccion", "www.sat.gob.mx/esquemas/ContabilidadE/1_3/PolizasPeriodo"),
                            new XAttribute("NumCta", item.AccountNumber),
                            new XAttribute("DesCta", item.AccountName),
                            new XAttribute("Concepto", item.Concept),
                            new XAttribute("Debe", item.DebitAmount.ToString("F2")),
                            new XAttribute("Haber", item.CreditAmount.ToString("F2")),
                            string.IsNullOrWhiteSpace(item.FiscalUuid) ? null : new XElement(XName.Get("CompNal", "www.sat.gob.mx/esquemas/ContabilidadE/1_3/PolizasPeriodo"),
                                new XAttribute("UUID_CFDI", item.FiscalUuid),
                                new XAttribute("MontoTotal", (item.DebitAmount > 0 ? item.DebitAmount : item.CreditAmount).ToString("F2")),
                                new XAttribute("RFC", request.Rfc.ToUpperInvariant())
                            )
                        ))
                    ))
                )
            );
            xmlContent = doc.ToString();
            count = vouchers.Count;
        }

        var batch = new ElectronicAccountingXmlBatch
        {
            CompanyId = request.CompanyId,
            FiscalYear = request.FiscalYear,
            PeriodNumber = request.PeriodNumber,
            XmlType = request.XmlType.ToUpperInvariant(),
            Rfc = request.Rfc.ToUpperInvariant(),
            Version = "1.3",
            GeneratedXmlContent = xmlContent,
            TotalAccountsOrVouchers = count,
            TotalDebits = totalDebits,
            TotalCredits = totalCredits,
            Status = "GENERADO",
            GeneratedAtUtc = DateTime.UtcNow,
            GeneratedBy = "SYSTEM"
        };

        _context.ElectronicAccountingXmlBatches.Add(batch);
        await _context.SaveChangesAsync(ct);

        return Result<SatXmlBatchDto>.Success(MapToDto(batch));
    }

    public async Task<Result<List<SatXmlBatchDto>>> GetSatXmlBatchesAsync(int companyId, int fiscalYear, CancellationToken ct = default)
    {
        var list = await _context.ElectronicAccountingXmlBatches
            .Where(b => b.CompanyId == companyId && b.FiscalYear == fiscalYear)
            .OrderByDescending(b => b.GeneratedAtUtc)
            .ToListAsync(ct);

        return Result<List<SatXmlBatchDto>>.Success(list.Select(MapToDto).ToList());
    }

    public async Task<Result<ElectronicAccountingSummaryDto>> GetSummaryAsync(int companyId, int fiscalYear, CancellationToken ct = default)
    {
        await EnsureDefaultAccountsAndCodesAsync(companyId, ct);
        await EnsurePeriodsCreatedAsync(companyId, fiscalYear, ct);

        var totalAccounts = await _context.AccountingAccounts.CountAsync(a => a.CompanyId == companyId, ct);
        var affectableAccounts = await _context.AccountingAccounts.CountAsync(a => a.CompanyId == companyId && a.IsAffectable, ct);

        var vouchers = await _context.JournalVouchers
            .Where(v => v.CompanyId == companyId && v.FiscalYear == fiscalYear && v.Status == "APLICADA")
            .ToListAsync(ct);

        var totalVouchers = vouchers.Count;
        var totalDebits = vouchers.Sum(v => v.TotalDebits);
        var totalCredits = vouchers.Sum(v => v.TotalCredits);

        var openPeriods = await _context.AccountingPeriods.CountAsync(p => p.CompanyId == companyId && p.FiscalYear == fiscalYear && p.Status == "ABIERTO", ct);
        var closedPeriods = await _context.AccountingPeriods.CountAsync(p => p.CompanyId == companyId && p.FiscalYear == fiscalYear && p.Status == "CERRADO", ct);
        var batches = await _context.ElectronicAccountingXmlBatches.CountAsync(b => b.CompanyId == companyId && b.FiscalYear == fiscalYear, ct);

        var summary = new ElectronicAccountingSummaryDto(
            totalAccounts,
            affectableAccounts,
            totalVouchers,
            totalDebits,
            totalCredits,
            openPeriods,
            closedPeriods,
            batches
        );

        return Result<ElectronicAccountingSummaryDto>.Success(summary);
    }

    private static SatXmlBatchDto MapToDto(ElectronicAccountingXmlBatch b) => new(
        b.Id, b.CompanyId, b.FiscalYear, b.PeriodNumber, b.XmlType, b.Rfc, b.Version,
        b.GeneratedXmlContent, b.TotalAccountsOrVouchers, b.TotalDebits, b.TotalCredits, b.Status, b.GeneratedAtUtc
    );
}
