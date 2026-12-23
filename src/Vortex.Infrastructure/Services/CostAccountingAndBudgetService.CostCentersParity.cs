using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.CostAccountingAndBudget.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CostAccountingAndBudgetService
{
    public async Task<Result<LegacyCostCenterResultDto>> SaveLegacyCostCenterAsync(
        int companyId,
        SaveLegacyCostCenterRequest request,
        string userName,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.CostType))
            return Result<LegacyCostCenterResultDto>.Failure("Para guardar, es necesario capturar el campo <b>Tipo</b>");

        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<LegacyCostCenterResultDto>.Failure("Para guardar, es necesario capturar el campo <b>Nombre</b>");

        var costType = request.CostType.Trim();
        var name = request.Name.Trim();
        var performer = string.IsNullOrWhiteSpace(userName) ? "SYSTEM" : userName.Trim();

        var duplicateExists = await _dbContext.CostCenters
            .AnyAsync(c => c.CompanyId == companyId
                && !c.IsDeleted
                && c.Id != request.Id
                && c.CostType == costType
                && c.Name == name, cancellationToken);

        if (duplicateExists)
            return Result<LegacyCostCenterResultDto>.Failure(
                $"Ya existe un centro de costo de Tipo <b>{costType}</b> con el Nombre <b>{name}</b>.", "-1");

        CostCenter entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.CostCenters
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<LegacyCostCenterResultDto>.Failure(
                    "Ocurrió un error al intentar guardar, intente de nuevo mas tarde o contacte a soporte, por favor.");

            var linkedToPaidCxp = await _dbContext.VendorPayableSplitRecords
                .Include(s => s.Invoice)
                .AnyAsync(s => s.CompanyId == companyId
                    && !s.IsDeleted
                    && s.CostCenterCode == existing.Code
                    && s.Invoice != null
                    && !s.Invoice.IsDeleted
                    && (s.Invoice.PaidAmount > 0 || s.Invoice.Status == "PAID" || s.Invoice.PaymentDate != null),
                    cancellationToken);

            if (linkedToPaidCxp)
                return Result<LegacyCostCenterResultDto>.Failure("El centro de costo está relacionado a una CXP pagada.", "-2");

            existing.CostType = costType;
            existing.Name = name;
            existing.Description = request.Description?.Trim() ?? existing.Description;
            if (!string.IsNullOrWhiteSpace(request.Code))
                existing.Code = request.Code.Trim().ToUpperInvariant();
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            entity = existing;
        }
        else
        {
            var generatedCode = string.IsNullOrWhiteSpace(request.Code)
                ? $"CC-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}"
                : request.Code.Trim().ToUpperInvariant();

            entity = new CostCenter
            {
                CompanyId = companyId,
                Code = generatedCode,
                Name = name,
                Description = request.Description?.Trim() ?? string.Empty,
                CostType = costType,
                Status = "Activo",
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.CostCenters.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<LegacyCostCenterResultDto>.Success(
            new LegacyCostCenterResultDto(
                entity.Id, entity.CompanyId, entity.Code, entity.Name, entity.Description,
                entity.CostType, entity.IsActive, "Guardado exitosamente."));
    }

    public async Task<Result<string>> DeleteLegacyCostCenterAsync(
        int companyId,
        int id,
        string userName,
        CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.CostCenters
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);

        if (existing == null)
            return Result<string>.Failure(
                "Ocurrió un error al intentar eliminar, intente de nuevo mas tarde o contacte a soporte, por favor.");

        var linkedToAnyCxp = await _dbContext.VendorPayableSplitRecords
            .AnyAsync(s => s.CompanyId == companyId && !s.IsDeleted && s.CostCenterCode == existing.Code, cancellationToken);

        if (linkedToAnyCxp)
            return Result<string>.Failure("El centro de costo se encuentra relacionado a una <b>CXP</b>.", "-1");

        existing.IsDeleted = true;
        existing.IsActive = false;
        existing.Status = "Inactivo";
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(userName) ? "SYSTEM" : userName.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Eliminado exitosamente.");
    }

    public async Task<Result<LegacyCostCenterResultDto>> SaveSimpleCostCenterAsync(
        int companyId,
        SaveLegacySimpleCostCenterRequest request,
        string userName,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.CostCenterCode) || string.IsNullOrWhiteSpace(request.Description))
            return Result<LegacyCostCenterResultDto>.Failure("Ocurrió un error al guardar, contacte a soporte.");

        var code = request.CostCenterCode.Trim().ToUpperInvariant();
        var description = request.Description.Trim();
        var performer = string.IsNullOrWhiteSpace(userName) ? "SYSTEM" : userName.Trim();

        CostCenter entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.CostCenters
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<LegacyCostCenterResultDto>.Failure("Ocurrió un error al guardar, contacte a soporte.");

            existing.Code = code;
            existing.Description = description;
            existing.Name = description;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            entity = existing;
        }
        else
        {
            entity = new CostCenter
            {
                CompanyId = companyId,
                Code = code,
                Name = description,
                Description = description,
                CostType = "GENERAL",
                Status = "Activo",
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.CostCenters.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<LegacyCostCenterResultDto>.Success(
            new LegacyCostCenterResultDto(
                entity.Id, entity.CompanyId, entity.Code, entity.Name, entity.Description,
                entity.CostType, entity.IsActive, "Se guardó correctamente."));
    }

    public async Task<Result<string>> DeleteSimpleCostCenterAsync(
        int companyId,
        int id,
        string userName,
        CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.CostCenters
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);

        if (existing == null)
            return Result<string>.Failure("Ocurrió un error al eliminar, contacte a soporte.");

        existing.IsDeleted = true;
        existing.IsActive = false;
        existing.Status = "Inactivo";
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(userName) ? "SYSTEM" : userName.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Se eliminó correctamente.");
    }
}
