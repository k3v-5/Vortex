using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.TripSettlements.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TripSettlementService
{
    public async Task<Result<List<CargoLasherReceiptDto>>> GetLasherReceiptsAsync(int companyId, string? status = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.CargoLasherReceipts
            .AsNoTracking()
            .Where(r => companyId == 0 || r.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(r => r.Status == status);

        var list = await query.OrderByDescending(r => r.Id).ToListAsync(cancellationToken);
        return Result<List<CargoLasherReceiptDto>>.Success(list.Select(MapToLasherDto).ToList());
    }

    public async Task<Result<CargoLasherReceiptDto>> CreateLasherReceiptAsync(CreateCargoLasherReceiptRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _policyProvider.GetPolicy<IPartnerTripTreasurySettlementPolicy>(request.CompanyId);
        decimal withholding = policy.CalculateWithholdingTax(request.GrossPayAmount, "AMARRADOR_FISICA");
        decimal netPay = request.GrossPayAmount - withholding;

        var nextCount = await _dbContext.CargoLasherReceipts.CountAsync(cancellationToken) + 1;
        var folio = $"REC-AMARRE-{nextCount:D4}";

        var receipt = new CargoLasherReceipt
        {
            ReceiptFolio = folio,
            LasherWorkerId = request.LasherWorkerId,
            LasherWorkerName = request.LasherWorkerName,
            LasherWorkerTaxId = request.LasherWorkerTaxId,
            YardLocationId = request.YardLocationId,
            YardLocationName = request.YardLocationName,
            OperationType = request.OperationType,
            ManeuverDate = DateTime.UtcNow,
            VehiclePlates = request.VehiclePlates,
            EconomicNumber = request.EconomicNumber,
            WaybillFolio = request.WaybillFolio,
            GrossPayAmount = request.GrossPayAmount,
            TaxWithheld = withholding,
            NetPayAmount = netPay,
            Status = "GENERADO",
            CompanyId = request.CompanyId
        };

        _dbContext.CargoLasherReceipts.Add(receipt);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<CargoLasherReceiptDto>.Success(MapToLasherDto(receipt));
    }

    public async Task<Result<CargoLasherReceiptGroupDto>> GroupLasherReceiptsAsync(GroupCargoLasherReceiptsRequest request, CancellationToken cancellationToken = default)
    {
        if (request.ReceiptIds == null || !request.ReceiptIds.Any())
            return Result<CargoLasherReceiptGroupDto>.Failure("Debe seleccionar al menos un recibo para generar la agrupación.");

        var receipts = await _dbContext.CargoLasherReceipts
            .Where(r => request.ReceiptIds.Contains(r.Id) && (request.CompanyId == 0 || r.CompanyId == request.CompanyId))
            .ToListAsync(cancellationToken);

        if (!receipts.Any())
            return Result<CargoLasherReceiptGroupDto>.Failure("No se encontraron recibos válidos para la agrupación.");

        var nextCount = await _dbContext.CargoLasherReceiptGroups.CountAsync(cancellationToken) + 1;
        var groupFolio = $"GRP-AMARRE-{DateTime.UtcNow:yyyyMM}-{nextCount:D3}";

        decimal totalGross = receipts.Sum(r => r.GrossPayAmount);
        decimal totalTax = receipts.Sum(r => r.TaxWithheld);
        decimal totalNet = receipts.Sum(r => r.NetPayAmount);

        var group = new CargoLasherReceiptGroup
        {
            GroupFolio = groupFolio,
            PeriodStartDate = request.PeriodStartDate,
            PeriodEndDate = request.PeriodEndDate,
            TotalReceiptsCount = receipts.Count,
            TotalGrossAmount = totalGross,
            TotalWithholdingAmount = totalTax,
            TotalGroupAmount = totalNet,
            GroupStatus = "CONCILIADO",
            CompanyId = request.CompanyId
        };

        _dbContext.CargoLasherReceiptGroups.Add(group);
        await _dbContext.SaveChangesAsync(cancellationToken);

        foreach (var r in receipts)
        {
            r.ReceiptGroupId = group.Id;
            r.Status = "AGRUPADO";
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<CargoLasherReceiptGroupDto>.Success(new CargoLasherReceiptGroupDto
        {
            Id = group.Id,
            GroupFolio = group.GroupFolio,
            PeriodStartDate = group.PeriodStartDate,
            PeriodEndDate = group.PeriodEndDate,
            TotalReceiptsCount = group.TotalReceiptsCount,
            TotalGrossAmount = group.TotalGrossAmount,
            TotalWithholdingAmount = group.TotalWithholdingAmount,
            TotalGroupAmount = group.TotalGroupAmount,
            GroupStatus = group.GroupStatus,
            DispersalMethod = group.DispersalMethod,
            CompanyId = group.CompanyId
        });
    }

    public async Task<Result<List<TreasurySettlementBankLayoutDto>>> GetTreasuryLayoutsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.TreasurySettlementBankLayouts
            .AsNoTracking()
            .Include(l => l.Items)
            .Where(l => companyId == 0 || l.CompanyId == companyId)
            .OrderByDescending(l => l.Id)
            .ToListAsync(cancellationToken);

        return Result<List<TreasurySettlementBankLayoutDto>>.Success(list.Select(MapToLayoutDto).ToList());
    }

    public async Task<Result<TreasurySettlementBankLayoutDto>> GenerateTreasuryLayoutAsync(GenerateTreasuryLayoutRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _policyProvider.GetPolicy<IPartnerTripTreasurySettlementPolicy>(request.CompanyId);
        var bankEntity = string.IsNullOrWhiteSpace(request.BankEntity) ? policy.GetPreferredBankLayoutFormat() : request.BankEntity;

        var items = new List<TreasuryBankLayoutBeneficiaryItem>();
        decimal totalAmount = 0m;

        if (request.SettlementType == "SOCIOS")
        {
            var settlements = await _dbContext.PartnerTripSettlements
                .Where(s => request.SourceIds.Contains(s.Id) && s.Status == "AUTORIZADA")
                .ToListAsync(cancellationToken);

            foreach (var s in settlements)
            {
                items.Add(new TreasuryBankLayoutBeneficiaryItem
                {
                    BeneficiaryName = s.PartnerName,
                    BeneficiaryTaxId = s.PartnerTaxId,
                    ClabeAccount = string.IsNullOrWhiteSpace(s.BankAccountClabe) ? "012180009999999999" : s.BankAccountClabe,
                    BankCode = "012",
                    DispersedAmount = s.NetPayableAmount,
                    ConceptReference = s.Folio,
                    PaymentFolio = $"SPEI-{s.Id:D6}",
                    ItemStatus = "PENDIENTE"
                });
                totalAmount += s.NetPayableAmount;
                s.Status = "PAGADA";
            }
        }
        else
        {
            var receipts = await _dbContext.CargoLasherReceipts
                .Where(r => request.SourceIds.Contains(r.Id))
                .ToListAsync(cancellationToken);

            foreach (var r in receipts)
            {
                items.Add(new TreasuryBankLayoutBeneficiaryItem
                {
                    BeneficiaryName = r.LasherWorkerName,
                    BeneficiaryTaxId = r.LasherWorkerTaxId,
                    ClabeAccount = "072180008888888888",
                    BankCode = "072",
                    DispersedAmount = r.NetPayAmount,
                    ConceptReference = r.ReceiptFolio,
                    PaymentFolio = $"SPEI-{r.Id:D6}",
                    ItemStatus = "PENDIENTE"
                });
                totalAmount += r.NetPayAmount;
                r.Status = "PAGADO";
            }
        }

        var nextCount = await _dbContext.TreasurySettlementBankLayouts.CountAsync(cancellationToken) + 1;
        var layoutFolio = $"LAY-{bankEntity}-{DateTime.UtcNow:yyyyMMdd}-{nextCount:D3}";
        var token = $"TOK-{Guid.NewGuid():N}"[..18];

        using var md5 = MD5.Create();
        var hashBytes = md5.ComputeHash(Encoding.UTF8.GetBytes($"{layoutFolio}:{totalAmount}:{items.Count}"));
        var hash = Convert.ToHexString(hashBytes).ToLowerInvariant();

        var layout = new TreasurySettlementBankLayout
        {
            LayoutFolio = layoutFolio,
            BankEntity = bankEntity,
            SettlementType = request.SettlementType,
            GeneratedDateUtc = DateTime.UtcNow,
            TotalBeneficiariesCount = items.Count,
            TotalDispersedAmount = totalAmount,
            Currency = "MXN",
            FileHashMd5 = hash,
            DownloadToken = token,
            LayoutStatus = "GENERADO",
            CompanyId = request.CompanyId,
            Items = items
        };

        _dbContext.TreasurySettlementBankLayouts.Add(layout);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<TreasurySettlementBankLayoutDto>.Success(MapToLayoutDto(layout));
    }

    public async Task<Result<List<CargoLasherConceptCatalogDto>>> GetLasherConceptsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var concepts = await _dbContext.CargoLasherConceptCatalogs
            .AsNoTracking()
            .Where(c => !c.IsDeleted && (companyId == 0 || c.CompanyId == companyId))
            .OrderBy(c => c.ConceptCode)
            .ToListAsync(cancellationToken);

        return Result<List<CargoLasherConceptCatalogDto>>.Success(concepts.Select(MapToConceptDto).ToList());
    }

    public async Task<Result<CargoLasherConceptCatalogDto>> GetLasherConceptByIdAsync(int id, int companyId, CancellationToken cancellationToken = default)
    {
        var concept = await _dbContext.CargoLasherConceptCatalogs
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted && (companyId == 0 || c.CompanyId == companyId), cancellationToken);

        if (concept == null)
            return Result<CargoLasherConceptCatalogDto>.Failure($"Concepto de maniobra {id} no encontrado.");

        return Result<CargoLasherConceptCatalogDto>.Success(MapToConceptDto(concept));
    }

    public async Task<Result<CargoLasherConceptCatalogDto>> UpsertLasherConceptAsync(UpsertCargoLasherConceptRequest request, CancellationToken cancellationToken = default)
    {
        var validator = new Vortex.Application.Features.TripSettlements.Validators.UpsertCargoLasherConceptRequestValidator();
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<CargoLasherConceptCatalogDto>.Failure(validation.Errors[0].ErrorMessage);

        var currentUser = _tenantContext?.CurrentUser ?? "SYSTEM";
        var effectiveCompanyId = request.CompanyId > 0 ? request.CompanyId : (_tenantContext?.CurrentCompanyId ?? 1);

        CargoLasherConceptCatalog concept;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existing = await _dbContext.CargoLasherConceptCatalogs
                .FirstOrDefaultAsync(c => c.Id == request.Id.Value && !c.IsDeleted && (request.CompanyId == 0 || c.CompanyId == request.CompanyId), cancellationToken);

            if (existing == null)
                return Result<CargoLasherConceptCatalogDto>.Failure($"Concepto {request.Id.Value} no encontrado.");

            concept = existing;
            concept.ConceptCode = request.ConceptCode;
            concept.ConceptName = request.ConceptName;
            concept.Description = request.Description;
            concept.StandardRate = request.StandardRate;
            concept.RequiresVehiclePlate = request.RequiresVehiclePlate;
            concept.IsActive = request.IsActive;
            concept.IsPerception = request.IsPerception;
            concept.IsExpense = request.IsExpense;
            concept.IsAdvance = request.IsAdvance;
            concept.IsDeduction = request.IsDeduction;
            concept.IsPromissoryNoteRelated = request.IsPromissoryNoteRelated;
            concept.RequiresVoucher = request.RequiresVoucher;
            concept.BreakdownTaxes = request.BreakdownTaxes;
            concept.SubjectToDiot = request.SubjectToDiot;
            concept.IsExemptVat = request.IsExemptVat;
            concept.VatRate = request.VatRate;
            concept.IncomeTaxRate = request.IncomeTaxRate;
            concept.VatRetentionRate = request.VatRetentionRate;
            concept.HasIeps = request.HasIeps;
            concept.AppliesToLogbook = request.AppliesToLogbook;
            concept.AppliesToTrip = request.AppliesToTrip;
            concept.AppliesToSettlement = request.AppliesToSettlement;
            concept.IsExtraExpense = request.IsExtraExpense;
            concept.CfdiReportCode = request.CfdiReportCode;
            concept.IsTaxable = request.IsTaxable;
            concept.IsIncome = request.IsIncome;
            concept.RelatedAccountId = request.RelatedAccountId;
            concept.AnnualDeductionId = request.AnnualDeductionId;
            concept.GroupDeductionId = request.GroupDeductionId;
            concept.UpdatedAtUtc = DateTime.UtcNow;
            concept.UpdatedBy = currentUser;
        }
        else
        {
            concept = new CargoLasherConceptCatalog
            {
                CompanyId = effectiveCompanyId,
                ConceptCode = request.ConceptCode,
                ConceptName = request.ConceptName,
                Description = request.Description,
                StandardRate = request.StandardRate,
                RequiresVehiclePlate = request.RequiresVehiclePlate,
                IsActive = request.IsActive,
                IsPerception = request.IsPerception,
                IsExpense = request.IsExpense,
                IsAdvance = request.IsAdvance,
                IsDeduction = request.IsDeduction,
                IsPromissoryNoteRelated = request.IsPromissoryNoteRelated,
                RequiresVoucher = request.RequiresVoucher,
                BreakdownTaxes = request.BreakdownTaxes,
                SubjectToDiot = request.SubjectToDiot,
                IsExemptVat = request.IsExemptVat,
                VatRate = request.VatRate,
                IncomeTaxRate = request.IncomeTaxRate,
                VatRetentionRate = request.VatRetentionRate,
                HasIeps = request.HasIeps,
                AppliesToLogbook = request.AppliesToLogbook,
                AppliesToTrip = request.AppliesToTrip,
                AppliesToSettlement = request.AppliesToSettlement,
                IsExtraExpense = request.IsExtraExpense,
                CfdiReportCode = request.CfdiReportCode,
                IsTaxable = request.IsTaxable,
                IsIncome = request.IsIncome,
                RelatedAccountId = request.RelatedAccountId,
                AnnualDeductionId = request.AnnualDeductionId,
                GroupDeductionId = request.GroupDeductionId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = currentUser
            };
            _dbContext.CargoLasherConceptCatalogs.Add(concept);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<CargoLasherConceptCatalogDto>.Success(MapToConceptDto(concept));
    }

    public async Task<Result<bool>> DeleteLasherConceptAsync(int id, int companyId, CancellationToken cancellationToken = default)
    {
        var concept = await _dbContext.CargoLasherConceptCatalogs
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted && (companyId == 0 || c.CompanyId == companyId), cancellationToken);

        if (concept == null)
            return Result<bool>.Failure("El registro no fue eliminado, intente mas tarde o llame a soporte por favor!!!");

        concept.IsDeleted = true;
        concept.DeletedAtUtc = DateTime.UtcNow;
        concept.DeletedBy = _tenantContext?.CurrentUser ?? "SYSTEM";

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }

    private static CargoLasherConceptCatalogDto MapToConceptDto(CargoLasherConceptCatalog c) =>
        new()
        {
            Id = c.Id,
            CompanyId = c.CompanyId,
            ConceptCode = c.ConceptCode,
            ConceptName = c.ConceptName,
            Description = c.Description,
            StandardRate = c.StandardRate,
            RequiresVehiclePlate = c.RequiresVehiclePlate,
            IsActive = c.IsActive,
            IsPerception = c.IsPerception,
            IsExpense = c.IsExpense,
            IsAdvance = c.IsAdvance,
            IsDeduction = c.IsDeduction,
            IsPromissoryNoteRelated = c.IsPromissoryNoteRelated,
            RequiresVoucher = c.RequiresVoucher,
            BreakdownTaxes = c.BreakdownTaxes,
            SubjectToDiot = c.SubjectToDiot,
            IsExemptVat = c.IsExemptVat,
            VatRate = c.VatRate,
            IncomeTaxRate = c.IncomeTaxRate,
            VatRetentionRate = c.VatRetentionRate,
            HasIeps = c.HasIeps,
            AppliesToLogbook = c.AppliesToLogbook,
            AppliesToTrip = c.AppliesToTrip,
            AppliesToSettlement = c.AppliesToSettlement,
            IsExtraExpense = c.IsExtraExpense,
            CfdiReportCode = c.CfdiReportCode,
            IsTaxable = c.IsTaxable,
            IsIncome = c.IsIncome,
            RelatedAccountId = c.RelatedAccountId,
            AnnualDeductionId = c.AnnualDeductionId,
            GroupDeductionId = c.GroupDeductionId
        };
}
