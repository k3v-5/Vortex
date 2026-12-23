using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.CommercialPortal.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class CommercialPortalService
{
    public async Task<Result<List<PortalUserAccessDto>>> GetPortalUsersAsync(int? accountId = null, int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var cid = companyId ?? 1;
            var query = _context.B2bPortalUserAccesses
                .AsNoTracking()
                .Include(u => u.CommercialAccount)
                .Where(u => u.CompanyId == cid);

            if (accountId.HasValue)
            {
                query = query.Where(u => u.CommercialAccountId == accountId.Value);
            }

            var users = await query
                .OrderBy(u => u.FullName)
                .Select(u => new PortalUserAccessDto(
                    u.Id,
                    u.CompanyId,
                    u.CommercialAccountId,
                    u.CommercialAccount != null ? u.CommercialAccount.LegalBusinessName : "N/A",
                    u.Username,
                    u.FullName,
                    u.Email,
                    u.UserRole,
                    u.IsActive,
                    u.IsMfaRequired,
                    u.LastLoginAtUtc,
                    u.AssignedExecutiveEmployeeName,
                    u.PhoneNumber,
                    u.CreatedAtUtc
                ))
                .ToListAsync(ct);

            return Result<List<PortalUserAccessDto>>.Success(users);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener usuarios del portal B2B");
            return Result<List<PortalUserAccessDto>>.Failure($"Error al obtener usuarios: {ex.Message}");
        }
    }

    public async Task<Result<PortalUserAccessDto>> CreatePortalUserAccessAsync(
        RegisterPortalUserAccessRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var accountExists = await _context.B2bCommercialAccounts
                .AnyAsync(a => a.Id == request.CommercialAccountId && a.CompanyId == companyId, ct);

            if (!accountExists)
            {
                return Result<PortalUserAccessDto>.Failure($"La cuenta comercial asociada no existe.");
            }

            var usernameExists = await _context.B2bPortalUserAccesses
                .AnyAsync(u => u.CompanyId == companyId && u.Username == request.Username, ct);

            if (usernameExists)
            {
                return Result<PortalUserAccessDto>.Failure($"El usuario '{request.Username}' ya está registrado en el portal.");
            }

            var hash = ComputeSha256(request.InitialPassword);

            var portalUser = new B2bPortalUserAccess
            {
                CompanyId = companyId,
                CommercialAccountId = request.CommercialAccountId,
                Username = request.Username.Trim().ToLowerInvariant(),
                FullName = request.FullName.Trim(),
                Email = request.Email.Trim().ToLowerInvariant(),
                PasswordHashSha256 = hash,
                UserRole = request.UserRole,
                IsActive = true,
                IsMfaRequired = request.IsMfaRequired,
                AssignedExecutiveEmployeeName = request.AssignedExecutiveEmployeeName,
                PhoneNumber = request.PhoneNumber,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.B2bPortalUserAccesses.Add(portalUser);
            await _context.SaveChangesAsync(ct);

            var account = await _context.B2bCommercialAccounts
                .AsNoTracking()
                .FirstAsync(a => a.Id == request.CommercialAccountId, ct);

            var dto = new PortalUserAccessDto(
                portalUser.Id,
                portalUser.CompanyId,
                portalUser.CommercialAccountId,
                account.LegalBusinessName,
                portalUser.Username,
                portalUser.FullName,
                portalUser.Email,
                portalUser.UserRole,
                portalUser.IsActive,
                portalUser.IsMfaRequired,
                portalUser.LastLoginAtUtc,
                portalUser.AssignedExecutiveEmployeeName,
                portalUser.PhoneNumber,
                portalUser.CreatedAtUtc
            );

            return Result<PortalUserAccessDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar acceso a portal para usuario {Username}", request.Username);
            return Result<PortalUserAccessDto>.Failure($"Error al registrar usuario: {ex.Message}");
        }
    }

    public async Task<Result<List<DeliveryEvidenceDto>>> GetDeliveryEvidencesAsync(
        int? accountId = null,
        string? shippingOrderFolio = null,
        int? companyId = null,
        CancellationToken ct = default)
    {
        try
        {
            var cid = companyId ?? 1;
            var query = _context.B2bDeliveryEvidences
                .AsNoTracking()
                .Include(e => e.CommercialAccount)
                .Where(e => e.CompanyId == cid);

            if (accountId.HasValue)
            {
                query = query.Where(e => e.CommercialAccountId == accountId.Value);
            }

            if (!string.IsNullOrWhiteSpace(shippingOrderFolio))
            {
                var folio = shippingOrderFolio.Trim();
                query = query.Where(e => e.ShippingOrderFolio == folio);
            }

            var evidences = await query
                .OrderByDescending(e => e.DeliveryTimestampUtc)
                .Select(e => new DeliveryEvidenceDto(
                    e.Id,
                    e.CompanyId,
                    e.CommercialAccountId,
                    e.CommercialAccount != null ? e.CommercialAccount.LegalBusinessName : "N/A",
                    e.EvidenceFolio,
                    e.ShippingOrderFolio,
                    e.InvoiceFolio,
                    e.EvidenceType,
                    e.FileName,
                    e.StorageUrl,
                    e.FileSha256Hash,
                    e.DeliveryTimestampUtc,
                    e.ReceiverPersonName,
                    e.DeliveryLocationAddress,
                    e.Latitude,
                    e.Longitude,
                    e.IsVerified,
                    e.VerifiedBy,
                    e.Notes,
                    e.CreatedAtUtc
                ))
                .ToListAsync(ct);

            return Result<List<DeliveryEvidenceDto>>.Success(evidences);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener evidencias de entrega");
            return Result<List<DeliveryEvidenceDto>>.Failure($"Error al obtener evidencias: {ex.Message}");
        }
    }

    public async Task<Result<DeliveryEvidenceDto>> UploadDeliveryEvidenceAsync(
        UploadDeliveryEvidenceRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ICommercialPortalPolicy>(companyId);

            var account = await _context.B2bCommercialAccounts
                .FirstOrDefaultAsync(a => a.Id == request.CommercialAccountId && a.CompanyId == companyId, ct);

            if (account == null)
            {
                return Result<DeliveryEvidenceDto>.Failure($"La cuenta comercial asociada no existe.");
            }

            var hash = ComputeSha256($"{request.ShippingOrderFolio}|{request.ReceiverPersonName}|{DateTime.UtcNow:O}|{request.StorageUrl}");
            var folio = $"EVD-{DateTime.UtcNow:yyyyMM}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

            var evidence = new B2bDeliveryEvidence
            {
                CompanyId = companyId,
                CommercialAccountId = request.CommercialAccountId,
                EvidenceFolio = folio,
                ShippingOrderFolio = request.ShippingOrderFolio.Trim(),
                InvoiceFolio = request.InvoiceFolio?.Trim(),
                EvidenceType = request.EvidenceType,
                FileName = request.FileName.Trim(),
                StorageUrl = request.StorageUrl.Trim(),
                FileSha256Hash = hash,
                DeliveryTimestampUtc = DateTime.UtcNow,
                ReceiverPersonName = request.ReceiverPersonName.Trim(),
                DeliveryLocationAddress = request.DeliveryLocationAddress,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                IsVerified = true,
                VerifiedBy = user,
                Notes = request.Notes,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            if (!policy.ValidateDeliveryEvidence(evidence, out var validationError))
            {
                return Result<DeliveryEvidenceDto>.Failure($"Validación de política comercial fallida: {validationError}");
            }

            _context.B2bDeliveryEvidences.Add(evidence);
            await _context.SaveChangesAsync(ct);

            var dto = new DeliveryEvidenceDto(
                evidence.Id,
                evidence.CompanyId,
                evidence.CommercialAccountId,
                account.LegalBusinessName,
                evidence.EvidenceFolio,
                evidence.ShippingOrderFolio,
                evidence.InvoiceFolio,
                evidence.EvidenceType,
                evidence.FileName,
                evidence.StorageUrl,
                evidence.FileSha256Hash,
                evidence.DeliveryTimestampUtc,
                evidence.ReceiverPersonName,
                evidence.DeliveryLocationAddress,
                evidence.Latitude,
                evidence.Longitude,
                evidence.IsVerified,
                evidence.VerifiedBy,
                evidence.Notes,
                evidence.CreatedAtUtc
            );

            return Result<DeliveryEvidenceDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar evidencia de entrega para orden {OrderFolio}", request.ShippingOrderFolio);
            return Result<DeliveryEvidenceDto>.Failure($"Error al guardar evidencia: {ex.Message}");
        }
    }
}
