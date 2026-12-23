using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ThirdPartyCarrierService
{
    public async Task<Result<IReadOnlyList<FleetOwnerSummaryLegacyDto>>> ListFleetOwnersLegacyAsync(
        int companyId,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<IReadOnlyList<FleetOwnerSummaryLegacyDto>>.Failure("Empresa requerida.");

        var query = _context.FleetOwnerProfiles
            .AsNoTracking()
            .Where(o => o.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(o => o.FullName.ToUpper().Contains(term) || o.TaxIdRfc.ToUpper().Contains(term));
        }

        var list = await query
            .OrderByDescending(o => o.Id)
            .Select(o => new FleetOwnerSummaryLegacyDto(
                o.Id,
                o.CompanyId,
                o.FullName,
                o.TaxIdRfc,
                o.IsPermisionario,
                o.CommissionPercentage,
                o.StampOnDispatch,
                o.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<FleetOwnerSummaryLegacyDto>>.Success(list);
    }

    public async Task<Result<FleetOwnerDetailLegacyDto>> GetFleetOwnerLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<FleetOwnerDetailLegacyDto>.Failure("Empresa requerida.");
        if (id <= 0) return Result<FleetOwnerDetailLegacyDto>.Failure("Propietario requerido.");

        var owner = await LoadOwnerAggregateAsync(companyId, id, asNoTracking: true, ct);
        if (owner is null)
            return Result<FleetOwnerDetailLegacyDto>.Failure($"No se pudo obtener la información del propietario {id}.");

        return Result<FleetOwnerDetailLegacyDto>.Success(MapToDetailDto(owner));
    }

    public async Task<Result<FleetOwnerDetailLegacyDto>> SaveFleetOwnerLegacyAsync(
        SaveFleetOwnerLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0) return Result<FleetOwnerDetailLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.FullName))
            return Result<FleetOwnerDetailLegacyDto>.Failure("El nombre del propietario es obligatorio.");

        var rfc = (request.TaxIdRfc ?? string.Empty).Trim().ToUpperInvariant();
        if (request.Id <= 0 && await _context.FleetOwnerProfiles.AnyAsync(o => o.CompanyId == request.CompanyId && o.TaxIdRfc == rfc, ct))
            return Result<FleetOwnerDetailLegacyDto>.Failure("El RFC ya está registrado");

        var rfcValidation = ValidateLegacyRfc(rfc);
        if (rfcValidation is not null)
            return Result<FleetOwnerDetailLegacyDto>.Failure(rfcValidation);

        var bonusValidation = ValidateLegacyBonuses(request.BonusConfig);
        if (bonusValidation is not null)
            return Result<FleetOwnerDetailLegacyDto>.Failure(bonusValidation);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        FleetOwnerProfile? owner = request.Id > 0
            ? await LoadOwnerAggregateAsync(request.CompanyId, request.Id, asNoTracking: false, ct)
            : null;

        if (request.Id > 0 && owner is null)
            return Result<FleetOwnerDetailLegacyDto>.Failure("Propietario no encontrado para la empresa.");

        if (owner is null)
        {
            owner = new FleetOwnerProfile
            {
                CompanyId = request.CompanyId,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor,
                OperationalProfile = new FleetOwnerOperationalProfile { CompanyId = request.CompanyId, CreatedBy = actor },
                AddressAndFiscalProfile = new FleetOwnerAddressAndFiscalProfile { CompanyId = request.CompanyId, CreatedBy = actor },
                BonusConfiguration = new FleetOwnerBonusConfiguration { CompanyId = request.CompanyId, CreatedBy = actor },
                BonusConceptMapping = new FleetOwnerBonusConceptMapping { CompanyId = request.CompanyId, CreatedBy = actor }
            };
            _context.FleetOwnerProfiles.Add(owner);
        }

        ApplyOwnerUpdates(owner, request, rfc, actor);
        await _context.SaveChangesAsync(ct);

        return Result<FleetOwnerDetailLegacyDto>.Success(MapToDetailDto(owner));
    }

    public async Task<Result<string>> DeleteFleetOwnerLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.");
        var owner = await _context.FleetOwnerProfiles
            .FirstOrDefaultAsync(o => o.CompanyId == companyId && o.Id == id, ct);

        if (owner is null)
            return Result<string>.Failure("No se pudo eliminar el registro, por favor contacte a soporte.");

        owner.IsDeleted = true;
        owner.DeletedAtUtc = DateTime.UtcNow;
        owner.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        owner.Status = "BAJA";

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se eliminó el registro.");
    }

    public async Task<Result<bool>> ClearOwnerLogoAsync(
        int companyId,
        int ownerId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<bool>.Failure("Empresa requerida.");
        var op = await _context.FleetOwnerOperationalProfiles
            .FirstOrDefaultAsync(o => o.CompanyId == companyId && o.FleetOwnerProfileId == ownerId, ct);

        if (op is null) return Result<bool>.Failure("Propietario no encontrado.");

        op.HasLogo = false;
        op.UpdatedAtUtc = DateTime.UtcNow;
        op.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private Task<FleetOwnerProfile?> LoadOwnerAggregateAsync(int companyId, int id, bool asNoTracking, CancellationToken ct)
    {
        IQueryable<FleetOwnerProfile> q = _context.FleetOwnerProfiles;
        if (asNoTracking) q = q.AsNoTracking();
        return q
            .Include(o => o.OperationalProfile)
            .Include(o => o.AddressAndFiscalProfile)
            .Include(o => o.CsdCredential)
            .Include(o => o.BonusConfiguration)
            .Include(o => o.BonusConceptMapping)
            .FirstOrDefaultAsync(o => o.CompanyId == companyId && o.Id == id, ct);
    }

    private static string? ValidateLegacyRfc(string rfc)
    {
        if (rfc.Length < 12 || rfc.Length > 13)
            return "El RFC no corresponde a una persona moral o física.";

        if (rfc.Length == 13)
        {
            if (rfc != "XEXX010101000" && rfc != "XAXX010101000")
            {
                if (!DateTime.TryParseExact(rfc.Substring(4, 6), "yyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                    return "El RFC de la persona física no contiene una fecha válida en sus datos, verifique bien la información y vuelva a capturar.";
            }
            return null;
        }

        if (!DateTime.TryParseExact(rfc.Substring(3, 6), "yyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            return "El RFC de la persona moral no contiene una fecha válida en sus datos, verifique bien la información y vuelva a capturar.";

        return null;
    }

    private static string? ValidateLegacyBonuses(FleetOwnerBonusConfigDto? bonus)
    {
        if (bonus is null) return null;
        if (bonus.BonoFinSemana && (bonus.ViajeBonoFinSemana <= 0 || bonus.ImporteBonoFinSemana <= 0))
            return "El campo Viaje e Importe para Bono Fin Semana es requerido.";
        if (bonus.BonoRegional && (bonus.ViajeBonoRegional <= 0 || bonus.ImporteBonoRegional <= 0))
            return "El campo Viaje e Importe para Bono Regional es requerido.";
        if (bonus.VaciosConfirmados && bonus.ImporteVaciosConfirmados <= 0)
            return "El campo Importe para Vacíos Confirmados es requerido.";
        if (bonus.ExcesoTonelaje && (bonus.ViajeExcesoTonelaje <= 0 || bonus.ImporteExcesoTonelaje <= 0))
            return "El campo Viaje e Importe para Exceso Tonelaje es requerido.";
        return null;
    }

    private static void ApplyOwnerUpdates(FleetOwnerProfile owner, SaveFleetOwnerLegacyRequest req, string rfc, string actor)
    {
        owner.FullName = req.FullName.Trim();
        owner.TaxIdRfc = rfc;
        owner.CommissionPercentage = req.CommissionPercentage;
        owner.IsPermisionario = req.IsPermisionario;
        owner.StampOnDispatch = req.StampOnDispatch;
        owner.PartnerTariff = req.PartnerTariff;
        owner.AccountingAccountId = req.AccountingAccountId;
        owner.AccountingAccountName = req.AccountingAccountName?.Trim() ?? string.Empty;
        owner.CanSettle = req.CanSettle;
        owner.ReceivesAdvances = req.ReceivesAdvances;
        owner.ReceivesComplements = req.ReceivesComplements;
        owner.ReceivesDieselVouchers = req.ReceivesDieselVouchers;
        owner.UpdatedAtUtc = DateTime.UtcNow;
        owner.UpdatedBy = actor;

        var op = owner.OperationalProfile ??= new FleetOwnerOperationalProfile { CompanyId = req.CompanyId, CreatedBy = actor };
        op.Observations = req.Observations?.Trim() ?? string.Empty;
        op.EmployerRegistrationKey = req.EmployerRegistrationKey?.Trim() ?? string.Empty;
        op.ExpensePolicy = req.ExpensePolicy?.Trim() ?? string.Empty;
        op.AuthorizedExpenseCaptureUsers = req.AuthorizedExpenseCaptureUsers?.Trim() ?? string.Empty;
        op.FiscalDataNotes = req.FiscalDataNotes?.Trim() ?? string.Empty;
        op.FuelEnabled = req.FuelEnabled;
        op.MaintenanceOrderEnabled = req.MaintenanceOrderEnabled;
        op.AssignTiresEnabled = req.AssignTiresEnabled;
        op.EcmDownloadEnabled = req.EcmDownloadEnabled;
        op.ExpressExitEnabled = req.ExpressExitEnabled;
        op.ForeignLineEnabled = req.ForeignLineEnabled;
        op.UpdatedBy = actor;

        var addr = owner.AddressAndFiscalProfile ??= new FleetOwnerAddressAndFiscalProfile { CompanyId = req.CompanyId, CreatedBy = actor };
        addr.CountryName = req.CountryName?.Trim() ?? string.Empty;
        addr.StateId = req.StateId;
        addr.StateName = req.StateName?.Trim() ?? string.Empty;
        addr.MunicipalityId = req.MunicipalityId;
        addr.MunicipalityName = req.MunicipalityName?.Trim() ?? string.Empty;
        addr.Neighborhood = req.Neighborhood?.Trim() ?? string.Empty;
        addr.Street = req.Street?.Trim() ?? string.Empty;
        addr.ExteriorNumber = req.ExteriorNumber?.Trim() ?? string.Empty;
        addr.InteriorNumber = req.InteriorNumber?.Trim() ?? string.Empty;
        addr.PostalCode = req.PostalCode?.Trim() ?? string.Empty;
        addr.FiscalBusinessName = req.FiscalBusinessName?.Trim() ?? string.Empty;
        addr.FiscalRegime = req.FiscalRegime?.Trim() ?? string.Empty;
        addr.FiscalPostalCode = req.FiscalPostalCode?.Trim() ?? string.Empty;
        addr.UpdatedBy = actor;

        var bc = owner.BonusConfiguration ??= new FleetOwnerBonusConfiguration { CompanyId = req.CompanyId, CreatedBy = actor };
        var b = req.BonusConfig;
        bc.PagoDeRepartos = b.PagoDeRepartos;
        bc.BonoFinSemana = b.BonoFinSemana;
        bc.ViajeBonoFinSemana = b.ViajeBonoFinSemana;
        bc.Sabado = b.Sabado;
        bc.Domingo = b.Domingo;
        bc.ImporteBonoFinSemana = b.ImporteBonoFinSemana;
        bc.BonoRegional = b.BonoRegional;
        bc.ViajeBonoRegional = b.ViajeBonoRegional;
        bc.ImporteBonoRegional = b.ImporteBonoRegional;
        bc.VaciosConfirmados = b.VaciosConfirmados;
        bc.ImporteVaciosConfirmados = b.ImporteVaciosConfirmados;
        bc.ViajesLocales = b.ViajesLocales;
        bc.ExcesoTonelaje = b.ExcesoTonelaje;
        bc.ViajeExcesoTonelaje = b.ViajeExcesoTonelaje;
        bc.ImporteExcesoTonelaje = b.ImporteExcesoTonelaje;
        bc.UpdatedBy = actor;

        var bm = owner.BonusConceptMapping ??= new FleetOwnerBonusConceptMapping { CompanyId = req.CompanyId, CreatedBy = actor };
        var c = req.BonusConcepts;
        bm.IdConceptoPagoDeRepartos = c.IdConceptoPagoDeRepartos;
        bm.ConceptoPagoDeRepartos = c.ConceptoPagoDeRepartos?.Trim() ?? string.Empty;
        bm.IdConceptoBonoFinSemana = c.IdConceptoBonoFinSemana;
        bm.ConceptoBonoFinSemana = c.ConceptoBonoFinSemana?.Trim() ?? string.Empty;
        bm.IdConceptoBonoRegional = c.IdConceptoBonoRegional;
        bm.ConceptoBonoRegional = c.ConceptoBonoRegional?.Trim() ?? string.Empty;
        bm.IdConceptoVaciosConfirmados = c.IdConceptoVaciosConfirmados;
        bm.ConceptoVaciosConfirmados = c.ConceptoVaciosConfirmados?.Trim() ?? string.Empty;
        bm.IdConceptoViajesLocales = c.IdConceptoViajesLocales;
        bm.ConceptoViajesLocales = c.ConceptoViajesLocales?.Trim() ?? string.Empty;
        bm.IdConceptoExcesoTonelaje = c.IdConceptoExcesoTonelaje;
        bm.ConceptoExcesoTonelaje = c.ConceptoExcesoTonelaje?.Trim() ?? string.Empty;
        bm.UpdatedBy = actor;
    }

    private static FleetOwnerDetailLegacyDto MapToDetailDto(FleetOwnerProfile o)
    {
        var op = o.OperationalProfile ?? new FleetOwnerOperationalProfile();
        var addr = o.AddressAndFiscalProfile ?? new FleetOwnerAddressAndFiscalProfile();
        var csd = o.CsdCredential ?? new FleetOwnerCsdCredential();
        var bc = o.BonusConfiguration ?? new FleetOwnerBonusConfiguration();
        var bm = o.BonusConceptMapping ?? new FleetOwnerBonusConceptMapping();

        return new FleetOwnerDetailLegacyDto(
            o.Id, o.CompanyId, o.FullName, o.TaxIdRfc, o.CommissionPercentage, o.IsPermisionario, o.StampOnDispatch,
            o.PartnerTariff, o.AccountingAccountId, o.AccountingAccountName,
            op.Observations, op.EmployerRegistrationKey, op.ExpensePolicy, op.AuthorizedExpenseCaptureUsers, op.FiscalDataNotes,
            o.CanSettle, o.ReceivesAdvances, o.ReceivesComplements, o.ReceivesDieselVouchers,
            op.FuelEnabled, op.MaintenanceOrderEnabled, op.AssignTiresEnabled, op.EcmDownloadEnabled, op.ExpressExitEnabled, op.ForeignLineEnabled, op.HasLogo,
            addr.CountryName, addr.StateId, addr.StateName, addr.MunicipalityId, addr.MunicipalityName,
            addr.Neighborhood, addr.Street, addr.ExteriorNumber, addr.InteriorNumber, addr.PostalCode,
            addr.FiscalBusinessName, addr.FiscalRegime, addr.FiscalPostalCode,
            csd.CerFileName, csd.KeyFileName, csd.HasCsdPassword, csd.CerExpirationDateUtc,
            new FleetOwnerBonusConfigDto(
                bc.PagoDeRepartos, bc.BonoFinSemana, bc.ViajeBonoFinSemana, bc.Sabado, bc.Domingo, bc.ImporteBonoFinSemana,
                bc.BonoRegional, bc.ViajeBonoRegional, bc.ImporteBonoRegional, bc.VaciosConfirmados, bc.ImporteVaciosConfirmados,
                bc.ViajesLocales, bc.ExcesoTonelaje, bc.ViajeExcesoTonelaje, bc.ImporteExcesoTonelaje),
            new FleetOwnerBonusConceptMappingDto(
                bm.IdConceptoPagoDeRepartos, bm.ConceptoPagoDeRepartos, bm.IdConceptoBonoFinSemana, bm.ConceptoBonoFinSemana,
                bm.IdConceptoBonoRegional, bm.ConceptoBonoRegional, bm.IdConceptoVaciosConfirmados, bm.ConceptoVaciosConfirmados,
                bm.IdConceptoViajesLocales, bm.ConceptoViajesLocales, bm.IdConceptoExcesoTonelaje, bm.ConceptoExcesoTonelaje));
    }
}
