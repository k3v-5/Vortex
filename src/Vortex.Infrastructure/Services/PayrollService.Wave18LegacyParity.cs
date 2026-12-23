using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<int>> RegisterImssSuaMovementWave18Async(
        ImssSuaMovementWave18Request request,
        CancellationToken cancellationToken = default)
    {
        var movement = new ImssAfiliatoryMovement
        {
            CompanyId = request.CompanyId,
            WorkerId = request.WorkerId,
            WorkerFullName = request.WorkerFullName.Trim(),
            MovementType = string.IsNullOrWhiteSpace(request.MovementKind) ? "08" : request.MovementKind.Trim(),
            SocialSecurityNumber = request.Ssn.Trim(),
            IntegratedDailySalary = request.IntegratedDailySalary,
            MovementDate = DateTime.UtcNow,
            Status = "GENERADO",
            DispmagFormattedLine = $"{request.MovementKind}|{request.Ssn}|{request.IntegratedDailySalary:0.00}",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _dbContext.ImssAfiliatoryMovements.Add(movement);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(movement.Id);
    }
}
