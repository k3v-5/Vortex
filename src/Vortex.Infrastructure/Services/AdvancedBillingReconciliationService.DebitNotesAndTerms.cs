using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.AdvancedBillingReconciliation.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class AdvancedBillingReconciliationService
{
    public async Task<Result<PagedResult<CustomerDebitNoteItemDto>>> GetDebitNotesAsync(
        int companyId,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.CustomerDebitNoteItems
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(d => d.CreatedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(d => new CustomerDebitNoteItemDto(
                d.Id,
                d.CompanyId,
                d.DebitNoteFolio,
                d.CustomerId,
                d.CustomerName,
                d.RelatedInvoiceId,
                d.RelatedInvoiceFolio,
                d.DebitReasonCategory,
                d.DebitAmount,
                d.TaxAmount,
                d.TotalAmount,
                d.Status,
                d.JustificationText,
                d.RequiresManagerApproval,
                d.IsApproved,
                d.ApprovedBy
            ))
            .ToListAsync(cancellationToken);

        return Result<PagedResult<CustomerDebitNoteItemDto>>.Success(
            new PagedResult<CustomerDebitNoteItemDto>(items, totalCount, pageNumber, pageSize));
    }

    public async Task<Result<CustomerDebitNoteItemDto>> CreateDebitNoteAsync(CreateCustomerDebitNoteCommand command, CancellationToken cancellationToken = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<IAdvancedBillingReconciliationPolicy>(command.CompanyId);

        var requiresApproval = policy.RequiresDebitNoteApproval(command.DebitAmount);

        var debitNote = new CustomerDebitNoteItem
        {
            CompanyId = command.CompanyId,
            DebitNoteFolio = command.DebitNoteFolio,
            CustomerId = command.CustomerId,
            CustomerName = command.CustomerName,
            RelatedInvoiceId = command.RelatedInvoiceId,
            RelatedInvoiceFolio = command.RelatedInvoiceFolio,
            DebitReasonCategory = command.DebitReasonCategory,
            DebitAmount = command.DebitAmount,
            TaxAmount = command.TaxAmount,
            TotalAmount = command.DebitAmount + command.TaxAmount,
            Status = "ACTIVA",
            JustificationText = command.JustificationText,
            RequiresManagerApproval = requiresApproval,
            IsApproved = !requiresApproval,
            ApprovedBy = requiresApproval ? null : "AUTO_POLICY",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "DEBIT_NOTE_CREATOR"
        };

        _dbContext.CustomerDebitNoteItems.Add(debitNote);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new CustomerDebitNoteItemDto(
            debitNote.Id,
            debitNote.CompanyId,
            debitNote.DebitNoteFolio,
            debitNote.CustomerId,
            debitNote.CustomerName,
            debitNote.RelatedInvoiceId,
            debitNote.RelatedInvoiceFolio,
            debitNote.DebitReasonCategory,
            debitNote.DebitAmount,
            debitNote.TaxAmount,
            debitNote.TotalAmount,
            debitNote.Status,
            debitNote.JustificationText,
            debitNote.RequiresManagerApproval,
            debitNote.IsApproved,
            debitNote.ApprovedBy
        );

        return Result<CustomerDebitNoteItemDto>.Success(dto);
    }

    public async Task<Result<CustomerDebitNoteItemDto>> ApproveDebitNoteAsync(ApproveCustomerDebitNoteCommand command, CancellationToken cancellationToken = default)
    {
        var debitNote = await _dbContext.CustomerDebitNoteItems
            .FirstOrDefaultAsync(d => d.Id == command.Id, cancellationToken);

        if (debitNote == null)
            return Result<CustomerDebitNoteItemDto>.Failure($"Nota de Cargo ID {command.Id} no encontrada.");

        debitNote.IsApproved = true;
        debitNote.ApprovedBy = command.ApprovedBy;
        debitNote.UpdatedAtUtc = DateTime.UtcNow;
        debitNote.UpdatedBy = command.ApprovedBy;

        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new CustomerDebitNoteItemDto(
            debitNote.Id,
            debitNote.CompanyId,
            debitNote.DebitNoteFolio,
            debitNote.CustomerId,
            debitNote.CustomerName,
            debitNote.RelatedInvoiceId,
            debitNote.RelatedInvoiceFolio,
            debitNote.DebitReasonCategory,
            debitNote.DebitAmount,
            debitNote.TaxAmount,
            debitNote.TotalAmount,
            debitNote.Status,
            debitNote.JustificationText,
            debitNote.RequiresManagerApproval,
            debitNote.IsApproved,
            debitNote.ApprovedBy
        );

        return Result<CustomerDebitNoteItemDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<BillingFrequencyScheduleDto>>> GetBillingFrequencySchedulesAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.BillingFrequencySchedules
            .AsNoTracking()
            .Where(f => f.CompanyId == companyId)
            .OrderBy(f => f.CustomerName)
            .Select(f => new BillingFrequencyScheduleDto(
                f.Id,
                f.CompanyId,
                f.CustomerId,
                f.CustomerName,
                f.FrequencyCode,
                f.FrequencyDescription,
                f.CutoffDay,
                f.PaymentTermsDays,
                f.PreferredPaymentMethod,
                f.PreferredPaymentForm,
                f.BillingContactEmail,
                f.IsActive
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<BillingFrequencyScheduleDto>>.Success(items);
    }

    public async Task<Result<BillingFrequencyScheduleDto>> CreateBillingFrequencyScheduleAsync(CreateBillingFrequencyCommand command, CancellationToken cancellationToken = default)
    {
        var schedule = new BillingFrequencySchedule
        {
            CompanyId = command.CompanyId,
            CustomerId = command.CustomerId,
            CustomerName = command.CustomerName,
            FrequencyCode = command.FrequencyCode,
            FrequencyDescription = command.FrequencyDescription,
            CutoffDay = command.CutoffDay,
            PaymentTermsDays = command.PaymentTermsDays,
            PreferredPaymentMethod = command.PreferredPaymentMethod,
            PreferredPaymentForm = command.PreferredPaymentForm,
            BillingContactEmail = command.BillingContactEmail,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "FREQUENCY_CONFIG"
        };

        _dbContext.BillingFrequencySchedules.Add(schedule);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new BillingFrequencyScheduleDto(
            schedule.Id,
            schedule.CompanyId,
            schedule.CustomerId,
            schedule.CustomerName,
            schedule.FrequencyCode,
            schedule.FrequencyDescription,
            schedule.CutoffDay,
            schedule.PaymentTermsDays,
            schedule.PreferredPaymentMethod,
            schedule.PreferredPaymentForm,
            schedule.BillingContactEmail,
            schedule.IsActive
        );

        return Result<BillingFrequencyScheduleDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<PaymentTermsCategoryDto>>> GetPaymentTermsCategoriesAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.PaymentTermsCategories
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId)
            .OrderBy(p => p.CreditDays)
            .Select(p => new PaymentTermsCategoryDto(
                p.Id,
                p.CompanyId,
                p.TermsCode,
                p.TermsName,
                p.CreditDays,
                p.DefaultPaymentMethod,
                p.RequiresCreditApproval,
                p.MaxCreditLimit,
                p.IsActive
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<PaymentTermsCategoryDto>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<VendorBillingObservationIncidentDto>>> GetVendorBillingObservationsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.VendorBillingObservationIncidents
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId)
            .OrderByDescending(v => v.CreatedAtUtc)
            .Select(v => new VendorBillingObservationIncidentDto(
                v.Id,
                v.CompanyId,
                v.VendorId,
                v.VendorRfc,
                v.VendorName,
                v.InvoiceFolio,
                v.SatUuid,
                v.ObservationCategory,
                v.ObservationDetails,
                v.DiscrepancyAmount,
                v.ResolutionStatus,
                v.ResolutionNotes
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<VendorBillingObservationIncidentDto>>.Success(items);
    }

    public async Task<Result<VendorBillingObservationIncidentDto>> CreateVendorBillingObservationAsync(CreateVendorObservationCommand command, CancellationToken cancellationToken = default)
    {
        var incident = new VendorBillingObservationIncident
        {
            CompanyId = command.CompanyId,
            VendorId = command.VendorId,
            VendorRfc = command.VendorRfc,
            VendorName = command.VendorName,
            InvoiceFolio = command.InvoiceFolio,
            SatUuid = command.SatUuid,
            ObservationCategory = command.ObservationCategory,
            ObservationDetails = command.ObservationDetails,
            DiscrepancyAmount = command.DiscrepancyAmount,
            ResolutionStatus = "EN_REVISION",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "VENDOR_AUDITOR"
        };

        _dbContext.VendorBillingObservationIncidents.Add(incident);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new VendorBillingObservationIncidentDto(
            incident.Id,
            incident.CompanyId,
            incident.VendorId,
            incident.VendorRfc,
            incident.VendorName,
            incident.InvoiceFolio,
            incident.SatUuid,
            incident.ObservationCategory,
            incident.ObservationDetails,
            incident.DiscrepancyAmount,
            incident.ResolutionStatus,
            incident.ResolutionNotes
        );

        return Result<VendorBillingObservationIncidentDto>.Success(dto);
    }
}
