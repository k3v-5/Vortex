using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.Accounting.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class ErpAccountingService
{
    public async Task<IReadOnlyList<InterAccountFundTransferDto>> GetInterAccountTransfersAsync(int companyId)
    {
        return await _context.InterAccountFundTransfers
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId)
            .OrderByDescending(e => e.TransferDateUtc)
            .Select(e => new InterAccountFundTransferDto(
                e.Id, e.CompanyId, e.TransferFolio, e.SourceBankAccountId,
                e.SourceAccountNumber, e.DestinationBankAccountId, e.DestinationAccountNumber,
                e.TransferAmountMxn, e.CurrencyCode, e.ExchangeRate, e.TransferDateUtc,
                e.BankingReference, e.Status, e.AuthorizationUser, e.Remarks, e.CreatedAtUtc))
            .ToListAsync();
    }

    public async Task<InterAccountFundTransferDto> ExecuteInterAccountTransferAsync(ExecuteInterAccountTransferRequest request, int companyId)
    {
        var policy = _policyProvider.GetPolicy<IErpAccountingPolicy>(companyId);
        var transferLimit = policy.GetInterAccountTransferLimitWithoutDualAuth();

        var initialStatus = "APLICADO";
        if (request.TransferAmountMxn > transferLimit && string.IsNullOrWhiteSpace(request.AuthorizationUser))
        {
            initialStatus = "PENDIENTE";
        }

        var transfer = new InterAccountFundTransfer
        {
            CompanyId = companyId,
            TransferFolio = request.TransferFolio,
            SourceBankAccountId = request.SourceBankAccountId,
            SourceAccountNumber = request.SourceAccountNumber,
            DestinationBankAccountId = request.DestinationBankAccountId,
            DestinationAccountNumber = request.DestinationAccountNumber,
            TransferAmountMxn = request.TransferAmountMxn,
            CurrencyCode = request.CurrencyCode,
            ExchangeRate = 1.0m,
            TransferDateUtc = DateTime.UtcNow,
            BankingReference = request.BankingReference,
            Status = initialStatus,
            AuthorizationUser = request.AuthorizationUser,
            Remarks = request.Remarks
        };
        _context.InterAccountFundTransfers.Add(transfer);
        await _context.SaveChangesAsync();

        return new InterAccountFundTransferDto(
            transfer.Id, transfer.CompanyId, transfer.TransferFolio, transfer.SourceBankAccountId,
            transfer.SourceAccountNumber, transfer.DestinationBankAccountId, transfer.DestinationAccountNumber,
            transfer.TransferAmountMxn, transfer.CurrencyCode, transfer.ExchangeRate, transfer.TransferDateUtc,
            transfer.BankingReference, transfer.Status, transfer.AuthorizationUser, transfer.Remarks, transfer.CreatedAtUtc);
    }

    public async Task<IReadOnlyList<FinancialBillingCutoffDto>> GetFinancialCutoffsAsync(int companyId)
    {
        return await _context.FinancialBillingCutoffs
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId)
            .OrderByDescending(e => e.CutoffDateUtc)
            .Select(e => new FinancialBillingCutoffDto(
                e.Id, e.CompanyId, e.CutoffFolio, e.CutoffDateUtc, e.CutoffType,
                e.PeriodYear, e.TotalOrdersCount, e.TotalBilledMxn, e.TotalCollectedMxn,
                e.PendingBalanceMxn, e.Status, e.ApprovedBy, e.CreatedAtUtc))
            .ToListAsync();
    }

    public async Task<FinancialBillingCutoffDto> CreateFinancialCutoffAsync(CreateFinancialBillingCutoffRequest request, int companyId)
    {
        var pending = Math.Max(0, request.TotalBilledMxn - request.TotalCollectedMxn);
        var cutoff = new FinancialBillingCutoff
        {
            CompanyId = companyId,
            CutoffFolio = request.CutoffFolio,
            CutoffDateUtc = request.CutoffDateUtc,
            CutoffType = request.CutoffType,
            PeriodYear = request.PeriodYear,
            TotalOrdersCount = request.TotalOrdersCount,
            TotalBilledMxn = request.TotalBilledMxn,
            TotalCollectedMxn = request.TotalCollectedMxn,
            PendingBalanceMxn = pending,
            Status = "CERRADO",
            ApprovedBy = request.ApprovedBy
        };
        _context.FinancialBillingCutoffs.Add(cutoff);
        await _context.SaveChangesAsync();

        return new FinancialBillingCutoffDto(
            cutoff.Id, cutoff.CompanyId, cutoff.CutoffFolio, cutoff.CutoffDateUtc,
            cutoff.CutoffType, cutoff.PeriodYear, cutoff.TotalOrdersCount, cutoff.TotalBilledMxn,
            cutoff.TotalCollectedMxn, cutoff.PendingBalanceMxn, cutoff.Status, cutoff.ApprovedBy, cutoff.CreatedAtUtc);
    }

    public async Task<IReadOnlyList<LogisticsAgingBalanceItemDto>> GetLogisticsAgingBalancesAsync(int companyId)
    {
        return await _context.LogisticsAgingBalanceItems
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId)
            .OrderByDescending(e => e.DaysOverdue)
            .Select(e => new LogisticsAgingBalanceItemDto(
                e.Id, e.CompanyId, e.ClientId, e.ClientName, e.InvoiceId,
                e.InvoiceFolio, e.FiscalUuid, e.InvoiceDateUtc, e.DueDateUtc,
                e.TotalAmountMxn, e.CurrentBalanceMxn, e.DaysOverdue, e.AgingBucket,
                e.LastPaymentDateUtc, e.CreatedAtUtc))
            .ToListAsync();
    }

    public async Task<LogisticsAgingBalanceItemDto> RegisterLogisticsAgingBalanceAsync(RegisterLogisticsAgingBalanceRequest request, int companyId)
    {
        var overdueDays = (int)(DateTime.UtcNow.Date - request.DueDateUtc.Date).TotalDays;
        if (overdueDays < 0) overdueDays = 0;

        var bucket = overdueDays switch
        {
            0 => "CORRIENTE",
            <= 30 => "1_30_DIAS",
            <= 60 => "31_60_DIAS",
            <= 90 => "61_90_DIAS",
            _ => "MAS_90_DIAS"
        };

        var item = new LogisticsAgingBalanceItem
        {
            CompanyId = companyId,
            ClientId = request.ClientId,
            ClientName = request.ClientName,
            InvoiceId = request.InvoiceId,
            InvoiceFolio = request.InvoiceFolio,
            FiscalUuid = request.FiscalUuid,
            InvoiceDateUtc = request.InvoiceDateUtc,
            DueDateUtc = request.DueDateUtc,
            TotalAmountMxn = request.TotalAmountMxn,
            CurrentBalanceMxn = request.CurrentBalanceMxn,
            DaysOverdue = overdueDays,
            AgingBucket = bucket
        };
        _context.LogisticsAgingBalanceItems.Add(item);
        await _context.SaveChangesAsync();

        return new LogisticsAgingBalanceItemDto(
            item.Id, item.CompanyId, item.ClientId, item.ClientName, item.InvoiceId,
            item.InvoiceFolio, item.FiscalUuid, item.InvoiceDateUtc, item.DueDateUtc,
            item.TotalAmountMxn, item.CurrentBalanceMxn, item.DaysOverdue, item.AgingBucket,
            item.LastPaymentDateUtc, item.CreatedAtUtc);
    }

    public async Task<IReadOnlyList<CorporateExpenseCardDto>> GetCorporateExpenseCardsAsync(int companyId)
    {
        return await _context.CorporateExpenseCards
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId)
            .OrderBy(e => e.CardNumberMasked)
            .Select(e => new CorporateExpenseCardDto(
                e.Id, e.CompanyId, e.CardNumberMasked, e.BankOrVendorName,
                e.CardType, e.CreditLimitMxn, e.CurrentBalanceMxn,
                e.AssignedEmployeeId, e.AssignedEmployeeName, e.ExpirationDateUtc,
                e.Status, e.CreatedAtUtc))
            .ToListAsync();
    }

    public async Task<CorporateExpenseCardDto> CreateCorporateExpenseCardAsync(CreateCorporateExpenseCardRequest request, int companyId)
    {
        var card = new CorporateExpenseCard
        {
            CompanyId = companyId,
            CardNumberMasked = request.CardNumberMasked,
            BankOrVendorName = request.BankOrVendorName,
            CardType = request.CardType,
            CreditLimitMxn = request.CreditLimitMxn,
            CurrentBalanceMxn = 0,
            ExpirationDateUtc = request.ExpirationDateUtc,
            Status = "ACTIVA"
        };
        _context.CorporateExpenseCards.Add(card);
        await _context.SaveChangesAsync();

        return new CorporateExpenseCardDto(
            card.Id, card.CompanyId, card.CardNumberMasked, card.BankOrVendorName,
            card.CardType, card.CreditLimitMxn, card.CurrentBalanceMxn, card.AssignedEmployeeId,
            card.AssignedEmployeeName, card.ExpirationDateUtc, card.Status, card.CreatedAtUtc);
    }

    public async Task<IReadOnlyList<ExpenseCardAssignmentDto>> GetCardAssignmentsAsync(int cardId, int companyId)
    {
        return await _context.ExpenseCardAssignments
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && e.CardId == cardId)
            .OrderByDescending(e => e.AssignmentDateUtc)
            .Select(e => new ExpenseCardAssignmentDto(
                e.Id, e.CompanyId, e.CardId, e.CardNumberMasked, e.EmployeeId,
                e.EmployeeName, e.AssignmentDateUtc, e.ReleaseDateUtc, e.AssignedBy,
                e.DailySpendingLimitMxn, e.IsPrimaryCard, e.Notes, e.CreatedAtUtc))
            .ToListAsync();
    }

    public async Task<ExpenseCardAssignmentDto> AssignExpenseCardAsync(AssignExpenseCardRequest request, int companyId)
    {
        var card = await _context.CorporateExpenseCards.FirstOrDefaultAsync(c => c.Id == request.CardId && c.CompanyId == companyId)
            ?? throw new InvalidOperationException($"La tarjeta corporativa {request.CardId} no existe.");

        card.AssignedEmployeeId = request.EmployeeId;
        card.AssignedEmployeeName = request.EmployeeName;

        var assignment = new ExpenseCardAssignment
        {
            CompanyId = companyId,
            CardId = card.Id,
            CardNumberMasked = card.CardNumberMasked,
            EmployeeId = request.EmployeeId,
            EmployeeName = request.EmployeeName,
            AssignmentDateUtc = DateTime.UtcNow,
            AssignedBy = request.AssignedBy,
            DailySpendingLimitMxn = request.DailySpendingLimitMxn,
            IsPrimaryCard = true,
            Notes = request.Notes
        };
        _context.ExpenseCardAssignments.Add(assignment);
        await _context.SaveChangesAsync();

        return new ExpenseCardAssignmentDto(
            assignment.Id, assignment.CompanyId, assignment.CardId, assignment.CardNumberMasked,
            assignment.EmployeeId, assignment.EmployeeName, assignment.AssignmentDateUtc,
            assignment.ReleaseDateUtc, assignment.AssignedBy, assignment.DailySpendingLimitMxn,
            assignment.IsPrimaryCard, assignment.Notes, assignment.CreatedAtUtc);
    }
}
