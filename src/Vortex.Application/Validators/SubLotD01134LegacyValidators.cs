// —————————————————————————————————————————————————————————————————————————————
// <copyright file="SubLotD01134LegacyValidators.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators
{
    public class TripMasterLogFilterRequestValidator : AbstractValidator<TripMasterLogFilterRequest>
    {
        public TripMasterLogFilterRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0);
        }
    }

    public class SaveTripMasterLogOperationalSummaryRequestValidator : AbstractValidator<SaveTripMasterLogOperationalSummaryRequest>
    {
        public SaveTripMasterLogOperationalSummaryRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0);
            RuleFor(x => x.TripId).GreaterThan(0);
            RuleFor(x => x.TripFolio).NotEmpty().MaximumLength(50);
            RuleFor(x => x.EmptyDistanceKm).GreaterThanOrEqualTo(0m);
            RuleFor(x => x.LoadedDistanceKm).GreaterThanOrEqualTo(0m);
            RuleFor(x => x.TotalTollCost).GreaterThanOrEqualTo(0m);
        }
    }

    public class TripMasterPreLogFilterRequestValidator : AbstractValidator<TripMasterPreLogFilterRequest>
    {
        public TripMasterPreLogFilterRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0);
        }
    }

    public class ConvertPreLogToBitacoraRequestValidator : AbstractValidator<ConvertPreLogToBitacoraRequest>
    {
        public ConvertPreLogToBitacoraRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0);
            RuleFor(x => x.PreTripId).GreaterThan(0);
            RuleFor(x => x.PreTripFolio).NotEmpty().MaximumLength(50);
            RuleFor(x => x.ConvertedTripId).GreaterThan(0);
            RuleFor(x => x.ConvertedTripFolio).NotEmpty().MaximumLength(50);
            RuleFor(x => x.RecalculatedExpensesAmount).GreaterThanOrEqualTo(0m);
            RuleFor(x => x.RecalculatedAdvancesAmount).GreaterThanOrEqualTo(0m);
        }
    }

    public class CancelPreLogRequestValidator : AbstractValidator<CancelPreLogRequest>
    {
        public CancelPreLogRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0);
            RuleFor(x => x.PreTripId).GreaterThan(0);
            RuleFor(x => x.CancellationReason).NotEmpty().MaximumLength(300);
        }
    }

    public class TripDispatchEquipmentFilterRequestValidator : AbstractValidator<TripDispatchEquipmentFilterRequest>
    {
        public TripDispatchEquipmentFilterRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0);
        }
    }

    public class AssignDispatchEquipmentRequestValidator : AbstractValidator<AssignDispatchEquipmentRequest>
    {
        public AssignDispatchEquipmentRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0);
            RuleFor(x => x.TripId).GreaterThan(0);
            RuleFor(x => x.TripFolio).NotEmpty().MaximumLength(50);
        }
    }

    public class ConfirmDispatchDepartureRequestValidator : AbstractValidator<ConfirmDispatchDepartureRequest>
    {
        public ConfirmDispatchDepartureRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0);
            RuleFor(x => x.TripId).GreaterThan(0);
        }
    }

    public class CancelDispatchDepartureRequestValidator : AbstractValidator<CancelDispatchDepartureRequest>
    {
        public CancelDispatchDepartureRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0);
            RuleFor(x => x.TripId).GreaterThan(0);
            RuleFor(x => x.Reason).NotEmpty().MaximumLength(300);
        }
    }

    public class TripDispatchStampingFilterRequestValidator : AbstractValidator<TripDispatchStampingFilterRequest>
    {
        public TripDispatchStampingFilterRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0);
        }
    }

    public class UpdateStampingNotificationStatusRequestValidator : AbstractValidator<UpdateStampingNotificationStatusRequest>
    {
        public UpdateStampingNotificationStatusRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0);
            RuleFor(x => x.TripId).GreaterThan(0);
            RuleFor(x => x.TripFolio).NotEmpty().MaximumLength(50);
            RuleFor(x => x.StampingStatus).NotEmpty().MaximumLength(50);
        }
    }

    public class SendDistributionEmailNotificationRequestValidator : AbstractValidator<SendDistributionEmailNotificationRequest>
    {
        public SendDistributionEmailNotificationRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0);
            RuleFor(x => x.TripId).GreaterThan(0);
            RuleFor(x => x.DistributionCenterEmail).NotEmpty().EmailAddress().MaximumLength(200);
            RuleFor(x => x.DistributionCenterName).NotEmpty().MaximumLength(150);
        }
    }

    public class TripDistanceOdometerFilterRequestValidator : AbstractValidator<TripDistanceOdometerFilterRequest>
    {
        public TripDistanceOdometerFilterRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0);
        }
    }

    public class RecordTripOdometerAuditRequestValidator : AbstractValidator<RecordTripOdometerAuditRequest>
    {
        public RecordTripOdometerAuditRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0);
            RuleFor(x => x.TripId).GreaterThan(0);
            RuleFor(x => x.TripFolio).NotEmpty().MaximumLength(50);
            RuleFor(x => x.UnitNumber).NotEmpty().MaximumLength(50);
            RuleFor(x => x.InitialHubOdometerKm).GreaterThanOrEqualTo(0m);
            RuleFor(x => x.FinalHubOdometerKm).GreaterThanOrEqualTo(x => x.InitialHubOdometerKm);
            RuleFor(x => x.GpsDistanceKm).GreaterThanOrEqualTo(0m);
            RuleFor(x => x.EcmDistanceKm).GreaterThanOrEqualTo(0m);
            RuleFor(x => x.ToleranceThresholdKm).GreaterThan(0m);
        }
    }

    public class ReconcileTripOdometerAuditRequestValidator : AbstractValidator<ReconcileTripOdometerAuditRequest>
    {
        public ReconcileTripOdometerAuditRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0);
            RuleFor(x => x.AuditRecordId).GreaterThan(0);
            RuleFor(x => x.AuditStatus).NotEmpty().MaximumLength(50);
        }
    }

    public class OperatorAnnualImssFilterRequestValidator : AbstractValidator<OperatorAnnualImssFilterRequest>
    {
        public OperatorAnnualImssFilterRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0);
        }
    }

    public class CalculateOperatorAnnualImssDeductionRequestValidator : AbstractValidator<CalculateOperatorAnnualImssDeductionRequest>
    {
        public CalculateOperatorAnnualImssDeductionRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0);
            RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100);
            RuleFor(x => x.EmployeeId).GreaterThan(0);
            RuleFor(x => x.EmployeeCode).NotEmpty().MaximumLength(50);
            RuleFor(x => x.EmployeeName).NotEmpty().MaximumLength(150);
            RuleFor(x => x.DailyIntegratedSalary).GreaterThan(0m);
            RuleFor(x => x.TotalAnnualGrossWages).GreaterThanOrEqualTo(0m);
            RuleFor(x => x.ImssEmployeeRetainedAmount).GreaterThanOrEqualTo(0m);
        }
    }

    public class ApplyOperatorAnnualImssSettlementRequestValidator : AbstractValidator<ApplyOperatorAnnualImssSettlementRequest>
    {
        public ApplyOperatorAnnualImssSettlementRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0);
            RuleFor(x => x.RecordId).GreaterThan(0);
            RuleFor(x => x.SettlementStatus).NotEmpty().MaximumLength(50);
        }
    }
}
