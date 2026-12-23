using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class VendorPortalService
{
    public async Task<Result<VendorComplianceDocumentDto>> UploadComplianceDocumentAsync(UploadComplianceDocumentRequest request, CancellationToken ct = default)
    {
        var validation = await _documentValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<VendorComplianceDocumentDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var document = new VendorComplianceDocument
        {
            CompanyId = request.CompanyId,
            VendorId = request.VendorId,
            DocumentType = request.DocumentType.Trim().ToUpperInvariant(),
            DocumentFolio = request.DocumentFolio.Trim(),
            FileName = request.FileName.Trim(),
            FileExtension = request.FileExtension.Trim().ToLowerInvariant(),
            FileUrl = request.FileUrl.Trim(),
            IssueDate = request.IssueDate,
            ExpiryDate = request.ExpiryDate,
            VerificationStatus = "PENDIENTE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "PORTAL_VENDOR"
        };

        _context.VendorComplianceDocuments.Add(document);
        await _context.SaveChangesAsync(ct);

        return Result<VendorComplianceDocumentDto>.Success(MapComplianceDoc(document));
    }

    public async Task<Result<VendorComplianceDocumentDto>> VerifyComplianceDocumentAsync(VerifyComplianceDocumentRequest request, CancellationToken ct = default)
    {
        var document = await _context.VendorComplianceDocuments.FindAsync(new object[] { request.DocumentId }, ct);
        if (document == null)
        {
            return Result<VendorComplianceDocumentDto>.Failure($"Documento con ID {request.DocumentId} no encontrado.");
        }

        document.VerificationStatus = request.VerificationStatus.Trim().ToUpperInvariant();
        document.RejectionReason = request.RejectionReason;
        document.VerifiedBy = request.VerifiedBy.Trim();
        document.VerifiedAtUtc = DateTime.UtcNow;
        document.UpdatedAtUtc = DateTime.UtcNow;
        document.UpdatedBy = request.VerifiedBy.Trim();

        await _context.SaveChangesAsync(ct);

        return Result<VendorComplianceDocumentDto>.Success(MapComplianceDoc(document));
    }

    public async Task<Result<VendorComplianceResult>> CheckVendorComplianceStatusAsync(int companyId, int vendorId, CancellationToken ct = default)
    {
        var documents = await _context.VendorComplianceDocuments
            .Where(d => d.CompanyId == companyId && d.VendorId == vendorId)
            .ToListAsync(ct);

        var policy = _policyProvider.GetPolicy<IVendorPortalPolicy>(companyId);
        var evaluation = policy.EvaluateCompliance(documents, DateTime.UtcNow);

        return Result<VendorComplianceResult>.Success(evaluation);
    }

    public async Task<Result<DockAppointmentDto>> ScheduleDockAppointmentAsync(ScheduleDockAppointmentRequest request, CancellationToken ct = default)
    {
        var validation = await _appointmentValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<DockAppointmentDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var complianceDocs = await _context.VendorComplianceDocuments
            .Where(d => d.CompanyId == request.CompanyId && d.VendorId == request.VendorId)
            .ToListAsync(ct);

        var policy = _policyProvider.GetPolicy<IVendorPortalPolicy>(request.CompanyId);
        var compliance = policy.EvaluateCompliance(complianceDocs, DateTime.UtcNow);

        if (!compliance.CanBookAppointments)
        {
            return Result<DockAppointmentDto>.Failure($"No se permite programar citas de descarga: Proveedor en estatus '{compliance.ComplianceLevel}'. {string.Join("; ", compliance.MissingOrExpiredDocuments)}");
        }

        var count = await _context.DockAppointments.CountAsync(d => d.CompanyId == request.CompanyId, ct);
        var folio = $"DOCK-{DateTime.UtcNow:yyyyMMdd}-{count + 1:D4}";

        var appointment = new DockAppointment
        {
            CompanyId = request.CompanyId,
            YardLocationId = request.YardLocationId,
            VendorId = request.VendorId,
            VendorPortalAccountId = request.VendorPortalAccountId,
            Folio = folio,
            AppointmentType = request.AppointmentType,
            ScheduledStartUtc = request.ScheduledStartUtc,
            ScheduledEndUtc = request.ScheduledEndUtc,
            AssignedDockDoor = request.AssignedDockDoor,
            VehiclePlates = request.VehiclePlates.Trim().ToUpperInvariant(),
            DriverName = request.DriverName.Trim(),
            DriverPhone = request.DriverPhone.Trim(),
            CargoDescription = request.CargoDescription.Trim(),
            PalletsOrPackagesCount = request.PalletsOrPackagesCount,
            PurchaseOrderId = request.PurchaseOrderId,
            AssignmentOrderId = request.AssignmentOrderId,
            Status = "PROGRAMADA",
            Remarks = request.Remarks.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "PORTAL_VENDOR"
        };

        _context.DockAppointments.Add(appointment);
        await _context.SaveChangesAsync(ct);

        return Result<DockAppointmentDto>.Success(MapDockAppointment(appointment));
    }

    public async Task<Result<DockAppointmentDto>> CheckInDockAppointmentAsync(CheckInDockAppointmentRequest request, CancellationToken ct = default)
    {
        var appointment = await _context.DockAppointments.FindAsync(new object[] { request.AppointmentId }, ct);
        if (appointment == null)
        {
            return Result<DockAppointmentDto>.Failure($"Cita con ID {request.AppointmentId} no encontrada.");
        }

        var policy = _policyProvider.GetPolicy<IVendorPortalPolicy>(appointment.CompanyId);
        var punctuality = policy.EvaluateDockPunctuality(appointment.ScheduledStartUtc, request.ActualArrivalUtc);

        appointment.ActualArrivalUtc = request.ActualArrivalUtc;
        appointment.CheckInBy = request.CheckInBy.Trim();
        appointment.Remarks = $"{appointment.Remarks} | Check-in: {punctuality.Message}".Trim(' ', '|');

        if (punctuality.Status == "CUARENTENA_PATIO")
        {
            appointment.Status = "CUARENTENA_PATIO";
        }
        else if (punctuality.IsAllowed)
        {
            appointment.Status = "EN_RAMPA";
        }
        else
        {
            appointment.Status = "NO_SHOW";
        }

        appointment.UpdatedAtUtc = DateTime.UtcNow;
        appointment.UpdatedBy = request.CheckInBy.Trim();

        await _context.SaveChangesAsync(ct);

        return Result<DockAppointmentDto>.Success(MapDockAppointment(appointment));
    }

    public async Task<Result<IReadOnlyList<DockAppointmentDto>>> GetDockAppointmentsAsync(int companyId, int? vendorId = null, CancellationToken ct = default)
    {
        var query = _context.DockAppointments.Where(d => d.CompanyId == companyId);
        if (vendorId.HasValue && vendorId.Value > 0)
        {
            query = query.Where(d => d.VendorId == vendorId.Value);
        }

        var list = await query.OrderByDescending(d => d.ScheduledStartUtc).ToListAsync(ct);
        return Result<IReadOnlyList<DockAppointmentDto>>.Success(list.Select(MapDockAppointment).ToList());
    }

    private static VendorComplianceDocumentDto MapComplianceDoc(VendorComplianceDocument d) =>
        new(d.Id, d.CompanyId, d.VendorId, d.DocumentType, d.DocumentFolio, d.FileName, d.FileExtension, d.FileUrl, d.IssueDate, d.ExpiryDate, d.VerificationStatus, d.RejectionReason, d.VerifiedBy, d.VerifiedAtUtc);

    private static DockAppointmentDto MapDockAppointment(DockAppointment a) =>
        new(a.Id, a.CompanyId, a.YardLocationId, a.VendorId, a.Folio, a.AppointmentType, a.ScheduledStartUtc, a.ScheduledEndUtc, a.ActualArrivalUtc, a.ActualDepartureUtc, a.AssignedDockDoor, a.VehiclePlates, a.DriverName, a.DriverPhone, a.CargoDescription, a.PalletsOrPackagesCount, a.PurchaseOrderId, a.AssignmentOrderId, a.Status, a.Remarks, a.CheckInBy);
}
