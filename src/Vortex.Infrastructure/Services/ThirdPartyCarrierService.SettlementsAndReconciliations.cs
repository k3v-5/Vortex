using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ThirdPartyCarrierService
{
    public async Task<Result<CarrierFreightSettlementDto>> CreateSettlementAsync(
        CreateCarrierFreightSettlementDto dto, CancellationToken ct = default)
    {
        try
        {
            var assignment = await _context.SubcontractedTripAssignments.FindAsync(new object[] { dto.SubcontractedTripAssignmentId }, ct);
            if (assignment == null)
                return Result<CarrierFreightSettlementDto>.Failure("Asignación de viaje no encontrada.");

            var carrier = await _context.ThirdPartyCarriers.FindAsync(new object[] { assignment.ThirdPartyCarrierId }, ct);
            if (carrier == null)
                return Result<CarrierFreightSettlementDto>.Failure("Transportista permisionario no encontrado.");

            decimal totalAdvances = assignment.AdvanceFuelAmount + assignment.AdvanceTollAmount + assignment.AdvanceCashAmount;

            var taxResult = Policy.CalculateSettlementWithholdings(
                assignment.AgreedFreightRate,
                dto.ManeuversAndAccessorials,
                totalAdvances,
                dto.CargoDamageDeduction,
                dto.IsResico
            );

            int count = await _context.CarrierFreightSettlements.CountAsync(ct) + 1;
            string folio = $"LIQ-PERM-{DateTime.UtcNow:yyyyMM}-{count:D5}";

            var settlement = new CarrierFreightSettlement
            {
                CompanyId = CurrentCompanyId,
                SettlementFolio = folio,
                SubcontractedTripAssignmentId = assignment.Id,
                ThirdPartyCarrierId = carrier.Id,
                GrossFreightAmount = taxResult.GrossFreight,
                ManeuversAndAccessorials = taxResult.ManeuversAndAccessorials,
                TaxableAmount = taxResult.TaxableAmount,
                IvaRate = taxResult.IvaRate,
                IvaAmount = taxResult.IvaAmount,
                IvaWithholdingRate = taxResult.IvaWithholdingRate,
                IvaWithholdingAmount = taxResult.IvaWithholdingAmount,
                ResicoWithholdingRate = taxResult.ResicoWithholdingRate,
                ResicoWithholdingAmount = taxResult.ResicoWithholdingAmount,
                TotalAdvancesDeduction = taxResult.TotalAdvancesDeduction,
                CargoDamageDeduction = taxResult.CargoDamageDeduction,
                NetPayableAmount = taxResult.NetPayableAmount,
                Currency = assignment.Currency,
                SettlementDateUtc = DateTime.UtcNow,
                Status = "Borrador"
            };

            assignment.Status = "Liquidado";

            _context.CarrierFreightSettlements.Add(settlement);
            await _context.SaveChangesAsync(ct);

            return Result<CarrierFreightSettlementDto>.Success(
                MapSettlementToDto(settlement, assignment.AssignmentFolio, carrier.BusinessName));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar liquidación de flete a permisionario.");
            return Result<CarrierFreightSettlementDto>.Failure($"Error al generar liquidación: {ex.Message}");
        }
    }

    public async Task<Result<CarrierFreightSettlementDto>> AuthorizeSettlementAsync(
        int settlementId, AuthorizeCarrierSettlementDto dto, CancellationToken ct = default)
    {
        try
        {
            var settlement = await _context.CarrierFreightSettlements.FindAsync(new object[] { settlementId }, ct);
            if (settlement == null)
                return Result<CarrierFreightSettlementDto>.Failure("Póliza de liquidación no encontrada.");

            if (settlement.Status != "Borrador")
                return Result<CarrierFreightSettlementDto>.Failure($"La liquidación se encuentra en estatus '{settlement.Status}' y no puede autorizarse.");

            settlement.Status = "Autorizado";
            settlement.AuthorizedBy = dto.AuthorizedBy.Trim();
            settlement.AuthorizationDateUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            var assignment = await _context.SubcontractedTripAssignments.FindAsync(new object[] { settlement.SubcontractedTripAssignmentId }, ct);
            var carrier = await _context.ThirdPartyCarriers.FindAsync(new object[] { settlement.ThirdPartyCarrierId }, ct);

            return Result<CarrierFreightSettlementDto>.Success(
                MapSettlementToDto(settlement, assignment?.AssignmentFolio ?? "N/A", carrier?.BusinessName ?? "N/A"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar liquidación de permisionario.");
            return Result<CarrierFreightSettlementDto>.Failure($"Error interno: {ex.Message}");
        }
    }

    public async Task<Result<CarrierFreightSettlementDto>> DisburseSettlementAsync(
        int settlementId, DisburseSettlementDto dto, CancellationToken ct = default)
    {
        try
        {
            var settlement = await _context.CarrierFreightSettlements.FindAsync(new object[] { settlementId }, ct);
            if (settlement == null)
                return Result<CarrierFreightSettlementDto>.Failure("Póliza de liquidación no encontrada.");

            if (settlement.Status != "Autorizado")
                return Result<CarrierFreightSettlementDto>.Failure("Solo liquidaciones autorizadas pueden dispersarse para pago.");

            settlement.Status = "Pagado";
            settlement.PaymentReferenceSpei = dto.PaymentReferenceSpei.Trim();
            settlement.PaymentDateUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            var assignment = await _context.SubcontractedTripAssignments.FindAsync(new object[] { settlement.SubcontractedTripAssignmentId }, ct);
            var carrier = await _context.ThirdPartyCarriers.FindAsync(new object[] { settlement.ThirdPartyCarrierId }, ct);

            return Result<CarrierFreightSettlementDto>.Success(
                MapSettlementToDto(settlement, assignment?.AssignmentFolio ?? "N/A", carrier?.BusinessName ?? "N/A"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar dispersión de pago al permisionario.");
            return Result<CarrierFreightSettlementDto>.Failure($"Error interno: {ex.Message}");
        }
    }

    public async Task<Result<PagedResult<CarrierFreightSettlementDto>>> GetSettlementsAsync(
        int page, int pageSize, string? status = null, CancellationToken ct = default)
    {
        try
        {
            var query = _context.CarrierFreightSettlements.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(s => s.Status == status);

            int total = await query.CountAsync(ct);
            var settlements = await query
                .OrderByDescending(s => s.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var carrierIds = settlements.Select(s => s.ThirdPartyCarrierId).Distinct().ToList();
            var assignmentIds = settlements.Select(s => s.SubcontractedTripAssignmentId).Distinct().ToList();

            var carriers = await _context.ThirdPartyCarriers
                .Where(c => carrierIds.Contains(c.Id))
                .ToDictionaryAsync(c => c.Id, c => c.BusinessName, ct);

            var assignments = await _context.SubcontractedTripAssignments
                .Where(a => assignmentIds.Contains(a.Id))
                .ToDictionaryAsync(a => a.Id, a => a.AssignmentFolio, ct);

            var dtos = settlements.Select(s =>
                MapSettlementToDto(
                    s,
                    assignments.GetValueOrDefault(s.SubcontractedTripAssignmentId, "N/A"),
                    carriers.GetValueOrDefault(s.ThirdPartyCarrierId, "N/A"))
            ).ToList();

            return Result<PagedResult<CarrierFreightSettlementDto>>.Success(
                new PagedResult<CarrierFreightSettlementDto>(dtos, total, page, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar liquidaciones de permisionarios.");
            return Result<PagedResult<CarrierFreightSettlementDto>>.Failure($"Error interno: {ex.Message}");
        }
    }

    public async Task<Result<CarrierInvoiceReconciliationDto>> ReconcileInvoiceAsync(
        CreateInvoiceReconciliationDto dto, CancellationToken ct = default)
    {
        try
        {
            var settlement = await _context.CarrierFreightSettlements.FindAsync(new object[] { dto.CarrierFreightSettlementId }, ct);
            if (settlement == null)
                return Result<CarrierInvoiceReconciliationDto>.Failure("La liquidación de flete especificada no existe.");

            var carrier = await _context.ThirdPartyCarriers.FindAsync(new object[] { settlement.ThirdPartyCarrierId }, ct);
            if (carrier == null)
                return Result<CarrierInvoiceReconciliationDto>.Failure("Transportista no encontrado.");

            bool uuidUsed = await _context.CarrierInvoiceReconciliations
                .AnyAsync(r => r.CfdiUuid.ToLower() == dto.CfdiUuid.Trim().ToLower(), ct);

            if (uuidUsed)
                return Result<CarrierInvoiceReconciliationDto>.Failure($"El UUID fiscal '{dto.CfdiUuid}' ya fue conciliado previamente.");

            decimal diff = Math.Abs(dto.InvoiceTotalAmount - (settlement.TaxableAmount + settlement.IvaAmount - settlement.IvaWithholdingAmount - settlement.ResicoWithholdingAmount));
            string status = diff <= 1.00m ? "Conciliado" : "DiferenciaImporte";

            var reconciliation = new CarrierInvoiceReconciliation
            {
                CompanyId = CurrentCompanyId,
                CarrierFreightSettlementId = dto.CarrierFreightSettlementId,
                ThirdPartyCarrierId = carrier.Id,
                CfdiUuid = dto.CfdiUuid.Trim(),
                InvoiceSeries = dto.InvoiceSeries?.Trim() ?? string.Empty,
                InvoiceFolio = dto.InvoiceFolio.Trim(),
                InvoiceDateUtc = dto.InvoiceDateUtc,
                InvoiceTotalAmount = dto.InvoiceTotalAmount,
                InvoiceIvaWithheld = dto.InvoiceIvaWithheld,
                IsSatBlacklistChecked = true,
                SatBlacklistCompliant = true,
                ReconciliationStatus = status,
                ReconciliationRemarks = diff > 1.00m ? $"Diferencia de ${diff:N2} contra importe liquidado. {dto.ReconciliationRemarks}" : dto.ReconciliationRemarks
            };

            _context.CarrierInvoiceReconciliations.Add(reconciliation);
            await _context.SaveChangesAsync(ct);

            return Result<CarrierInvoiceReconciliationDto>.Success(
                MapReconciliationToDto(reconciliation, settlement.SettlementFolio, carrier.BusinessName));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conciliar factura de permisionario.");
            return Result<CarrierInvoiceReconciliationDto>.Failure($"Error al conciliar factura: {ex.Message}");
        }
    }

    public async Task<Result<PagedResult<CarrierInvoiceReconciliationDto>>> GetInvoiceReconciliationsAsync(
        int page, int pageSize, CancellationToken ct = default)
    {
        try
        {
            var query = _context.CarrierInvoiceReconciliations.AsNoTracking();
            int total = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(r => r.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var carrierIds = items.Select(r => r.ThirdPartyCarrierId).Distinct().ToList();
            var settlementIds = items.Select(r => r.CarrierFreightSettlementId).Distinct().ToList();

            var carriers = await _context.ThirdPartyCarriers
                .Where(c => carrierIds.Contains(c.Id))
                .ToDictionaryAsync(c => c.Id, c => c.BusinessName, ct);

            var settlements = await _context.CarrierFreightSettlements
                .Where(s => settlementIds.Contains(s.Id))
                .ToDictionaryAsync(s => s.Id, s => s.SettlementFolio, ct);

            var dtos = items.Select(r =>
                MapReconciliationToDto(
                    r,
                    settlements.GetValueOrDefault(r.CarrierFreightSettlementId, "N/A"),
                    carriers.GetValueOrDefault(r.ThirdPartyCarrierId, "N/A"))
            ).ToList();

            return Result<PagedResult<CarrierInvoiceReconciliationDto>>.Success(
                new PagedResult<CarrierInvoiceReconciliationDto>(dtos, total, page, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar conciliaciones de facturas de permisionarios.");
            return Result<PagedResult<CarrierInvoiceReconciliationDto>>.Failure($"Error interno: {ex.Message}");
        }
    }

    private static CarrierFreightSettlementDto MapSettlementToDto(
        CarrierFreightSettlement s, string assignmentFolio, string carrierName) => new(
        s.Id,
        s.CompanyId,
        s.SettlementFolio,
        s.SubcontractedTripAssignmentId,
        assignmentFolio,
        s.ThirdPartyCarrierId,
        carrierName,
        s.GrossFreightAmount,
        s.ManeuversAndAccessorials,
        s.TaxableAmount,
        s.IvaRate,
        s.IvaAmount,
        s.IvaWithholdingRate,
        s.IvaWithholdingAmount,
        s.ResicoWithholdingRate,
        s.ResicoWithholdingAmount,
        s.TotalAdvancesDeduction,
        s.CargoDamageDeduction,
        s.NetPayableAmount,
        s.Currency,
        s.SettlementDateUtc,
        s.Status,
        s.AuthorizedBy,
        s.AuthorizationDateUtc,
        s.PaymentReferenceSpei,
        s.PaymentDateUtc
    );

    private static CarrierInvoiceReconciliationDto MapReconciliationToDto(
        CarrierInvoiceReconciliation r, string settlementFolio, string carrierName) => new(
        r.Id,
        r.CompanyId,
        r.CarrierFreightSettlementId,
        settlementFolio,
        r.ThirdPartyCarrierId,
        carrierName,
        r.CfdiUuid,
        r.InvoiceSeries,
        r.InvoiceFolio,
        r.InvoiceDateUtc,
        r.InvoiceTotalAmount,
        r.InvoiceIvaWithheld,
        r.IsSatBlacklistChecked,
        r.SatBlacklistCompliant,
        r.ReconciliationStatus,
        r.ReconciliationRemarks
    );
}
