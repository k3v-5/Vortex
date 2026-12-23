// —————————————————————————————————————————————————————————————————————————————
// <copyright file="SubLotD01135LegacyValidators.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators
{
    // =========================================================================
    // L692: brwCalendarioDiasFestivos.aspx
    // =========================================================================

    public class HolidayCalendarFilterRequestValidator : AbstractValidator<HolidayCalendarFilterRequest>
    {
        public HolidayCalendarFilterRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a 0.");
            RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100).WithMessage("El año fiscal debe ser válido (2000-2100).");
            When(x => x.FiscalMonth.HasValue, () =>
            {
                RuleFor(x => x.FiscalMonth!.Value).InclusiveBetween(1, 12).WithMessage("El mes fiscal debe estar entre 1 y 12.");
            });
        }
    }

    public class SaveHolidayCalendarDayRequestValidator : AbstractValidator<SaveHolidayCalendarDayRequest>
    {
        public SaveHolidayCalendarDayRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a 0.");
            RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100).WithMessage("El año fiscal debe ser válido.");
            RuleFor(x => x.FiscalMonth).InclusiveBetween(1, 12).WithMessage("El mes fiscal debe estar entre 1 y 12.");
            RuleFor(x => x.DayNumber).InclusiveBetween(1, 31).WithMessage("El número de día debe estar entre 1 y 31.");
            RuleFor(x => x.HolidayName).NotEmpty().MaximumLength(150).WithMessage("El nombre de la festividad es requerido.");
            RuleFor(x => x.OvertimePremiumMultiplier).GreaterThanOrEqualTo(1.0m).WithMessage("El multiplicador de prima debe ser al menos 1.0.");
        }
    }

    // =========================================================================
    // L693: brwCambioImpuestosOperador.aspx
    // =========================================================================

    public class OperatorTaxAdjustmentFilterRequestValidator : AbstractValidator<OperatorTaxAdjustmentFilterRequest>
    {
        public OperatorTaxAdjustmentFilterRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a 0.");
        }
    }

    public class AuthorizeOperatorTaxAdjustmentRequestValidator : AbstractValidator<AuthorizeOperatorTaxAdjustmentRequest>
    {
        public AuthorizeOperatorTaxAdjustmentRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a 0.");
            RuleFor(x => x.OperatorId).GreaterThan(0).WithMessage("El ID del operador debe ser mayor a 0.");
            RuleFor(x => x.OperatorCode).NotEmpty().MaximumLength(50).WithMessage("El código del operador es requerido.");
            RuleFor(x => x.OperatorFullName).NotEmpty().MaximumLength(200).WithMessage("El nombre completo del operador es requerido.");
            RuleFor(x => x.CurrentIsrRetentionRate).GreaterThanOrEqualTo(0m).WithMessage("La tasa ISR actual no puede ser negativa.");
            RuleFor(x => x.RequestedIsrRetentionRate).GreaterThanOrEqualTo(0m).WithMessage("La tasa ISR solicitada no puede ser negativa.");
        }
    }

    public class RemoveOperatorTaxAdjustmentRequestValidator : AbstractValidator<RemoveOperatorTaxAdjustmentRequest>
    {
        public RemoveOperatorTaxAdjustmentRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a 0.");
            RuleFor(x => x.RecordId).GreaterThan(0).WithMessage("El ID de registro debe ser mayor a 0.");
            RuleFor(x => x.RemovalReason).NotEmpty().MaximumLength(300).WithMessage("El motivo de eliminación es requerido.");
        }
    }

    // =========================================================================
    // L694: brwCancelaCFDIEstatusSAT.aspx
    // =========================================================================

    public class SatCfdiCancellationFilterRequestValidator : AbstractValidator<SatCfdiCancellationFilterRequest>
    {
        public SatCfdiCancellationFilterRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a 0.");
        }
    }

    public class SyncSatCfdiStatusRequestValidator : AbstractValidator<SyncSatCfdiStatusRequest>
    {
        public SyncSatCfdiStatusRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a 0.");
            RuleFor(x => x.InvoiceId).GreaterThan(0).WithMessage("El ID de factura debe ser mayor a 0.");
            RuleFor(x => x.InvoiceFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de factura es requerido.");
            RuleFor(x => x.FiscalUuid).NotEmpty().MaximumLength(100).WithMessage("El UUID fiscal es requerido.");
            RuleFor(x => x.ReceptorRfc).NotEmpty().MaximumLength(20).WithMessage("El RFC receptor es requerido.");
            RuleFor(x => x.InvoiceTotalAmount).GreaterThanOrEqualTo(0m).WithMessage("El importe total de la factura no puede ser negativo.");
            RuleFor(x => x.CancellationMotiveCode).NotEmpty().MaximumLength(10).WithMessage("El motivo de cancelación SAT es requerido.");
            RuleFor(x => x.SatCancellationStatus).NotEmpty().MaximumLength(50).WithMessage("El estatus SAT es requerido.");
            RuleFor(x => x.SatAcceptanceStatus).NotEmpty().MaximumLength(50).WithMessage("El estatus de aceptación SAT es requerido.");
        }
    }

    public class ReactivateSatCfdiInvoiceRequestValidator : AbstractValidator<ReactivateSatCfdiInvoiceRequest>
    {
        public ReactivateSatCfdiInvoiceRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a 0.");
            RuleFor(x => x.InvoiceId).GreaterThan(0).WithMessage("El ID de factura debe ser mayor a 0.");
            RuleFor(x => x.JustificationNotes).NotEmpty().MaximumLength(500).WithMessage("La justificación de reactivación es requerida.");
        }
    }

    // =========================================================================
    // L695: brwCancelacionAnticiposProveedor.aspx
    // =========================================================================

    public class VendorAdvanceCancellationFilterRequestValidator : AbstractValidator<VendorAdvanceCancellationFilterRequest>
    {
        public VendorAdvanceCancellationFilterRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a 0.");
        }
    }

    public class CancelVendorAdvanceRequestValidator : AbstractValidator<CancelVendorAdvanceRequest>
    {
        public CancelVendorAdvanceRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a 0.");
            RuleFor(x => x.AdvanceId).GreaterThan(0).WithMessage("El ID de anticipo debe ser mayor a 0.");
            RuleFor(x => x.AdvanceFolio).NotEmpty().MaximumLength(50).WithMessage("El folio del anticipo es requerido.");
            RuleFor(x => x.VendorId).GreaterThan(0).WithMessage("El ID de proveedor debe ser mayor a 0.");
            RuleFor(x => x.VendorName).NotEmpty().MaximumLength(200).WithMessage("El nombre de proveedor es requerido.");
            RuleFor(x => x.AccountingAccountId).GreaterThan(0).WithMessage("La cuenta contable debe ser válida.");
            RuleFor(x => x.AdvanceOriginalAmount).GreaterThan(0m).WithMessage("El importe original del anticipo debe ser mayor a 0.");
            RuleFor(x => x.AdvanceCancelledAmount).GreaterThan(0m).WithMessage("El importe a cancelar debe ser mayor a 0.");
            RuleFor(x => x.CancellationReason).NotEmpty().MaximumLength(300).WithMessage("El motivo de cancelación es requerido.");
        }
    }

    public class UncancelVendorAdvanceRequestValidator : AbstractValidator<UncancelVendorAdvanceRequest>
    {
        public UncancelVendorAdvanceRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a 0.");
            RuleFor(x => x.AdvanceCancellationRecordId).GreaterThan(0).WithMessage("El ID del registro de cancelación debe ser mayor a 0.");
            RuleFor(x => x.UncancelReason).NotEmpty().MaximumLength(300).WithMessage("El motivo de des-cancelación es requerido.");
        }
    }

    // =========================================================================
    // L696: brwCancelacionAnticiposProveedor_v2.aspx
    // =========================================================================

    public class VendorAdvanceBalanceAdjustmentFilterRequestValidator : AbstractValidator<VendorAdvanceBalanceAdjustmentFilterRequest>
    {
        public VendorAdvanceBalanceAdjustmentFilterRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a 0.");
        }
    }

    public class AdjustVendorAdvanceBalanceRequestValidator : AbstractValidator<AdjustVendorAdvanceBalanceRequest>
    {
        public AdjustVendorAdvanceBalanceRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a 0.");
            RuleFor(x => x.AdvanceId).GreaterThan(0).WithMessage("El ID del anticipo debe ser mayor a 0.");
            RuleFor(x => x.AdvanceFolio).NotEmpty().MaximumLength(50).WithMessage("El folio del anticipo es requerido.");
            RuleFor(x => x.VendorId).GreaterThan(0).WithMessage("El ID del proveedor debe ser mayor a 0.");
            RuleFor(x => x.VendorName).NotEmpty().MaximumLength(200).WithMessage("El nombre del proveedor es requerido.");
            RuleFor(x => x.OriginalBalanceAmount).GreaterThanOrEqualTo(0m).WithMessage("El saldo original no puede ser negativo.");
            RuleFor(x => x.AdjustedBalanceAmount).GreaterThanOrEqualTo(0m).WithMessage("El saldo ajustado no puede ser negativo.");
            RuleFor(x => x.ReleasedAmount).GreaterThanOrEqualTo(0m).WithMessage("El importe liberado no puede ser negativo.");
            RuleFor(x => x.JustificationNotes).NotEmpty().MaximumLength(500).WithMessage("Las notas de justificación son requeridas.");
        }
    }

    // =========================================================================
    // L697: brwCancelacionCFDI.aspx
    // =========================================================================

    public class InvoiceCancellationWorkflowFilterRequestValidator : AbstractValidator<InvoiceCancellationWorkflowFilterRequest>
    {
        public InvoiceCancellationWorkflowFilterRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a 0.");
        }
    }

    public class ProcessInvoiceCancellationWorkflowRequestValidator : AbstractValidator<ProcessInvoiceCancellationWorkflowRequest>
    {
        public ProcessInvoiceCancellationWorkflowRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a 0.");
            RuleFor(x => x.InvoiceId).GreaterThan(0).WithMessage("El ID de factura debe ser mayor a 0.");
            RuleFor(x => x.InvoiceFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de factura es requerido.");
            RuleFor(x => x.FiscalUuid).NotEmpty().MaximumLength(100).WithMessage("El UUID fiscal es requerido.");
            RuleFor(x => x.CancellationReasonCode).NotEmpty().MaximumLength(10).WithMessage("El motivo de cancelación SAT es requerido.");
            RuleFor(x => x.OriginalInvoiceAmount).GreaterThan(0m).WithMessage("El importe original de la factura debe ser mayor a 0.");
            RuleFor(x => x.RecalculatedTripAmount).GreaterThanOrEqualTo(0m).WithMessage("El importe recalculado de viaje no puede ser negativo.");
        }
    }

    public class RelinkOrderToReplacementInvoiceRequestValidator : AbstractValidator<RelinkOrderToReplacementInvoiceRequest>
    {
        public RelinkOrderToReplacementInvoiceRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a 0.");
            RuleFor(x => x.WorkflowRecordId).GreaterThan(0).WithMessage("El ID del flujo de cancelación debe ser mayor a 0.");
            RuleFor(x => x.ReplacementInvoiceFolio).NotEmpty().MaximumLength(50).WithMessage("El folio sustituto es requerido.");
            RuleFor(x => x.ReplacementFiscalUuid).NotEmpty().MaximumLength(100).WithMessage("El UUID sustituto es requerido.");
        }
    }
}
