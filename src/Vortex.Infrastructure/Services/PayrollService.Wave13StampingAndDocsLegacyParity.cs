using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<IReadOnlyList<WorkerStampingRequirementWave13Dto>>> GetWorkerStampingRequirementsWave13Async(
        int companyId, string? statusFilter = null, string? search = null, CancellationToken ct = default)
    {
        var query = _dbContext.Employees.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(statusFilter))
        {
            var st = statusFilter.Trim();
            query = query.Where(x => x.Status == st);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var q = search.Trim();
            query = query.Where(x => x.FullName.Contains(q) || x.Rfc.Contains(q) || x.EmployeeNumber.Contains(q));
        }

        var rows = await query.OrderBy(x => x.FullName).Take(200)
            .Select(x => new { x.Id, x.EmployeeNumber, x.FullName, x.Rfc, x.Curp, x.AddressPostalCode, x.Status })
            .ToListAsync(ct);

        var result = rows.Select(x =>
        {
            var missing = new List<string>();
            if (string.IsNullOrWhiteSpace(x.Rfc) || x.Rfc.Trim().Length < 12) missing.Add("RFC");
            if (string.IsNullOrWhiteSpace(x.Curp) || x.Curp.Trim().Length != 18) missing.Add("CURP");
            if (string.IsNullOrWhiteSpace(x.AddressPostalCode) || x.AddressPostalCode.Trim().Length != 5) missing.Add("CP");
            return new WorkerStampingRequirementWave13Dto(
                x.Id, x.EmployeeNumber, x.FullName, x.Rfc, x.Curp, x.AddressPostalCode, x.Status,
                missing.Count == 0, string.Join(",", missing));
        }).ToList();

        return Result<IReadOnlyList<WorkerStampingRequirementWave13Dto>>.Success(result);
    }

    public async Task<Result<int>> AttachBeneficiaryDocumentWave13Async(
        int companyId, RegisterTypedAttachmentWave13Request request, string user = "system", CancellationToken ct = default)
    {
        var doc = new DigitalAttachmentRecord
        {
            CompanyId = companyId,
            EntityType = "BENEFICIARIO",
            EntityId = request.EntityId.ToString(),
            Folio = request.Folio?.Trim() ?? $"BEN-{request.EntityId}",
            DocumentCategory = "TipoDocumentoBeneficiario",
            DocumentTypeName = request.DocumentTypeName.Trim(),
            FileName = request.FileName.Trim(),
            FileExtension = System.IO.Path.GetExtension(request.FileName.Trim()),
            FilePath = $"/attachments/beneficiaries/{request.EntityId}/{request.FileName.Trim()}",
            ExpirationDate = request.ExpirationDateUtc,
            Notes = request.Notes?.Trim() ?? string.Empty,
            ValidationStatus = "Validado",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        _dbContext.DigitalAttachmentRecords.Add(doc);
        await _dbContext.SaveChangesAsync(ct);
        return Result<int>.Success(doc.Id);
    }
}
