using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollIncidentsService
{
    public async Task<Result<IncidentAuthorizationEmailRuleLegacyDto>> GetAuthorizationEmailRuleByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IncidentAuthorizationEmailRuleLegacyDto>.Failure("Empresa requerida.");

        var entity = await _context.IncidentAuthorizationEmailRules
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
        {
            return Result<IncidentAuthorizationEmailRuleLegacyDto>.Failure(
                "Ocurrió un error al obtener la informacion de las cuentas contables, por favor contacte a soporte.");
        }

        return Result<IncidentAuthorizationEmailRuleLegacyDto>.Success(new IncidentAuthorizationEmailRuleLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.PositionOrRole,
            entity.RecipientEmails,
            entity.AutoCcInvolvedDepartment,
            entity.Status,
            string.Empty));
    }

    public async Task<Result<IncidentAuthorizationEmailRuleLegacyDto>> SaveAuthorizationEmailRuleLegacyAsync(
        int companyId,
        SaveIncidentAuthorizationEmailRuleLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IncidentAuthorizationEmailRuleLegacyDto>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.Puesto))
            return Result<IncidentAuthorizationEmailRuleLegacyDto>.Failure("El puesto es obligatorio.");

        if (string.IsNullOrWhiteSpace(request.Correos))
            return Result<IncidentAuthorizationEmailRuleLegacyDto>.Failure("El correo es obligatorio.");

        var actor = string.IsNullOrWhiteSpace(request.User)
            ? (string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim())
            : request.User.Trim();

        IncidentAuthorizationEmailRule? entity = null;
        if (request.Id > 0)
        {
            entity = await _context.IncidentAuthorizationEmailRules
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (entity == null)
                return Result<IncidentAuthorizationEmailRuleLegacyDto>.Failure("Ocurrió un error, contacte a soporte");
        }

        if (entity == null)
        {
            entity = new IncidentAuthorizationEmailRule
            {
                CompanyId = companyId,
                PositionOrRole = request.Puesto.Trim(),
                RecipientEmails = request.Correos.Trim(),
                AutoCcInvolvedDepartment = request.ConCopiaEnAutomatico,
                Status = "ACTIVE",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            await _context.IncidentAuthorizationEmailRules.AddAsync(entity, ct);
        }
        else
        {
            entity.PositionOrRole = request.Puesto.Trim();
            entity.RecipientEmails = request.Correos.Trim();
            entity.AutoCcInvolvedDepartment = request.ConCopiaEnAutomatico;
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(ct);

        return Result<IncidentAuthorizationEmailRuleLegacyDto>.Success(new IncidentAuthorizationEmailRuleLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.PositionOrRole,
            entity.RecipientEmails,
            entity.AutoCcInvolvedDepartment,
            entity.Status,
            "Se guardó el registro"));
    }

    public async Task<Result<string>> DeleteAuthorizationEmailRuleLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        if (id <= 0)
            return Result<string>.Failure("Ocurrió un error, contacte a soporte");

        var entity = await _context.IncidentAuthorizationEmailRules
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("Ocurrió un error, contacte a soporte");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.IsDeleted = true;
        entity.Status = "DELETED";
        entity.DeletedBy = actor;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Se eliminó el registro");
    }
}
