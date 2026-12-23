using Vortex.Common.Results;
using Vortex.Application.Features.CorporateSecurityAndUserCredentials.DTOs;
using Vortex.Common.Security;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class CorporateSecurityAndUserCredentialsService
{
    private static string HashPassword(string password, string salt)
    {
        return SecurityHelper.ComputeSha256Hash($"{password}:{salt}");
    }

    public async Task<Result<UserSecurityCredentialDto>> ChangeUserPasswordAsync(ChangePasswordRequest request, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ICorporateSecurityAndUserCredentialsPolicy>(request.CompanyId);
            var (isValid, reason) = policy.ValidatePasswordComplexity(request.NewPassword, request.CompanyId);
            if (!isValid)
            {
                return Result<UserSecurityCredentialDto>.Failure(reason);
            }

            var cred = await _dbContext.UserSecurityCredentials
                .FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId && c.UserId == request.UserId, ct);

            if (cred == null)
            {
                return Result<UserSecurityCredentialDto>.Failure("No se encontró el registro de credenciales para el usuario especificado.");
            }

            if (!string.IsNullOrEmpty(cred.PasswordHash))
            {
                string expectedHash = HashPassword(request.CurrentPassword, cred.PasswordSalt);
                if (!string.Equals(cred.PasswordHash, expectedHash, StringComparison.OrdinalIgnoreCase))
                {
                    cred.FailedLoginAttempts++;
                    if (cred.FailedLoginAttempts >= policy.GetMaxFailedLoginAttempts(request.CompanyId))
                    {
                        cred.IsLockedOut = true;
                        cred.LockoutEndUtc = DateTime.UtcNow.AddMinutes(policy.GetLockoutDurationMinutes(request.CompanyId));
                    }
                    await _dbContext.SaveChangesAsync(ct);
                    return Result<UserSecurityCredentialDto>.Failure("La contraseña actual proporcionada es incorrecta.");
                }
            }

            string newSalt = Guid.NewGuid().ToString("N")[..16];
            string newHash = HashPassword(request.NewPassword, newSalt);

            cred.PasswordSalt = newSalt;
            cred.PasswordHash = newHash;
            cred.LastPasswordChangedUtc = DateTime.UtcNow;
            cred.PasswordExpiresAtUtc = DateTime.UtcNow.AddDays(policy.GetPasswordExpirationDays(request.CompanyId));
            cred.MustChangePasswordOnLogin = false;
            cred.FailedLoginAttempts = 0;
            cred.IsLockedOut = false;
            cred.LockoutEndUtc = null;
            cred.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);

            var dto = MapToCredentialDto(cred);
            return Result<UserSecurityCredentialDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar la contraseña del usuario {UserId}", request.UserId);
            return Result<UserSecurityCredentialDto>.Failure("Ocurrió un error al procesar el cambio de contraseña.");
        }
    }

    public async Task<Result<UserSecurityCredentialDto>> AdminResetPasswordAsync(AdminResetPasswordRequest request, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ICorporateSecurityAndUserCredentialsPolicy>(request.CompanyId);
            var (isValid, reason) = policy.ValidatePasswordComplexity(request.TemporaryPassword, request.CompanyId);
            if (!isValid)
            {
                return Result<UserSecurityCredentialDto>.Failure(reason);
            }

            var cred = await _dbContext.UserSecurityCredentials
                .FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId && c.UserId == request.UserId, ct);

            if (cred == null)
            {
                return Result<UserSecurityCredentialDto>.Failure("Usuario no encontrado.");
            }

            string newSalt = Guid.NewGuid().ToString("N")[..16];
            cred.PasswordSalt = newSalt;
            cred.PasswordHash = HashPassword(request.TemporaryPassword, newSalt);
            cred.LastPasswordChangedUtc = DateTime.UtcNow;
            cred.PasswordExpiresAtUtc = DateTime.UtcNow.AddDays(7); 
            cred.MustChangePasswordOnLogin = request.RequireChangeOnNextLogin;
            cred.FailedLoginAttempts = 0;
            cred.IsLockedOut = false;
            cred.LockoutEndUtc = null;
            cred.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);
            return Result<UserSecurityCredentialDto>.Success(MapToCredentialDto(cred));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al restablecer contraseña por administrador para usuario {UserId}", request.UserId);
            return Result<UserSecurityCredentialDto>.Failure("Error al restablecer la contraseña.");
        }
    }

    public async Task<Result<string>> GenerateSingleUseTokenAsync(GenerateSingleUseTokenRequest request, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ICorporateSecurityAndUserCredentialsPolicy>(request.CompanyId);
            var cred = await _dbContext.UserSecurityCredentials
                .FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId && c.UserId == request.UserId, ct);

            if (cred == null)
            {
                return Result<string>.Failure("Usuario no registrado en credenciales.");
            }

            string token = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N")[..8];
            cred.SingleUseToken = token;
            cred.SingleUseTokenType = request.TokenType;
            cred.TokenExpiresAtUtc = DateTime.UtcNow.AddMinutes(policy.GetSingleUseTokenValidityMinutes(request.CompanyId));
            cred.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);
            return Result<string>.Success(token);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar token de un solo uso para usuario {UserId}", request.UserId);
            return Result<string>.Failure("No se pudo generar el token de seguridad.");
        }
    }

    public async Task<Result<TokenValidationResultDto>> ValidateSingleUseTokenAsync(ValidateSingleUseTokenRequest request, CancellationToken ct = default)
    {
        try
        {
            var cred = await _dbContext.UserSecurityCredentials
                .FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId && c.UserId == request.UserId, ct);

            if (cred == null || string.IsNullOrEmpty(cred.SingleUseToken))
            {
                return Result<TokenValidationResultDto>.Success(new TokenValidationResultDto(
                    IsValid: false,
                    Message: "No existe un token activo para este usuario.",
                    UserId: request.UserId,
                    Username: null,
                    Email: null
                ));
            }

            if (!string.Equals(cred.SingleUseToken, request.Token.Trim(), StringComparison.Ordinal))
            {
                return Result<TokenValidationResultDto>.Success(new TokenValidationResultDto(
                    IsValid: false,
                    Message: "El token proporcionado no coincide con el registrado.",
                    UserId: request.UserId,
                    Username: cred.Username,
                    Email: null
                ));
            }

            if (cred.TokenExpiresAtUtc.HasValue && cred.TokenExpiresAtUtc.Value < DateTime.UtcNow)
            {
                return Result<TokenValidationResultDto>.Success(new TokenValidationResultDto(
                    IsValid: false,
                    Message: "El token de un solo uso ha expirado.",
                    UserId: request.UserId,
                    Username: cred.Username,
                    Email: null
                ));
            }

            var profile = await _dbContext.UserProfilePreferences
                .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.UserId == request.UserId, ct);

            return Result<TokenValidationResultDto>.Success(new TokenValidationResultDto(
                IsValid: true,
                Message: "Token validado y activo.",
                UserId: cred.UserId,
                Username: cred.Username,
                Email: profile?.Email
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al validar token para usuario {UserId}", request.UserId);
            return Result<TokenValidationResultDto>.Failure("Error al verificar la validez del token.");
        }
    }

    public async Task<Result<bool>> ConfirmUserEmailAsync(ConfirmEmailRequest request, CancellationToken ct = default)
    {
        try
        {
            var cred = await _dbContext.UserSecurityCredentials
                .FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId && c.UserId == request.UserId, ct);

            if (cred == null)
            {
                return Result<bool>.Failure("Usuario no encontrado.");
            }

            cred.IsEmailConfirmed = true;
            cred.EmailConfirmationToken = string.Empty;
            cred.UpdatedAtUtc = DateTime.UtcNow;

            var profile = await _dbContext.UserProfilePreferences
                .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.UserId == request.UserId, ct);

            if (profile != null)
            {
                profile.Email = request.Email;
                profile.UpdatedAtUtc = DateTime.UtcNow;
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al confirmar correo para usuario {UserId}", request.UserId);
            return Result<bool>.Failure("Error al procesar la confirmación de correo.");
        }
    }

    public async Task<Result<bool>> UnlockUserAccountAsync(UnlockAccountRequest request, CancellationToken ct = default)
    {
        try
        {
            var cred = await _dbContext.UserSecurityCredentials
                .FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId && c.UserId == request.UserId, ct);

            if (cred == null)
            {
                return Result<bool>.Failure("Usuario no encontrado.");
            }

            cred.IsLockedOut = false;
            cred.LockoutEndUtc = null;
            cred.FailedLoginAttempts = 0;
            cred.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al desbloquear cuenta de usuario {UserId}", request.UserId);
            return Result<bool>.Failure("Error al desbloquear la cuenta.");
        }
    }
}
