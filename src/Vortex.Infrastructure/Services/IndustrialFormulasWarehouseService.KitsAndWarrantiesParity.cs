using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.IndustrialFormulasWarehouse.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class IndustrialFormulasWarehouseService
{
    private static readonly string[] CgiDateFormats = { "dd/MM/yyyy", "dd/MM/yyyy HH:mm", "yyyy-MM-dd", "yyyy-MM-ddTHH:mm:ss" };

    public async Task<Result<LegacyWarrantyCardCgiResultDto>> GetCgiCardByIdAsync(
        int id,
        int companyId,
        CancellationToken ct = default)
    {
        var card = await _dbContext.WarrantyCardsCgi
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && (c.CompanyId == companyId || companyId <= 0) && !c.IsDeleted, ct);

        if (card == null)
            return Result<LegacyWarrantyCardCgiResultDto>.Failure(
                $"Error al cargar datos : {id} intente mas tarde o llame a soporte por favor.");

        return Result<LegacyWarrantyCardCgiResultDto>.Success(
            new LegacyWarrantyCardCgiResultDto(
                card.Id, card.CompanyId, card.CardNumber, card.ActivationDate,
                card.ExpirationDate, card.Comments, card.Status, string.Empty));
    }

    public async Task<Result<LegacyWarrantyCardCgiResultDto>> SaveLegacyCgiCardAsync(
        int companyId,
        SaveLegacyWarrantyCardCgiRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.CardNumber))
            return Result<LegacyWarrantyCardCgiResultDto>.Failure("No se pudo Guardar la tarjeta, por favor contacte a soporte");

        DateTime activationDate;
        if (request.ActivationDate.HasValue)
        {
            activationDate = request.ActivationDate.Value;
        }
        else if (!DateTime.TryParseExact(
            request.ActivationDateText?.Trim(),
            CgiDateFormats,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out activationDate))
        {
            activationDate = DateTime.UtcNow;
        }

        var policy = _tenantPolicyProvider.GetPolicy<IIndustrialFormulasWarehousePolicy>(companyId);
        var validityMonths = policy.GetDefaultCgiValidityMonths(companyId);
        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var cardNumber = request.CardNumber.Trim().ToUpperInvariant();
        var comments = request.Comments?.Trim() ?? string.Empty;

        WarrantyCardCgi card;
        if (request.Id > 0)
        {
            var existing = await _dbContext.WarrantyCardsCgi
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == companyId && !c.IsDeleted, ct);

            if (existing == null)
                return Result<LegacyWarrantyCardCgiResultDto>.Failure("No se pudo Guardar la tarjeta, por favor contacte a soporte");

            existing.CardNumber = cardNumber;
            existing.ActivationDate = activationDate;
            existing.ExpirationDate = activationDate.AddMonths(validityMonths);
            existing.Comments = comments;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            card = existing;
        }
        else
        {
            card = new WarrantyCardCgi
            {
                CompanyId = companyId,
                CardNumber = cardNumber,
                ActivationDate = activationDate,
                ExpirationDate = activationDate.AddMonths(validityMonths),
                AssociatedProductId = request.AssociatedProductId,
                AssociatedProductCode = request.AssociatedProductCode?.Trim().ToUpperInvariant() ?? string.Empty,
                AssociatedProductName = request.AssociatedProductName?.Trim() ?? string.Empty,
                SupplierOrVendor = request.SupplierOrVendor?.Trim() ?? string.Empty,
                Comments = comments,
                Status = "ACTIVA",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.WarrantyCardsCgi.Add(card);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<LegacyWarrantyCardCgiResultDto>.Success(
            new LegacyWarrantyCardCgiResultDto(
                card.Id, card.CompanyId, card.CardNumber, card.ActivationDate,
                card.ExpirationDate, card.Comments, card.Status, "Se ha guardado la tarjeta correctamente."));
    }

    public async Task<Result<string>> DeleteLegacyCgiCardAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        var existing = await _dbContext.WarrantyCardsCgi
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure("No se pudo Eliminar la tarjeta, por favor contacte a soporte.");

        existing.IsDeleted = true;
        existing.Status = "ELIMINADA";
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Inventario Eliminado.");
    }
}
