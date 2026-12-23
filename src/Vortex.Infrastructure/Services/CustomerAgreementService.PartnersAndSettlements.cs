using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CustomerAgreementService
{
    public async Task<Result<List<PartnerCarrierAgreementDto>>> GetPartnerCarrierAgreementsAsync(string? status = null, CancellationToken ct = default)
    {
        try
        {
            var query = _context.PartnerCarrierAgreements
                .Where(p => p.CompanyId == CurrentCompanyId && !p.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(p => p.Status == status);
            }

            var list = await query.OrderByDescending(p => p.CreatedAtUtc).ToListAsync(ct);
            var dtos = list.Select(p => new PartnerCarrierAgreementDto(
                Id: p.Id,
                CompanyId: p.CompanyId,
                PartnerCarrierFolio: p.PartnerCarrierFolio,
                PartnerId: p.PartnerId,
                PartnerName: p.PartnerName,
                PartnerRfc: p.PartnerRfc,
                AgreementType: p.AgreementType,
                CommissionPercentage: p.CommissionPercentage,
                RetentionPercentage: p.RetentionPercentage,
                AllowsAdvancePayment: p.AllowsAdvancePayment,
                MaxAdvancePercentage: p.MaxAdvancePercentage,
                RequiresGpsTracking: p.RequiresGpsTracking,
                RequiresCtpatCertification: p.RequiresCtpatCertification,
                PaymentTermDays: p.PaymentTermDays,
                Status: p.Status,
                CreatedAtUtc: p.CreatedAtUtc
            )).ToList();

            return Result<List<PartnerCarrierAgreementDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar convenios de aliados transportistas");
            return Result<List<PartnerCarrierAgreementDto>>.Failure($"Error al consultar aliados: {ex.Message}");
        }
    }

    public async Task<Result<PartnerCarrierAgreementDto>> CreatePartnerCarrierAgreementAsync(CreatePartnerCarrierAgreementDto dto, string username, CancellationToken ct = default)
    {
        var valResult = await _createPartnerValidator.ValidateAsync(dto, ct);
        if (!valResult.IsValid)
        {
            return Result<PartnerCarrierAgreementDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var count = await _context.PartnerCarrierAgreements.CountAsync(p => p.CompanyId == CurrentCompanyId, ct);
            var folio = $"CONV-ALI-{DateTime.UtcNow:yyyy}-{(count + 1):D4}";

            var entity = new PartnerCarrierAgreement
            {
                CompanyId = CurrentCompanyId,
                PartnerCarrierFolio = folio,
                PartnerId = dto.PartnerId,
                PartnerName = dto.PartnerName.Trim(),
                PartnerRfc = dto.PartnerRfc.Trim().ToUpperInvariant(),
                AgreementType = dto.AgreementType,
                CommissionPercentage = dto.CommissionPercentage,
                RetentionPercentage = dto.RetentionPercentage,
                AllowsAdvancePayment = dto.AllowsAdvancePayment,
                MaxAdvancePercentage = dto.MaxAdvancePercentage,
                RequiresGpsTracking = dto.RequiresGpsTracking || Policy.RequireGpsTrackingForPartnerAdvance,
                RequiresCtpatCertification = dto.RequiresCtpatCertification || Policy.RequirePartnerCtpatCertification,
                PaymentTermDays = dto.PaymentTermDays,
                Status = "ACTIVO",
                CreatedBy = username,
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.PartnerCarrierAgreements.Add(entity);
            await _context.SaveChangesAsync(ct);

            var resultDto = new PartnerCarrierAgreementDto(
                Id: entity.Id,
                CompanyId: entity.CompanyId,
                PartnerCarrierFolio: entity.PartnerCarrierFolio,
                PartnerId: entity.PartnerId,
                PartnerName: entity.PartnerName,
                PartnerRfc: entity.PartnerRfc,
                AgreementType: entity.AgreementType,
                CommissionPercentage: entity.CommissionPercentage,
                RetentionPercentage: entity.RetentionPercentage,
                AllowsAdvancePayment: entity.AllowsAdvancePayment,
                MaxAdvancePercentage: entity.MaxAdvancePercentage,
                RequiresGpsTracking: entity.RequiresGpsTracking,
                RequiresCtpatCertification: entity.RequiresCtpatCertification,
                PaymentTermDays: entity.PaymentTermDays,
                Status: entity.Status,
                CreatedAtUtc: entity.CreatedAtUtc
            );

            return Result<PartnerCarrierAgreementDto>.Success(resultDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear convenio de aliado para compañía {CompanyId}", CurrentCompanyId);
            return Result<PartnerCarrierAgreementDto>.Failure($"Error al crear convenio de aliado: {ex.Message}");
        }
    }

    public async Task<Result<List<B1FreightSettlementDto>>> GetB1SettlementsAsync(string? status = null, CancellationToken ct = default)
    {
        try
        {
            var query = _context.B1FreightSettlements
                .Where(s => s.CompanyId == CurrentCompanyId && !s.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(s => s.PaymentStatus == status);
            }

            var list = await query.OrderByDescending(s => s.CreatedAtUtc).ToListAsync(ct);
            var dtos = list.Select(s => new B1FreightSettlementDto(
                Id: s.Id,
                CompanyId: s.CompanyId,
                SettlementFolio: s.SettlementFolio,
                PartnerAgreementId: s.PartnerAgreementId,
                PartnerId: s.PartnerId,
                PartnerName: s.PartnerName,
                WaybillFolio: s.WaybillFolio,
                SubtotalMxn: s.SubtotalMxn,
                IvaPercentage: s.IvaPercentage,
                IvaAmountMxn: s.IvaAmountMxn,
                RetentionPercentage: s.RetentionPercentage,
                RetentionAmountMxn: s.RetentionAmountMxn,
                DieselAdvanceMxn: s.DieselAdvanceMxn,
                TollAdvanceMxn: s.TollAdvanceMxn,
                NetPayableMxn: s.NetPayableMxn,
                Currency: s.Currency,
                PaymentStatus: s.PaymentStatus,
                CxPInvoiceUuid: s.CxPInvoiceUuid,
                CreatedAtUtc: s.CreatedAtUtc
            )).ToList();

            return Result<List<B1FreightSettlementDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar liquidaciones B1");
            return Result<List<B1FreightSettlementDto>>.Failure($"Error al consultar liquidaciones B1: {ex.Message}");
        }
    }

    public async Task<Result<B1FreightSettlementDto>> CreateB1SettlementAsync(CreateB1FreightSettlementDto dto, string username, CancellationToken ct = default)
    {
        var valResult = await _createSettlementValidator.ValidateAsync(dto, ct);
        if (!valResult.IsValid)
        {
            return Result<B1FreightSettlementDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var partnerAgreement = await _context.PartnerCarrierAgreements
                .FirstOrDefaultAsync(p => p.CompanyId == CurrentCompanyId && p.Id == dto.PartnerAgreementId && !p.IsDeleted, ct);

            if (partnerAgreement == null)
                return Result<B1FreightSettlementDto>.Failure($"Convenio de aliado {dto.PartnerAgreementId} no encontrado.");

            var totalAdvances = dto.DieselAdvanceMxn + dto.TollAdvanceMxn;
            var (isAdvValid, advMsg) = Policy.ValidatePartnerAdvance(dto.SubtotalMxn, totalAdvances, dto.HasActiveGps, dto.IsCtpatCertified);
            if (!isAdvValid)
            {
                return Result<B1FreightSettlementDto>.Failure($"Rechazo de Anticipo por Política: {advMsg}");
            }

            var ivaAmount = Math.Round(dto.SubtotalMxn * (dto.IvaPercentage / 100m), 2);
            var retAmount = Math.Round(dto.SubtotalMxn * (dto.RetentionPercentage / 100m), 2);
            var netPayable = Math.Round(dto.SubtotalMxn + ivaAmount - retAmount - totalAdvances, 2);

            var count = await _context.B1FreightSettlements.CountAsync(s => s.CompanyId == CurrentCompanyId, ct);
            var folio = $"LIQ-B1-{DateTime.UtcNow:yyyy}-{(count + 1):D4}";

            var entity = new B1FreightSettlement
            {
                CompanyId = CurrentCompanyId,
                SettlementFolio = folio,
                PartnerAgreementId = dto.PartnerAgreementId,
                PartnerId = dto.PartnerId,
                PartnerName = dto.PartnerName.Trim(),
                WaybillFolio = dto.WaybillFolio.Trim(),
                SubtotalMxn = dto.SubtotalMxn,
                IvaPercentage = dto.IvaPercentage,
                IvaAmountMxn = ivaAmount,
                RetentionPercentage = dto.RetentionPercentage,
                RetentionAmountMxn = retAmount,
                DieselAdvanceMxn = dto.DieselAdvanceMxn,
                TollAdvanceMxn = dto.TollAdvanceMxn,
                NetPayableMxn = netPayable,
                Currency = dto.Currency,
                PaymentStatus = "PENDIENTE",
                CreatedBy = username,
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.B1FreightSettlements.Add(entity);
            await _context.SaveChangesAsync(ct);

            var resultDto = new B1FreightSettlementDto(
                Id: entity.Id,
                CompanyId: entity.CompanyId,
                SettlementFolio: entity.SettlementFolio,
                PartnerAgreementId: entity.PartnerAgreementId,
                PartnerId: entity.PartnerId,
                PartnerName: entity.PartnerName,
                WaybillFolio: entity.WaybillFolio,
                SubtotalMxn: entity.SubtotalMxn,
                IvaPercentage: entity.IvaPercentage,
                IvaAmountMxn: entity.IvaAmountMxn,
                RetentionPercentage: entity.RetentionPercentage,
                RetentionAmountMxn: entity.RetentionAmountMxn,
                DieselAdvanceMxn: entity.DieselAdvanceMxn,
                TollAdvanceMxn: entity.TollAdvanceMxn,
                NetPayableMxn: entity.NetPayableMxn,
                Currency: entity.Currency,
                PaymentStatus: entity.PaymentStatus,
                CxPInvoiceUuid: entity.CxPInvoiceUuid,
                CreatedAtUtc: entity.CreatedAtUtc
            );

            return Result<B1FreightSettlementDto>.Success(resultDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar liquidación B1");
            return Result<B1FreightSettlementDto>.Failure($"Error al crear liquidación B1: {ex.Message}");
        }
    }

    public async Task<Result<B1FreightSettlementDto>> AuthorizeB1SettlementAsync(AuthorizeB1SettlementDto dto, CancellationToken ct = default)
    {
        var valResult = await _authorizeSettlementValidator.ValidateAsync(dto, ct);
        if (!valResult.IsValid)
        {
            return Result<B1FreightSettlementDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var settlement = await _context.B1FreightSettlements
                .FirstOrDefaultAsync(s => s.CompanyId == CurrentCompanyId && s.Id == dto.SettlementId && !s.IsDeleted, ct);

            if (settlement == null)
                return Result<B1FreightSettlementDto>.Failure($"Liquidación B1 {dto.SettlementId} no encontrada.");

            settlement.PaymentStatus = "AUTORIZADO";
            settlement.CxPInvoiceUuid = dto.CxPInvoiceUuid.Trim();
            settlement.UpdatedBy = dto.AuthorizerUsername;
            settlement.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            var resultDto = new B1FreightSettlementDto(
                Id: settlement.Id,
                CompanyId: settlement.CompanyId,
                SettlementFolio: settlement.SettlementFolio,
                PartnerAgreementId: settlement.PartnerAgreementId,
                PartnerId: settlement.PartnerId,
                PartnerName: settlement.PartnerName,
                WaybillFolio: settlement.WaybillFolio,
                SubtotalMxn: settlement.SubtotalMxn,
                IvaPercentage: settlement.IvaPercentage,
                IvaAmountMxn: settlement.IvaAmountMxn,
                RetentionPercentage: settlement.RetentionPercentage,
                RetentionAmountMxn: settlement.RetentionAmountMxn,
                DieselAdvanceMxn: settlement.DieselAdvanceMxn,
                TollAdvanceMxn: settlement.TollAdvanceMxn,
                NetPayableMxn: settlement.NetPayableMxn,
                Currency: settlement.Currency,
                PaymentStatus: settlement.PaymentStatus,
                CxPInvoiceUuid: settlement.CxPInvoiceUuid,
                CreatedAtUtc: settlement.CreatedAtUtc
            );

            return Result<B1FreightSettlementDto>.Success(resultDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar liquidación B1 {SettlementId}", dto.SettlementId);
            return Result<B1FreightSettlementDto>.Failure($"Error al autorizar liquidación: {ex.Message}");
        }
    }

    public async Task<Result<List<AgreementAuditEntryDto>>> GetAgreementAuditLogAsync(int agreementId, CancellationToken ct = default)
    {
        try
        {
            var list = await _context.AgreementAuditEntries
                .Where(a => a.CompanyId == CurrentCompanyId && a.AgreementId == agreementId && !a.IsDeleted)
                .OrderByDescending(a => a.TimestampUtc)
                .ToListAsync(ct);

            var dtos = list.Select(a => new AgreementAuditEntryDto(
                Id: a.Id,
                CompanyId: a.CompanyId,
                AgreementId: a.AgreementId,
                ActionType: a.ActionType,
                PreviousStatus: a.PreviousStatus,
                NewStatus: a.NewStatus,
                PerformedBy: a.PerformedBy,
                TimestampUtc: a.TimestampUtc,
                DigitalSealSha256: a.DigitalSealSha256,
                Comments: a.Comments
            )).ToList();

            return Result<List<AgreementAuditEntryDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar bitácora de auditoría para convenio {AgreementId}", agreementId);
            return Result<List<AgreementAuditEntryDto>>.Failure($"Error al consultar auditoría: {ex.Message}");
        }
    }
}
