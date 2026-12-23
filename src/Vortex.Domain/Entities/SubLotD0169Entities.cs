namespace Vortex.Domain.Entities;

public sealed class TireModelCatalogLegacyRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Estatus { get; set; } = "ACTIVO";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public sealed class VehicleModelCatalogLegacyRecord
{
    public int Id { get; set; }
    public int? CompanyId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool StatusReg { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public sealed class HeavyVehicleModelDetailRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int Fabricante { get; set; }
    public int? Marca { get; set; }
    public double? Alto { get; set; }
    public double? Largo { get; set; }
    public double? Peso { get; set; }
    public string? TipoVehiculo { get; set; }
    public double? Coeficiente { get; set; }
    public string? LineaModelo { get; set; }
    public bool StatusReg { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public sealed class VehicleModelOccupationTariffRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int ModelId { get; set; }
    public int ClientId { get; set; }
    public string? ClientName { get; set; }
    public double Coeficiente { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public sealed class OperationCancellationReasonLegacyRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string Estatus { get; set; } = "ACTIVO";
    public string? ComentariosSistema { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
