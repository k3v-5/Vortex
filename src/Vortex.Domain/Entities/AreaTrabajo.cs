using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class AreaTrabajo : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public string Nombre { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public int Orden { get; private set; }
    public string Estatus { get; private set; } = "ACTIVO";
    public bool EsParaVentas { get; private set; }
    public int IdEmpresa { get; private set; }

    public int CompanyId => IdEmpresa;
    public string Status => Estatus;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    private AreaTrabajo() { }

    public AreaTrabajo(int id, string nombre, string? descripcion, int orden, string estatus, bool esParaVentas, int idEmpresa, string user)
    {
        Id = id;
        Update(nombre, descripcion, orden, estatus, esParaVentas, user);
        IdEmpresa = idEmpresa;
        CreatedBy = user;
    }

    public void Update(string nombre, string? descripcion, int orden, string estatus, bool esParaVentas, string user)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del área de trabajo no puede ser nulo ni vacío.", nameof(nombre));

        Nombre = nombre.Trim();
        Descripcion = descripcion?.Trim();
        Orden = Math.Max(0, orden);
        Estatus = string.IsNullOrWhiteSpace(estatus) ? "ACTIVO" : estatus.Trim().ToUpperInvariant();
        EsParaVentas = esParaVentas;
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = user;
    }
}
