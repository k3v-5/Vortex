using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ShippingOrderSpecializedService
{
    public async Task<Result<ShippingOrderValidationLegacyResultDto>> ValidateShippingOrderCreationLegacyAsync(
        int companyId,
        ValidateShippingOrderCreationLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<ShippingOrderValidationLegacyResultDto>.Failure("Empresa requerida.");
        }

        if (request.CustomerId <= 0)
        {
            return Result<ShippingOrderValidationLegacyResultDto>.Failure("Cliente requerido.");
        }

        if (request.IsMoroso)
        {
            var auditRecord = new CustomerShippingOrderValidationRecord
            {
                CompanyId = companyId,
                CustomerId = request.CustomerId,
                CustomerName = request.CustomerName?.Trim() ?? string.Empty,
                BookingReference = request.BookingReference?.Trim() ?? string.Empty,
                IsClientDelinquent = true,
                IsBookingMandatory = request.RefBookingObligatoria,
                IsBookingDuplicateForbidden = request.NoDuplicarRefBooking,
                IsBookingUnique = !request.BookingAlreadyExists,
                IsLocationAlignedWithAgreement = request.LocalidadCoincideConConvenio,
                IsOrderApprovedForCreation = false,
                ValidationMessage = "No se puede generar un pedido porque el cliente que estás seleccionando está marcado como cliente Moroso.",
                CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim(),
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.CustomerShippingOrderValidationRecords.Add(auditRecord);
            await _dbContext.SaveChangesAsync(ct);

            return Result<ShippingOrderValidationLegacyResultDto>.Failure(
                "No se puede generar un pedido porque el cliente que estás seleccionando está marcado como cliente Moroso.");
        }

        if (request.RefBookingObligatoria && string.IsNullOrWhiteSpace(request.BookingReference))
        {
            var auditRecord = new CustomerShippingOrderValidationRecord
            {
                CompanyId = companyId,
                CustomerId = request.CustomerId,
                CustomerName = request.CustomerName?.Trim() ?? string.Empty,
                BookingReference = string.Empty,
                IsClientDelinquent = false,
                IsBookingMandatory = true,
                IsBookingDuplicateForbidden = request.NoDuplicarRefBooking,
                IsBookingUnique = true,
                IsLocationAlignedWithAgreement = request.LocalidadCoincideConConvenio,
                IsOrderApprovedForCreation = false,
                ValidationMessage = "La referencia booking es obligatoria para este cliente.",
                CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim(),
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.CustomerShippingOrderValidationRecords.Add(auditRecord);
            await _dbContext.SaveChangesAsync(ct);

            return Result<ShippingOrderValidationLegacyResultDto>.Failure(
                "La referencia booking es obligatoria para este cliente.");
        }

        if ((request.NoDuplicarRefBooking || request.ValidaBookingRepetidoPedidoRuleActive) && request.BookingAlreadyExists)
        {
            var bookingRef = request.BookingReference?.Trim() ?? string.Empty;
            var msg = $"Ya existe un pedido con la referencia booking: {bookingRef}.";

            var auditRecord = new CustomerShippingOrderValidationRecord
            {
                CompanyId = companyId,
                CustomerId = request.CustomerId,
                CustomerName = request.CustomerName?.Trim() ?? string.Empty,
                BookingReference = bookingRef,
                IsClientDelinquent = false,
                IsBookingMandatory = request.RefBookingObligatoria,
                IsBookingDuplicateForbidden = true,
                IsBookingUnique = false,
                IsLocationAlignedWithAgreement = request.LocalidadCoincideConConvenio,
                IsOrderApprovedForCreation = false,
                ValidationMessage = msg,
                CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim(),
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.CustomerShippingOrderValidationRecords.Add(auditRecord);
            await _dbContext.SaveChangesAsync(ct);

            return Result<ShippingOrderValidationLegacyResultDto>.Failure(msg);
        }

        if (!request.UnitExists)
        {
            return Result<ShippingOrderValidationLegacyResultDto>.Failure(
                "La unidad especificada no existe para esta empresa.");
        }

        if (!request.LocalidadCoincideConConvenio)
        {
            return Result<ShippingOrderValidationLegacyResultDto>.Failure(
                "Las localidades no coinciden con las del convenio seleccionado.");
        }

        var successRecord = new CustomerShippingOrderValidationRecord
        {
            CompanyId = companyId,
            CustomerId = request.CustomerId,
            CustomerName = request.CustomerName?.Trim() ?? string.Empty,
            BookingReference = request.BookingReference?.Trim() ?? string.Empty,
            IsClientDelinquent = false,
            IsBookingMandatory = request.RefBookingObligatoria,
            IsBookingDuplicateForbidden = request.NoDuplicarRefBooking,
            IsBookingUnique = true,
            IsLocationAlignedWithAgreement = true,
            IsOrderApprovedForCreation = true,
            ValidationMessage = "Pedido validado exitosamente para su creación.",
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.CustomerShippingOrderValidationRecords.Add(successRecord);
        await _dbContext.SaveChangesAsync(ct);

        var resultDto = new ShippingOrderValidationLegacyResultDto(
            IsApproved: true,
            Message: "Pedido validado exitosamente para su creación.");

        return Result<ShippingOrderValidationLegacyResultDto>.Success(resultDto);
    }

    public async Task<Result<ShippingOrderValidationLegacyResultDto>> GetShippingOrderValidationStatusLegacyAsync(
        int companyId,
        int customerId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<ShippingOrderValidationLegacyResultDto>.Failure("Empresa requerida.");
        }

        var record = await _dbContext.CustomerShippingOrderValidationRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && r.CustomerId == customerId && !r.IsDeleted)
            .OrderByDescending(r => r.CreatedAtUtc)
            .FirstOrDefaultAsync(ct);

        if (record == null)
        {
            return Result<ShippingOrderValidationLegacyResultDto>.Failure("No se encontró registro de validación para el cliente especificado.");
        }

        var dto = new ShippingOrderValidationLegacyResultDto(
            record.IsOrderApprovedForCreation,
            record.ValidationMessage);

        return Result<ShippingOrderValidationLegacyResultDto>.Success(dto);
    }
}
