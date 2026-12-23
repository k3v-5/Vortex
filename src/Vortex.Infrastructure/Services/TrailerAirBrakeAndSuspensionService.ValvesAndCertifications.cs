using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services
{
    public partial class TrailerAirBrakeAndSuspensionService
    {
        public async Task<IReadOnlyList<PneumaticValveConfigDto>> GetPneumaticValvesAsync(
            long companyId,
            string? valveType = null,
            CancellationToken ct = default)
        {
            var query = _dbContext.PneumaticValveConfigs
                .Where(v => v.CompanyId == companyId)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(valveType))
                query = query.Where(v => v.ValveType == valveType);

            var list = await query.OrderBy(v => v.ValveCode).ToListAsync(ct);

            return list.Select(v => new PneumaticValveConfigDto(
                v.Id,
                v.CompanyId,
                v.ValveCode,
                v.ValveType,
                v.Manufacturer,
                v.PartNumber,
                v.OperatingPressurePsi,
                v.RelayCrackPressurePsi,
                v.AbsBlinkCode,
                v.Status,
                v.LastServiceDate,
                v.Notes
            )).ToList();
        }

        public async Task<PneumaticValveConfigDto> CreatePneumaticValveConfigAsync(
            CreatePneumaticValveConfigRequest request,
            CancellationToken ct = default)
        {
            var valve = new PneumaticValveConfig
            {
                CompanyId = request.CompanyId,
                ValveCode = request.ValveCode.Trim().ToUpperInvariant(),
                ValveType = request.ValveType,
                Manufacturer = request.Manufacturer,
                PartNumber = request.PartNumber,
                OperatingPressurePsi = request.OperatingPressurePsi,
                RelayCrackPressurePsi = request.RelayCrackPressurePsi,
                AbsBlinkCode = request.AbsBlinkCode,
                Status = "OPERATIVA",
                LastServiceDate = DateTime.UtcNow,
                Notes = request.Notes,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "EspecialistaNeumatico"
            };

            _dbContext.PneumaticValveConfigs.Add(valve);
            await _dbContext.SaveChangesAsync(ct);

            return new PneumaticValveConfigDto(
                valve.Id,
                valve.CompanyId,
                valve.ValveCode,
                valve.ValveType,
                valve.Manufacturer,
                valve.PartNumber,
                valve.OperatingPressurePsi,
                valve.RelayCrackPressurePsi,
                valve.AbsBlinkCode,
                valve.Status,
                valve.LastServiceDate,
                valve.Notes
            );
        }

        public async Task<IReadOnlyList<TrailerNom068CertificationDto>> GetNom068CertificationsAsync(
            long companyId,
            string? trailerNumber = null,
            CancellationToken ct = default)
        {
            var query = _dbContext.TrailerNom068Certifications
                .Where(c => c.CompanyId == companyId)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(trailerNumber))
                query = query.Where(c => c.TrailerNumber.Contains(trailerNumber));

            var list = await query.OrderByDescending(c => c.CreatedAtUtc).ToListAsync(ct);

            return list.Select(c => new TrailerNom068CertificationDto(
                c.Id,
                c.CompanyId,
                c.CertificateFolio,
                c.TrailerNumber,
                c.TrailerVin,
                c.Plates,
                c.InspectionDate,
                c.ExpirationDate,
                c.AuthorizedInspectionUnit,
                c.TechnicianLicense,
                c.StickerNumber,
                c.BrakesScore,
                c.SuspensionScore,
                c.TiresScore,
                c.LightsAndElectricalScore,
                c.IsApproved,
                c.CertificatePdfPath,
                c.Observations
            )).ToList();
        }

        public async Task<TrailerNom068CertificationDto> CreateNom068CertificationAsync(
            CreateNom068CertificationRequest request,
            CancellationToken ct = default)
        {
            var policy = ResolvePolicy(request.CompanyId);
            long count = await _dbContext.TrailerNom068Certifications.CountAsync(c => c.CompanyId == request.CompanyId, ct);
            string folio = $"NOM068-REM-{DateTime.UtcNow:yyyy}-{(count + 1):D4}";

            bool isApproved = request.BrakesScore >= 80m &&
                              request.SuspensionScore >= 80m &&
                              request.TiresScore >= 80m &&
                              request.LightsAndElectricalScore >= 90m;

            var cert = new TrailerNom068Certification
            {
                CompanyId = request.CompanyId,
                CertificateFolio = folio,
                TrailerNumber = request.TrailerNumber.Trim().ToUpperInvariant(),
                TrailerVin = request.TrailerVin.Trim().ToUpperInvariant(),
                Plates = request.Plates.Trim().ToUpperInvariant(),
                InspectionDate = DateTime.UtcNow,
                ExpirationDate = DateTime.UtcNow.AddMonths(6),
                AuthorizedInspectionUnit = request.AuthorizedInspectionUnit,
                TechnicianLicense = request.TechnicianLicense,
                StickerNumber = request.StickerNumber,
                BrakesScore = request.BrakesScore,
                SuspensionScore = request.SuspensionScore,
                TiresScore = request.TiresScore,
                LightsAndElectricalScore = request.LightsAndElectricalScore,
                IsApproved = isApproved,
                Observations = request.Observations,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "InspectorNOM068"
            };

            _dbContext.TrailerNom068Certifications.Add(cert);
            await _dbContext.SaveChangesAsync(ct);

            string digest = policy.GenerateIntegrityDigest("TrailerNom068Certification", cert.Id, cert.TrailerNumber, "CERTIFICACION_NOM068", $"Aprobado: {isApproved}, Holograma: {cert.StickerNumber}");
            _dbContext.TrailerBrakeAuditLogs.Add(new TrailerBrakeAuditLog
            {
                CompanyId = cert.CompanyId,
                EntityName = "TrailerNom068Certification",
                EntityId = cert.Id,
                Action = isApproved ? "CERTIFICACION_APROBADA" : "CERTIFICACION_RECHAZADA",
                TrailerNumber = cert.TrailerNumber,
                PerformedBy = "InspectorNOM068",
                TimestampUtc = DateTime.UtcNow,
                Details = $"Dictamen técnico Físico-Mecánica {cert.CertificateFolio} para remolque {cert.TrailerNumber} (Calcomanía {cert.StickerNumber})",
                IntegrityDigest = digest
            });
            await _dbContext.SaveChangesAsync(ct);

            return new TrailerNom068CertificationDto(
                cert.Id,
                cert.CompanyId,
                cert.CertificateFolio,
                cert.TrailerNumber,
                cert.TrailerVin,
                cert.Plates,
                cert.InspectionDate,
                cert.ExpirationDate,
                cert.AuthorizedInspectionUnit,
                cert.TechnicianLicense,
                cert.StickerNumber,
                cert.BrakesScore,
                cert.SuspensionScore,
                cert.TiresScore,
                cert.LightsAndElectricalScore,
                cert.IsApproved,
                cert.CertificatePdfPath,
                cert.Observations
            );
        }

        public async Task<IReadOnlyList<TrailerBrakeAuditLogDto>> GetAuditLogsAsync(
            long companyId,
            string? trailerNumber = null,
            CancellationToken ct = default)
        {
            var query = _dbContext.TrailerBrakeAuditLogs
                .Where(a => a.CompanyId == companyId)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(trailerNumber))
                query = query.Where(a => a.TrailerNumber.Contains(trailerNumber));

            var list = await query.OrderByDescending(a => a.TimestampUtc).Take(50).ToListAsync(ct);

            return list.Select(a => new TrailerBrakeAuditLogDto(
                a.Id,
                a.CompanyId,
                a.EntityName,
                a.EntityId,
                a.Action,
                a.TrailerNumber,
                a.PerformedBy,
                a.TimestampUtc,
                a.Details,
                a.IntegrityDigest
            )).ToList();
        }
    }
}
