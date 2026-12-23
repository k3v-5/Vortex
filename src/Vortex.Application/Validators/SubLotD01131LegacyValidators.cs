// —————————————————————————————————————————————————————————————————————————————
// <copyright file="SubLotD01131LegacyValidators.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators
{
    public class AuthorizeProfitSharingRequestValidator : AbstractValidator<AuthorizeProfitSharingRequestDto>
    {
        public AuthorizeProfitSharingRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
            RuleFor(x => x.PeriodId).GreaterThan(0).WithMessage("El identificador de período debe ser mayor a cero.");
            RuleFor(x => x.AuthorizationType).NotEmpty().WithMessage("El tipo de autorización es obligatorio.");
            RuleFor(x => x.AuthorizerUser).NotEmpty().WithMessage("El usuario autorizador es obligatorio.");
        }
    }

    public class CancelProfitSharingAuthorizationRequestValidator : AbstractValidator<CancelProfitSharingAuthorizationRequestDto>
    {
        public CancelProfitSharingAuthorizationRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
            RuleFor(x => x.PeriodId).GreaterThan(0).WithMessage("El identificador de período debe ser mayor a cero.");
            RuleFor(x => x.AuthorizationType).NotEmpty().WithMessage("El tipo de autorización es obligatorio.");
            RuleFor(x => x.CancelledByUser).NotEmpty().WithMessage("El usuario que cancela es obligatorio.");
        }
    }

    public class AuthorizeOperatorPerDiemBatchRequestValidator : AbstractValidator<AuthorizeOperatorPerDiemBatchRequestDto>
    {
        public AuthorizeOperatorPerDiemBatchRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
            RuleFor(x => x.Items).NotEmpty().WithMessage("La lista de viáticos a autorizar no puede estar vacía.");
            RuleFor(x => x.AuthorizerUser).NotEmpty().WithMessage("El usuario autorizador es obligatorio.");
        }
    }

    public class CancelOperatorPerDiemBatchRequestValidator : AbstractValidator<CancelOperatorPerDiemBatchRequestDto>
    {
        public CancelOperatorPerDiemBatchRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
            RuleFor(x => x.Items).NotEmpty().WithMessage("La lista de viáticos a cancelar no puede estar vacía.");
            RuleFor(x => x.CancelledByUser).NotEmpty().WithMessage("El usuario que cancela es obligatorio.");
        }
    }

    public class RevertOperatorPerDiemToRegisteredRequestValidator : AbstractValidator<RevertOperatorPerDiemToRegisteredRequestDto>
    {
        public RevertOperatorPerDiemToRegisteredRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
            RuleFor(x => x.VoucherFolio).GreaterThan(0).WithMessage("El folio de vale debe ser mayor a cero.");
            RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");
        }
    }

    public class AuthorizeDieselFuelVoucherRequestValidator : AbstractValidator<AuthorizeDieselFuelVoucherRequestDto>
    {
        public AuthorizeDieselFuelVoucherRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
            RuleFor(x => x.VoucherId).GreaterThan(0).WithMessage("El identificador de vale debe ser mayor a cero.");
            RuleFor(x => x.AuthorizerUser).NotEmpty().WithMessage("El usuario autorizador es obligatorio.");
        }
    }

    public class RejectDieselFuelVoucherRequestValidator : AbstractValidator<RejectDieselFuelVoucherRequestDto>
    {
        public RejectDieselFuelVoucherRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
            RuleFor(x => x.VoucherId).GreaterThan(0).WithMessage("El identificador de vale debe ser mayor a cero.");
            RuleFor(x => x.CancelledByUser).NotEmpty().WithMessage("El usuario que rechaza es obligatorio.");
        }
    }

    public class AttachOrderToInvoiceRequestDtoValidator : AbstractValidator<AttachOrderToInvoiceRequestDto>
    {
        public AttachOrderToInvoiceRequestDtoValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
            RuleFor(x => x.InvoiceId).GreaterThan(0).WithMessage("El identificador de factura debe ser mayor a cero.");
            RuleFor(x => x.TransportOrderId).GreaterThan(0).WithMessage("El identificador de pedido debe ser mayor a cero.");
            RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");
        }
    }

    public class DetachOrderFromInvoiceRequestDtoValidator : AbstractValidator<DetachOrderFromInvoiceRequestDto>
    {
        public DetachOrderFromInvoiceRequestDtoValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
            RuleFor(x => x.InvoiceId).GreaterThan(0).WithMessage("El identificador de factura debe ser mayor a cero.");
            RuleFor(x => x.TransportOrderId).GreaterThan(0).WithMessage("El identificador de pedido debe ser mayor a cero.");
            RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");
        }
    }
}
