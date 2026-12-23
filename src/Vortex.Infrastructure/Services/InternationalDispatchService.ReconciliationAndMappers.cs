using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class InternationalDispatchService
{
    public async Task<Result<List<ManeuverVoucherReconciliationDto>>> GetReconciliationsAsync(
        int companyId,
        string? filter = null,
        VoucherReconciliationStatus? status = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken ct = default)
    {
        var query = _context.ManeuverVoucherReconciliations
            .Include(r => r.ManeuverVoucher)
            .Where(r => r.CompanyId == companyId);

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        if (startDate.HasValue)
        {
            query = query.Where(r => r.ReconciliationDateUtc >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(r => r.ReconciliationDateUtc <= endDate.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var f = filter.Trim().ToLower();
            query = query.Where(r => r.Folio.ToLower().Contains(f) ||
                                     r.ProviderName.ToLower().Contains(f) ||
                                     r.InvoiceUuid.ToLower().Contains(f) ||
                                     r.ManeuverVoucherFolio.ToLower().Contains(f));
        }

        var reconciliations = await query.OrderByDescending(r => r.ReconciliationDateUtc).ToListAsync(ct);
        var dtos = reconciliations.Select(MapReconciliationToDto).ToList();

        return Result<List<ManeuverVoucherReconciliationDto>>.Success(dtos);
    }

    public async Task<Result<ManeuverVoucherReconciliationDto>> CreateReconciliationAsync(CreateManeuverVoucherReconciliationDto dto, CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<IInternationalDispatchPolicy>(dto.CompanyId);

        var voucher = await _context.CustomsManeuverVouchers.FirstOrDefaultAsync(v => v.Id == dto.ManeuverVoucherId, ct);
        if (voucher == null)
            return Result<ManeuverVoucherReconciliationDto>.Failure("Vale de maniobra no encontrado.");

        if (voucher.Status != ManeuverVoucherStatus.Autorizado)
            return Result<ManeuverVoucherReconciliationDto>.Failure("El vale de maniobra debe estar previamente autorizado para ser conciliado.");

        var val = policy.ValidateVoucherReconciliation(voucher, dto.InvoiceTotalAmount);
        if (!val.IsSuccess)
            return Result<ManeuverVoucherReconciliationDto>.Failure(val.Error);

        var discrepancy = dto.InvoiceTotalAmount - voucher.TotalAmount;
        var year = DateTime.UtcNow.Year;
        var count = await _context.ManeuverVoucherReconciliations.CountAsync(r => r.CompanyId == dto.CompanyId, ct) + 1;
        var folio = $"CONC-MAN-{year}-{count:D5}";

        var reconciliation = new ManeuverVoucherReconciliation
        {
            CompanyId = dto.CompanyId,
            Folio = folio,
            ProviderId = dto.ProviderId,
            ProviderName = dto.ProviderName,
            ProviderRfc = dto.ProviderRfc ?? string.Empty,
            InvoiceUuid = dto.InvoiceUuid,
            InvoiceFolio = dto.InvoiceFolio ?? string.Empty,
            InvoiceDateUtc = dto.InvoiceDateUtc,
            InvoiceTotalAmount = dto.InvoiceTotalAmount,
            ManeuverVoucherId = voucher.Id,
            ManeuverVoucherFolio = voucher.Folio,
            VoucherTotalAmount = voucher.TotalAmount,
            DiscrepancyAmount = discrepancy,
            Status = Math.Abs(discrepancy) > 0.05m ? VoucherReconciliationStatus.DiferenciaRetenida : VoucherReconciliationStatus.ConciliadoConforme,
            ReconciliationDateUtc = DateTime.UtcNow,
            ReconciledBy = dto.ReconciledBy,
            CxPPaymentReference = dto.CxPPaymentReference,
            Notes = dto.Notes,
            DigitalSignatureHash = ComputeHash($"{dto.CompanyId}:{folio}:{dto.InvoiceUuid}:{voucher.Folio}:{dto.ReconciledBy}")
        };

        voucher.Status = ManeuverVoucherStatus.ConciliadoFactura;

        _context.ManeuverVoucherReconciliations.Add(reconciliation);
        await _context.SaveChangesAsync(ct);

        return Result<ManeuverVoucherReconciliationDto>.Success(MapReconciliationToDto(reconciliation));
    }

    private static TransferCustomsCrossingDto MapCrossingToDto(TransferCustomsCrossing c)
    {
        var checkpoints = c.Checkpoints?.Select(cp => new TransferCustomsCrossingCheckpointDto(
            Id: cp.Id,
            CompanyId: cp.CompanyId,
            TransferCrossingId: cp.TransferCrossingId,
            CheckpointStage: cp.CheckpointStage,
            TimestampUtc: cp.TimestampUtc,
            LocationName: cp.LocationName,
            Latitude: cp.Latitude,
            Longitude: cp.Longitude,
            BridgeWaitTimeMinutes: cp.BridgeWaitTimeMinutes,
            SatResult: cp.SatResult,
            SatResultName: cp.SatResult.ToString(),
            CbpResult: cp.CbpResult,
            CbpResultName: cp.CbpResult.ToString(),
            Observations: cp.Observations,
            ReportedByUser: cp.ReportedByUser,
            CreatedAtUtc: cp.CreatedAtUtc
        )).ToList() ?? new List<TransferCustomsCrossingCheckpointDto>();

        return new TransferCustomsCrossingDto(
            Id: c.Id,
            CompanyId: c.CompanyId,
            Folio: c.Folio,
            AssignmentOrderId: c.AssignmentOrderId,
            CustomerId: c.CustomerId,
            CustomerName: c.CustomerName,
            IsCompanyOwnedVehicle: c.IsCompanyOwnedVehicle,
            TractorUnitId: c.TractorUnitId,
            TractorUnitCode: c.TractorUnitCode,
            Trailer1Id: c.Trailer1Id,
            Trailer1Code: c.Trailer1Code,
            Trailer2Id: c.Trailer2Id,
            Trailer2Code: c.Trailer2Code,
            TransferDriverId: c.TransferDriverId,
            TransferDriverFullName: c.TransferDriverFullName,
            DriverGafeteUnico: c.DriverGafeteUnico,
            DriverFastCardId: c.DriverFastCardId,
            ThirdPartyCarrierId: c.ThirdPartyCarrierId,
            ThirdPartyCarrierName: c.ThirdPartyCarrierName,
            CrossingType: c.CrossingType,
            CrossingTypeName: c.CrossingType.ToString(),
            CustomsBridgeName: c.CustomsBridgeName,
            CustomsPortCode: c.CustomsPortCode,
            OriginLocation: c.OriginLocation,
            DestinationLocation: c.DestinationLocation,
            DodaQrBarcode: c.DodaQrBarcode,
            MexicanCustomsPedimentoNumber: c.MexicanCustomsPedimentoNumber,
            UsCustomsEntryNumber: c.UsCustomsEntryNumber,
            SecuritySealNumber: c.SecuritySealNumber,
            CrossingCost: c.CrossingCost,
            Currency: c.Currency,
            ScheduledCrossingDateUtc: c.ScheduledCrossingDateUtc,
            ActualDepartureUtc: c.ActualDepartureUtc,
            ActualBridgeCrossingUtc: c.ActualBridgeCrossingUtc,
            ActualDeliveryUtc: c.ActualDeliveryUtc,
            Status: c.Status,
            StatusName: c.Status.ToString(),
            IsDryRunMovement: c.IsDryRunMovement,
            DryRunReason: c.DryRunReason,
            SatInspectionResult: c.SatInspectionResult,
            SatInspectionResultName: c.SatInspectionResult.ToString(),
            CbpInspectionStatus: c.CbpInspectionStatus,
            CbpInspectionStatusName: c.CbpInspectionStatus.ToString(),
            Notes: c.Notes,
            DigitalSignatureHash: c.DigitalSignatureHash,
            CreatedAtUtc: c.CreatedAtUtc,
            Checkpoints: checkpoints
        );
    }

    private static BridgeCrossingTariffDto MapTariffToDto(BridgeCrossingTariff t)
    {
        return new BridgeCrossingTariffDto(
            Id: t.Id,
            CompanyId: t.CompanyId,
            ThirdPartyCarrierId: t.ThirdPartyCarrierId,
            ThirdPartyCarrierName: t.ThirdPartyCarrierName,
            CustomsBridgeName: t.CustomsBridgeName,
            ServiceType: t.ServiceType,
            ServiceTypeName: t.ServiceType.ToString(),
            BaseAmount: t.BaseAmount,
            VatPercentage: t.VatPercentage,
            VatAmount: t.VatAmount,
            VatRetentionPercentage: t.VatRetentionPercentage,
            VatRetentionAmount: t.VatRetentionAmount,
            TotalAmount: t.TotalAmount,
            Currency: t.Currency,
            BillableToCustomer: t.BillableToCustomer,
            IsActive: t.IsActive,
            Notes: t.Notes
        );
    }

    private static CustomsManeuverVoucherDto MapVoucherToDto(CustomsManeuverVoucher v)
    {
        return new CustomsManeuverVoucherDto(
            Id: v.Id,
            CompanyId: v.CompanyId,
            Folio: v.Folio,
            ProviderId: v.ProviderId,
            ProviderName: v.ProviderName,
            AssignmentOrderId: v.AssignmentOrderId,
            TransferCrossingId: v.TransferCrossingId,
            TractorUnitId: v.TractorUnitId,
            TractorUnitCode: v.TractorUnitCode,
            OperatorId: v.OperatorId,
            OperatorFullName: v.OperatorFullName,
            ServiceType: v.ServiceType,
            ServiceTypeName: v.ServiceType.ToString(),
            IssueDateUtc: v.IssueDateUtc,
            Subtotal: v.Subtotal,
            VatPercentage: v.VatPercentage,
            VatAmount: v.VatAmount,
            VatRetentionPercentage: v.VatRetentionPercentage,
            VatRetentionAmount: v.VatRetentionAmount,
            TotalAmount: v.TotalAmount,
            Currency: v.Currency,
            Status: v.Status,
            StatusName: v.Status.ToString(),
            AuthorizedBy: v.AuthorizedBy,
            AuthorizedAtUtc: v.AuthorizedAtUtc,
            CancellationReason: v.CancellationReason,
            CancelledBy: v.CancelledBy,
            CancelledAtUtc: v.CancelledAtUtc,
            QrCodePayload: v.QrCodePayload,
            DigitalSignatureHash: v.DigitalSignatureHash,
            Notes: v.Notes,
            CreatedAtUtc: v.CreatedAtUtc
        );
    }

    private static ManeuverVoucherReconciliationDto MapReconciliationToDto(ManeuverVoucherReconciliation r)
    {
        return new ManeuverVoucherReconciliationDto(
            Id: r.Id,
            CompanyId: r.CompanyId,
            Folio: r.Folio,
            ProviderId: r.ProviderId,
            ProviderName: r.ProviderName,
            ProviderRfc: r.ProviderRfc,
            InvoiceUuid: r.InvoiceUuid,
            InvoiceFolio: r.InvoiceFolio,
            InvoiceDateUtc: r.InvoiceDateUtc,
            InvoiceTotalAmount: r.InvoiceTotalAmount,
            ManeuverVoucherId: r.ManeuverVoucherId,
            ManeuverVoucherFolio: r.ManeuverVoucherFolio,
            VoucherTotalAmount: r.VoucherTotalAmount,
            DiscrepancyAmount: r.DiscrepancyAmount,
            Status: r.Status,
            StatusName: r.Status.ToString(),
            ReconciliationDateUtc: r.ReconciliationDateUtc,
            ReconciledBy: r.ReconciledBy,
            CxPPaymentReference: r.CxPPaymentReference,
            Notes: r.Notes,
            DigitalSignatureHash: r.DigitalSignatureHash,
            CreatedAtUtc: r.CreatedAtUtc
        );
    }

    private static string ComputeHash(string input)
    {
                var bytes = Encoding.UTF8.GetBytes(input);
        return Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(bytes);
    }
}
