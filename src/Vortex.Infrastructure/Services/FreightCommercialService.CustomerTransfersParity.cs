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
    public async Task<Result<CustomerTransferClientDto>> GetCustomerTransferClientByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.CustomerTransferClients
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == CurrentCompanyId && !x.IsDeleted, cancellationToken);

        if (item == null)
            return Result<CustomerTransferClientDto>.Failure("Registro no encontrado.");

        return Result<CustomerTransferClientDto>.Success(new CustomerTransferClientDto(
            item.Id,
            item.CompanyId,
            item.Code,
            item.Name,
            item.TaxId,
            item.ManufacturerId,
            item.ManufacturerName,
            item.IsActive,
            string.Empty
        ));
    }

    public async Task<Result<CustomerTransferClientDto>> SaveCustomerTransferClientAsync(
        SaveCustomerTransferClientRequest request,
        CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var performer = string.IsNullOrWhiteSpace(request.User) ? (_tenantContext.CurrentUser ?? "SYSTEM") : request.User.Trim();

        CustomerTransferClient entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.CustomerTransferClients
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<CustomerTransferClientDto>.Failure("No se pudo guardar, por favor contacte a soporte");

            existing.Code = request.Codigo?.Trim() ?? string.Empty;
            existing.Name = request.Nombre?.Trim() ?? string.Empty;
            existing.TaxId = request.Rfc?.Trim();
            existing.ManufacturerId = request.Fabricante;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            entity = existing;
        }
        else
        {
            entity = new CustomerTransferClient
            {
                CompanyId = companyId,
                Code = request.Codigo?.Trim() ?? string.Empty,
                Name = request.Nombre?.Trim() ?? string.Empty,
                TaxId = request.Rfc?.Trim(),
                ManufacturerId = request.Fabricante,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.CustomerTransferClients.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<CustomerTransferClientDto>.Success(new CustomerTransferClientDto(
            entity.Id,
            entity.CompanyId,
            entity.Code,
            entity.Name,
            entity.TaxId,
            entity.ManufacturerId,
            entity.ManufacturerName,
            entity.IsActive,
            "Guardado Correctamente"
        ));
    }

    public async Task<Result<string>> DeleteCustomerTransferClientAsync(
        int id,
        string? user,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<string>.Failure("No se pudo eliminar, por favor contacte a soporte");

        var companyId = CurrentCompanyId;
        var performer = string.IsNullOrWhiteSpace(user) ? (_tenantContext.CurrentUser ?? "SYSTEM") : user.Trim();

        var existing = await _dbContext.CustomerTransferClients
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (existing == null)
            return Result<string>.Failure("No se pudo eliminar, por favor contacte a soporte");

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = performer;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Eliminado Correctamente");
    }
}
