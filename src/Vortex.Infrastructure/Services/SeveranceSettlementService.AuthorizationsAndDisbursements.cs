using System.Security.Cryptography;
using System.Text;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class SeveranceSettlementService
{
    public async Task<EmployeeSeveranceSettlementDto> AuthorizeSettlementAsync(int companyId, AuthorizeEmployeeSeveranceRequest request)
    {
        var settlement = await _context.PayrollSeveranceSettlements
            .Include(s => s.ConceptItems)
            .FirstOrDefaultAsync(s => s.Id == request.SettlementId && s.CompanyId == companyId);

        if (settlement == null)
            throw new KeyNotFoundException($"No se encontró el finiquito con ID {request.SettlementId}.");

        var policy = GetPolicy(companyId);
        var validation = policy.ValidateSettlementAuthorization(
            settlement.TotalNetPayable,
            settlement.IsFullSeveranceIndemnity,
            request.HmacToken,
            request.LaborConciliationFolio ?? settlement.LaborConciliationRatificationFolio
        );

        if (!validation.IsValid)
        {
            throw new InvalidOperationException(validation.ErrorMessage);
        }

        settlement.HmacAuthorizationToken = request.HmacToken;
        if (!string.IsNullOrWhiteSpace(request.LaborConciliationFolio))
        {
            settlement.LaborConciliationRatificationFolio = request.LaborConciliationFolio;
        }

        settlement.AuthorizedBy = request.AuthorizedBy;
        settlement.AuthorizedAtUtc = DateTime.UtcNow;
        settlement.SettlementStatus = "Authorized";

        _context.SeveranceAuditLogs.Add(new SeveranceAuditLog
        {
            CompanyId = companyId,
            Action = "AuthorizeSettlement",
            Folio = settlement.Folio,
            EmployeeId = settlement.EmployeeId,
            Description = $"Autorización formal de finiquito {settlement.Folio} por {request.AuthorizedBy}.",
            TotalAmount = settlement.TotalNetPayable,
            PerformedBy = request.AuthorizedBy,
            SecurityHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{settlement.Folio}|{request.AuthorizedBy}|{request.HmacToken}")))
        });

        await _context.SaveChangesAsync();
        return MapToDto(settlement);
    }

    public async Task<EmployeeSeveranceSettlementDto> StampSettlementCfdiAsync(int companyId, StampSeveranceSettlementRequest request)
    {
        var settlement = await _context.PayrollSeveranceSettlements
            .Include(s => s.ConceptItems)
            .FirstOrDefaultAsync(s => s.Id == request.SettlementId && s.CompanyId == companyId);

        if (settlement == null)
            throw new KeyNotFoundException($"No se encontró el finiquito con ID {request.SettlementId}.");

        if (settlement.SettlementStatus != "Authorized" && settlement.SettlementStatus != "Disbursed")
        {
            throw new InvalidOperationException("El finiquito debe estar formalmente autorizado antes de proceder al timbrado fiscal CFDI.");
        }

        settlement.IsStampedCfdi = true;
        settlement.FiscalUuid = Guid.NewGuid().ToString("D").ToUpperInvariant();
        settlement.StampedAtUtc = DateTime.UtcNow;
        settlement.PacProvider = request.PacProvider;
        settlement.CfdiXmlUrl = $"/storage/cfdi/severance/{settlement.Folio}.xml";
        settlement.SettlementStatus = "Stamped";

        _context.SeveranceAuditLogs.Add(new SeveranceAuditLog
        {
            CompanyId = companyId,
            Action = "StampCfdi",
            Folio = settlement.Folio,
            EmployeeId = settlement.EmployeeId,
            Description = $"Timbrado fiscal CFDI exitoso con PAC {request.PacProvider}. UUID: {settlement.FiscalUuid}",
            TotalAmount = settlement.NetFiscalPayable,
            PerformedBy = "PAC_GATEWAY",
            SecurityHash = settlement.FiscalUuid
        });

        await _context.SaveChangesAsync();
        return MapToDto(settlement);
    }

    public async Task<List<SeveranceSettlementConceptItemDto>> GetSettlementConceptsAsync(int settlementId, int companyId)
    {
        var items = await _context.SeveranceSettlementConceptItems
            .Where(ci => ci.SeveranceSettlementId == settlementId && ci.CompanyId == companyId)
            .OrderBy(ci => ci.Id)
            .ToListAsync();

        return items.Select(ci => new SeveranceSettlementConceptItemDto(
            ci.Id, ci.CompanyId, ci.SeveranceSettlementId, ci.ConceptCode, ci.ConceptName,
            ci.SatConceptCode, ci.ConceptType, ci.UnitsOrDays, ci.Amount,
            ci.TaxableAmount, ci.ExemptAmount, ci.IsFiscal, ci.Notes
        )).ToList();
    }

    public async Task<SeveranceSettlementConceptItemDto> AddSettlementConceptAsync(int companyId, AddSeveranceConceptItemRequest request)
    {
        var item = new SeveranceSettlementConceptItem
        {
            CompanyId = companyId,
            SeveranceSettlementId = request.SeveranceSettlementId,
            ConceptCode = request.ConceptCode,
            ConceptName = request.ConceptName,
            SatConceptCode = request.SatConceptCode,
            ConceptType = request.ConceptType,
            UnitsOrDays = request.UnitsOrDays,
            Amount = request.Amount,
            TaxableAmount = request.TaxableAmount,
            ExemptAmount = request.ExemptAmount,
            IsFiscal = request.IsFiscal,
            Notes = request.Notes
        };
        _context.SeveranceSettlementConceptItems.Add(item);
        await _context.SaveChangesAsync();

        return new SeveranceSettlementConceptItemDto(
            item.Id, item.CompanyId, item.SeveranceSettlementId, item.ConceptCode, item.ConceptName,
            item.SatConceptCode, item.ConceptType, item.UnitsOrDays, item.Amount,
            item.TaxableAmount, item.ExemptAmount, item.IsFiscal, item.Notes
        );
    }

    public async Task<List<SeveranceTreasuryDisbursementDto>> GetTreasuryDisbursementsAsync(int companyId)
    {
        var list = await _context.SeveranceTreasuryDisbursements
            .Where(d => d.CompanyId == companyId)
            .OrderByDescending(d => d.Id)
            .ToListAsync();

        return list.Select(d => new SeveranceTreasuryDisbursementDto(
            d.Id, d.CompanyId, d.DisbursementFolio, d.SeveranceSettlementId, d.SettlementFolio,
            d.EmployeeId, d.EmployeeFullName, d.AmountDisbursed, d.DisbursementType,
            d.PaymentMethod, d.BankAccountSource, d.EmployeeDestinationClabe,
            d.SpeiTrackingKey, d.DisbursementDate, d.DisbursedBy, d.Status
        )).ToList();
    }

    public async Task<SeveranceTreasuryDisbursementDto> CreateTreasuryDisbursementAsync(int companyId, CreateSeveranceDisbursementRequest request)
    {
        var settlement = await _context.PayrollSeveranceSettlements
            .FirstOrDefaultAsync(s => s.Id == request.SeveranceSettlementId && s.CompanyId == companyId);

        if (settlement == null)
            throw new KeyNotFoundException($"No se encontró el finiquito {request.SeveranceSettlementId}.");

        if (settlement.SettlementStatus != "Authorized" && settlement.SettlementStatus != "Stamped")
        {
            throw new InvalidOperationException("Solo se pueden dispersar finiquitos en estatus 'Authorized' o 'Stamped'.");
        }

        var count = await _context.SeveranceTreasuryDisbursements.CountAsync(d => d.CompanyId == companyId);
        var folio = $"DISP-FIN-{DateTime.UtcNow.Year}-{(count + 1):D4}";

        var amount = request.DisbursementType.Equals("Fiscal", StringComparison.OrdinalIgnoreCase)
            ? settlement.NetFiscalPayable
            : request.DisbursementType.Equals("NonFiscal", StringComparison.OrdinalIgnoreCase)
                ? settlement.NetNonFiscalPayable
                : settlement.TotalNetPayable;

        var disbursement = new SeveranceTreasuryDisbursement
        {
            CompanyId = companyId,
            DisbursementFolio = folio,
            SeveranceSettlementId = settlement.Id,
            SettlementFolio = settlement.Folio,
            EmployeeId = settlement.EmployeeId,
            EmployeeFullName = settlement.EmployeeFullName,
            AmountDisbursed = amount,
            DisbursementType = request.DisbursementType,
            PaymentMethod = request.PaymentMethod,
            BankAccountSource = request.BankAccountSource,
            EmployeeDestinationClabe = request.EmployeeDestinationClabe,
            SpeiTrackingKey = $"SPEI{DateTime.UtcNow:yyyyMMdd}{Guid.NewGuid():N}"[..24].ToUpperInvariant(),
            DisbursementDate = DateTime.UtcNow,
            DisbursedBy = request.DisbursedBy,
            Status = "Disbursed"
        };

        _context.SeveranceTreasuryDisbursements.Add(disbursement);
        settlement.SettlementStatus = "Disbursed";

        await _context.SaveChangesAsync();

        return new SeveranceTreasuryDisbursementDto(
            disbursement.Id, disbursement.CompanyId, disbursement.DisbursementFolio, disbursement.SeveranceSettlementId,
            disbursement.SettlementFolio, disbursement.EmployeeId, disbursement.EmployeeFullName,
            disbursement.AmountDisbursed, disbursement.DisbursementType, disbursement.PaymentMethod,
            disbursement.BankAccountSource, disbursement.EmployeeDestinationClabe, disbursement.SpeiTrackingKey,
            disbursement.DisbursementDate, disbursement.DisbursedBy, disbursement.Status
        );
    }

    public async Task<List<SeveranceEmployerObligationItemDto>> GetEmployerObligationsAsync(int settlementId, int companyId)
    {
        var list = await _context.SeveranceEmployerObligationItems
            .Where(o => o.SeveranceSettlementId == settlementId && o.CompanyId == companyId)
            .ToListAsync();

        return list.Select(o => new SeveranceEmployerObligationItemDto(
            o.Id, o.CompanyId, o.SeveranceSettlementId, o.SettlementFolio, o.EmployeeId,
            o.EmployeeFullName, o.ObligationCode, o.ObligationName, o.BaseAmount,
            o.ContributionPercentage, o.TotalAmount, o.Status
        )).ToList();
    }

    private static EmployeeSeveranceSettlementDto MapToDto(PayrollEmployeeSeveranceSettlement s)
    {
        return new EmployeeSeveranceSettlementDto(
            s.Id, s.CompanyId, s.Folio, s.EmployeeId, s.EmployeeCode, s.EmployeeFullName,
            s.DepartmentName, s.PositionTitle, s.HireDate, s.TerminationDate,
            s.YearsOfService, s.DailySalary, s.IntegratedDailySalary, s.MonthlySalary,
            s.TerminationCauseId, s.TerminationCauseName, s.IsFullSeveranceIndemnity,
            s.WorkedDaysInPeriod, s.PendingSalaryAmount, s.ProportionalAguinaldoDays,
            s.ProportionalAguinaldoAmount, s.ProportionalVacationDays, s.ProportionalVacationAmount,
            s.ProportionalVacationPremiumAmount, s.ConstitutionalIndemnityAmount, s.TwentyDaysPerYearAmount,
            s.SeniorityPremiumAmount, s.OtherCompensationsAmount, s.TotalGrossPerceptions,
            s.ExemptPerceptions, s.TaxablePerceptions, s.IsrOrdinaryRetained, s.IsrSeveranceRetained,
            s.ImssEmployeeDeduction, s.InfonavitPendingDeduction, s.ScheduledLoansDeduction,
            s.OtherDeductionsAmount, s.TotalDeductions, s.NetFiscalPayable, s.NetNonFiscalPayable,
            s.TotalNetPayable, s.IsStampedCfdi, s.FiscalUuid, s.StampedAtUtc, s.PacProvider,
            s.CfdiXmlUrl, s.HmacAuthorizationToken, s.AuthorizedBy, s.AuthorizedAtUtc,
            s.LaborConciliationRatificationFolio, s.SettlementStatus, s.CreatedAtUtc,
            s.ConceptItems.Select(ci => new SeveranceSettlementConceptItemDto(
                ci.Id, ci.CompanyId, ci.SeveranceSettlementId, ci.ConceptCode, ci.ConceptName,
                ci.SatConceptCode, ci.ConceptType, ci.UnitsOrDays, ci.Amount,
                ci.TaxableAmount, ci.ExemptAmount, ci.IsFiscal, ci.Notes
            )).ToList()
        );
    }
}
