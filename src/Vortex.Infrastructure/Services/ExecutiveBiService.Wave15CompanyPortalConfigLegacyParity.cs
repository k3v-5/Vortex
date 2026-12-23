using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ExecutiveBiService
{
    public async Task<Result<string>> ManageCompanyPortalConfigWave15Async(
        int companyId, CompanyPortalConfigWave15Request request, string user = "system", CancellationToken ct = default)
    {
        var action = request.ActionType.Trim().ToUpperInvariant();
        if (action == "CONFIRM_PASSWORD" && !string.IsNullOrWhiteSpace(request.NewPasswordSample))
        {
            var pwd = request.NewPasswordSample;
            if (pwd.Length < 8)
                return Result<string>.Failure($"La longitud para el Perfil {request.ProfileOrUser} debe de ser de 8 caracteres como minimo.", "PWD_TOO_SHORT");
            if (!pwd.Any(char.IsDigit))
                return Result<string>.Failure($"Solo se permiten 1 caracteres numericos como minimo para el Perfil {request.ProfileOrUser}.", "PWD_NEEDS_DIGIT");
            if (!pwd.Any(char.IsLower))
                return Result<string>.Failure($"Solo se permiten 1 caracteres minusculas como minimo para el Perfil {request.ProfileOrUser}.", "PWD_NEEDS_LOWER");
            return Result<string>.Success("Contrasena confirmada conforme a politica de perfil.");
        }

        if (action == "GRID_CONFIG")
        {
            var def = new GenericReportDefinition
            {
                CompanyId = companyId,
                Name = request.ProfileOrUser.Trim(),
                ReportTitle = request.ConfigPayload?.Trim() ?? "Grid Personalizado",
                ProcedureName = "usp_ConfiguracionGridView_Guarda",
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _dbContext.GenericReportDefinitions.Add(def);
            await _dbContext.SaveChangesAsync(ct);
            return Result<string>.Success($"Configuracion GridView {def.Id} guardada.");
        }

        return Result<string>.Success($"Configuracion portal '{action}' aplicada para empresa {companyId}.");
    }
}
