using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services
{
    public partial class PayrollFiscalService
    {
        public async Task<List<SuaMovementDto>> GetSuaMovementsAsync(int companyId, string? movementTypeCode, string? exportStatus, CancellationToken ct = default)
        {

            var query = _dbContext.SuaAffiliationMovementRecords.Where(s => s.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(movementTypeCode))
                query = query.Where(s => s.MovementTypeCode == movementTypeCode);

            if (!string.IsNullOrWhiteSpace(exportStatus))
                query = query.Where(s => s.ExportStatus == exportStatus);

            var list = await query.OrderByDescending(s => s.CreatedAtUtc).ToListAsync(ct);

            return list.Select(s => new SuaMovementDto(
                s.Id,
                s.CompanyId,
                s.MovementBatchFolio,
                s.EmployeeId,
                s.SocialSecurityNumberNss,
                s.Curp,
                s.Rfc,
                s.EmployeeFullName,
                s.MovementTypeCode,
                s.MovementTypeDescription,
                s.MovementDateUtc,
                s.IntegratedDailySalarySbc,
                s.SeparationReasonCode,
                s.ExportStatus,
                s.ExportedAtUtc,
                s.ExportedByUser,
                s.FormattedSuaLayoutLine
            )).ToList();
        }

        public async Task<SuaBatchExportResultDto> GenerateSuaMovementBatchAsync(int companyId, GenerateSuaMovementBatchRequest request, string? user, CancellationToken ct = default)
        {

            var policy = GetPolicy(companyId);
            if (policy.RequiresCryptoTokenForSuaExport && string.IsNullOrWhiteSpace(request.CryptoToken))
            {
                throw new InvalidOperationException("La política corporativa exige token de autorización para exportar lotes afiliatorios SUA.");
            }

            var movements = await _dbContext.SuaAffiliationMovementRecords
                .Where(s => s.CompanyId == companyId &&
                            request.EmployeeIds.Contains(s.EmployeeId) &&
                            s.MovementTypeCode == request.MovementTypeCode &&
                            s.ExportStatus == "Pending")
                .ToListAsync(ct);

            var batchFolio = $"SUA-LOT-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper()}";
            var sb = new StringBuilder();

            foreach (var mov in movements)
            {
                mov.ExportStatus = "Exported";
                mov.ExportedAtUtc = DateTime.UtcNow;
                mov.ExportedByUser = user ?? "SYSTEM";
                mov.MovementBatchFolio = batchFolio;
                mov.MovementDateUtc = request.MovementDateUtc;
                if (!string.IsNullOrWhiteSpace(request.SeparationReasonCode))
                    mov.SeparationReasonCode = request.SeparationReasonCode;

                var sbcFormatted = ((int)(mov.IntegratedDailySalarySbc * 100)).ToString().PadLeft(7, '0');
                var line = $"{mov.SocialSecurityNumberNss.PadRight(11)}{mov.MovementTypeCode}{request.MovementDateUtc:ddMMyyyy}{sbcFormatted}{mov.Curp.PadRight(18)}{mov.EmployeeFullName.PadRight(40)}";
                mov.FormattedSuaLayoutLine = line;
                sb.AppendLine(line);
            }

            _dbContext.PayrollFiscalAuditLogs.Add(new PayrollFiscalAuditLog
            {
                CompanyId = companyId,
                ActionType = "EXPORT_SUA_BATCH",
                EntityAffected = "SuaAffiliationMovementRecord",
                EntityId = movements.Count,
                Description = $"Exportado lote SUA {batchFolio} con {movements.Count} movimientos tipo {request.MovementTypeCode}.",
                PerformedByUser = user ?? "SYSTEM"
            });

            await _dbContext.SaveChangesAsync(ct);

            return new SuaBatchExportResultDto(
                MovementBatchFolio: batchFolio,
                TotalMovements: movements.Count,
                ExportDateUtc: DateTime.UtcNow,
                LayoutPlainTextContent: sb.ToString()
            );
        }
    }
}
