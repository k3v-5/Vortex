using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Parity;

public static partial class Wave06PickParityLookups
{
    public static void RegisterAll(Action<LookupDefinition> register)
    {
        RegisterPart1(register);
        RegisterPart2(register);
        RegisterPart3(register);
        RegisterPart4(register);
        RegisterPart5(register);
        RegisterPart6(register);
    }

    public static IReadOnlyList<string> GetAllKeys()
    {
        var keys = new List<string>(469);
        RegisterAll(d => keys.Add(d.Key));
        return keys;
    }

    private static void Reg(
        Action<LookupDefinition> register,
        string key,
        string displayName,
        string spName,
        string idCol,
        string codeCol,
        string descCol,
        bool requiresCompanyId,
        params string[] visibleCols)
    {
        register(new LookupDefinition
        {
            Key = key,
            DisplayName = displayName,
            StoredProcedureName = spName,
            IdColumn = idCol,
            CodeColumn = codeCol,
            DescriptionColumn = descCol,
            RequiresCompanyId = requiresCompanyId,
            VisibleColumns = visibleCols
        });
    }
}
