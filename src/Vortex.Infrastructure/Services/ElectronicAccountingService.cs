using Vortex.Application.Features.ElectronicAccounting.Dtos;
using Vortex.Application.Features.ElectronicAccounting.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class ElectronicAccountingService : IElectronicAccountingService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;

    public ElectronicAccountingService(VortexDbContext context, ITenantPolicyProvider policyProvider)
    {
        _context = context;
        _policyProvider = policyProvider;
    }

    public async Task<Result<AccountingAccountDto>> CreateAccountAsync(CreateAccountingAccountRequest request, CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<IElectronicAccountingPolicy>(request.CompanyId);

        if (policy.RequireSatGroupingCodeOnAllAccounts(request.CompanyId) && string.IsNullOrWhiteSpace(request.SatGroupingCode))
        {
            return Result<AccountingAccountDto>.Failure("POLÍTICA ESTRICTA: El código agrupador SAT es obligatorio para dar de alta cuentas contables.");
        }

        var exists = await _context.AccountingAccounts
            .AnyAsync(a => a.CompanyId == request.CompanyId && a.AccountNumber == request.AccountNumber.Trim(), ct);

        if (exists)
        {
            return Result<AccountingAccountDto>.Failure($"La cuenta contable '{request.AccountNumber}' ya se encuentra registrada en esta empresa.");
        }

        var account = new AccountingAccount
        {
            CompanyId = request.CompanyId,
            ParentAccountId = request.ParentAccountId,
            AccountNumber = request.AccountNumber.Trim(),
            AccountName = request.AccountName.Trim(),
            AccountType = request.AccountType.ToUpperInvariant(),
            AccountSubtype = request.AccountSubtype.ToUpperInvariant(),
            Level = request.Level,
            Nature = request.Nature.ToUpperInvariant(),
            IsAffectable = request.IsAffectable,
            Status = "ACTIVA",
            SatGroupingCodeId = request.SatGroupingCodeId,
            SatGroupingCode = request.SatGroupingCode?.Trim() ?? string.Empty,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.ToUpperInvariant(),
            CurrentBalance = 0m,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _context.AccountingAccounts.Add(account);
        await _context.SaveChangesAsync(ct);

        return Result<AccountingAccountDto>.Success(MapToDto(account));
    }

    public async Task<Result<List<AccountingAccountDto>>> GetAccountsAsync(int companyId, CancellationToken ct = default)
    {
        await EnsureDefaultAccountsAndCodesAsync(companyId, ct);

        var list = await _context.AccountingAccounts
            .Where(a => a.CompanyId == companyId)
            .OrderBy(a => a.AccountNumber)
            .ToListAsync(ct);

        return Result<List<AccountingAccountDto>>.Success(list.Select(MapToDto).ToList());
    }

    public async Task<Result<AccountingPeriodDto>> ChangePeriodStatusAsync(ChangeAccountingPeriodStatusRequest request, CancellationToken ct = default)
    {
        var period = await _context.AccountingPeriods
            .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.FiscalYear == request.FiscalYear && p.PeriodNumber == request.PeriodNumber, ct);

        if (period == null)
        {
            period = new AccountingPeriod
            {
                CompanyId = request.CompanyId,
                FiscalYear = request.FiscalYear,
                PeriodNumber = request.PeriodNumber,
                StartDateUtc = new DateTime(request.FiscalYear, Math.Min(request.PeriodNumber, 12), 1),
                EndDateUtc = new DateTime(request.FiscalYear, Math.Min(request.PeriodNumber, 12), DateTime.DaysInMonth(request.FiscalYear, Math.Min(request.PeriodNumber, 12))),
                Status = request.TargetStatus.ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow
            };
            if (period.Status == "CERRADO")
            {
                period.ClosedAtUtc = DateTime.UtcNow;
                period.ClosedBy = request.User;
            }
            _context.AccountingPeriods.Add(period);
        }
        else
        {
            period.Status = request.TargetStatus.ToUpperInvariant();
            if (period.Status == "CERRADO")
            {
                period.ClosedAtUtc = DateTime.UtcNow;
                period.ClosedBy = request.User;
            }
            else
            {
                period.ReopenedAtUtc = DateTime.UtcNow;
                period.ReopenedBy = request.User;
            }
        }

        await _context.SaveChangesAsync(ct);
        return Result<AccountingPeriodDto>.Success(MapToDto(period));
    }

    public async Task<Result<List<AccountingPeriodDto>>> GetPeriodsAsync(int companyId, int fiscalYear, CancellationToken ct = default)
    {
        await EnsurePeriodsCreatedAsync(companyId, fiscalYear, ct);

        var list = await _context.AccountingPeriods
            .Where(p => p.CompanyId == companyId && p.FiscalYear == fiscalYear)
            .OrderBy(p => p.PeriodNumber)
            .ToListAsync(ct);

        return Result<List<AccountingPeriodDto>>.Success(list.Select(MapToDto).ToList());
    }

    private async Task EnsureDefaultAccountsAndCodesAsync(int companyId, CancellationToken ct)
    {
        if (!await _context.AccountingAccounts.AnyAsync(a => a.CompanyId == companyId, ct))
        {
            var seedAccounts = new List<AccountingAccount>
            {
                new() { CompanyId = companyId, AccountNumber = "1000-000-000", AccountName = "ACTIVO", AccountType = "ACTIVO", AccountSubtype = "CIRCULANTE", Level = 1, Nature = "DEUDORA", IsAffectable = false, SatGroupingCode = "100", CurrentBalance = 0m },
                new() { CompanyId = companyId, AccountNumber = "1101-001-000", AccountName = "Caja General Operativa", AccountType = "ACTIVO", AccountSubtype = "CIRCULANTE", Level = 2, Nature = "DEUDORA", IsAffectable = true, SatGroupingCode = "101.01", CurrentBalance = 150000m },
                new() { CompanyId = companyId, AccountNumber = "1102-001-000", AccountName = "Bancos Nacionales BBVA", AccountType = "ACTIVO", AccountSubtype = "CIRCULANTE", Level = 2, Nature = "DEUDORA", IsAffectable = true, SatGroupingCode = "102.01", CurrentBalance = 8450200m },
                new() { CompanyId = companyId, AccountNumber = "1103-001-000", AccountName = "Clientes de Fletes y Logística", AccountType = "ACTIVO", AccountSubtype = "CIRCULANTE", Level = 2, Nature = "DEUDORA", IsAffectable = true, SatGroupingCode = "105.01", CurrentBalance = 5230000m },
                new() { CompanyId = companyId, AccountNumber = "1201-001-000", AccountName = "Tractocamiones y Equipo de Transporte", AccountType = "ACTIVO", AccountSubtype = "NO_CIRCULANTE", Level = 2, Nature = "DEUDORA", IsAffectable = true, SatGroupingCode = "154.01", CurrentBalance = 24500000m },
                new() { CompanyId = companyId, AccountNumber = "2000-000-000", AccountName = "PASIVO", AccountType = "PASIVO", AccountSubtype = "CORTO_PLAZO", Level = 1, Nature = "ACREEDORA", IsAffectable = false, SatGroupingCode = "200", CurrentBalance = 0m },
                new() { CompanyId = companyId, AccountNumber = "2101-001-000", AccountName = "Proveedores de Refacciones y Diesel", AccountType = "PASIVO", AccountSubtype = "CORTO_PLAZO", Level = 2, Nature = "ACREEDORA", IsAffectable = true, SatGroupingCode = "201.01", CurrentBalance = 6750000m },
                new() { CompanyId = companyId, AccountNumber = "2102-001-000", AccountName = "IVA Trasladado Cobrado 16%", AccountType = "PASIVO", AccountSubtype = "CORTO_PLAZO", Level = 2, Nature = "ACREEDORA", IsAffectable = true, SatGroupingCode = "208.01", CurrentBalance = 1240000m },
                new() { CompanyId = companyId, AccountNumber = "3000-000-000", AccountName = "CAPITAL CONTABLE", AccountType = "CAPITAL", AccountSubtype = "CAPITAL", Level = 1, Nature = "ACREEDORA", IsAffectable = false, SatGroupingCode = "300", CurrentBalance = 0m },
                new() { CompanyId = companyId, AccountNumber = "3101-001-000", AccountName = "Capital Social Fijo", AccountType = "CAPITAL", AccountSubtype = "CAPITAL", Level = 2, Nature = "ACREEDORA", IsAffectable = true, SatGroupingCode = "301.01", CurrentBalance = 25000000m },
                new() { CompanyId = companyId, AccountNumber = "4000-000-000", AccountName = "INGRESOS", AccountType = "RESULTADOS_ACREEDORAS", AccountSubtype = "INGRESOS", Level = 1, Nature = "ACREEDORA", IsAffectable = false, SatGroupingCode = "400", CurrentBalance = 0m },
                new() { CompanyId = companyId, AccountNumber = "4101-001-000", AccountName = "Ingresos por Servicios de Flete", AccountType = "RESULTADOS_ACREEDORAS", AccountSubtype = "INGRESOS", Level = 2, Nature = "ACREEDORA", IsAffectable = true, SatGroupingCode = "401.01", CurrentBalance = 11250000m },
                new() { CompanyId = companyId, AccountNumber = "5000-000-000", AccountName = "COSTOS Y GASTOS", AccountType = "RESULTADOS_DEUDORAS", AccountSubtype = "COSTOS", Level = 1, Nature = "DEUDORA", IsAffectable = false, SatGroupingCode = "500", CurrentBalance = 0m },
                new() { CompanyId = companyId, AccountNumber = "5101-001-000", AccountName = "Costo de Combustible Diésel", AccountType = "RESULTADOS_DEUDORAS", AccountSubtype = "COSTOS", Level = 2, Nature = "DEUDORA", IsAffectable = true, SatGroupingCode = "501.01", CurrentBalance = 4150000m },
                new() { CompanyId = companyId, AccountNumber = "5102-001-000", AccountName = "Sueldos y Viáticos de Operadores", AccountType = "RESULTADOS_DEUDORAS", AccountSubtype = "COSTOS", Level = 2, Nature = "DEUDORA", IsAffectable = true, SatGroupingCode = "502.01", CurrentBalance = 1790200m }
            };

            _context.AccountingAccounts.AddRange(seedAccounts);
            await _context.SaveChangesAsync(ct);
        }
    }

    private async Task EnsurePeriodsCreatedAsync(int companyId, int fiscalYear, CancellationToken ct)
    {
        var existing = await _context.AccountingPeriods.Where(p => p.CompanyId == companyId && p.FiscalYear == fiscalYear).CountAsync(ct);
        if (existing < 12)
        {
            var periods = new List<AccountingPeriod>();
            for (int m = 1; m <= 12; m++)
            {
                var periodExists = await _context.AccountingPeriods.AnyAsync(p => p.CompanyId == companyId && p.FiscalYear == fiscalYear && p.PeriodNumber == m, ct);
                if (!periodExists)
                {
                    periods.Add(new AccountingPeriod
                    {
                        CompanyId = companyId,
                        FiscalYear = fiscalYear,
                        PeriodNumber = m,
                        StartDateUtc = new DateTime(fiscalYear, m, 1),
                        EndDateUtc = new DateTime(fiscalYear, m, DateTime.DaysInMonth(fiscalYear, m)),
                        Status = m < 10 ? "CERRADO" : "ABIERTO",
                        ClosedAtUtc = m < 10 ? DateTime.UtcNow.AddDays(-30 * (10 - m)) : null,
                        ClosedBy = m < 10 ? "CONTADOR_GENERAL" : null,
                        CreatedAtUtc = DateTime.UtcNow
                    });
                }
            }

            var p13Exists = await _context.AccountingPeriods.AnyAsync(p => p.CompanyId == companyId && p.FiscalYear == fiscalYear && p.PeriodNumber == 13, ct);
            if (!p13Exists)
            {
                periods.Add(new AccountingPeriod
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    PeriodNumber = 13,
                    StartDateUtc = new DateTime(fiscalYear, 12, 31),
                    EndDateUtc = new DateTime(fiscalYear, 12, 31),
                    Status = "ABIERTO",
                    CreatedAtUtc = DateTime.UtcNow
                });
            }

            if (periods.Any())
            {
                _context.AccountingPeriods.AddRange(periods);
                await _context.SaveChangesAsync(ct);
            }
        }
    }

    private static AccountingAccountDto MapToDto(AccountingAccount a) => new(
        a.Id, a.CompanyId, a.ParentAccountId, a.AccountNumber, a.AccountName, a.AccountType, a.AccountSubtype,
        a.Level, a.Nature, a.IsAffectable, a.Status, a.SatGroupingCodeId, a.SatGroupingCode, a.Currency, a.CurrentBalance
    );

    private static AccountingPeriodDto MapToDto(AccountingPeriod p) => new(
        p.Id, p.CompanyId, p.FiscalYear, p.PeriodNumber, p.StartDateUtc, p.EndDateUtc, p.Status,
        p.JournalVoucherCount, p.IncomeVoucherCount, p.ExpenseVoucherCount, p.ClosingVoucherCount,
        p.ClosedAtUtc, p.ClosedBy
    );
}
