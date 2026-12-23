using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class VendorPortalService : IVendorPortalService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateVendorPortalAccountRequest> _accountValidator;
    private readonly IValidator<UploadComplianceDocumentRequest> _documentValidator;
    private readonly IValidator<ScheduleDockAppointmentRequest> _appointmentValidator;
    private readonly IValidator<SubmitPreInvoiceRequest> _preInvoiceValidator;
    private readonly IValidator<AddSubmissionObservationRequest> _observationValidator;

    public VendorPortalService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateVendorPortalAccountRequest> accountValidator,
        IValidator<UploadComplianceDocumentRequest> documentValidator,
        IValidator<ScheduleDockAppointmentRequest> appointmentValidator,
        IValidator<SubmitPreInvoiceRequest> preInvoiceValidator,
        IValidator<AddSubmissionObservationRequest> observationValidator)
    {
        _context = context;
        _policyProvider = policyProvider;
        _accountValidator = accountValidator;
        _documentValidator = documentValidator;
        _appointmentValidator = appointmentValidator;
        _preInvoiceValidator = preInvoiceValidator;
        _observationValidator = observationValidator;
    }

    public async Task<Result<VendorPortalAccountDto>> CreateAccountAsync(CreateVendorPortalAccountRequest request, CancellationToken ct = default)
    {
        var validation = await _accountValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<VendorPortalAccountDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var exists = await _context.VendorPortalAccounts
            .AnyAsync(a => a.CompanyId == request.CompanyId && a.UserName.ToLower() == request.UserName.ToLower(), ct);

        if (exists)
        {
            return Result<VendorPortalAccountDto>.Failure($"Ya existe una cuenta con el usuario '{request.UserName}' en esta empresa.");
        }

        var account = new VendorPortalAccount
        {
            CompanyId = request.CompanyId,
            VendorId = request.VendorId,
            UserName = request.UserName.Trim(),
            PasswordHash = HashPassword(request.Password),
            ContactName = request.ContactName.Trim(),
            ContactEmail = request.ContactEmail.Trim(),
            ContactPhone = request.ContactPhone.Trim(),
            IsActive = true,
            CanScheduleDocks = request.CanScheduleDocks,
            CanSubmitInvoices = request.CanSubmitInvoices,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _context.VendorPortalAccounts.Add(account);
        await _context.SaveChangesAsync(ct);

        return Result<VendorPortalAccountDto>.Success(new VendorPortalAccountDto(
            account.Id,
            account.CompanyId,
            account.VendorId,
            account.UserName,
            account.ContactName,
            account.ContactEmail,
            account.ContactPhone,
            account.IsActive,
            account.CanScheduleDocks,
            account.CanSubmitInvoices,
            account.LastLoginAtUtc,
            account.CreatedAtUtc
        ));
    }

    public async Task<Result<VendorPortalDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default)
    {
        var activeAccounts = await _context.VendorPortalAccounts.CountAsync(a => a.CompanyId == companyId && a.IsActive, ct);
        var pendingDocs = await _context.VendorComplianceDocuments.CountAsync(d => d.CompanyId == companyId && d.VerificationStatus == "PENDIENTE", ct);

        var today = DateTime.UtcNow.Date;
        var scheduledAppointmentsToday = await _context.DockAppointments.CountAsync(d => d.CompanyId == companyId && d.ScheduledStartUtc.Date == today, ct);

        var pendingPreInvoices = await _context.VendorPreInvoiceSubmissions.CountAsync(s => s.CompanyId == companyId && (s.Status == "CARGADA" || s.Status == "PRE_VALIDADA"), ct);

        var approvedMonthSubmissions = await _context.VendorPreInvoiceSubmissions
            .Where(s => s.CompanyId == companyId && s.Status == "APROBADA_CXP" && s.AuthorizedAtUtc.HasValue && s.AuthorizedAtUtc.Value.Month == DateTime.UtcNow.Month)
            .ToListAsync(ct);

        var approvedCount = approvedMonthSubmissions.Count;
        var approvedAmount = approvedMonthSubmissions.Sum(s => s.Total);

        return Result<VendorPortalDashboardSummaryDto>.Success(new VendorPortalDashboardSummaryDto(
            activeAccounts,
            pendingDocs,
            scheduledAppointmentsToday,
            pendingPreInvoices,
            approvedCount,
            approvedAmount
        ));
    }

    private static string HashPassword(string password)
    {
        return Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(password);
    }
}
