using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class BillingAndSatPaymentService
{
    private const string MsgPaymentMethodSaveError = "El registro no fue actualizado! intente mas tarde o llame a soporte por favor.";

    public async Task<Result<PaymentMethodLegacyDto>> GetPaymentMethodLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        var term = await _dbContext.SatPaymentMethodTerms
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted && (companyId <= 0 || x.CompanyId == companyId), cancellationToken);
        if (term is null)
            return Result<PaymentMethodLegacyDto>.Failure("Forma de pago no encontrada.");

        var ext = await _dbContext.PaymentMethodTermLegacyExtensions
            .FirstOrDefaultAsync(x => x.SatPaymentMethodTermId == term.Id && !x.IsDeleted, cancellationToken);

        return Result<PaymentMethodLegacyDto>.Success(MapPaymentMethodLegacyDto(term, ext, "OK"));
    }

    public async Task<Result<PaymentMethodLegacyDto>> SavePaymentMethodLegacyAsync(
        SavePaymentMethodLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Description))
            return Result<PaymentMethodLegacyDto>.Failure("La clave y la descripción de la forma de pago son requeridas.");

        if (request.EffectiveStartDateUtc.HasValue
            && request.EffectiveEndDateUtc.HasValue
            && request.EffectiveEndDateUtc.Value.Date < request.EffectiveStartDateUtc.Value.Date)
        {
            return Result<PaymentMethodLegacyDto>.Failure("La fecha fin de vigencia no puede ser menor a la fecha inicio de vigencia.");
        }

        var companyId = request.CompanyId > 0 ? request.CompanyId : 1;
        var code = request.Code.Trim().ToUpperInvariant();
        var description = request.Description.Trim();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var duplicateExists = await _dbContext.SatPaymentMethodTerms.AnyAsync(
            x => !x.IsDeleted && x.CompanyId == companyId && x.Id != request.Id && x.Code == code,
            cancellationToken);
        if (duplicateExists)
            return Result<PaymentMethodLegacyDto>.Failure($"Ya existe una forma de pago registrada con clave {code}.");

        SatPaymentMethodTerm? term;
        if (request.Id > 0)
        {
            term = await _dbContext.SatPaymentMethodTerms
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted && (request.CompanyId <= 0 || x.CompanyId == companyId), cancellationToken);
            if (term is null)
                return Result<PaymentMethodLegacyDto>.Failure(MsgPaymentMethodSaveError);

            term.Code = code;
            term.Description = description;
            term.TermType = "FormaPago";
            term.IsActive = true;
            term.UpdatedAtUtc = DateTime.UtcNow;
            term.UpdatedBy = actor;
        }
        else
        {
            term = new SatPaymentMethodTerm
            {
                CompanyId = companyId,
                Code = code,
                Description = description,
                TermType = "FormaPago",
                IsElectronic = true,
                IsActive = true,
                CreatedBy = actor
            };
            _dbContext.SatPaymentMethodTerms.Add(term);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var ext = await _dbContext.PaymentMethodTermLegacyExtensions
            .FirstOrDefaultAsync(x => x.SatPaymentMethodTermId == term.Id && !x.IsDeleted, cancellationToken);
        if (ext is null)
        {
            ext = new PaymentMethodTermLegacyExtension
            {
                CompanyId = companyId,
                SatPaymentMethodTermId = term.Id,
                EffectiveStartDateUtc = request.EffectiveStartDateUtc,
                EffectiveEndDateUtc = request.EffectiveEndDateUtc,
                CreatedBy = actor
            };
            _dbContext.PaymentMethodTermLegacyExtensions.Add(ext);
        }
        else
        {
            ext.EffectiveStartDateUtc = request.EffectiveStartDateUtc;
            ext.EffectiveEndDateUtc = request.EffectiveEndDateUtc;
            ext.UpdatedAtUtc = DateTime.UtcNow;
            ext.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<PaymentMethodLegacyDto>.Success(
            MapPaymentMethodLegacyDto(term, ext, $"El registro <b>{term.Id}</b> fue guardado!."));
    }

    public async Task<Result<string>> DeletePaymentMethodLegacyAsync(
        int companyId,
        int id,
        string? user,
        CancellationToken cancellationToken = default)
    {
        var term = await _dbContext.SatPaymentMethodTerms
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted && (companyId <= 0 || x.CompanyId == companyId), cancellationToken);
        if (term is null)
            return Result<string>.Failure(MsgPaymentMethodSaveError);

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        term.IsDeleted = true;
        term.IsActive = false;
        term.DeletedAtUtc = now;
        term.DeletedBy = actor;

        var ext = await _dbContext.PaymentMethodTermLegacyExtensions
            .FirstOrDefaultAsync(x => x.SatPaymentMethodTermId == term.Id && !x.IsDeleted, cancellationToken);
        if (ext is not null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"El registro <b>{id}</b> fue Eliminado!.");
    }

    private static PaymentMethodLegacyDto MapPaymentMethodLegacyDto(
        SatPaymentMethodTerm term,
        PaymentMethodTermLegacyExtension? ext,
        string message) =>
        new(
            term.Id,
            term.CompanyId,
            term.Code,
            term.Description,
            ext?.EffectiveStartDateUtc,
            ext?.EffectiveEndDateUtc,
            term.IsActive,
            message);
}
