using Vortex.Application.Features.ScreenViews.DTOs;
using Vortex.Application.Features.ScreenViews.Services;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public class ScreenViewService : IScreenViewService
{
    private readonly VortexDbContext _context;
    private readonly ILogger<ScreenViewService> _logger;

    public ScreenViewService(VortexDbContext context, ILogger<ScreenViewService> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<ScreenViewDto>> GetViewConfigurationAsync(string screenKey, int companyId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(screenKey))
            return Result<ScreenViewDto>.Failure("La clave de pantalla (screenKey) es requerida.", "INVALID_SCREEN_KEY");

        var customView = await _context.ScreenViews
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.ScreenKey == screenKey && v.CompanyId == companyId, cancellationToken);

        if (customView is not null)
        {
            return Result<ScreenViewDto>.Success(new ScreenViewDto
            {
                Id = customView.Id,
                CompanyId = customView.CompanyId,
                ScreenKey = customView.ScreenKey,
                ViewName = customView.ViewName,
                LayoutJson = customView.LayoutJson,
                IsDefault = customView.IsDefault
            });
        }

        var defaultView = await _context.ScreenViews
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.ScreenKey == screenKey && v.CompanyId == 0, cancellationToken);

        if (defaultView is not null)
        {
            return Result<ScreenViewDto>.Success(new ScreenViewDto
            {
                Id = defaultView.Id,
                CompanyId = companyId, 
                ScreenKey = defaultView.ScreenKey,
                ViewName = defaultView.ViewName,
                LayoutJson = defaultView.LayoutJson,
                IsDefault = true
            });
        }

        var fallbackLayout = "{\"columns\":[],\"hiddenFields\":[],\"defaultSort\":null,\"density\":\"normal\"}";
        return Result<ScreenViewDto>.Success(new ScreenViewDto
        {
            Id = 0,
            CompanyId = companyId,
            ScreenKey = screenKey,
            ViewName = "Vista Predeterminada del Sistema",
            LayoutJson = fallbackLayout,
            IsDefault = true
        });
    }

    public async Task<Result<int>> UpdateViewConfigurationAsync(SaveScreenViewRequest request, string currentUser, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.ScreenKey))
            return Result<int>.Failure("La clave de pantalla (screenKey) es requerida.", "INVALID_SCREEN_KEY");

        if (request.CompanyId <= 0)
            return Result<int>.Failure("El identificador de empresa debe ser mayor a cero.", "INVALID_COMPANY_ID");

        var existing = await _context.ScreenViews
            .FirstOrDefaultAsync(v => v.ScreenKey == request.ScreenKey && v.CompanyId == request.CompanyId, cancellationToken);

        int viewId;
        if (existing is not null)
        {
            existing.UpdateLayout(request.LayoutJson, currentUser);
            viewId = existing.Id;
            _logger.LogInformation("Vista {ScreenKey} para empresa {CompanyId} actualizada por {User}.", request.ScreenKey, request.CompanyId, currentUser);
        }
        else
        {
            var newConfig = new ScreenViewConfiguration(
                request.CompanyId,
                request.ScreenKey,
                request.ViewName,
                request.LayoutJson,
                request.IsDefault)
            {
                CreatedBy = currentUser
            };

            _context.ScreenViews.Add(newConfig);
            await _context.SaveChangesAsync(cancellationToken);
            viewId = newConfig.Id;
            _logger.LogInformation("Nueva vista {ScreenKey} para empresa {CompanyId} guardada con ID {Id} por {User}.", request.ScreenKey, request.CompanyId, viewId, currentUser);
            return Result<int>.Success(viewId);
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(viewId);
    }
}
