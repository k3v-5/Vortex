using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PartnerSettlementService
{
    public async Task<Result<List<PartnerSettlementAuditLogDto>>> GetAuditLogsAsync(int companyId, int? settlementId = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.PartnerSettlementAuditLogs
                .AsNoTracking()
                .Where(a => a.CompanyId == companyId && !a.IsDeleted);

            if (settlementId.HasValue && settlementId.Value > 0)
            {
                query = query.Where(a => a.SpecializedPartnerSettlementId == settlementId.Value);
            }

            var list = await query.OrderByDescending(a => a.Id).Take(100).ToListAsync(cancellationToken);

            var dtos = list.Select(a => new PartnerSettlementAuditLogDto(
                a.Id,
                a.CompanyId,
                a.SpecializedPartnerSettlementId,
                a.Folio,
                a.ActionType,
                a.PerformedBy,
                a.EventTimestampUtc,
                a.Comments,
                a.IntegrityHash,
                a.DigitalSeal
            )).ToList();

            return Result<List<PartnerSettlementAuditLogDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return Result<List<PartnerSettlementAuditLogDto>>.Failure($"Error al obtener bitácora de liquidaciones: {ex.Message}");
        }
    }

    public async Task<Result<GeneratePartnerTreasuryLayoutResult>> GenerateTreasuryLayoutAsync(GeneratePartnerTreasuryLayoutRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var settlements = await _dbContext.SpecializedPartnerSettlements
                .Where(s => request.SettlementIds.Contains(s.Id) && s.CompanyId == request.CompanyId && !s.IsDeleted && s.IsAuthorized)
                .ToListAsync(cancellationToken);

            if (settlements.Count == 0)
                return Result<GeneratePartnerTreasuryLayoutResult>.Failure("No se encontraron liquidaciones autorizadas seleccionadas para dispersión bancaria.");

            var batchFolio = $"BATCH-PARTNER-{request.BankCode}-{DateTime.UtcNow:yyyyMMddHHmmss}";
            var totalAmount = settlements.Sum(s => s.NetPayableAmount);

            var sb = new StringBuilder();
            sb.AppendLine($"H|{batchFolio}|{DateTime.UtcNow:yyyy-MM-dd}|{request.BankCode}|{settlements.Count}|{totalAmount:F2}|MXN");

            int idx = 1;
            foreach (var s in settlements)
            {
                sb.AppendLine($"D|{idx++}|{s.Folio}|{s.PartnerRfc}|{s.PartnerName}|{s.NetPayableAmount:F2}|SETTLEMENT|000000000000000000");
                s.SettlementStatus = "DISPERSADA";
                s.BankDisbursementFolio = batchFolio;
                s.UpdatedBy = request.PerformedBy;
                s.UpdatedAtUtc = DateTime.UtcNow;
            }

            var rawBytes = Encoding.UTF8.GetBytes(sb.ToString());
            var base64 = Convert.ToBase64String(rawBytes);

                        var hash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawBytes);

            _dbContext.PartnerSettlementAuditLogs.Add(new PartnerSettlementAuditLog
            {
                CompanyId = request.CompanyId,
                SpecializedPartnerSettlementId = 0,
                Folio = batchFolio,
                ActionType = "LAYOUT_EMITIDO",
                PerformedBy = request.PerformedBy,
                Comments = $"Generado lote de dispersión bancaria {request.BankCode} para {settlements.Count} liquidaciones por un monto de ${totalAmount:N2} MXN.",
                IntegrityHash = hash,
                DigitalSeal = $"TREASURY-DISPERSION-SHA256:{hash[..16]}",
                CreatedBy = request.PerformedBy,
                CreatedAtUtc = DateTime.UtcNow
            });

            await _dbContext.SaveChangesAsync(cancellationToken);

            var result = new GeneratePartnerTreasuryLayoutResult(
                BatchId: idx,
                BatchFolio: batchFolio,
                TotalRecords: settlements.Count,
                TotalAmountMxn: totalAmount,
                LayoutContentBase64: base64,
                FileName: $"{batchFolio}.txt",
                DigitalSignatureSha256: hash
            );

            return Result<GeneratePartnerTreasuryLayoutResult>.Success(result);
        }
        catch (Exception ex)
        {
            return Result<GeneratePartnerTreasuryLayoutResult>.Failure($"Error al generar layout de tesorería: {ex.Message}");
        }
    }
}
