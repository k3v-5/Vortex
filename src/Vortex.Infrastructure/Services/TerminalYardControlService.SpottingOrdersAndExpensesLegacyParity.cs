using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

/// <summary>
/// Paridad 1:1 para pedidos y gastos ligados al seguimiento de movimientos de patio
/// (<c>stp_SeguimientoMovimientoPatioPedido_insert_v1</c>, <c>stp_SeguiemientoPatioPedidos_delete_v1</c>,
/// <c>stp_SeguimientoMovimientoPatioGastos_insert_v1</c>, <c>stp_SeguiemientoPatioGastos_delete_v1</c>).
/// </summary>
public partial class TerminalYardControlService
{
    public async Task<Result<(string Message, TerminalYardMovementOrderLinkDto Data)>> AddYardMovementOrderLegacyAsync(
        int companyId,
        AddYardMovementOrderLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<(string, TerminalYardMovementOrderLinkDto)>.Failure("Empresa requerida.");
        if (request.OrderId <= 0)
            return Result<(string, TerminalYardMovementOrderLinkDto)>.Failure("¡Selecciona un pedido primero!");

        var movement = await _context.TerminalYardSpottingMovements
            .FirstOrDefaultAsync(m => m.Id == request.SpottingMovementId && m.CompanyId == companyId && !m.IsDeleted, ct);
        if (movement is null)
            return Result<(string, TerminalYardMovementOrderLinkDto)>.Failure($"Movimiento de patio #{request.SpottingMovementId} no encontrado.");

        var alreadyActiveElsewhere = await _context.TerminalYardMovementOrderLinks
            .AsNoTracking()
            .AnyAsync(o =>
                o.CompanyId == companyId &&
                o.OrderId == request.OrderId &&
                !o.IsDeleted &&
                o.Status == "ACTIVO", ct);

        if (alreadyActiveElsewhere)
            return Result<(string, TerminalYardMovementOrderLinkDto)>.Failure("¡El pedido ya esta en un movimiento de patio!");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        var link = new TerminalYardMovementOrderLink
        {
            CompanyId = companyId,
            SpottingMovementId = movement.Id,
            OrderId = request.OrderId,
            OrderFolio = string.IsNullOrWhiteSpace(request.OrderFolio) ? $"PED-{request.OrderId}" : request.OrderFolio.Trim().ToUpperInvariant(),
            ContainerNumber = request.ContainerNumber?.Trim().ToUpperInvariant() ?? string.Empty,
            Status = "ACTIVO",
            CreatedAtUtc = now,
            CreatedBy = normalizedUser
        };

        _context.TerminalYardMovementOrderLinks.Add(link);
        if (string.IsNullOrWhiteSpace(movement.DispatchOrderFolio))
        {
            movement.DispatchOrderFolio = link.OrderFolio;
            movement.UpdatedAtUtc = now;
            movement.UpdatedBy = normalizedUser;
        }

        await _context.SaveChangesAsync(ct);

        var dto = new TerminalYardMovementOrderLinkDto(
            link.Id, link.SpottingMovementId, link.OrderId, link.OrderFolio, link.ContainerNumber, link.Status);

        return Result<(string, TerminalYardMovementOrderLinkDto)>.Success(("¡Pedido guardado correctamente!", dto));
    }

    public async Task<Result<string>> DeleteYardMovementOrderLegacyAsync(
        int companyId,
        int orderLinkId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var link = await _context.TerminalYardMovementOrderLinks
            .FirstOrDefaultAsync(o => o.Id == orderLinkId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (link is null)
            return Result<string>.Failure($"Asociacion de pedido #{orderLinkId} no encontrada.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        link.Status = "ELIMINADO";
        link.IsDeleted = true;
        link.DeletedAtUtc = now;
        link.DeletedBy = normalizedUser;
        link.UpdatedAtUtc = now;
        link.UpdatedBy = normalizedUser;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("¡El pedido fue eliminado del movimiento!");
    }

    public async Task<Result<(string Message, TerminalYardMovementExpenseItemLegacyDto Data)>> AddYardMovementExpenseLegacyAsync(
        int companyId,
        AddYardMovementExpenseLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<(string, TerminalYardMovementExpenseItemLegacyDto)>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.ExpenseType))
            return Result<(string, TerminalYardMovementExpenseItemLegacyDto)>.Failure("Tipo de gasto requerido.");
        if (request.Amount <= 0m)
            return Result<(string, TerminalYardMovementExpenseItemLegacyDto)>.Failure("El importe del gasto debe ser mayor a cero.");

        var movement = await _context.TerminalYardSpottingMovements
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == request.SpottingMovementId && m.CompanyId == companyId && !m.IsDeleted, ct);
        if (movement is null)
            return Result<(string, TerminalYardMovementExpenseItemLegacyDto)>.Failure($"Movimiento de patio #{request.SpottingMovementId} no encontrado.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        var expense = new TerminalYardOperationExpense
        {
            CompanyId = companyId,
            YardSpottingMovementId = movement.Id,
            ExpenseType = request.ExpenseType.Trim(),
            Amount = Math.Round(request.Amount, 2, MidpointRounding.AwayFromZero),
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant(),
            AuthorizedBy = string.IsNullOrWhiteSpace(request.AuthorizedBy) ? normalizedUser : request.AuthorizedBy.Trim(),
            ReceiptOrTicketNumber = request.ReceiptOrTicketNumber?.Trim(),
            ExpenseDescription = request.ExpenseDescription?.Trim(),
            IsReimbursed = false,
            CreatedAtUtc = now,
            CreatedBy = normalizedUser
        };

        _context.TerminalYardOperationExpenses.Add(expense);
        await _context.SaveChangesAsync(ct);

        var dto = new TerminalYardMovementExpenseItemLegacyDto(
            expense.Id,
            expense.YardSpottingMovementId,
            expense.ExpenseType,
            expense.Amount,
            expense.Currency,
            expense.AuthorizedBy,
            expense.ReceiptOrTicketNumber,
            expense.ExpenseDescription,
            expense.CreatedAtUtc);

        return Result<(string, TerminalYardMovementExpenseItemLegacyDto)>.Success(("¡Gasto guardado correctamente!", dto));
    }

    public async Task<Result<string>> DeleteYardMovementExpenseLegacyAsync(
        int companyId,
        int expenseId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var expense = await _context.TerminalYardOperationExpenses
            .FirstOrDefaultAsync(x => x.Id == expenseId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (expense is null)
            return Result<string>.Failure($"Gasto de movimiento #{expenseId} no encontrado.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        expense.IsDeleted = true;
        expense.DeletedAtUtc = now;
        expense.DeletedBy = normalizedUser;
        expense.UpdatedAtUtc = now;
        expense.UpdatedBy = normalizedUser;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("¡El gasto fue eliminado!");
    }
}
