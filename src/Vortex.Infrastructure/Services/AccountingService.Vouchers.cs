using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class AccountingService
{
    public async Task<Result<AccountingVoucherDto>> CreateVoucherAsync(CreateAccountingVoucherRequest request, CancellationToken ct = default)
    {
        var validation = await _voucherValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<AccountingVoucherDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        int companyId = GetCurrentCompanyId();

        int fiscalYear = request.AccountingDateUtc.Year;
        int fiscalMonth = request.AccountingDateUtc.Month;

        var period = await _context.AccountingFiscalPeriods
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.FiscalYear == fiscalYear && p.FiscalMonth == fiscalMonth && !p.IsDeleted, ct);

        if (period != null && period.PeriodStatus.StartsWith("CERRADO", StringComparison.OrdinalIgnoreCase))
        {
            return Result<AccountingVoucherDto>.Failure($"El periodo contable fiscal {fiscalYear}-{fiscalMonth:D2} se encuentra '{period.PeriodStatus}'. No es posible registrar nuevas pólizas.");
        }

        string prefix = request.VoucherType switch
        {
            "INGRESO" => "POL-ING",
            "EGRESO" => "POL-EGR",
            _ => "POL-DIA"
        };
        int count = await _context.AccountingVouchers.CountAsync(v => v.CompanyId == companyId, ct) + 1;
        string folio = $"{prefix}-{fiscalYear}{fiscalMonth:D2}-{count:D4}";

        decimal totalDebit = request.Entries.Sum(e => e.Debit);
        decimal totalCredit = request.Entries.Sum(e => e.Credit);

        var voucher = new AccountingVoucher
        {
            CompanyId = companyId,
            Folio = folio,
            VoucherType = request.VoucherType.ToUpperInvariant(),
            AccountingDateUtc = request.AccountingDateUtc,
            Concept = request.Concept.Trim(),
            TotalDebit = totalDebit,
            TotalCredit = totalCredit,
            Status = "REGISTRADA",
            AccountingFiscalPeriodId = period?.Id,
            ReferenceOrigin = request.ReferenceOrigin,
            ReferenceId = request.ReferenceId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var entries = new List<AccountingVoucherEntry>();
        var supports = new List<VoucherFiscalSupport>();

        foreach (var reqEntry in request.Entries)
        {
            var entry = new AccountingVoucherEntry
            {
                CompanyId = companyId,
                ChartOfAccountId = reqEntry.ChartOfAccountId,
                AccountNumber = reqEntry.AccountNumber.Trim(),
                AccountName = reqEntry.AccountName.Trim(),
                Concept = reqEntry.Concept.Trim(),
                Debit = reqEntry.Debit,
                Credit = reqEntry.Credit,
                EntryOrder = reqEntry.EntryOrder,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };

            if (reqEntry.FiscalSupports != null && reqEntry.FiscalSupports.Count > 0)
            {
                foreach (var supReq in reqEntry.FiscalSupports)
                {
                    var support = new VoucherFiscalSupport
                    {
                        CompanyId = companyId,
                        SupportType = supReq.SupportType.ToUpperInvariant(),
                        Uuid = supReq.Uuid?.Trim(),
                        Rfc = supReq.Rfc?.Trim(),
                        Amount = supReq.Amount,
                        Currency = string.IsNullOrWhiteSpace(supReq.Currency) ? "MXN" : supReq.Currency.Trim(),
                        ExchangeRate = supReq.ExchangeRate > 0 ? supReq.ExchangeRate : 1.0m,
                        SourceBank = supReq.SourceBank?.Trim(),
                        SourceAccount = supReq.SourceAccount?.Trim(),
                        TargetBank = supReq.TargetBank?.Trim(),
                        TargetAccount = supReq.TargetAccount?.Trim(),
                        BeneficiaryName = supReq.BeneficiaryName?.Trim(),
                        PaymentDateUtc = supReq.PaymentDateUtc,
                        CreatedAtUtc = DateTime.UtcNow,
                        CreatedBy = "SYSTEM"
                    };
                    entry.FiscalSupports.Add(support);
                    supports.Add(support);
                }
            }

            voucher.Entries.Add(entry);
            entries.Add(entry);
        }

        var policy = _policyProvider.GetPolicy<IAccountingPolicy>(companyId);
        var validationResult = policy.ValidateVoucher(voucher, entries, supports);

        if (!validationResult.IsValid)
        {
            return Result<AccountingVoucherDto>.Failure($"Validación de póliza rechazada ({validationResult.Status}): {string.Join("; ", validationResult.ValidationErrors)}");
        }

        _context.AccountingVouchers.Add(voucher);
        await _context.SaveChangesAsync(ct);

        return Result<AccountingVoucherDto>.Success(MapToDto(voucher));
    }

    public async Task<Result<AccountingVoucherDto>> GetVoucherByIdAsync(int id, CancellationToken ct = default)
    {
        int companyId = GetCurrentCompanyId();
        var voucher = await _context.AccountingVouchers
            .Include(v => v.Entries)
                .ThenInclude(e => e.FiscalSupports)
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == id && v.CompanyId == companyId && !v.IsDeleted, ct);

        if (voucher == null)
        {
            return Result<AccountingVoucherDto>.Failure($"Póliza contable con ID {id} no encontrada.");
        }

        return Result<AccountingVoucherDto>.Success(MapToDto(voucher));
    }

    public async Task<Result<IReadOnlyList<AccountingVoucherDto>>> GetVouchersByPeriodAsync(int fiscalYear, int fiscalMonth, CancellationToken ct = default)
    {
        int companyId = GetCurrentCompanyId();
        var vouchers = await _context.AccountingVouchers
            .Include(v => v.Entries)
                .ThenInclude(e => e.FiscalSupports)
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId && !v.IsDeleted &&
                        v.AccountingDateUtc.Year == fiscalYear &&
                        v.AccountingDateUtc.Month == fiscalMonth)
            .OrderByDescending(v => v.AccountingDateUtc)
            .ToListAsync(ct);

        return Result<IReadOnlyList<AccountingVoucherDto>>.Success(vouchers.Select(MapToDto).ToList());
    }

    public async Task<Result<VoucherValidationResult>> AuditVoucherAsync(int voucherId, CancellationToken ct = default)
    {
        int companyId = GetCurrentCompanyId();
        var voucher = await _context.AccountingVouchers
            .Include(v => v.Entries)
                .ThenInclude(e => e.FiscalSupports)
            .FirstOrDefaultAsync(v => v.Id == voucherId && v.CompanyId == companyId && !v.IsDeleted, ct);

        if (voucher == null)
        {
            return Result<VoucherValidationResult>.Failure($"Póliza contable con ID {voucherId} no encontrada.");
        }

        var policy = _policyProvider.GetPolicy<IAccountingPolicy>(companyId);
        var entries = voucher.Entries.ToList();
        var supports = entries.SelectMany(e => e.FiscalSupports).ToList();

        var valResult = policy.ValidateVoucher(voucher, entries, supports);
        if (valResult.IsValid)
        {
            voucher.Status = "AUDITADA";
            await _context.SaveChangesAsync(ct);
        }

        return Result<VoucherValidationResult>.Success(valResult);
    }

    public async Task<Result<string>> GenerateSatVouchersXmlAsync(int fiscalYear, int fiscalMonth, CancellationToken ct = default)
    {
        int companyId = GetCurrentCompanyId();
        var company = await _context.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.Id == companyId, ct);
        string rfc = company?.Rfc ?? "TNO950101AA1";

        var vouchers = await _context.AccountingVouchers
            .Include(v => v.Entries)
                .ThenInclude(e => e.FiscalSupports)
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId && !v.IsDeleted &&
                        v.AccountingDateUtc.Year == fiscalYear &&
                        v.AccountingDateUtc.Month == fiscalMonth &&
                        v.Status != "CANCELADA")
            .OrderBy(v => v.Folio)
            .ToListAsync(ct);

        XNamespace ns = "http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/PolizasPeriodo";
        XNamespace xsi = "http://www.w3.org/2001/XMLSchema-instance";

        var root = new XElement(ns + "Polizas",
            new XAttribute(XNamespace.Xmlns + "PLZ", ns.NamespaceName),
            new XAttribute(XNamespace.Xmlns + "xsi", xsi.NamespaceName),
            new XAttribute(xsi + "schemaLocation", "http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/PolizasPeriodo http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/PolizasPeriodo/PolizasPeriodo_1_3.xsd"),
            new XAttribute("Version", "1.3"),
            new XAttribute("RFC", rfc),
            new XAttribute("Mes", fiscalMonth.ToString("D2")),
            new XAttribute("Anio", fiscalYear),
            new XAttribute("TipoSolicitud", "AF")
        );

        foreach (var v in vouchers)
        {
            var polizaElem = new XElement(ns + "Poliza",
                new XAttribute("NumUnico", v.Folio),
                new XAttribute("Fecha", v.AccountingDateUtc.ToString("yyyy-MM-dd")),
                new XAttribute("Concepto", v.Concept)
            );

            foreach (var e in v.Entries.OrderBy(x => x.EntryOrder))
            {
                var transElem = new XElement(ns + "Transaccion",
                    new XAttribute("NumCta", e.AccountNumber),
                    new XAttribute("DesCta", e.AccountName),
                    new XAttribute("Concepto", e.Concept),
                    new XAttribute("Debe", e.Debit.ToString("0.00")),
                    new XAttribute("Haber", e.Credit.ToString("0.00"))
                );

                foreach (var sup in e.FiscalSupports)
                {
                    if (sup.SupportType == "CFDI_NACIONAL" && !string.IsNullOrWhiteSpace(sup.Uuid))
                    {
                        transElem.Add(new XElement(ns + "CompNal",
                            new XAttribute("UUID_CFDI", sup.Uuid),
                            new XAttribute("RFC", sup.Rfc ?? rfc),
                            new XAttribute("MontoTotal", sup.Amount.ToString("0.00")),
                            new XAttribute("Moneda", sup.Currency),
                            new XAttribute("TipCamb", sup.ExchangeRate.ToString("0.0000"))
                        ));
                    }
                    else if (sup.SupportType == "TRANSFERENCIA_SPEI")
                    {
                        var transfElem = new XElement(ns + "Transferencia",
                            new XAttribute("Monto", sup.Amount.ToString("0.00")),
                            new XAttribute("Benef", sup.BeneficiaryName ?? "BENEFICIARIO"),
                            new XAttribute("RFC", sup.Rfc ?? rfc)
                        );
                        if (!string.IsNullOrWhiteSpace(sup.SourceAccount)) transfElem.Add(new XAttribute("CtaOri", sup.SourceAccount));
                        if (!string.IsNullOrWhiteSpace(sup.SourceBank)) transfElem.Add(new XAttribute("BancoOriNal", sup.SourceBank));
                        if (!string.IsNullOrWhiteSpace(sup.TargetAccount)) transfElem.Add(new XAttribute("CtaDest", sup.TargetAccount));
                        if (!string.IsNullOrWhiteSpace(sup.TargetBank)) transfElem.Add(new XAttribute("BancoDestNal", sup.TargetBank));

                        transElem.Add(transfElem);
                    }
                }

                polizaElem.Add(transElem);
            }

            root.Add(polizaElem);
        }

        var doc = new XDocument(new XDeclaration("1.0", "UTF-8", "no"), root);
        return Result<string>.Success(doc.ToString());
    }
}
