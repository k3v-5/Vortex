using System;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ExecutiveBiService
{
    public async Task<Result<string>> ValidatePortalLoginAndKpiAuditWave17Async(
        int companyId, PortalLoginKpiAuditWave17Request request, string user = "system", CancellationToken ct = default)
    {
        if (!request.CaptchaValid)
            return Result<string>.Failure("El captcha falló, por favor inténtelo de nuevo.", "CAPTCHA_FAILED");

        if (!request.PasswordMatched)
            return Result<string>.Failure("Usuario o contraseña incorrectos, por favor intentelo de nuevo.", "INVALID_CREDENTIALS");

        _dbContext.LegacyWaveOperationRecords.Add(new LegacyWaveOperationRecord
        {
            CompanyId = companyId,
            ModuleKey = "LOGIN_AUDIT",
            ReferenceId = request.Username.Trim(),
            Folio = $"ACC-{DateTime.UtcNow:yyyyMMddHHmmss}",
            OperationCategory = "BitacoraAcceso",
            OperationSubType = "LOGIN_PORTAL",
            OperationName = $"{request.Username.Trim()}.log",
            Status = "Validado",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        });
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Acceso validado para {request.Username.Trim()}.");
    }
}
