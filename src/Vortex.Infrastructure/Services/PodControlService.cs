using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class PodControlService : IPodControlService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreatePodTripMasterRequest> _createValidator;
    private readonly IValidator<UploadPodDocumentFileRequest> _uploadValidator;
    private readonly IValidator<AuditPodDocumentFileRequest> _auditValidator;
    private readonly IValidator<RegisterPodDiscrepancyRequest> _discrepancyValidator;
    private readonly IValidator<ResolvePodDiscrepancyRequest> _resolveValidator;
    private readonly IValidator<LiberatePodForBillingRequest> _liberateValidator;

    public PodControlService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        IValidator<CreatePodTripMasterRequest> createValidator,
        IValidator<UploadPodDocumentFileRequest> uploadValidator,
        IValidator<AuditPodDocumentFileRequest> auditValidator,
        IValidator<RegisterPodDiscrepancyRequest> discrepancyValidator,
        IValidator<ResolvePodDiscrepancyRequest> resolveValidator,
        IValidator<LiberatePodForBillingRequest> liberateValidator)
    {
        _context = context;
        _policyProvider = policyProvider;
        _createValidator = createValidator;
        _uploadValidator = uploadValidator;
        _auditValidator = auditValidator;
        _discrepancyValidator = discrepancyValidator;
        _resolveValidator = resolveValidator;
        _liberateValidator = liberateValidator;
    }

    private int GetCurrentCompanyId() => _context.CurrentCompanyId == 0 ? 1 : _context.CurrentCompanyId;

    public async Task<Result<PodTripMasterDto>> CreatePodDossierAsync(CreatePodTripMasterRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _createValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<PodTripMasterDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        int companyId = request.CompanyId > 0 ? request.CompanyId : GetCurrentCompanyId();

        string monthPrefix = $"POD-{DateTime.UtcNow:yyyyMM}-";
        int count = await _context.PodTripMasters
            .IgnoreQueryFilters()
            .CountAsync(p => p.CompanyId == companyId && p.Folio.StartsWith(monthPrefix), cancellationToken);
        string folio = $"{monthPrefix}{(count + 1):D5}";

        var dossier = new PodTripMaster
        {
            CompanyId = companyId,
            Folio = folio,
            AssignmentOrderId = request.AssignmentOrderId,
            AssignmentOrderFolio = request.AssignmentOrderFolio,
            TripTrackingFolio = request.TripTrackingFolio,
            CustomerId = request.CustomerId,
            CustomerCode = request.CustomerCode,
            CustomerName = request.CustomerName,
            DeliveryDestinationCity = request.DeliveryDestinationCity,
            DeliveryAddress = request.DeliveryAddress,
            PlannedDeliveryUtc = request.PlannedDeliveryUtc,
            ActualDeliveryUtc = request.ActualDeliveryUtc,
            Status = PodAuditStatus.PendienteRecepcion,
            HasDiscrepancy = false,
            IsLiberatedForBilling = false,
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SISTEMA_EXPEDIENTES_POD"
        };

        _context.PodTripMasters.Add(dossier);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<PodTripMasterDto>.Success(MapToDossierDto(dossier));
    }

    public async Task<Result<PodTripMasterDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var dossier = await _context.PodTripMasters
            .Include(p => p.Files)
            .Include(p => p.Discrepancies)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (dossier == null)
            return Result<PodTripMasterDto>.Failure($"No se encontró el expediente POD con ID {id}.");

        return Result<PodTripMasterDto>.Success(MapToDossierDto(dossier));
    }

    public async Task<Result<PodTripMasterDto>> GetByFolioAsync(string folio, CancellationToken cancellationToken = default)
    {
        var dossier = await _context.PodTripMasters
            .Include(p => p.Files)
            .Include(p => p.Discrepancies)
            .FirstOrDefaultAsync(p => p.Folio == folio, cancellationToken);

        if (dossier == null)
            return Result<PodTripMasterDto>.Failure($"No se encontró el expediente POD con folio {folio}.");

        return Result<PodTripMasterDto>.Success(MapToDossierDto(dossier));
    }

    public async Task<Result<PodTripMasterDto>> GetByAssignmentOrderFolioAsync(string assignmentOrderFolio, CancellationToken cancellationToken = default)
    {
        var dossier = await _context.PodTripMasters
            .Include(p => p.Files)
            .Include(p => p.Discrepancies)
            .FirstOrDefaultAsync(p => p.AssignmentOrderFolio == assignmentOrderFolio, cancellationToken);

        if (dossier == null)
            return Result<PodTripMasterDto>.Failure($"No se encontró expediente POD para la orden {assignmentOrderFolio}.");

        return Result<PodTripMasterDto>.Success(MapToDossierDto(dossier));
    }

    public async Task<PagedResult<PodTripMasterDto>> GetDossiersPagedAsync(int pageNumber = 1, int pageSize = 20, PodAuditStatus? status = null, int? customerId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.PodTripMasters
            .AsNoTracking()
            .Include(p => p.Files)
            .Include(p => p.Discrepancies)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(p => p.Status == status.Value);

        if (customerId.HasValue && customerId.Value > 0)
            query = query.Where(p => p.CustomerId == customerId.Value);

        int totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(p => p.PlannedDeliveryUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var dtos = items.Select(MapToDossierDto).ToList();
        return new PagedResult<PodTripMasterDto>(dtos, totalCount, pageNumber, pageSize);
    }

    public async Task<Result<PodDocumentFileDto>> UploadDocumentAsync(UploadPodDocumentFileRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _uploadValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<PodDocumentFileDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var dossier = await _context.PodTripMasters
            .Include(p => p.Files)
            .FirstOrDefaultAsync(p => p.Id == request.PodTripMasterId, cancellationToken);

        if (dossier == null)
            return Result<PodDocumentFileDto>.Failure($"No se encontró el expediente POD con ID {request.PodTripMasterId}.");

        var file = new PodDocumentFile
        {
            CompanyId = dossier.CompanyId,
            PodTripMasterId = dossier.Id,
            DocumentType = request.DocumentType,
            DocumentTypeName = request.DocumentType.ToString(),
            FileName = request.FileName,
            FileExtension = request.FileExtension,
            FileStorageUri = request.FileStorageUri,
            FileSizeBytes = request.FileSizeBytes,
            FileHashSha256 = request.FileHashSha256,
            RecipientFullName = request.RecipientFullName,
            RecipientIdNumber = request.RecipientIdNumber,
            AuditStatus = PodAuditStatus.RecibidoDigital,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.UploadedByUsername
        };

        if (dossier.Status == PodAuditStatus.PendienteRecepcion)
            dossier.Status = PodAuditStatus.EnAuditoriaCalidad;

        dossier.Files.Add(file);
        dossier.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<PodDocumentFileDto>.Success(MapToFileDto(file));
    }
}
