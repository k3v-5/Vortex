using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record SaveCustomerBankDepositLegacyRequest(
    int? Id,
    int CompanyId,
    int BeneficiarioId,
    string? ClienteNombre,
    int BancoCuentaId,
    string? CuentaBancaria,
    string? ClabeInterbancaria,
    string? TipoDeposito,
    decimal TipoCambio,
    decimal ImporteTotal,
    DateTime? FechaDeposito,
    string? Referencia,
    string? Observaciones,
    decimal Comision,
    decimal Compensacion,
    decimal Factoraje,
    decimal AnticipoCliente,
    bool EsAnticipo,
    string? Moneda,
    decimal ComisionBancaria,
    string? User
);

public record CustomerBankDepositLegacyResultDto(
    int Id,
    string Folio,
    int CompanyId,
    decimal ImporteTotal,
    decimal SaldoDisponible,
    string Message
);

public record SaveAdditionalViaticoDepositLegacyRequest(
    int? Id,
    int CompanyId,
    int TripAssignmentId,
    DateTime? RequestDate,
    decimal RequestedAmount,
    string? ContingencyReason,
    string? Justification,
    string? User
);

public record AdditionalViaticoDepositLegacyResultDto(
    int Id,
    string Folio,
    int CompanyId,
    int TripAssignmentId,
    decimal RequestedAmount,
    string Message
);
