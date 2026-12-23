using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<CommercialAgreementB1LegacyDto>> GetCommercialAgreementB1ByIdLegacyAsync(
        int companyId,
        int agreementId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<CommercialAgreementB1LegacyDto>.Failure("Empresa requerida.");

        var agreement = await _dbContext.CommercialFreightAgreements
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == agreementId && a.CompanyId == companyId && !a.IsDeleted, cancellationToken);

        if (agreement == null)
            return Result<CommercialAgreementB1LegacyDto>.Failure("Convenio comercial no encontrado.");

        var profile = await LoadB1ProfileWithChildrenAsync(companyId, agreementId, false, cancellationToken);
        return Result<CommercialAgreementB1LegacyDto>.Success(MapAgreementB1ToDto(agreement, profile, string.Empty));
    }

    public async Task<Result<CommercialAgreementB1LegacyDto>> SaveCommercialAgreementB1LegacyAsync(
        int companyId,
        SaveCommercialAgreementB1LegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<CommercialAgreementB1LegacyDto>.Failure("Empresa requerida.");

        var validationError = await ValidateCommercialAgreementB1Async(companyId, request, cancellationToken);
        if (validationError != null)
            return Result<CommercialAgreementB1LegacyDto>.Failure(validationError);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        CommercialFreightAgreement? agreement = null;
        if (request.AgreementId > 0)
        {
            agreement = await _dbContext.CommercialFreightAgreements
                .FirstOrDefaultAsync(a => a.Id == request.AgreementId && a.CompanyId == companyId && !a.IsDeleted, cancellationToken);

            if (agreement == null)
                return Result<CommercialAgreementB1LegacyDto>.Failure("Convenio comercial no encontrado.");
        }

        if (agreement == null)
        {
            agreement = new CommercialFreightAgreement
            {
                CompanyId = companyId,
                AgreementType = "CONVENIO_VENTA_B1",
                Status = "ACTIVO",
                Currency = "MXN",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.CommercialFreightAgreements.Add(agreement);
        }

        agreement.AgreementFolio = request.Clave.Trim();
        agreement.AgreementName = request.Nombre.Trim();
        agreement.CustomerId = request.CustomerId;
        agreement.StartDateUtc = request.FechaAlta.ToUniversalTime();
        agreement.EndDateUtc = request.VigenciaHasta.ToUniversalTime();
        agreement.UpdatedBy = actor;
        agreement.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        var profile = await LoadB1ProfileWithChildrenAsync(companyId, agreement.Id, true, cancellationToken);
        if (profile == null)
        {
            profile = new CommercialAgreementB1Profile
            {
                CompanyId = companyId,
                CommercialFreightAgreementId = agreement.Id,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.CommercialAgreementB1Profiles.Add(profile);
        }

        if (profile.HasUnbilledPendingOrders || request.HasUnbilledPendingOrders)
            return Result<CommercialAgreementB1LegacyDto>.Failure("No es posible modificar el convenio ya que tiene pedidos sin timbrar");

        ApplyB1ProfileFields(profile, request, actor);
        ReplaceB1Children(profile, companyId, request, actor);

        await _dbContext.SaveChangesAsync(cancellationToken);

        var (_, hasWarning) = ComputeKmVariance(profile.BilledKm, profile.OperatingKm);
        var message = hasWarning
            ? "Variación mayor al 10% en Kms operativo y para cobro"
            : "Convenio guardado correctamente.";

        return Result<CommercialAgreementB1LegacyDto>.Success(MapAgreementB1ToDto(agreement, profile, message));
    }

    public async Task<Result<CommercialAgreementB1LegacyDto>> CloneCommercialAgreementB1LegacyAsync(
        int companyId,
        CloneCommercialAgreementB1Request request,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<CommercialAgreementB1LegacyDto>.Failure("Empresa requerida.");

        var source = await _dbContext.CommercialFreightAgreements
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == request.SourceAgreementId && a.CompanyId == companyId && !a.IsDeleted, cancellationToken);

        if (source == null)
            return Result<CommercialAgreementB1LegacyDto>.Failure("Convenio origen no encontrado.");

        var sourceProfile = await LoadB1ProfileWithChildrenAsync(companyId, source.Id, false, cancellationToken);
        var targetCompanyId = request.TargetCompanyId.HasValue && request.TargetCompanyId.Value > 0 ? request.TargetCompanyId.Value : companyId;
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var clone = new CommercialFreightAgreement
        {
            CompanyId = targetCompanyId,
            CustomerId = source.CustomerId,
            AgreementFolio = string.IsNullOrWhiteSpace(request.NewClave) ? $"{source.AgreementFolio}-CLONE" : request.NewClave.Trim(),
            AgreementName = string.IsNullOrWhiteSpace(request.NewNombre) ? $"{source.AgreementName} (Copia)" : request.NewNombre.Trim(),
            AgreementType = source.AgreementType,
            StartDateUtc = source.StartDateUtc,
            EndDateUtc = source.EndDateUtc,
            Status = "BORRADOR",
            Currency = source.Currency,
            FuelSurchargeBasePercentage = source.FuelSurchargeBasePercentage,
            TollsIncluded = source.TollsIncluded,
            ManueversIncluded = source.ManueversIncluded,
            MinimumMonthlyBillingAmount = source.MinimumMonthlyBillingAmount,
            PaymentCreditTermsDays = source.PaymentCreditTermsDays,
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow
        };
        _dbContext.CommercialFreightAgreements.Add(clone);
        await _dbContext.SaveChangesAsync(cancellationToken);

        CommercialAgreementB1Profile? cloneProfile = null;
        if (sourceProfile != null)
        {
            cloneProfile = CloneProfileAndChildren(sourceProfile, targetCompanyId, clone.Id, actor);
            _dbContext.CommercialAgreementB1Profiles.Add(cloneProfile);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return Result<CommercialAgreementB1LegacyDto>.Success(MapAgreementB1ToDto(clone, cloneProfile, "Convenio clonado correctamente."));
    }

    public async Task<Result<string>> DeleteCommercialAgreementB1LegacyAsync(
        int companyId,
        DeleteCommercialAgreementB1Request request,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var words = (request.Comment ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length < 5)
            return Result<string>.Failure("El comentario debe contener al menos cinco palabras");

        var agreement = await _dbContext.CommercialFreightAgreements
            .FirstOrDefaultAsync(a => a.Id == request.AgreementId && a.CompanyId == companyId && !a.IsDeleted, cancellationToken);

        if (agreement == null)
            return Result<string>.Failure("No se pudo guardar la informacion, por favor contacte a soporte.");

        var profile = await _dbContext.CommercialAgreementB1Profiles
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.CommercialFreightAgreementId == agreement.Id && !p.IsDeleted, cancellationToken);

        if (profile != null && profile.HasUnbilledPendingOrders)
            return Result<string>.Failure("No es posible modificar el convenio ya que tiene pedidos sin timbrar");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        agreement.IsDeleted = true;
        agreement.Status = "ELIMINADO";
        agreement.SuspensionReason = (request.Comment ?? string.Empty).Trim();
        agreement.DeletedBy = actor;
        agreement.DeletedAtUtc = DateTime.UtcNow;

        if (profile != null)
        {
            profile.IsDeleted = true;
            profile.DeletedBy = actor;
            profile.DeletedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Convenio Eliminado");
    }

    public async Task<Result<CommercialAgreementB1LegacyDto>> RecalculateDieselB1LegacyAsync(
        int companyId,
        RecalculateAgreementDieselB1Request request,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<CommercialAgreementB1LegacyDto>.Failure("Empresa requerida.");

        if (request.Liters < 0 || request.CurrentDieselPricePerLiter <= 0)
            return Result<CommercialAgreementB1LegacyDto>.Failure("Los litros y precio de diésel deben ser válidos.");

        var agreement = await _dbContext.CommercialFreightAgreements
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == request.AgreementId && a.CompanyId == companyId && !a.IsDeleted, cancellationToken);

        if (agreement == null)
            return Result<CommercialAgreementB1LegacyDto>.Failure("Convenio comercial no encontrado.");

        var profile = await LoadB1ProfileWithChildrenAsync(companyId, agreement.Id, true, cancellationToken);
        if (profile == null)
            return Result<CommercialAgreementB1LegacyDto>.Failure("Perfil B1 del convenio no encontrado.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        profile.DieselCostMxn = Math.Round(request.Liters * request.CurrentDieselPricePerLiter, 2);
        profile.UpdatedBy = actor;
        profile.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<CommercialAgreementB1LegacyDto>.Success(MapAgreementB1ToDto(agreement, profile, "Diésel recalculado correctamente."));
    }

    private async Task<string?> ValidateCommercialAgreementB1Async(
        int companyId,
        SaveCommercialAgreementB1LegacyRequest request,
        CancellationToken ct)
    {
        if ((request.StampCartaPorteIngreso || request.StampCartaPorteTraslado) && request.NoStampEmptyDispatch)
            return "No se puede seleccionar la opcion \"NoTimbrar\" si se selecciono la opcion de complemento \"(Ingreso/Traslado)\"";

        if (string.IsNullOrWhiteSpace(request.Clave)
            || string.IsNullOrWhiteSpace(request.Nombre)
            || request.FechaAlta == default
            || request.VigenciaHasta == default)
        {
            return "Debe introducir información en los campos Clave, Nombre, Fecha de Alta, Vigencia Hasta y seleccionar la Unidad de negocio";
        }

        if (string.IsNullOrWhiteSpace(request.BusinessUnitCode))
            return "No se puede guardar porque no tiene una base (unidad de negocio) configurada";

        if (request.CustomerId <= 0)
            return "Debe seleccionar un Cliente";

        if (string.IsNullOrWhiteSpace(request.CargoType))
            return "Debe seleccionar un Tipo de Carga";

        if (request.OriginLocationId <= 0 || request.DestinationLocationId <= 0)
        {
            return request.OriginLocationId <= 0
                ? "Debe seleccionar Localidad de Origen y Localidad de Destino"
                : "Debe seleccionar Localidad de Destino";
        }

        if (request.HasThirdPartyDeposits && string.IsNullOrWhiteSpace(request.ThirdPartyDepositCurrency))
            return "Debe de Seleccionar un tipo de moneda para Deposito a Terceros";

        var existingProfile = request.AgreementId > 0
            ? await _dbContext.CommercialAgreementB1Profiles.AsNoTracking()
                .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.CommercialFreightAgreementId == request.AgreementId && !p.IsDeleted, ct)
            : null;

        if (request.HasUnbilledPendingOrders || (existingProfile?.HasUnbilledPendingOrders ?? false))
            return "No es posible modificar el convenio ya que tiene pedidos sin timbrar";

        return await ValidateSaleChargesB1Async(companyId, request.SaleCharges, ct);
    }

    private async Task<string?> ValidateSaleChargesB1Async(
        int companyId,
        List<SaveCommercialAgreementB1SaleChargeInput>? charges,
        CancellationToken ct)
    {
        if (charges == null || charges.Count == 0)
            return null;

        var paramsMap = await _dbContext.CompanySystemConfigurationParameters
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted)
            .ToDictionaryAsync(p => p.ParameterKey, p => p.ParameterValue, ct);

        bool requireCategory = paramsMap.TryGetValue("CONVENIO_B1_ES_TARIFADO_CATEGORIA", out var catVal) && catVal == "true";
        bool requireGroupedConcept = paramsMap.TryGetValue("CONVENIO_B1_ES_AGRUPADO_CONCEPTO_FACTURA", out var grpVal) && grpVal == "true";

        decimal maxMxn = paramsMap.TryGetValue("CONVENIO_B1_IMPORTE_MXN_MAXIMO", out var mxnStr)
            && decimal.TryParse(mxnStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsedMxn) ? parsedMxn : 0m;
        decimal maxUsd = paramsMap.TryGetValue("CONVENIO_B1_IMPORTE_USD_MAXIMO", out var usdStr)
            && decimal.TryParse(usdStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsedUsd) ? parsedUsd : 0m;

        foreach (var charge in charges)
        {
            if (requireCategory && string.IsNullOrWhiteSpace(charge.UnitCategory))
                return "El campo Categoria es requerido";

            if (requireGroupedConcept && (!charge.GroupedConceptId.HasValue || charge.GroupedConceptId.Value <= 0))
                return "Se tiene que seleccionar un Agrupado por Concepto";

            var curr = string.IsNullOrWhiteSpace(charge.Currency) ? "MXN" : charge.Currency.Trim().ToUpperInvariant();
            if (curr == "MXN" && maxMxn > 0 && charge.Subtotal > maxMxn)
                return "Se capturo un importe mayor al permitido.";
            if (curr == "USD" && maxUsd > 0 && charge.Subtotal > maxUsd)
                return "Se capturo un importe mayor al permitido.";
        }

        return null;
    }
}
