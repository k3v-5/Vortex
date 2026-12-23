using System;
using System.Collections.Generic;
using FluentValidation;

namespace Vortex.Application.Dtos;

public record TollBoothMasterDto(
    int Id,
    int CompanyId,
    string BoothCode,
    string Name,
    string Concessionaire,
    string HighwaySection,
    string State,
    string Municipality,
    decimal? Latitude,
    decimal? Longitude,
    decimal Rate2Axles,
    decimal Rate3Axles,
    decimal Rate4Axles,
    decimal Rate5Axles,
    decimal Rate6Axles,
    decimal Rate7Axles,
    decimal Rate8Axles,
    decimal Rate9Axles,
    string IaveCode,
    bool RequiresCfdi,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record CreateTollBoothMasterDto(
    string BoothCode,
    string Name,
    string Concessionaire,
    string HighwaySection,
    string State,
    string Municipality,
    decimal? Latitude,
    decimal? Longitude,
    decimal Rate2Axles,
    decimal Rate3Axles,
    decimal Rate4Axles,
    decimal Rate5Axles,
    decimal Rate6Axles,
    decimal Rate7Axles,
    decimal Rate8Axles,
    decimal Rate9Axles,
    string IaveCode,
    bool RequiresCfdi
);

public record UpdateTollBoothMasterDto(
    string Name,
    string Concessionaire,
    string HighwaySection,
    string State,
    string Municipality,
    decimal? Latitude,
    decimal? Longitude,
    decimal Rate2Axles,
    decimal Rate3Axles,
    decimal Rate4Axles,
    decimal Rate5Axles,
    decimal Rate6Axles,
    decimal Rate7Axles,
    decimal Rate8Axles,
    decimal Rate9Axles,
    string IaveCode,
    bool RequiresCfdi,
    string Status
);

public record IaveTagTransactionDto(
    int Id,
    int CompanyId,
    string TagNumber,
    string VehicleUnitNumber,
    int? TripAssignmentId,
    int? TollBoothMasterId,
    string TollBoothName,
    string LaneNumber,
    DateTime CrossingDateTimeUtc,
    decimal DebitedAmount,
    int AxlesDetected,
    string TagProvider,
    string ReconciliationStatus,
    decimal? InvoicedAmount,
    string? InvoiceNumber,
    string? CfdiUuid,
    string? SecurityDigest,
    string? OperatorName,
    bool IsAuthorized,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? AuthorizationNotes
);

public record ImportIaveTagTransactionDto(
    string TagNumber,
    string VehicleUnitNumber,
    int? TripAssignmentId,
    int? TollBoothMasterId,
    string TollBoothName,
    string LaneNumber,
    DateTime CrossingDateTimeUtc,
    decimal DebitedAmount,
    int AxlesDetected,
    string TagProvider,
    string? OperatorName
);

public record AuthorizeTollTransactionDto(
    bool IsAuthorized,
    string? AuthorizationNotes
);

public record TollConcessionCfdiReconciliationDto(
    int Id,
    int CompanyId,
    int IaveTagTransactionId,
    int? TollBoothMasterId,
    string ConcessionaireRfc,
    string ConcessionaireName,
    string CfdiUuid,
    string InvoiceSeriesFolio,
    DateTime InvoiceDate,
    decimal ExpectedAmount,
    decimal InvoicedAmount,
    decimal DifferenceAmount,
    decimal TaxAmount,
    string ReconciliationStatus,
    int? CxpInvoiceId,
    string? Notes
);

public record ReconcileTollWithCfdiDto(
    int IaveTagTransactionId,
    int? TollBoothMasterId,
    string ConcessionaireRfc,
    string ConcessionaireName,
    string CfdiUuid,
    string InvoiceSeriesFolio,
    DateTime InvoiceDate,
    decimal InvoicedAmount,
    decimal TaxAmount,
    string? Notes
);

public record TollClearanceDisputeDto(
    int Id,
    int CompanyId,
    int IaveTagTransactionId,
    string DisputeFolio,
    string DisputeType,
    decimal ClaimedAmount,
    decimal? RefundedAmount,
    string Status,
    DateTime FilingDateUtc,
    DateTime? ResolutionDateUtc,
    string? ConcessionaireTicketNumber,
    string? ResolutionNotes,
    string? RegisteredBy
);

public record RegisterTollDisputeDto(
    int IaveTagTransactionId,
    string DisputeType,
    decimal ClaimedAmount,
    string? ConcessionaireTicketNumber,
    string? Notes
);

public record ResolveTollDisputeDto(
    string Status, 
    decimal? RefundedAmount,
    string ResolutionNotes
);

public record TollTripLiquidationAssignmentDto(
    int Id,
    int CompanyId,
    int TripAssignmentId,
    int IaveTagTransactionId,
    string AssignmentType,
    decimal AmountApplied,
    bool IsDeductibleInLiquidation,
    string LiquidationStatus,
    string? SettlementNotes
);

public record AssignTollToTripLiquidationDto(
    int TripAssignmentId,
    int IaveTagTransactionId,
    string AssignmentType,
    decimal AmountApplied,
    bool IsDeductibleInLiquidation,
    string? SettlementNotes
);

public record TollBoothDashboardMetricsDto(
    int TotalRegisteredBooths,
    int TotalMonthlyCrossings,
    decimal TotalTollDebitedAmount,
    int PendingReconciliationsCount,
    int AutoReconciledCount,
    int ActiveDisputesCount,
    decimal TotalDisputedAmount,
    int PendingAuthorizationsCount
);

public record TollBoothAuditLogDto(
    int Id,
    int CompanyId,
    string EntityType,
    int EntityId,
    string Action,
    string Details,
    string PerformedBy,
    DateTime PerformedAtUtc,
    string SecurityHash
);

public class CreateTollBoothMasterValidator : AbstractValidator<CreateTollBoothMasterDto>
{
    public CreateTollBoothMasterValidator()
    {
        RuleFor(x => x.BoothCode).NotEmpty().MaximumLength(50).WithMessage("El código de caseta es obligatorio (máx. 50 caracteres).");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150).WithMessage("El nombre de la caseta es obligatorio (máx. 150 caracteres).");
        RuleFor(x => x.Concessionaire).NotEmpty().MaximumLength(100).WithMessage("La concesionaria es obligatoria (máx. 100 caracteres).");
        RuleFor(x => x.HighwaySection).NotEmpty().MaximumLength(200).WithMessage("El tramo carretero es obligatorio.");
        RuleFor(x => x.Rate5Axles).GreaterThanOrEqualTo(0).WithMessage("La tarifa de 5 ejes debe ser mayor o igual a cero.");
        RuleFor(x => x.Rate6Axles).GreaterThanOrEqualTo(0).WithMessage("La tarifa de 6 ejes debe ser mayor o igual a cero.");
    }
}

public class ImportIaveTagTransactionValidator : AbstractValidator<ImportIaveTagTransactionDto>
{
    public ImportIaveTagTransactionValidator()
    {
        RuleFor(x => x.TagNumber).NotEmpty().MaximumLength(50).WithMessage("El número de tag es obligatorio.");
        RuleFor(x => x.VehicleUnitNumber).NotEmpty().MaximumLength(50).WithMessage("La unidad económica es obligatoria.");
        RuleFor(x => x.TollBoothName).NotEmpty().MaximumLength(150).WithMessage("El nombre de la caseta es obligatorio.");
        RuleFor(x => x.DebitedAmount).GreaterThan(0).WithMessage("El importe debitado debe ser mayor a cero.");
        RuleFor(x => x.TagProvider).NotEmpty().MaximumLength(50).WithMessage("El proveedor del tag es obligatorio.");
    }
}

public class AuthorizeTollTransactionValidator : AbstractValidator<AuthorizeTollTransactionDto>
{
    public AuthorizeTollTransactionValidator()
    {
        RuleFor(x => x.AuthorizationNotes).MaximumLength(500).WithMessage("Las notas de autorización no pueden exceder 500 caracteres.");
    }
}

public class ReconcileTollWithCfdiValidator : AbstractValidator<ReconcileTollWithCfdiDto>
{
    public ReconcileTollWithCfdiValidator()
    {
        RuleFor(x => x.IaveTagTransactionId).GreaterThan(0).WithMessage("ID de transacción de tag inválido.");
        RuleFor(x => x.ConcessionaireRfc).NotEmpty().Length(12, 13).WithMessage("RFC de la concesionaria inválido.");
        RuleFor(x => x.CfdiUuid).NotEmpty().Length(36).WithMessage("El UUID SAT debe tener 36 caracteres.");
        RuleFor(x => x.InvoicedAmount).GreaterThan(0).WithMessage("El importe facturado debe ser mayor a cero.");
    }
}

public class RegisterTollDisputeValidator : AbstractValidator<RegisterTollDisputeDto>
{
    public RegisterTollDisputeValidator()
    {
        RuleFor(x => x.IaveTagTransactionId).GreaterThan(0).WithMessage("ID de transacción inválido.");
        RuleFor(x => x.DisputeType).NotEmpty().MaximumLength(50).WithMessage("El tipo de disputa es obligatorio.");
        RuleFor(x => x.ClaimedAmount).GreaterThan(0).WithMessage("El importe reclamado debe ser mayor a cero.");
    }
}

public class AssignTollToTripLiquidationValidator : AbstractValidator<AssignTollToTripLiquidationDto>
{
    public AssignTollToTripLiquidationValidator()
    {
        RuleFor(x => x.TripAssignmentId).GreaterThan(0).WithMessage("ID de bitácora/viaje inválido.");
        RuleFor(x => x.IaveTagTransactionId).GreaterThan(0).WithMessage("ID de transacción de caseta inválido.");
        RuleFor(x => x.AmountApplied).GreaterThan(0).WithMessage("El importe aplicado debe ser mayor a cero.");
    }
}
