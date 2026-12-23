using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class InternalSparePartsSaleService
{
    public async Task<Result<CloseInternalSparePartsSaleResultDto>> CloseSaleAsync(
        CloseInternalSparePartsSaleRequest request,
        CancellationToken ct = default)
    {
        var validator = new CloseInternalSparePartsSaleRequestValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<CloseInternalSparePartsSaleResultDto>.Failure(validation.Errors[0].ErrorMessage);
        }

        var sale = await _dbContext.InternalSparePartsSales
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => !s.IsDeleted && s.CompanyId == request.CompanyId && s.Id == request.InternalSparePartsSaleId, ct);

        if (sale is null)
        {
            return Result<CloseInternalSparePartsSaleResultDto>.Failure("Venta interna no encontrada.");
        }

        if (sale.RequisitionStatus == "CERRADA")
        {
            return Result<CloseInternalSparePartsSaleResultDto>.Failure("La venta interna ya se encuentra cerrada.");
        }

        var details = await _dbContext.InternalSparePartsSaleDetails
            .IgnoreQueryFilters()
            .Where(d => !d.IsDeleted && d.CompanyId == request.CompanyId && d.InternalSparePartsSaleId == sale.Id)
            .ToListAsync(ct);

        if (details.Count == 0)
        {
            return Result<CloseInternalSparePartsSaleResultDto>.Failure("La venta interna no contiene partidas para cerrar.");
        }

        var partIds = details.Select(d => d.PartItemId).Distinct().ToList();
        var parts = await _dbContext.WarehousePartItems
            .IgnoreQueryFilters()
            .Where(p => !p.IsDeleted && p.CompanyId == request.CompanyId && partIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, ct);

        foreach (var d in details)
        {
            if (!parts.TryGetValue(d.PartItemId, out var part) || part.CurrentStock < d.Quantity)
            {
                return Result<CloseInternalSparePartsSaleResultDto>.Failure(
                    $"Stock insuficiente para cerrar partida '{d.PartDescription}'.");
            }
        }

        var stagingQuery = _dbContext.WarehouseExpressSerialStagingRecords
            .IgnoreQueryFilters()
            .Where(r => !r.IsDeleted
                && r.CompanyId == request.CompanyId
                && r.WarehouseId == sale.WarehouseId
                && !r.IsConsumed
                && partIds.Contains(r.PartItemId));

        if (!string.IsNullOrWhiteSpace(request.SerialStagingToken))
        {
            var token = request.SerialStagingToken.Trim();
            stagingQuery = stagingQuery.Where(r => r.StagingToken == token);
        }

        var stagingRecords = await stagingQuery.ToListAsync(ct);
        var pendingSerialPartIds = new List<int>();

        foreach (var d in details)
        {
            var part = parts[d.PartItemId];
            if (!part.RequiresSerialNumberTracking && !d.RequiresSerialNumber)
            {
                continue;
            }

            if (!string.IsNullOrWhiteSpace(d.SerialNumbersCsv))
            {
                continue;
            }

            var staged = stagingRecords.FirstOrDefault(s => s.PartItemId == d.PartItemId);
            if (staged is null || string.IsNullOrWhiteSpace(staged.SerialNumbersCsv))
            {
                pendingSerialPartIds.Add(d.PartItemId);
            }
            else
            {
                d.SerialNumbersCsv = staged.SerialNumbersCsv.Trim();
                staged.IsConsumed = true;
            }
        }

        if (pendingSerialPartIds.Count > 0)
        {
            return Result<CloseInternalSparePartsSaleResultDto>.Success(new CloseInternalSparePartsSaleResultDto(
                IsClosed: false,
                RequiresSerialSelection: true,
                PendingSerialPartItemIds: pendingSerialPartIds.Distinct().ToList(),
                SerialStagingToken: request.SerialStagingToken,
                LoanAgreementId: null,
                PartnerDeductionId: null,
                Sale: await BuildSaleDtoAsync(sale, ct),
                Message: "Existen refacciones con control de número de serie pendientes de seleccionar."));
        }

        var actor = NormalizeActor(request.ActorUser);
        var utcNow = DateTime.UtcNow;

        foreach (var d in details)
        {
            var part = parts[d.PartItemId];
            part.CurrentStock = decimal.Round(part.CurrentStock - d.Quantity, 4, MidpointRounding.AwayFromZero);
            part.UpdatedAtUtc = utcNow;
            part.UpdatedBy = actor;
            d.AuthorizedBy = actor;
            d.AuthorizedAtUtc = utcNow;
        }

        int? loanId = null;
        int? partnerDeductionId = null;

        if ((sale.EmployeeId ?? 0) > 0)
        {
            var emp = await _dbContext.Employees
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == request.CompanyId && e.Id == sale.EmployeeId!.Value, ct);

            if (emp is null)
            {
                return Result<CloseInternalSparePartsSaleResultDto>.Failure("Trabajador destinatario no encontrado en la empresa.");
            }

            var loan = new EmployeeLoan
            {
                CompanyId = request.CompanyId,
                EmployeeId = emp.Id,
                EmployeeNumber = emp.EmployeeNumber,
                EmployeeName = emp.FullName,
                Folio = $"CVR-{sale.Folio}",
                LoanType = "VENTA_INTERNA_REFACCIONES",
                RequestDate = sale.SaleDateUtc,
                PrincipalAmount = sale.TotalNetAmount,
                InterestRate = 0m,
                TotalInstallments = request.InstallmentsCount,
                InstallmentAmount = decimal.Round(sale.TotalNetAmount / request.InstallmentsCount, 2, MidpointRounding.AwayFromZero),
                TotalRepaid = 0m,
                RemainingBalance = sale.TotalNetAmount,
                Status = "ACTIVO",
                AuthorizedBy = actor,
                AuthorizedAtUtc = utcNow,
                CreatedBy = actor,
                CreatedAtUtc = utcNow
            };
            _dbContext.EmployeeLoans.Add(loan);
            await _dbContext.SaveChangesAsync(ct);
            loanId = loan.Id;
            sale.LoanAgreementId = loanId;
        }
        else if ((sale.OwnerPartnerId ?? 0) > 0)
        {
            var deduction = new PartnerExpenseDeduction
            {
                CompanyId = request.CompanyId,
                PartnerOwnerId = sale.OwnerPartnerId!.Value,
                PartnerName = $"PERMISIONARIO-{sale.OwnerPartnerId.Value}",
                DriverTravelAdvanceId = 0,
                DeductionAmount = sale.TotalNetAmount,
                DeductionReason = $"Venta interna refacciones {sale.Folio}",
                DeductionDateUtc = utcNow,
                IsAppliedToSettlement = false,
                CreatedBy = actor,
                CreatedAtUtc = utcNow
            };
            _dbContext.PartnerExpenseDeductions.Add(deduction);
            await _dbContext.SaveChangesAsync(ct);
            partnerDeductionId = deduction.Id;
            sale.PartnerDeductionId = partnerDeductionId;
        }

        var docName = string.IsNullOrWhiteSpace(request.DocumentFileName)
            ? $"AcuseVentaInterna_{sale.Folio}.pdf"
            : request.DocumentFileName.Trim();

        var docDigest = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper($"{sale.CompanyId}|{sale.Folio}|{sale.TotalNetAmount:F2}|{utcNow:O}");
        _dbContext.InternalSparePartsSaleDocuments.Add(new InternalSparePartsSaleDocument
        {
            CompanyId = sale.CompanyId,
            InternalSparePartsSaleId = sale.Id,
            FileName = docName,
            ContentType = "application/pdf",
            Sha256Hash = docDigest,
            FileSizeBytes = docName.Length * 128L,
            CreatedBy = actor,
            CreatedAtUtc = utcNow
        });

        sale.RequisitionStatus = "CERRADA";
        sale.ClosedAtUtc = utcNow;
        sale.ClosedBy = actor;
        sale.UpdatedAtUtc = utcNow;
        sale.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);

        return Result<CloseInternalSparePartsSaleResultDto>.Success(new CloseInternalSparePartsSaleResultDto(
            IsClosed: true,
            RequiresSerialSelection: false,
            PendingSerialPartItemIds: Array.Empty<int>(),
            SerialStagingToken: request.SerialStagingToken,
            LoanAgreementId: loanId,
            PartnerDeductionId: partnerDeductionId,
            Sale: await BuildSaleDtoAsync(sale, ct),
            Message: $"Venta interna {sale.Folio} cerrada y generada la afectación correspondiente."));
    }
}
