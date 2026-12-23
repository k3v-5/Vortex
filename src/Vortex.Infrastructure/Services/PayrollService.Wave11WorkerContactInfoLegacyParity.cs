using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<string>> UpdateWorkerContactWave11Async(
        int companyId, UpdateWorkerContactWave11Request request, string user = "system", CancellationToken ct = default)
    {
        var emp = await _dbContext.Employees
            .FirstOrDefaultAsync(e => e.Id == request.EmployeeId && e.CompanyId == companyId && !e.IsDeleted, ct);
        if (emp == null)
            return Result<string>.Failure("Trabajador no encontrado.", "EMPLOYEE_NOT_FOUND");

        emp.UpdatePersonalInfo(
            emp.FirstName, emp.MiddleName, emp.LastName, emp.SecondLastName,
            string.IsNullOrWhiteSpace(request.Email) ? emp.Email : request.Email.Trim(),
            string.IsNullOrWhiteSpace(request.Phone) ? emp.Phone : request.Phone.Trim(),
            emp.AddressStreet, emp.AddressCity, emp.AddressState, emp.AddressPostalCode);
        emp.UpdatedAtUtc = DateTime.UtcNow;
        emp.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Informacion de contacto actualizada para {emp.FullName}.");
    }
}
