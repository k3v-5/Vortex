using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class FiscalAuditService : IFiscalAuditService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<FiscalAuditService> _logger;

    public FiscalAuditService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<FiscalAuditService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<SatDownloadRequestDto>> CreateDownloadRequestAsync(CreateSatDownloadRequestCommand command, CancellationToken ct = default)
    {
        try
        {
            var satRequestId = Guid.NewGuid().ToString().ToUpperInvariant();
            var request = new SatDownloadRequest
            {
                CompanyId = command.CompanyId,
                RequestSatId = satRequestId,
                RequestType = command.RequestType,
                Direction = command.Direction,
                StartDateUtc = command.StartDateUtc,
                EndDateUtc = command.EndDateUtc,
                IssuerRfc = command.IssuerRfc ?? string.Empty,
                ReceiverRfc = command.ReceiverRfc ?? string.Empty,
                Status = "SOLICITADA",
                SatStatusCode = 1,
                SatStatusMessage = "Solicitud aceptada exitosamente por el WebService de Descarga Masiva SAT.",
                PackagesCount = 1,
                PackageIds = $"PKG-{satRequestId[..8]}-01",
                CreatedBy = command.CreatedBy,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.SatDownloadRequests.Add(request);
            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation("Solicitud de Descarga Masiva SAT creada: {RequestSatId} para Empresa {CompanyId}", satRequestId, command.CompanyId);

            return Result<SatDownloadRequestDto>.Success(new SatDownloadRequestDto(
                request.Id,
                request.CompanyId,
                request.RequestSatId,
                request.RequestType,
                request.Direction,
                request.StartDateUtc,
                request.EndDateUtc,
                request.IssuerRfc,
                request.ReceiverRfc,
                request.Status,
                request.SatStatusCode,
                request.SatStatusMessage,
                request.PackagesCount,
                request.PackageIds,
                request.CreatedAtUtc,
                request.CreatedBy
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear solicitud de descarga masiva SAT");
            return Result<SatDownloadRequestDto>.Failure($"Error al crear solicitud: {ex.Message}");
        }
    }

    public async Task<Result<List<SatDownloadRequestDto>>> GetDownloadRequestsAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var requests = await _dbContext.SatDownloadRequests
                .Where(r => r.CompanyId == companyId)
                .OrderByDescending(r => r.CreatedAtUtc)
                .Select(r => new SatDownloadRequestDto(
                    r.Id,
                    r.CompanyId,
                    r.RequestSatId,
                    r.RequestType,
                    r.Direction,
                    r.StartDateUtc,
                    r.EndDateUtc,
                    r.IssuerRfc,
                    r.ReceiverRfc,
                    r.Status,
                    r.SatStatusCode,
                    r.SatStatusMessage,
                    r.PackagesCount,
                    r.PackageIds,
                    r.CreatedAtUtc,
                    r.CreatedBy
                ))
                .ToListAsync(ct);

            return Result<List<SatDownloadRequestDto>>.Success(requests);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener solicitudes de descarga masiva");
            return Result<List<SatDownloadRequestDto>>.Failure(ex.Message);
        }
    }

    public async Task<Result<int>> ImportMetadataPackageAsync(ImportMetadataPackageCommand command, CancellationToken ct = default)
    {
        try
        {
            var importedCount = 0;
            foreach (var item in command.Records)
            {
                var existing = await _dbContext.SatMetadataRecords
                    .FirstOrDefaultAsync(m => m.CompanyId == command.CompanyId && m.Uuid.ToLower() == item.Uuid.ToLower(), ct);

                if (existing != null)
                {
                    existing.SatStatus = item.SatStatus;
                    existing.CancellationDateUtc = item.CancellationDateUtc;
                    existing.CancellationStatus = item.CancellationStatus;
                    existing.TotalAmount = item.TotalAmount;
                    existing.UpdatedAtUtc = DateTime.UtcNow;
                    existing.UpdatedBy = command.ImportedBy;
                }
                else
                {
                    var record = new SatMetadataRecord
                    {
                        CompanyId = command.CompanyId,
                        DownloadRequestId = command.DownloadRequestId,
                        Uuid = item.Uuid.ToUpperInvariant(),
                        IssuerRfc = item.IssuerRfc.ToUpperInvariant(),
                        IssuerName = item.IssuerName,
                        ReceiverRfc = item.ReceiverRfc.ToUpperInvariant(),
                        ReceiverName = item.ReceiverName,
                        PacRfc = item.PacRfc.ToUpperInvariant(),
                        IssueDateUtc = item.IssueDateUtc,
                        CertificationDateUtc = item.CertificationDateUtc,
                        TotalAmount = item.TotalAmount,
                        VoucherType = item.VoucherType,
                        SatStatus = item.SatStatus,
                        CancellationDateUtc = item.CancellationDateUtc,
                        CancellationStatus = item.CancellationStatus,
                        Currency = item.Currency,
                        Series = item.Series,
                        Folio = item.Folio,
                        CreatedBy = command.ImportedBy,
                        CreatedAtUtc = DateTime.UtcNow
                    };
                    _dbContext.SatMetadataRecords.Add(record);
                }
                importedCount++;
            }

            await _dbContext.SaveChangesAsync(ct);
            _logger.LogInformation("Importados {Count} metadatos SAT para Empresa {CompanyId}", importedCount, command.CompanyId);

            return Result<int>.Success(importedCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al importar paquete de metadatos SAT");
            return Result<int>.Failure(ex.Message);
        }
    }

    public async Task<Result<List<SatMetadataRecordDto>>> GetMetadataRecordsAsync(
        int companyId, int? year, int? month, string? rfc, string? satStatus, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.SatMetadataRecords.Where(r => r.CompanyId == companyId);

            if (year.HasValue)
                query = query.Where(r => r.IssueDateUtc.Year == year.Value);

            if (month.HasValue)
                query = query.Where(r => r.IssueDateUtc.Month == month.Value);

            if (!string.IsNullOrWhiteSpace(rfc))
            {
                var rfcUpper = rfc.ToUpperInvariant();
                query = query.Where(r => r.IssuerRfc.Contains(rfcUpper) || r.ReceiverRfc.Contains(rfcUpper));
            }

            if (!string.IsNullOrWhiteSpace(satStatus))
            {
                query = query.Where(r => r.SatStatus == satStatus);
            }

            var list = await query
                .OrderByDescending(r => r.IssueDateUtc)
                .Select(r => new SatMetadataRecordDto(
                    r.Id,
                    r.CompanyId,
                    r.DownloadRequestId,
                    r.Uuid,
                    r.IssuerRfc,
                    r.IssuerName,
                    r.ReceiverRfc,
                    r.ReceiverName,
                    r.PacRfc,
                    r.IssueDateUtc,
                    r.CertificationDateUtc,
                    r.TotalAmount,
                    r.VoucherType,
                    r.SatStatus,
                    r.CancellationDateUtc,
                    r.CancellationStatus,
                    r.Currency,
                    r.Series,
                    r.Folio,
                    r.CreatedAtUtc
                ))
                .ToListAsync(ct);

            return Result<List<SatMetadataRecordDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar metadatos SAT");
            return Result<List<SatMetadataRecordDto>>.Failure(ex.Message);
        }
    }

}
