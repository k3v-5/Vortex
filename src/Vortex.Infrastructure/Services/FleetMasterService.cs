using FluentValidation;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services.FleetMaster;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService : IFleetMasterService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<FleetMasterService> _logger;
    private readonly IValidator<CreateUnitRequest> _createUnitValidator;
    private readonly IValidator<UpdateUnitRequest> _updateUnitValidator;
    private readonly IValidator<CreateCompanyRequest> _createCompanyValidator;
    private readonly IValidator<UpdateCompanyRequest> _updateCompanyValidator;
    private FleetUnitsService? _unitsService;

    private FleetUnitsService UnitsOps =>
        _unitsService ??= new FleetUnitsService(_context, _tenantContext, _logger, _createUnitValidator, _updateUnitValidator);

    public FleetMasterService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger<FleetMasterService> logger,
        IValidator<CreateUnitRequest> createUnitValidator,
        IValidator<UpdateUnitRequest> updateUnitValidator,
        IValidator<CreateCompanyRequest> createCompanyValidator,
        IValidator<UpdateCompanyRequest> updateCompanyValidator)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _createUnitValidator = createUnitValidator ?? throw new ArgumentNullException(nameof(createUnitValidator));
        _updateUnitValidator = updateUnitValidator ?? throw new ArgumentNullException(nameof(updateUnitValidator));
        _createCompanyValidator = createCompanyValidator ?? throw new ArgumentNullException(nameof(createCompanyValidator));
        _updateCompanyValidator = updateCompanyValidator ?? throw new ArgumentNullException(nameof(updateCompanyValidator));
    }

    public Task<Result<IReadOnlyList<UnitSummaryDto>>> GetUnitsAsync(
        int? companyId = null, string? status = null, CancellationToken cancellationToken = default) =>
        UnitsOps.GetUnitsAsync(companyId, status, cancellationToken);

    public Task<Result<UnitDetailDto>> GetUnitByIdAsync(int id, CancellationToken cancellationToken = default) =>
        UnitsOps.GetUnitByIdAsync(id, cancellationToken);

    public Task<Result<UnitDetailDto>> CreateUnitAsync(CreateUnitRequest request, CancellationToken cancellationToken = default) =>
        UnitsOps.CreateUnitAsync(request, cancellationToken);

    public Task<Result<UnitDetailDto>> UpdateUnitAsync(int id, UpdateUnitRequest request, CancellationToken cancellationToken = default) =>
        UnitsOps.UpdateUnitAsync(id, request, cancellationToken);

    public Task<Result<bool>> DeleteUnitAsync(int id, CancellationToken cancellationToken = default) =>
        UnitsOps.DeleteUnitAsync(id, cancellationToken);

    public Task<Result<UnitDetailDto>> ReactivateUnitAsync(int id, CancellationToken cancellationToken = default) =>
        UnitsOps.ReactivateUnitAsync(id, cancellationToken);
}
