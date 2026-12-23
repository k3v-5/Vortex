using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.VendorAccountsPayableMatching.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services
{
    public partial class VendorAccountsPayableMatchingService
    {
        public async Task<Result<VendorPayableExpenseConceptLegacyDto>> GetExpenseConceptByIdLegacyAsync(
            int id,
            int companyId,
            CancellationToken ct = default)
        {
            var concept = await _dbContext.VendorPayableExpenseConcepts
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (concept == null)
                return Result<VendorPayableExpenseConceptLegacyDto>.Failure("Concepto de gasto CxP no encontrado.");

            return Result<VendorPayableExpenseConceptLegacyDto>.Success(new VendorPayableExpenseConceptLegacyDto(
                concept.Id,
                concept.CompanyId,
                concept.ConceptName,
                concept.Description,
                concept.AccountingAccountId,
                concept.AccountingAccountCode,
                string.Empty));
        }

        public async Task<Result<VendorPayableExpenseConceptLegacyDto>> SaveExpenseConceptLegacyAsync(
            int companyId,
            SaveVendorPayableExpenseConceptLegacyRequest request,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(request.Concepto))
                return Result<VendorPayableExpenseConceptLegacyDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

            var performer = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
            VendorPayableExpenseConcept entity;

            if (request.Id > 0)
            {
                var existing = await _dbContext.VendorPayableExpenseConcepts
                    .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);

                if (existing == null)
                    return Result<VendorPayableExpenseConceptLegacyDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

                existing.ConceptName = request.Concepto.Trim();
                existing.Description = request.Descripcion?.Trim();
                existing.AccountingAccountId = request.IdCuenta;
                existing.AccountingAccountCode = request.Cuenta?.Trim();
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = performer;
                entity = existing;
            }
            else
            {
                var count = await _dbContext.VendorPayableExpenseConcepts.CountAsync(x => x.CompanyId == companyId, ct) + 1;
                entity = new VendorPayableExpenseConcept
                {
                    CompanyId = companyId,
                    ConceptCode = $"CXP-{count:D4}",
                    ConceptName = request.Concepto.Trim(),
                    Description = request.Descripcion?.Trim(),
                    AccountingAccountId = request.IdCuenta,
                    AccountingAccountCode = request.Cuenta?.Trim(),
                    IsActive = true,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = performer
                };
                _dbContext.VendorPayableExpenseConcepts.Add(entity);
            }

            await _dbContext.SaveChangesAsync(ct);

            return Result<VendorPayableExpenseConceptLegacyDto>.Success(new VendorPayableExpenseConceptLegacyDto(
                entity.Id,
                entity.CompanyId,
                entity.ConceptName,
                entity.Description,
                entity.AccountingAccountId,
                entity.AccountingAccountCode,
                $"El registro {entity.Id} fue actualizado!."));
        }

        public async Task<Result<string>> DeleteExpenseConceptLegacyAsync(
            int id,
            int companyId,
            string? user,
            CancellationToken ct = default)
        {
            if (id <= 0)
                return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

            var existing = await _dbContext.VendorPayableExpenseConcepts
                .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (existing == null)
                return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

            existing.IsDeleted = true;
            existing.DeletedAtUtc = DateTime.UtcNow;
            existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

            await _dbContext.SaveChangesAsync(ct);
            return Result<string>.Success($"El registro {id} fue Eliminado!.");
        }
    }
}
