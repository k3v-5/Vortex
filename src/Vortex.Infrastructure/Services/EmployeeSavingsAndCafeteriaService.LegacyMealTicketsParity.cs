using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSavingsAndCafeteriaService
{
    public async Task<CafeteriaMealTicketLegacyDto?> GetMealTicketByIdLegacyAsync(
        int id,
        int? companyId = null,
        CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var ticket = await _context.CafeteriaMealTickets
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == targetCompanyId && !t.IsDeleted, cancellationToken);

        if (ticket == null)
            return null;

        return new CafeteriaMealTicketLegacyDto(
            ticket.Id,
            ticket.CompanyId,
            ticket.EmployeeFullName,
            ticket.EmployeeId,
            ticket.IsExternalGuest,
            ticket.ExternalGuestName,
            ticket.TicketToken,
            ticket.QrSecurityToken,
            ticket.Status,
            string.Empty
        );
    }

    public async Task<CafeteriaMealTicketLegacyDto> IssueMealTicketLegacyAsync(
        IssueCafeteriaMealTicketLegacyRequest request,
        int? companyId = null,
        CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var performer = string.IsNullOrWhiteSpace(request.User)
            ? (_tenantContext.CurrentUser ?? "SYSTEM")
            : request.User.Trim();

        var token = $"TKT-{Guid.NewGuid().ToString("N")[..12].ToUpperInvariant()}";
                var qrBase64 = Vortex.Common.Security.AuditDigestHelper.ComputeBase64($"{targetCompanyId}|{token}|{DateTime.UtcNow.Ticks}");

        string? employeeName = request.Trabajador?.Trim();
        if (request.IdTrabajador > 0 && string.IsNullOrWhiteSpace(employeeName))
        {
            var emp = await _context.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == request.IdTrabajador && e.CompanyId == targetCompanyId && !e.IsDeleted, cancellationToken);
            employeeName = emp?.FullName;
        }

        var ticket = new CafeteriaMealTicket
        {
            CompanyId = targetCompanyId,
            TicketFolio = token,
            TicketToken = token,
            QrSecurityToken = qrBase64,
            EmployeeId = request.IdTrabajador > 0 ? request.IdTrabajador : null,
            EmployeeFullName = request.EsExterno ? null : employeeName,
            IsExternalGuest = request.EsExterno,
            ExternalGuestName = request.EsExterno ? request.TrabajadorExterno?.Trim() : null,
            MenuItemName = "COMIDA_GENERAL",
            Quantity = 1,
            Status = "EMITIDO",
            IssueDateUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = performer
        };

        _context.CafeteriaMealTickets.Add(ticket);
        await _context.SaveChangesAsync(cancellationToken);

        return new CafeteriaMealTicketLegacyDto(
            ticket.Id,
            ticket.CompanyId,
            ticket.EmployeeFullName,
            ticket.EmployeeId,
            ticket.IsExternalGuest,
            ticket.ExternalGuestName,
            ticket.TicketToken,
            ticket.QrSecurityToken,
            ticket.Status,
            "Se guardó correctamente"
        );
    }

    public async Task<string> DeleteMealTicketLegacyAsync(
        int id,
        string? user = null,
        int? companyId = null,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return "Ocurrió un error al guardar, contacte a soporte";

        var targetCompanyId = ResolveCompanyId(companyId);
        var performer = string.IsNullOrWhiteSpace(user)
            ? (_tenantContext.CurrentUser ?? "SYSTEM")
            : user.Trim();

        var ticket = await _context.CafeteriaMealTickets
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == targetCompanyId && !t.IsDeleted, cancellationToken);

        if (ticket == null)
            return "Ocurrió un error al guardar, contacte a soporte";

        ticket.IsDeleted = true;
        ticket.Status = "CANCELADO";
        ticket.DeletedAtUtc = DateTime.UtcNow;
        ticket.DeletedBy = performer;

        await _context.SaveChangesAsync(cancellationToken);
        return "Se eliminó correctamente";
    }
}
