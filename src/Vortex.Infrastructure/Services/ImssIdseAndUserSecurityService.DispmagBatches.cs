using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.ImssIdse.DTOs;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ImssIdseAndUserSecurityService
{
    public async Task<Result<ImssIdseBatchResultDto>> GenerateDispmagBatchAsync(
        GenerateDispmagBatchRequest request,
        string user,
        CancellationToken ct = default)
    {
        var movements = await _dbContext.ImssAfiliatoryMovements
            .Where(m => (request.CompanyId == 0 || m.CompanyId == request.CompanyId) && request.MovementIds.Contains(m.Id))
            .ToListAsync(ct);

        if (movements.Count == 0)
            return Result<ImssIdseBatchResultDto>.Failure("No se encontraron movimientos válidos para incluir en el lote.", "NO_MOVEMENTS");

        var sb = new StringBuilder();
        decimal totalSdi = 0;

        foreach (var m in movements)
        {
            sb.AppendLine(m.DispmagFormattedLine);
            totalSdi += m.IntegratedDailySalary;
        }

        var rawContent = sb.ToString();
        var fileChecksum = SecurityHelper.ComputeSha256Hash(rawContent);
        var timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
        var fileName = $"IDSE_DISPMAG_{request.MovementType}_{timestamp}.txt";
        var batchFolio = $"IDSE-{DateTime.UtcNow:yyyyMM}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";

        var batch = new ImssIdseBatchHeader
        {
            CompanyId = request.CompanyId,
            BatchFolio = batchFolio,
            BatchMovementType = request.MovementType,
            TotalRecords = movements.Count,
            TotalSdiSum = totalSdi,
            DispmagFileName = fileName,
            FileSha256Checksum = fileChecksum,
            RawFileContent = rawContent,
            Status = "GENERADO",
            CreatedBy = user,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.ImssIdseBatchHeaders.Add(batch);
        await _dbContext.SaveChangesAsync(ct);

        foreach (var m in movements)
        {
            m.Status = "EN_LOTE";
            m.BatchHeaderId = batch.Id;
            m.UpdatedAtUtc = DateTime.UtcNow;
            m.UpdatedBy = user;
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = new ImssIdseBatchResultDto(
            batch.Id,
            batch.BatchFolio,
            batch.BatchMovementType,
            batch.TotalRecords,
            batch.TotalSdiSum,
            batch.DispmagFileName,
            batch.FileSha256Checksum,
            batch.RawFileContent,
            batch.Status,
            batch.CreatedAtUtc
        );

        return dto;
    }

    public async Task<Result<PagedResult<ImssIdseBatchResultDto>>> GetBatchHeadersPagedAsync(
        int companyId,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = _dbContext.ImssIdseBatchHeaders
            .AsNoTracking()
            .Where(b => companyId == 0 || b.CompanyId == companyId);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(b => b.CreatedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new ImssIdseBatchResultDto(
                b.Id,
                b.BatchFolio,
                b.BatchMovementType,
                b.TotalRecords,
                b.TotalSdiSum,
                b.DispmagFileName,
                b.FileSha256Checksum,
                b.RawFileContent,
                b.Status,
                b.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return new PagedResult<ImssIdseBatchResultDto>(items, total, pageNumber, pageSize);
    }

    public async Task<Result<ImssIdseBatchResultDto>> GetBatchByIdAsync(int id, CancellationToken ct = default)
    {
        var b = await _dbContext.ImssIdseBatchHeaders.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (b == null)
            return Result<ImssIdseBatchResultDto>.Failure("Lote DISPMAG no encontrado.", "NOT_FOUND");

        var dto = new ImssIdseBatchResultDto(
            b.Id,
            b.BatchFolio,
            b.BatchMovementType,
            b.TotalRecords,
            b.TotalSdiSum,
            b.DispmagFileName,
            b.FileSha256Checksum,
            b.RawFileContent,
            b.Status,
            b.CreatedAtUtc
        );

        return dto;
    }

    private static string BuildDispmagLine(
        string rp10,
        string rpDv,
        string nss10,
        string nssDv,
        string fullName,
        decimal sdi,
        int workerType,
        int salaryType,
        int workingDay,
        DateTime date,
        string clinic,
        string movementType,
        string guide,
        int workerId,
        string curp)
    {
        var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var paterno = parts.Length > 0 ? parts[0] : "PATERNO";
        var materno = parts.Length > 1 ? parts[1] : "MATERNO";
        var nombres = parts.Length > 2 ? string.Join(" ", parts.Skip(2)) : (parts.Length > 0 ? parts[0] : "NOMBRE");

        var p27 = (paterno.Length > 27 ? paterno[..27] : paterno).PadRight(27);
        var m27 = (materno.Length > 27 ? materno[..27] : materno).PadRight(27);
        var n27 = (nombres.Length > 27 ? nombres[..27] : nombres).PadRight(27);

        var sdiCentavos = ((long)Math.Round(sdi * 100)).ToString().PadLeft(6, '0');
        if (sdiCentavos.Length > 6) sdiCentavos = sdiCentavos[^6..];

        var curp18 = (curp.Length >= 18 ? curp[..18] : curp).PadRight(18);
        var clinic3 = (clinic.Length >= 3 ? clinic[..3] : clinic).PadLeft(3, '0');
        var guide5 = (guide.Length >= 5 ? guide[..5] : guide).PadLeft(5, '0');
        var worker10 = workerId.ToString().PadLeft(10, '0');

        return $"{rp10}{rpDv}{nss10}{nssDv}{p27}{m27}{n27}{sdiCentavos}000000{workerType}{salaryType}{workingDay}{date:ddMMyyyy}{clinic3}  {movementType}{guide5}{worker10} {curp18}9";
    }
}
