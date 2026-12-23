using System.Xml.Linq;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class AccountingService : IAccountingService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateChartOfAccountRequest> _accountValidator;
    private readonly IValidator<GenerateTrialBalanceRequest> _balanceValidator;
    private readonly IValidator<CreateAccountingVoucherRequest> _voucherValidator;
    private readonly IValidator<ClosePeriodRequest> _closePeriodValidator;
    private readonly IValidator<ReopenPeriodRequest> _reopenPeriodValidator;

    public AccountingService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateChartOfAccountRequest> accountValidator,
        IValidator<GenerateTrialBalanceRequest> balanceValidator,
        IValidator<CreateAccountingVoucherRequest> voucherValidator,
        IValidator<ClosePeriodRequest> closePeriodValidator,
        IValidator<ReopenPeriodRequest> reopenPeriodValidator)
    {
        _context = context;
        _policyProvider = policyProvider;
        _accountValidator = accountValidator;
        _balanceValidator = balanceValidator;
        _voucherValidator = voucherValidator;
        _closePeriodValidator = closePeriodValidator;
        _reopenPeriodValidator = reopenPeriodValidator;
    }

    private int GetCurrentCompanyId() => _context.CurrentCompanyId == 0 ? 1 : _context.CurrentCompanyId;

    public async Task<Result<ChartOfAccountDto>> CreateAccountAsync(CreateChartOfAccountRequest request, CancellationToken ct = default)
    {
        var validation = await _accountValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<ChartOfAccountDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        int companyId = GetCurrentCompanyId();

        var exists = await _context.ChartOfAccounts
            .AnyAsync(c => c.CompanyId == companyId && c.AccountNumber == request.AccountNumber.Trim(), ct);

        if (exists)
        {
            return Result<ChartOfAccountDto>.Failure($"La cuenta contable '{request.AccountNumber}' ya existe en el catálogo de esta empresa.");
        }

        var account = new ChartOfAccount
        {
            CompanyId = companyId,
            AccountNumber = request.AccountNumber.Trim(),
            AccountName = request.AccountName.Trim(),
            SatGroupingCode = request.SatGroupingCode.Trim(),
            AccountLevel = request.AccountLevel,
            Nature = request.Nature.ToUpperInvariant(),
            ParentAccountNumber = request.ParentAccountNumber?.Trim(),
            IsAffectable = request.IsAffectable,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _context.ChartOfAccounts.Add(account);
        await _context.SaveChangesAsync(ct);

        return Result<ChartOfAccountDto>.Success(MapToDto(account));
    }

    public async Task<Result<IReadOnlyList<ChartOfAccountDto>>> GetAccountsAsync(CancellationToken ct = default)
    {
        int companyId = GetCurrentCompanyId();
        var accounts = await _context.ChartOfAccounts
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted)
            .OrderBy(c => c.AccountNumber)
            .ToListAsync(ct);

        return Result<IReadOnlyList<ChartOfAccountDto>>.Success(accounts.Select(MapToDto).ToList());
    }

    public async Task<Result<string>> GenerateSatAccountsCatalogXmlAsync(CancellationToken ct = default)
    {
        int companyId = GetCurrentCompanyId();
        var company = await _context.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.Id == companyId, ct);
        string rfc = company?.Rfc ?? "TNO950101AA1";

        var accounts = await _context.ChartOfAccounts
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && c.IsActive)
            .OrderBy(c => c.AccountNumber)
            .ToListAsync(ct);

        XNamespace ns = "http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/CatalogoCuentas";
        XNamespace xsi = "http://www.w3.org/2001/XMLSchema-instance";

        var root = new XElement(ns + "Catalogo",
            new XAttribute(XNamespace.Xmlns + "catalogocuentas", ns.NamespaceName),
            new XAttribute(XNamespace.Xmlns + "xsi", xsi.NamespaceName),
            new XAttribute(xsi + "schemaLocation", "http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/CatalogoCuentas http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/CatalogoCuentas/CatalogoCuentas_1_3.xsd"),
            new XAttribute("Version", "1.3"),
            new XAttribute("RFC", rfc),
            new XAttribute("TotalCtas", accounts.Count),
            new XAttribute("Mes", DateTime.UtcNow.ToString("MM")),
            new XAttribute("Anio", DateTime.UtcNow.Year)
        );

        foreach (var acc in accounts)
        {
            var ctaElem = new XElement(ns + "Ctas",
                new XAttribute("CodAgrup", acc.SatGroupingCode),
                new XAttribute("NumCta", acc.AccountNumber),
                new XAttribute("Desc", acc.AccountName),
                new XAttribute("Nivel", acc.AccountLevel),
                new XAttribute("Naturaleza", acc.Nature == "DEUDORA" ? "D" : "A")
            );

            if (!string.IsNullOrWhiteSpace(acc.ParentAccountNumber))
            {
                ctaElem.Add(new XAttribute("SubCtaDe", acc.ParentAccountNumber));
            }

            root.Add(ctaElem);
        }

        var doc = new XDocument(new XDeclaration("1.0", "UTF-8", "no"), root);
        return Result<string>.Success(doc.ToString());
    }

    private static ChartOfAccountDto MapToDto(ChartOfAccount a) => new(
        a.Id,
        a.CompanyId,
        a.AccountNumber,
        a.AccountName,
        a.SatGroupingCode,
        a.AccountLevel,
        a.Nature,
        a.ParentAccountNumber,
        a.IsAffectable,
        a.IsActive
    );

    private static TrialBalanceDto MapToDto(TrialBalance b, IEnumerable<TrialBalanceItem> items) => new(
        b.Id,
        b.CompanyId,
        b.FiscalYear,
        b.FiscalMonth,
        b.BalanceType,
        b.DeliveryDateUtc,
        b.TotalInitialDebit,
        b.TotalInitialCredit,
        b.TotalPeriodDebit,
        b.TotalPeriodCredit,
        b.TotalEndingDebit,
        b.TotalEndingCredit,
        b.Status,
        b.SatXmlContent,
        b.ValidationRemarks,
        b.GeneratedBy,
        items.Select(i => new TrialBalanceItemDto(
            i.Id,
            i.TrialBalanceId,
            i.AccountNumber,
            i.SatGroupingCode,
            i.AccountName,
            i.InitialDebit,
            i.InitialCredit,
            i.PeriodDebit,
            i.PeriodCredit,
            i.EndingDebit,
            i.EndingCredit
        )).ToList()
    );

    private static AccountingVoucherDto MapToDto(AccountingVoucher v) => new(
        v.Id,
        v.CompanyId,
        v.Folio,
        v.VoucherType,
        v.AccountingDateUtc,
        v.Concept,
        v.TotalDebit,
        v.TotalCredit,
        v.IsBalanced,
        v.Status,
        v.AccountingFiscalPeriodId,
        v.ReferenceOrigin,
        v.ReferenceId,
        v.Entries.Select(e => new AccountingVoucherEntryDto(
            e.Id,
            e.AccountingVoucherId,
            e.ChartOfAccountId,
            e.AccountNumber,
            e.AccountName,
            e.Concept,
            e.Debit,
            e.Credit,
            e.EntryOrder,
            e.FiscalSupports.Select(s => new VoucherFiscalSupportDto(
                s.Id,
                s.AccountingVoucherEntryId,
                s.SupportType,
                s.Uuid,
                s.Rfc,
                s.Amount,
                s.Currency,
                s.ExchangeRate,
                s.SourceBank,
                s.SourceAccount,
                s.TargetBank,
                s.TargetAccount,
                s.BeneficiaryName,
                s.PaymentDateUtc
            )).ToList()
        )).ToList()
    );

    private static AccountingFiscalPeriodDto MapToDto(AccountingFiscalPeriod p) => new(
        p.Id,
        p.CompanyId,
        p.FiscalYear,
        p.FiscalMonth,
        p.PeriodStatus,
        p.ClosedAtUtc,
        p.ClosedBy,
        p.ReopenedBy,
        p.ReopenedAtUtc
    );
}
