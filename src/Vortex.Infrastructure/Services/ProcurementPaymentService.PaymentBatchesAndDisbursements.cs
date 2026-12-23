using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Vortex.Application.Features.Procurement.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementPaymentService
{
    public async Task<IReadOnlyList<PaymentSchedulingBatchDto>> GetPaymentBatchesAsync(int companyId, CancellationToken ct = default)
    {

        var list = await _dbContext.PaymentSchedulingBatches
            .Where(b => b.CompanyId == companyId && !b.IsDeleted)
            .OrderByDescending(b => b.Id)
            .ToListAsync(ct);

        return list.Select(MapToDto).ToList();
    }

    public async Task<PaymentSchedulingBatchDto> CreatePaymentBatchAsync(CreatePaymentSchedulingBatchRequest request, int companyId, CancellationToken ct = default)
    {
        await _batchValidator.ValidateAndThrowAsync(request, ct);

        var entity = new PaymentSchedulingBatch
        {
            CompanyId = companyId,
            BatchFolio = request.BatchFolio,
            ScheduledPaymentDateUtc = request.ScheduledPaymentDateUtc,
            BankAccountId = request.BankAccountId,
            BankAccountNumber = request.BankAccountNumber,
            CurrencyCode = request.CurrencyCode,
            TotalBatchAmountMxn = 0,
            TotalItemsCount = 0,
            BatchStatus = "PROGRAMADO",
            ApprovedBy = request.ApprovedBy,
            Remarks = request.Remarks,
            CreatedBy = "TESORERIA"
        };

        _dbContext.PaymentSchedulingBatches.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return MapToDto(entity);
    }

    public async Task<IReadOnlyList<PaymentSchedulingItemDto>> GetPaymentItemsAsync(int batchId, int companyId, CancellationToken ct = default)
    {

        var list = await _dbContext.PaymentSchedulingItems
            .Where(i => i.CompanyId == companyId && i.BatchId == batchId && !i.IsDeleted)
            .OrderBy(i => i.Id)
            .ToListAsync(ct);

        return list.Select(MapToDto).ToList();
    }

    public async Task<PaymentSchedulingItemDto> AddPaymentItemAsync(AddPaymentSchedulingItemRequest request, int companyId, CancellationToken ct = default)
    {
        await _itemValidator.ValidateAndThrowAsync(request, ct);

        var policy = _policyProvider.GetPolicy<IProcurementPaymentPolicy>(companyId);
        if (!policy.CanSchedulePayment(request.ScheduledAmountMxn, request.RemainingBalanceMxn, hasGoodsReceipt: true))
        {
            throw new ValidationException("El importe a programar excede el saldo pendiente o no cumple la política de recepción de la empresa.");
        }

        var commissionAmount = request.CommissionPercentage > 0
            ? request.ScheduledAmountMxn * (request.CommissionPercentage / 100m)
            : 0m;

        var entity = new PaymentSchedulingItem
        {
            CompanyId = companyId,
            BatchId = request.BatchId,
            SupplierInvoiceId = request.SupplierInvoiceId,
            SupplierInvoiceFolio = request.SupplierInvoiceFolio,
            SupplierId = request.SupplierId,
            SupplierName = request.SupplierName,
            ScheduledAmountMxn = request.ScheduledAmountMxn,
            RemainingBalanceMxn = Math.Max(0, request.RemainingBalanceMxn - request.ScheduledAmountMxn),
            CommissionPercentage = request.CommissionPercentage,
            CommissionAmountMxn = commissionAmount,
            PaymentMethodCode = request.PaymentMethodCode,
            PaymentStatus = "PROGRAMADO",
            CreatedBy = "TESORERIA"
        };

        _dbContext.PaymentSchedulingItems.Add(entity);

        var batch = await _dbContext.PaymentSchedulingBatches
            .FirstOrDefaultAsync(b => b.Id == request.BatchId && b.CompanyId == companyId, ct);

        if (batch != null)
        {
            batch.TotalBatchAmountMxn += request.ScheduledAmountMxn;
            batch.TotalItemsCount += 1;
        }

        await _dbContext.SaveChangesAsync(ct);

        return MapToDto(entity);
    }

    public async Task<IReadOnlyList<MassivePaymentDisbursementDto>> GetDisbursementsAsync(int companyId, CancellationToken ct = default)
    {

        var list = await _dbContext.MassivePaymentDisbursements
            .Where(d => d.CompanyId == companyId && !d.IsDeleted)
            .OrderByDescending(d => d.Id)
            .ToListAsync(ct);

        return list.Select(MapToDto).ToList();
    }

    public async Task<MassivePaymentDisbursementDto> ExecuteDisbursementAsync(ExecuteMassivePaymentDisbursementRequest request, int companyId, CancellationToken ct = default)
    {
        await _disbursementValidator.ValidateAndThrowAsync(request, ct);

        var policy = _policyProvider.GetPolicy<IProcurementPaymentPolicy>(companyId);
        if (!policy.ValidatePaymentDisbursement(request.TotalDisbursedMxn, request.AccountingVoucherId.HasValue))
        {
            throw new ValidationException("La dispersión masiva requiere validación contable obligatoria según las políticas corporativas.");
        }

        var entity = new MassivePaymentDisbursement
        {
            CompanyId = companyId,
            DisbursementFolio = request.DisbursementFolio,
            BatchId = request.BatchId,
            AccountingVoucherId = request.AccountingVoucherId,
            BankingReference = request.BankingReference,
            TotalDisbursedMxn = request.TotalDisbursedMxn,
            DisbursementDateUtc = DateTime.UtcNow,
            ExecutedBy = request.ExecutedBy,
            BankConfirmationSlip = request.BankConfirmationSlip,
            ExecutionNotes = request.ExecutionNotes,
            CreatedBy = request.ExecutedBy
        };

        _dbContext.MassivePaymentDisbursements.Add(entity);

        var batch = await _dbContext.PaymentSchedulingBatches
            .FirstOrDefaultAsync(b => b.Id == request.BatchId && b.CompanyId == companyId, ct);

        if (batch != null)
        {
            batch.BatchStatus = "DISPERSADO";
        }

        var items = await _dbContext.PaymentSchedulingItems
            .Where(i => i.BatchId == request.BatchId && i.CompanyId == companyId)
            .ToListAsync(ct);

        foreach (var item in items)
        {
            item.PaymentStatus = "PAGADO";
        }

        await _dbContext.SaveChangesAsync(ct);

        return MapToDto(entity);
    }

    public async Task<IReadOnlyList<WarehousePurchaseRequisitionDto>> GetRequisitionsAsync(int companyId, CancellationToken ct = default)
    {

        var list = await _dbContext.WarehousePurchaseRequisitions
            .Where(r => r.CompanyId == companyId && !r.IsDeleted)
            .OrderByDescending(r => r.Id)
            .ToListAsync(ct);

        return list.Select(MapToDto).ToList();
    }

    public async Task<WarehousePurchaseRequisitionDto> CreateRequisitionAsync(CreateWarehousePurchaseRequisitionRequest request, int companyId, CancellationToken ct = default)
    {
        await _requisitionValidator.ValidateAndThrowAsync(request, ct);

        var entity = new WarehousePurchaseRequisition
        {
            CompanyId = companyId,
            RequisitionFolio = request.RequisitionFolio,
            DepartmentCode = request.DepartmentCode,
            RequestedBy = request.RequestedBy,
            RequiredDateUtc = request.RequiredDateUtc,
            EstimatedCostMxn = request.EstimatedCostMxn,
            Status = "PENDIENTE",
            Justification = request.Justification,
            CreatedBy = request.RequestedBy
        };

        _dbContext.WarehousePurchaseRequisitions.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return MapToDto(entity);
    }

    public async Task<IReadOnlyList<GoodsReceiptConfirmationDto>> GetReceiptsAsync(int companyId, CancellationToken ct = default)
    {

        var list = await _dbContext.GoodsReceiptConfirmations
            .Where(r => r.CompanyId == companyId && !r.IsDeleted)
            .OrderByDescending(r => r.Id)
            .ToListAsync(ct);

        return list.Select(MapToDto).ToList();
    }

    public async Task<GoodsReceiptConfirmationDto> CreateReceiptAsync(CreateGoodsReceiptConfirmationRequest request, int companyId, CancellationToken ct = default)
    {
        await _receiptValidator.ValidateAndThrowAsync(request, ct);

        var entity = new GoodsReceiptConfirmation
        {
            CompanyId = companyId,
            ReceiptFolio = request.ReceiptFolio,
            PurchaseOrderId = request.PurchaseOrderId,
            PurchaseOrderFolio = request.PurchaseOrderFolio,
            WarehouseId = request.WarehouseId,
            WarehouseName = request.WarehouseName,
            ReceiverName = request.ReceiverName,
            ReceiptDateUtc = DateTime.UtcNow,
            HasDiscrepancy = request.HasDiscrepancy,
            DiscrepancyNotes = request.DiscrepancyNotes,
            IsLiberated = !request.HasDiscrepancy,
            LiberationDateUtc = request.HasDiscrepancy ? null : DateTime.UtcNow,
            CreatedBy = request.ReceiverName
        };

        _dbContext.GoodsReceiptConfirmations.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return MapToDto(entity);
    }

    public async Task<GoodsReceiptConfirmationDto> LiberateReceiptAsync(int receiptId, int companyId, string user, CancellationToken ct = default)
    {
        var entity = await _dbContext.GoodsReceiptConfirmations
            .FirstOrDefaultAsync(r => r.Id == receiptId && r.CompanyId == companyId && !r.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Confirmación de recepción {receiptId} no encontrada.");

        entity.HasDiscrepancy = false;
        entity.IsLiberated = true;
        entity.LiberationDateUtc ??= DateTime.UtcNow;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "TESORERIA" : user;

        await _dbContext.SaveChangesAsync(ct);
        return MapToDto(entity);
    }
}
