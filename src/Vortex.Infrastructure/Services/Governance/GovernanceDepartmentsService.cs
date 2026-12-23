using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Governance.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.Governance;

public sealed class GovernanceDepartmentsService
{
    private readonly VortexDbContext _dbContext;

    public GovernanceDepartmentsService(VortexDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<Result<List<CorporateDepartmentDto>>> GetDepartmentsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.CorporateDepartments
            .Where(e => e.CompanyId == companyId)
            .OrderBy(e => e.Order).ThenBy(e => e.Name)
            .Select(e => new CorporateDepartmentDto(
                e.Id, e.CompanyId, e.Code, e.Name, e.Description, e.ManagerName,
                e.CostCenterCode, e.Order, e.Status, e.CreatedAtUtc))
            .ToListAsync(cancellationToken);
        return Result<List<CorporateDepartmentDto>>.Success(list);
    }

    public async Task<Result<CorporateDepartmentDto>> CreateDepartmentAsync(
        int companyId, CreateCorporateDepartmentRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new CorporateDepartment
        {
            CompanyId = companyId,
            Code = request.Code.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            ManagerName = request.ManagerName.Trim(),
            CostCenterCode = request.CostCenterCode.Trim().ToUpperInvariant(),
            Order = request.Order,
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow
        };
        _dbContext.CorporateDepartments.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<CorporateDepartmentDto>.Success(new CorporateDepartmentDto(
            entity.Id, entity.CompanyId, entity.Code, entity.Name, entity.Description,
            entity.ManagerName, entity.CostCenterCode, entity.Order, entity.Status, entity.CreatedAtUtc));
    }

    public async Task<Result<List<CorporateJobPositionDto>>> GetJobPositionsAsync(
        int companyId, int? departmentId = null, CancellationToken cancellationToken = default)
    {
        var query = from p in _dbContext.CorporateJobPositions
                    join d in _dbContext.CorporateDepartments on p.DepartmentId equals d.Id
                    where p.CompanyId == companyId
                    select new { p, DepartmentName = d.Name };
        if (departmentId is > 0) query = query.Where(x => x.p.DepartmentId == departmentId.Value);
        var results = await query.OrderBy(x => x.DepartmentName).ThenBy(x => x.p.Title)
            .Select(x => new CorporateJobPositionDto(
                x.p.Id, x.p.CompanyId, x.p.DepartmentId, x.DepartmentName, x.p.Code, x.p.Title,
                x.p.Description, x.p.Responsibilities, x.p.RequiredSkills, x.p.RiskLevel,
                x.p.WorkerCategory, x.p.MinSalaryMxn, x.p.MaxSalaryMxn, x.p.Status, x.p.CreatedAtUtc))
            .ToListAsync(cancellationToken);
        return Result<List<CorporateJobPositionDto>>.Success(results);
    }

    public async Task<Result<CorporateJobPositionDto>> CreateJobPositionAsync(
        int companyId, CreateCorporateJobPositionRequest request, CancellationToken cancellationToken = default)
    {
        var dept = await _dbContext.CorporateDepartments
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == request.DepartmentId, cancellationToken);
        if (dept == null) return Result<CorporateJobPositionDto>.Failure("El departamento seleccionado no existe.");

        var entity = new CorporateJobPosition
        {
            CompanyId = companyId,
            DepartmentId = request.DepartmentId,
            Code = request.Code.Trim().ToUpperInvariant(),
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Responsibilities = request.Responsibilities.Trim(),
            RequiredSkills = request.RequiredSkills.Trim(),
            RiskLevel = request.RiskLevel.Trim().ToUpperInvariant(),
            WorkerCategory = request.WorkerCategory.Trim().ToUpperInvariant(),
            MinSalaryMxn = request.MinSalaryMxn,
            MaxSalaryMxn = request.MaxSalaryMxn,
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow
        };
        _dbContext.CorporateJobPositions.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<CorporateJobPositionDto>.Success(new CorporateJobPositionDto(
            entity.Id, entity.CompanyId, entity.DepartmentId, dept.Name, entity.Code, entity.Title,
            entity.Description, entity.Responsibilities, entity.RequiredSkills, entity.RiskLevel,
            entity.WorkerCategory, entity.MinSalaryMxn, entity.MaxSalaryMxn, entity.Status, entity.CreatedAtUtc));
    }
}
