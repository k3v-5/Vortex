using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Governance.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.Governance;

public sealed class GovernanceChecklistsService
{
    private readonly VortexDbContext _dbContext;

    public GovernanceChecklistsService(VortexDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<Result<List<PersonnelChecklistSectionDto>>> GetChecklistSectionsAsync(
        int companyId, CancellationToken cancellationToken = default)
    {
        var sections = await _dbContext.RequisitionChecklistSections
            .Where(e => e.CompanyId == companyId).OrderBy(e => e.Order).ToListAsync(cancellationToken);
        var sectionIds = sections.Select(e => e.Id).ToList();
        var items = await _dbContext.RequisitionChecklistItems
            .Where(e => e.CompanyId == companyId && sectionIds.Contains(e.SectionId))
            .OrderBy(e => e.Order).ToListAsync(cancellationToken);

        var list = sections.Select(s =>
        {
            var secItems = items.Where(i => i.SectionId == s.Id).Select(i => new PersonnelChecklistItemDto(
                i.Id, i.CompanyId, i.SectionId, i.ItemCode, i.ItemDescription, i.DocumentType,
                i.IsMandatory, i.RequiresFileAttachment, i.ExpiryValidationRequired, i.Order, i.Status, i.CreatedAtUtc)).ToList();
            return new PersonnelChecklistSectionDto(
                s.Id, s.CompanyId, s.SectionCode, s.SectionName, s.Order, s.TargetWorkerCategory,
                s.IsMandatory, s.Status, s.CreatedAtUtc, secItems);
        }).ToList();

        return Result<List<PersonnelChecklistSectionDto>>.Success(list);
    }

    public async Task<Result<PersonnelChecklistSectionDto>> CreateChecklistSectionAsync(
        int companyId, CreatePersonnelChecklistSectionRequest request, CancellationToken cancellationToken = default)
    {
        var section = new RequisitionChecklistSection
        {
            CompanyId = companyId,
            SectionCode = request.SectionCode.Trim().ToUpperInvariant(),
            SectionName = request.SectionName.Trim(),
            Order = request.Order,
            TargetWorkerCategory = request.TargetWorkerCategory.Trim().ToUpperInvariant(),
            IsMandatory = request.IsMandatory,
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow
        };
        _dbContext.RequisitionChecklistSections.Add(section);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<PersonnelChecklistSectionDto>.Success(new PersonnelChecklistSectionDto(
            section.Id, section.CompanyId, section.SectionCode, section.SectionName, section.Order,
            section.TargetWorkerCategory, section.IsMandatory, section.Status, section.CreatedAtUtc,
            new List<PersonnelChecklistItemDto>()));
    }

    public async Task<Result<PersonnelChecklistItemDto>> CreateChecklistItemAsync(
        int companyId, CreatePersonnelChecklistItemRequest request, CancellationToken cancellationToken = default)
    {
        var sec = await _dbContext.RequisitionChecklistSections
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == request.SectionId, cancellationToken);
        if (sec == null) return Result<PersonnelChecklistItemDto>.Failure("La sección de checklist indicada no existe.");

        var item = new RequisitionChecklistItem
        {
            CompanyId = companyId,
            SectionId = request.SectionId,
            ItemCode = request.ItemCode.Trim().ToUpperInvariant(),
            ItemDescription = request.ItemDescription.Trim(),
            DocumentType = request.DocumentType.Trim().ToUpperInvariant(),
            IsMandatory = request.IsMandatory,
            RequiresFileAttachment = request.RequiresFileAttachment,
            ExpiryValidationRequired = request.ExpiryValidationRequired,
            Order = request.Order,
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow
        };
        _dbContext.RequisitionChecklistItems.Add(item);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<PersonnelChecklistItemDto>.Success(new PersonnelChecklistItemDto(
            item.Id, item.CompanyId, item.SectionId, item.ItemCode, item.ItemDescription, item.DocumentType,
            item.IsMandatory, item.RequiresFileAttachment, item.ExpiryValidationRequired, item.Order, item.Status, item.CreatedAtUtc));
    }
}
