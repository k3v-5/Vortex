using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.CommercialAgreements.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FreightCommercialService
{
    public async Task<Result<OrderClassificationDto>> GetOrderClassificationByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.OrderClassifications
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == CurrentCompanyId && !x.IsDeleted, cancellationToken);

        if (item == null)
            return Result<OrderClassificationDto>.Failure("Registro no encontrado.");

        return Result<OrderClassificationDto>.Success(new OrderClassificationDto(
            item.Id,
            item.CompanyId,
            item.Name,
            item.IsTransfer,
            item.IsActive,
            string.Empty
        ));
    }

    public async Task<Result<OrderClassificationDto>> SaveOrderClassificationAsync(
        SaveOrderClassificationRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
            return Result<OrderClassificationDto>.Failure("Nombre es requerido");

        var companyId = CurrentCompanyId;
        var name = request.Nombre.Trim().ToUpperInvariant();
        var performer = string.IsNullOrWhiteSpace(request.User) ? (_tenantContext.CurrentUser ?? "SYSTEM") : request.User.Trim();

        OrderClassification entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.OrderClassifications
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<OrderClassificationDto>.Failure("Ocurrió un error, contacte a soporte");

            existing.Name = name;
            existing.IsTransfer = request.IsTransfer;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            entity = existing;
        }
        else
        {
            entity = new OrderClassification
            {
                CompanyId = companyId,
                Name = name,
                IsTransfer = request.IsTransfer,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.OrderClassifications.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<OrderClassificationDto>.Success(new OrderClassificationDto(
            entity.Id,
            entity.CompanyId,
            entity.Name,
            entity.IsTransfer,
            entity.IsActive,
            "Registro guardado con éxito"
        ));
    }

    public async Task<Result<string>> DeleteOrderClassificationAsync(
        int id,
        string? user,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<string>.Failure("Tiene que seleccionar un registro para eliminar");

        var companyId = CurrentCompanyId;
        var performer = string.IsNullOrWhiteSpace(user) ? (_tenantContext.CurrentUser ?? "SYSTEM") : user.Trim();

        var existing = await _dbContext.OrderClassifications
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (existing == null)
            return Result<string>.Failure("Ocurrió un error, contacte a soporte");

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = performer;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Registro eliminado con éxito");
    }
}
