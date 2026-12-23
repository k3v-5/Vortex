using System;

namespace Vortex.Domain.Policies;

public interface IYardOperationsPolicy
{
    int GetMaxRampDwellTimeMinutes();
    int GetMaxYardDwellTimeHours();
    bool Requires17PointCtpatInspection();
    decimal GetDefaultManeuverCost(string movementReason);
    bool IsDwellTimeExceeded(TimeSpan dwellTime, string slotType);
    string GetYardSecurityProtocolName();
}

public class DefaultYardOperationsPolicy : IYardOperationsPolicy
{
    public int GetMaxRampDwellTimeMinutes() => 180; 
    public int GetMaxYardDwellTimeHours() => 24; 
    public bool Requires17PointCtpatInspection() => false;
    public string GetYardSecurityProtocolName() => "Inspección General de Caseta (Odómetro, Combustible y Sellos)";

    public decimal GetDefaultManeuverCost(string movementReason)
    {
        return movementReason switch
        {
            "POSICIONAR_RAMPA" => 250.0m,
            "RETIRAR_RAMPA" => 200.0m,
            "MOVER_A_TALLER" => 300.0m,
            _ => 220.0m
        };
    }

    public bool IsDwellTimeExceeded(TimeSpan dwellTime, string slotType)
    {
        if (slotType.StartsWith("RAMPA"))
        {
            return dwellTime.TotalMinutes > GetMaxRampDwellTimeMinutes();
        }
        return dwellTime.TotalHours > GetMaxYardDwellTimeHours();
    }
}

public class StrictProfileYardOperationsPolicy : IYardOperationsPolicy
{
    public int GetMaxRampDwellTimeMinutes() => 90; 
    public int GetMaxYardDwellTimeHours() => 8; 
    public bool Requires17PointCtpatInspection() => true;
    public string GetYardSecurityProtocolName() => "Inspección Exhaustiva de Seguridad Seguridad 17 Puntos (Placas, Remaches, Sellos ISO 17712)";

    public decimal GetDefaultManeuverCost(string movementReason)
    {
        return movementReason switch
        {
            "POSICIONAR_RAMPA" => 450.0m,
            "RETIRAR_RAMPA" => 400.0m,
            "MOVER_A_TALLER" => 500.0m,
            _ => 420.0m
        };
    }

    public bool IsDwellTimeExceeded(TimeSpan dwellTime, string slotType)
    {
        if (slotType.StartsWith("RAMPA"))
        {
            return dwellTime.TotalMinutes > GetMaxRampDwellTimeMinutes();
        }
        return dwellTime.TotalHours > GetMaxYardDwellTimeHours();
    }
}
