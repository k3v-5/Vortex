using Vortex.Common.Results;
using Vortex.Application.Features.CorporateSecurityAndUserCredentials.DTOs;
using Vortex.Common.Security;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class CorporateSecurityAndUserCredentialsService
{
    public async Task<Result<CorporateFileRepositoryItemDto>> CreateFileRepositoryItemAsync(RegisterFileRepositoryItemRequest request, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ICorporateSecurityAndUserCredentialsPolicy>(request.CompanyId);
            var (isValid, reason) = policy.ValidateFileUpload(request.FileName, request.FileSizeBytes, request.ContentType, request.CompanyId);
            if (!isValid)
            {
                return Result<CorporateFileRepositoryItemDto>.Failure(reason);
            }

            var item = new CorporateFileRepositoryItem
            {
                CompanyId = request.CompanyId,
                FileCode = request.FileCode,
                FileName = request.FileName,
                OriginalFileName = request.OriginalFileName ?? request.FileName,
                ContentType = request.ContentType,
                FileSizeBytes = request.FileSizeBytes,
                StoragePathUri = request.StoragePathUri,
                Sha256Checksum = request.Sha256Checksum ?? SecurityHelper.ComputeSha256Hash(request.FileName + DateTime.UtcNow.Ticks),
                DestinationEntity = request.DestinationEntity ?? "General",
                DestinationEntityId = request.DestinationEntityId,
                Category = request.Category,
                IsCompanyLogo = request.IsCompanyLogo,
                Status = "ACTIVO"
            };

            _dbContext.CorporateFileRepositoryItems.Add(item);
            await _dbContext.SaveChangesAsync(ct);

            return Result<CorporateFileRepositoryItemDto>.Success(MapToFileDto(item));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar archivo en repositorio para empresa {CompanyId}", request.CompanyId);
            return Result<CorporateFileRepositoryItemDto>.Failure("Error al registrar el archivo.");
        }
    }

    public async Task<Result<IReadOnlyList<CorporateFileRepositoryItemDto>>> GetFileRepositoryItemsAsync(FileRepositoryFilterRequest filter, CancellationToken ct = default)
    {
        try
        {
            await EnsureSeededDemoDataAsync(filter.CompanyId, ct);

            var query = _dbContext.CorporateFileRepositoryItems
                .Where(f => f.CompanyId == filter.CompanyId && f.Status == "ACTIVO");

            if (!string.IsNullOrWhiteSpace(filter.SearchText))
            {
                string search = filter.SearchText.Trim().ToLower();
                query = query.Where(f => f.FileName.ToLower().Contains(search) || f.FileCode.ToLower().Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(filter.Category))
            {
                query = query.Where(f => f.Category == filter.Category);
            }

            if (!string.IsNullOrWhiteSpace(filter.DestinationEntity))
            {
                query = query.Where(f => f.DestinationEntity == filter.DestinationEntity);
            }

            if (filter.DestinationEntityId.HasValue && filter.DestinationEntityId.Value > 0)
            {
                query = query.Where(f => f.DestinationEntityId == filter.DestinationEntityId.Value);
            }

            var items = await query
                .OrderByDescending(f => f.CreatedAtUtc)
                .Take(100)
                .ToListAsync(ct);

            var dtos = items.Select(MapToFileDto).ToList();
            return Result<IReadOnlyList<CorporateFileRepositoryItemDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar repositorio de archivos para empresa {CompanyId}", filter.CompanyId);
            return Result<IReadOnlyList<CorporateFileRepositoryItemDto>>.Failure("Error al listar archivos.");
        }
    }

    public async Task<Result<CompanyShareholderRecordDto>> CreateShareholderRecordAsync(CreateShareholderRecordRequest request, CancellationToken ct = default)
    {
        try
        {
            var rfc = (request.TaxIdRfc ?? string.Empty).Trim().ToUpperInvariant();
            var nationality = (request.Nationality ?? "MEXICANA").Trim();
            bool isNational = string.Equals(nationality, "NACIONAL", StringComparison.OrdinalIgnoreCase) ||
                              string.Equals(nationality, "MEXICANA", StringComparison.OrdinalIgnoreCase) ||
                              string.Equals(nationality, "MEXICO", StringComparison.OrdinalIgnoreCase);

            if (isNational)
            {
                if (string.IsNullOrWhiteSpace(request.PostalCode))
                {
                    return Result<CompanyShareholderRecordDto>.Failure("Código Postal Requerido.");
                }
                if (string.IsNullOrWhiteSpace(rfc))
                {
                    return Result<CompanyShareholderRecordDto>.Failure("RFC Requerido.");
                }
            }

            bool rfcExists = await _dbContext.CompanyShareholderRecords
                .AnyAsync(s => s.CompanyId == request.CompanyId && s.TaxIdRfc == rfc && !s.IsDeleted, ct);
            if (rfcExists)
            {
                return Result<CompanyShareholderRecordDto>.Failure("RFC previamente Registrado favor de verificar.");
            }

            var currentUser = string.IsNullOrWhiteSpace(_tenantContext?.CurrentUser) ? "auditor.flota@vortextransportes.mx" : _tenantContext.CurrentUser;

            var shareholder = new CompanyShareholderRecord
            {
                CompanyId = request.CompanyId,
                ShareholderName = request.ShareholderName.Trim(),
                TaxIdRfc = rfc,
                PostalCode = request.PostalCode?.Trim() ?? string.Empty,
                Nationality = nationality,
                ParticipationPercentage = request.ParticipationPercentage,
                SharesCount = request.SharesCount,
                CapitalContribution = request.CapitalContribution,
                IsLegalRepresentative = request.IsLegalRepresentative,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = currentUser
            };

            _dbContext.CompanyShareholderRecords.Add(shareholder);
            await _dbContext.SaveChangesAsync(ct);

            return Result<CompanyShareholderRecordDto>.Success(MapToShareholderDto(shareholder));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar accionista para empresa {CompanyId}", request.CompanyId);
            return Result<CompanyShareholderRecordDto>.Failure("Error al registrar accionista.");
        }
    }

    public async Task<Result<CompanyShareholderRecordDto>> UpdateShareholderRecordAsync(UpdateShareholderRecordRequest request, CancellationToken ct = default)
    {
        try
        {
            var record = await _dbContext.CompanyShareholderRecords
                .FirstOrDefaultAsync(s => s.CompanyId == request.CompanyId && s.Id == request.Id, ct);

            if (record == null)
            {
                return Result<CompanyShareholderRecordDto>.Failure("Registro de accionista no encontrado.");
            }

            var rfc = (request.TaxIdRfc ?? string.Empty).Trim().ToUpperInvariant();
            var nationality = (request.Nationality ?? "MEXICANA").Trim();
            bool isNational = string.Equals(nationality, "NACIONAL", StringComparison.OrdinalIgnoreCase) ||
                              string.Equals(nationality, "MEXICANA", StringComparison.OrdinalIgnoreCase) ||
                              string.Equals(nationality, "MEXICO", StringComparison.OrdinalIgnoreCase);

            if (isNational)
            {
                if (string.IsNullOrWhiteSpace(request.PostalCode))
                {
                    return Result<CompanyShareholderRecordDto>.Failure("Código Postal Requerido.");
                }
                if (string.IsNullOrWhiteSpace(rfc))
                {
                    return Result<CompanyShareholderRecordDto>.Failure("RFC Requerido.");
                }
            }

            bool rfcExists = await _dbContext.CompanyShareholderRecords
                .AnyAsync(s => s.CompanyId == request.CompanyId && s.TaxIdRfc == rfc && s.Id != request.Id && !s.IsDeleted, ct);
            if (rfcExists)
            {
                return Result<CompanyShareholderRecordDto>.Failure("RFC previamente Registrado favor de verificar.");
            }

            var currentUser = string.IsNullOrWhiteSpace(_tenantContext?.CurrentUser) ? "auditor.flota@vortextransportes.mx" : _tenantContext.CurrentUser;

            record.ShareholderName = request.ShareholderName.Trim();
            record.TaxIdRfc = rfc;
            record.PostalCode = request.PostalCode?.Trim() ?? string.Empty;
            record.Nationality = nationality;
            record.ParticipationPercentage = request.ParticipationPercentage;
            record.SharesCount = request.SharesCount;
            record.CapitalContribution = request.CapitalContribution;
            record.IsLegalRepresentative = request.IsLegalRepresentative;
            record.Status = request.Status;
            record.UpdatedAtUtc = DateTime.UtcNow;
            record.UpdatedBy = currentUser;

            await _dbContext.SaveChangesAsync(ct);
            return Result<CompanyShareholderRecordDto>.Success(MapToShareholderDto(record));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar accionista {Id}", request.Id);
            return Result<CompanyShareholderRecordDto>.Failure("Error al actualizar información del accionista.");
        }
    }

    public async Task<Result<bool>> DeleteShareholderRecordAsync(int companyId, int id, CancellationToken ct = default)
    {
        try
        {
            var record = await _dbContext.CompanyShareholderRecords
                .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == id, ct);

            if (record == null)
            {
                return Result<bool>.Failure("Registro de accionista no encontrado.");
            }

            var currentUser = string.IsNullOrWhiteSpace(_tenantContext?.CurrentUser) ? "auditor.flota@vortextransportes.mx" : _tenantContext.CurrentUser;

            record.IsDeleted = true;
            record.Status = "BAJA";
            record.DeletedAtUtc = DateTime.UtcNow;
            record.DeletedBy = currentUser;

            await _dbContext.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar accionista {Id} para empresa {CompanyId}", id, companyId);
            return Result<bool>.Failure("Error al eliminar el accionista.");
        }
    }

    public async Task<Result<IReadOnlyList<CompanyShareholderRecordDto>>> GetShareholdersAsync(int companyId, string? filter = null, CancellationToken ct = default)
    {
        try
        {
            await EnsureSeededDemoDataAsync(companyId, ct);

            var query = _dbContext.CompanyShareholderRecords
                .Where(s => s.CompanyId == companyId && s.Status == "ACTIVO");

            if (!string.IsNullOrWhiteSpace(filter))
            {
                string search = filter.Trim().ToLower();
                query = query.Where(s => s.ShareholderName.ToLower().Contains(search) || s.TaxIdRfc.ToLower().Contains(search));
            }

            var list = await query.OrderByDescending(s => s.ParticipationPercentage).ToListAsync(ct);
            var dtos = list.Select(MapToShareholderDto).ToList();
            return Result<IReadOnlyList<CompanyShareholderRecordDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar accionistas para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<CompanyShareholderRecordDto>>.Failure("Error al consultar catálogo de accionistas.");
        }
    }

    public async Task<Result<CorporateBranchBaseLocationDto>> CreateBranchBaseLocationAsync(CreateCorporateBranchBaseLocationRequest request, CancellationToken ct = default)
    {
        try
        {
            var baseLoc = new CorporateBranchBaseLocation
            {
                CompanyId = request.CompanyId,
                BaseCode = request.BaseCode.ToUpperInvariant(),
                BaseName = request.BaseName,
                OperationalZone = request.OperationalZone,
                StreetAddress = request.StreetAddress ?? string.Empty,
                City = request.City ?? string.Empty,
                State = request.State ?? string.Empty,
                Country = request.Country ?? "MEXICO",
                PostalCode = request.PostalCode ?? string.Empty,
                ContactPhone = request.ContactPhone ?? string.Empty,
                CoordinatorName = request.CoordinatorName ?? string.Empty,
                DisplayOrder = request.DisplayOrder,
                Status = "ACTIVA"
            };

            _dbContext.CorporateBranchBaseLocations.Add(baseLoc);
            await _dbContext.SaveChangesAsync(ct);

            return Result<CorporateBranchBaseLocationDto>.Success(MapToBranchDto(baseLoc));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear base operativa para empresa {CompanyId}", request.CompanyId);
            return Result<CorporateBranchBaseLocationDto>.Failure("Error al registrar base operativa.");
        }
    }

    public async Task<Result<CorporateBranchBaseLocationDto>> UpdateBranchBaseLocationAsync(UpdateCorporateBranchBaseLocationRequest request, CancellationToken ct = default)
    {
        try
        {
            var baseLoc = await _dbContext.CorporateBranchBaseLocations
                .FirstOrDefaultAsync(b => b.CompanyId == request.CompanyId && b.Id == request.Id, ct);

            if (baseLoc == null)
            {
                return Result<CorporateBranchBaseLocationDto>.Failure("Base operativa no encontrada.");
            }

            baseLoc.BaseCode = request.BaseCode.ToUpperInvariant();
            baseLoc.BaseName = request.BaseName;
            baseLoc.OperationalZone = request.OperationalZone;
            baseLoc.StreetAddress = request.StreetAddress;
            baseLoc.City = request.City;
            baseLoc.State = request.State;
            baseLoc.Country = request.Country;
            baseLoc.PostalCode = request.PostalCode;
            baseLoc.ContactPhone = request.ContactPhone;
            baseLoc.CoordinatorName = request.CoordinatorName;
            baseLoc.DisplayOrder = request.DisplayOrder;
            baseLoc.Status = request.Status;
            baseLoc.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);
            return Result<CorporateBranchBaseLocationDto>.Success(MapToBranchDto(baseLoc));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar base operativa {Id}", request.Id);
            return Result<CorporateBranchBaseLocationDto>.Failure("Error al actualizar base operativa.");
        }
    }

    public async Task<Result<IReadOnlyList<CorporateBranchBaseLocationDto>>> GetBranchBaseLocationsAsync(int companyId, string? filter = null, CancellationToken ct = default)
    {
        try
        {
            await EnsureSeededDemoDataAsync(companyId, ct);

            var query = _dbContext.CorporateBranchBaseLocations
                .Where(b => b.CompanyId == companyId && b.Status == "ACTIVA");

            if (!string.IsNullOrWhiteSpace(filter))
            {
                string search = filter.Trim().ToLower();
                query = query.Where(b => b.BaseName.ToLower().Contains(search) || b.BaseCode.ToLower().Contains(search));
            }

            var list = await query.OrderBy(b => b.DisplayOrder).ToListAsync(ct);
            var dtos = list.Select(MapToBranchDto).ToList();
            return Result<IReadOnlyList<CorporateBranchBaseLocationDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar bases operativas para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<CorporateBranchBaseLocationDto>>.Failure("Error al listar bases operativas.");
        }
    }

    public Task<Result<IReadOnlyList<CorporateGroupCompanyDto>>> GetCorporateGroupCompaniesAsync(int companyId, string? filter = null, CancellationToken ct = default)
    {
        var group = new List<CorporateGroupCompanyDto>
        {
            new(1, "MATRIZ", "Vortex Enterprise Logistics S.A. de C.V.", true, "Compañía Controladora y Operaciones Troncales"),
            new(2, "ESPECIALIZADA", "Vortex Refrigerated Freight S.A. de C.V.", true, "División Frío y Transporte Químico"),
            new(3, "CROSSBORDER", "Vortex USA Transborder Logistics LLC", false, "Operación Internacional Laredo / McAllen"),
            new(4, "PATIOS", "Vortex Yard Terminal Management S.A.", true, "Operación de Patios de Clientes y Cross-dock")
        };

        if (!string.IsNullOrWhiteSpace(filter))
        {
            string search = filter.Trim().ToLower();
            group = group.Where(g => g.CompanyName.ToLower().Contains(search) || g.CompanyType.ToLower().Contains(search)).ToList();
        }

        return Task.FromResult(Result<IReadOnlyList<CorporateGroupCompanyDto>>.Success((IReadOnlyList<CorporateGroupCompanyDto>)group));
    }
}
