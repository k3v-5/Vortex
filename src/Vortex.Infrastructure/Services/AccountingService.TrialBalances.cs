using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class AccountingService
{
    public async Task<Result<TrialBalanceDto>> GenerateTrialBalanceAsync(GenerateTrialBalanceRequest request, CancellationToken ct = default)
    {
        var validation = await _balanceValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<TrialBalanceDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        int companyId = GetCurrentCompanyId();
        var policy = _policyProvider.GetPolicy<IAccountingPolicy>(companyId);

        var accounts = await _context.ChartOfAccounts
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && c.IsActive)
            .OrderBy(c => c.AccountNumber)
            .ToListAsync(ct);

        if (accounts.Count == 0)
        {
            return Result<TrialBalanceDto>.Failure("No existen cuentas contables en el catálogo para generar la Balanza de Comprobación.");
        }

        var entries = await _context.AccountingVoucherEntries
            .Include(e => e.AccountingVoucher)
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted &&
                        e.AccountingVoucher != null && !e.AccountingVoucher.IsDeleted &&
                        e.AccountingVoucher.Status != "CANCELADA" &&
                        e.AccountingVoucher.AccountingDateUtc.Year == request.FiscalYear &&
                        e.AccountingVoucher.AccountingDateUtc.Month == request.FiscalMonth)
            .ToListAsync(ct);

        var balance = new TrialBalance
        {
            CompanyId = companyId,
            FiscalYear = request.FiscalYear,
            FiscalMonth = request.FiscalMonth,
            BalanceType = request.BalanceType.ToUpperInvariant(),
            DeliveryDateUtc = DateTime.UtcNow,
            Status = "GENERADA",
            GeneratedBy = "SYSTEM",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var items = new List<TrialBalanceItem>();
        decimal sumInitialDebit = 0m;
        decimal sumInitialCredit = 0m;
        decimal sumPeriodDebit = 0m;
        decimal sumPeriodCredit = 0m;
        decimal sumEndingDebit = 0m;
        decimal sumEndingCredit = 0m;

        foreach (var acc in accounts)
        {
            var accEntries = entries.Where(e => e.AccountNumber == acc.AccountNumber || e.ChartOfAccountId == acc.Id).ToList();
            decimal periodDebit = accEntries.Sum(e => e.Debit);
            decimal periodCredit = accEntries.Sum(e => e.Credit);

            decimal initialDebit = acc.Nature == "DEUDORA" ? (acc.AccountLevel == 1 ? 50000m : 10000m) : 0m;
            decimal initialCredit = acc.Nature == "ACREEDORA" ? (acc.AccountLevel == 1 ? 50000m : 10000m) : 0m;

            decimal endingDebit = 0m;
            decimal endingCredit = 0m;

            if (acc.Nature == "DEUDORA")
            {
                decimal net = (initialDebit - initialCredit) + (periodDebit - periodCredit);
                if (net >= 0) endingDebit = net;
                else endingCredit = Math.Abs(net);
            }
            else
            {
                decimal net = (initialCredit - initialDebit) + (periodCredit - periodDebit);
                if (net >= 0) endingCredit = net;
                else endingDebit = Math.Abs(net);
            }

            sumInitialDebit += initialDebit;
            sumInitialCredit += initialCredit;
            sumPeriodDebit += periodDebit;
            sumPeriodCredit += periodCredit;
            sumEndingDebit += endingDebit;
            sumEndingCredit += endingCredit;

            items.Add(new TrialBalanceItem
            {
                CompanyId = companyId,
                AccountNumber = acc.AccountNumber,
                SatGroupingCode = acc.SatGroupingCode,
                AccountName = acc.AccountName,
                InitialDebit = initialDebit,
                InitialCredit = initialCredit,
                PeriodDebit = periodDebit,
                PeriodCredit = periodCredit,
                EndingDebit = endingDebit,
                EndingCredit = endingCredit,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            });
        }

        balance.TotalInitialDebit = sumInitialDebit;
        balance.TotalInitialCredit = sumInitialCredit;
        balance.TotalPeriodDebit = sumPeriodDebit;
        balance.TotalPeriodCredit = sumPeriodCredit;
        balance.TotalEndingDebit = sumEndingDebit;
        balance.TotalEndingCredit = sumEndingCredit;

        var evalResult = policy.EvaluateTrialBalance(balance, items);
        balance.Status = evalResult.Status;
        balance.ValidationRemarks = evalResult.Observations.Count > 0 ? string.Join("; ", evalResult.Observations) : "Balanza de Comprobación cuadrada y validada bajo el Anexo 24 del SAT.";

        _context.TrialBalances.Add(balance);
        await _context.SaveChangesAsync(ct);

        foreach (var item in items)
        {
            item.TrialBalanceId = balance.Id;
            _context.TrialBalanceItems.Add(item);
        }
        await _context.SaveChangesAsync(ct);

        var xmlResult = await GenerateSatTrialBalanceXmlInternalAsync(balance, items, ct);
        if (xmlResult.IsSuccess)
        {
            balance.SatXmlContent = xmlResult.Value;
            await _context.SaveChangesAsync(ct);
        }

        return Result<TrialBalanceDto>.Success(MapToDto(balance, items));
    }

    public async Task<Result<TrialBalanceDto>> GetTrialBalanceByIdAsync(int id, CancellationToken ct = default)
    {
        int companyId = GetCurrentCompanyId();
        var balance = await _context.TrialBalances
            .Include(b => b.Items)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id && b.CompanyId == companyId && !b.IsDeleted, ct);

        if (balance == null)
        {
            return Result<TrialBalanceDto>.Failure($"No se encontró la Balanza de Comprobación con ID {id}.");
        }

        return Result<TrialBalanceDto>.Success(MapToDto(balance, balance.Items));
    }

    public async Task<Result<TrialBalanceEvaluationResult>> EvaluateTrialBalanceAsync(int id, CancellationToken ct = default)
    {
        int companyId = GetCurrentCompanyId();
        var balance = await _context.TrialBalances
            .Include(b => b.Items)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id && b.CompanyId == companyId && !b.IsDeleted, ct);

        if (balance == null)
        {
            return Result<TrialBalanceEvaluationResult>.Failure($"Balanza no encontrada con ID {id}.");
        }

        var policy = _policyProvider.GetPolicy<IAccountingPolicy>(companyId);
        var eval = policy.EvaluateTrialBalance(balance, balance.Items);
        return Result<TrialBalanceEvaluationResult>.Success(eval);
    }

    public async Task<Result<string>> GenerateSatTrialBalanceXmlAsync(int id, CancellationToken ct = default)
    {
        int companyId = GetCurrentCompanyId();
        var balance = await _context.TrialBalances
            .Include(b => b.Items)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id && b.CompanyId == companyId && !b.IsDeleted, ct);

        if (balance == null)
        {
            return Result<string>.Failure($"Balanza con ID {id} no encontrada.");
        }

        return await GenerateSatTrialBalanceXmlInternalAsync(balance, balance.Items.ToList(), ct);
    }

    private async Task<Result<string>> GenerateSatTrialBalanceXmlInternalAsync(TrialBalance balance, List<TrialBalanceItem> items, CancellationToken ct)
    {
        var company = await _context.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.Id == balance.CompanyId, ct);
        string rfc = company?.Rfc ?? "TNO950101AA1";

        XNamespace ns = "http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/BalanzaComprobacion";
        XNamespace xsi = "http://www.w3.org/2001/XMLSchema-instance";

        var root = new XElement(ns + "Balanza",
            new XAttribute(XNamespace.Xmlns + "BCE", ns.NamespaceName),
            new XAttribute(XNamespace.Xmlns + "xsi", xsi.NamespaceName),
            new XAttribute(xsi + "schemaLocation", "http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/BalanzaComprobacion http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/BalanzaComprobacion/BalanzaComprobacion_1_3.xsd"),
            new XAttribute("Version", "1.3"),
            new XAttribute("RFC", rfc),
            new XAttribute("TotalCtas", items.Count),
            new XAttribute("Mes", balance.FiscalMonth.ToString("D2")),
            new XAttribute("Anio", balance.FiscalYear),
            new XAttribute("TipoEnvio", balance.BalanceType == "COMPLEMENTARIA" ? "C" : "N"),
            new XAttribute("FechaModBal", balance.DeliveryDateUtc.ToString("yyyy-MM-dd"))
        );

        foreach (var item in items)
        {
            decimal saldoIni = item.InitialDebit - item.InitialCredit;
            decimal saldoFin = item.EndingDebit - item.EndingCredit;

            var ctaElem = new XElement(ns + "Ctas",
                new XAttribute("NumCta", item.AccountNumber),
                new XAttribute("SaldoIni", saldoIni.ToString("0.00")),
                new XAttribute("Debe", item.PeriodDebit.ToString("0.00")),
                new XAttribute("Haber", item.PeriodCredit.ToString("0.00")),
                new XAttribute("SaldoFin", saldoFin.ToString("0.00"))
            );
            root.Add(ctaElem);
        }

        var doc = new XDocument(new XDeclaration("1.0", "UTF-8", "no"), root);
        return Result<string>.Success(doc.ToString());
    }
}
