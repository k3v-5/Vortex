using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Vortex.Domain.Common;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class VortexDbContext
{
    /// <summary>
    /// Aplica por convención el filtro global de aislamiento multi-empresa y los índices sobre CompanyId
    /// a toda entidad raíz con propiedad CompanyId que no los haya declarado explícitamente.
    /// </summary>
    private void ApplyGlobalTenantFiltersAndIndexes(ModelBuilder modelBuilder)
    {
        var usedIndexNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var et in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var ix in et.GetIndexes())
            {
                var name = ix.GetDatabaseName();
                if (!string.IsNullOrWhiteSpace(name))
                    usedIndexNames.Add(name);
            }
        }

        var dbContextParam = Expression.Constant(this);
        var currentCompanyIdExpr = Expression.Property(dbContextParam, nameof(CurrentCompanyId));

        foreach (var entityType in modelBuilder.Model.GetEntityTypes().ToList())
        {
            if (entityType.IsOwned() || entityType.BaseType != null || entityType.ClrType == typeof(Company))
                continue;

            if (entityType.ClrType == typeof(AreaTrabajo))
            {
                var idEmpresaProp = entityType.FindProperty("IdEmpresa");
                if (idEmpresaProp != null)
                {
                    EnsureTenantQueryFilter(entityType, idEmpresaProp, currentCompanyIdExpr);
                }
                continue;
            }

            var companyIdProp = entityType.FindProperty("CompanyId");
            if (companyIdProp == null)
                continue;

            EnsureTenantQueryFilter(entityType, companyIdProp, currentCompanyIdExpr);
            EnsureCompanyIdIndex(entityType, companyIdProp, usedIndexNames);
        }
    }

    private static void EnsureTenantQueryFilter(
        IMutableEntityType entityType,
        IMutableProperty companyIdProp,
        MemberExpression currentCompanyIdExpr)
    {
        var existingFilter = entityType.GetQueryFilter();
        string filterText = existingFilter?.ToString() ?? string.Empty;
        if (filterText.Contains("CompanyId", StringComparison.Ordinal) ||
            filterText.Contains("CurrentCompanyId", StringComparison.Ordinal))
        {
            return;
        }

        var param = Expression.Parameter(entityType.ClrType, "e");
        var tenantPredicate = BuildTenantPredicate(entityType, companyIdProp, param, currentCompanyIdExpr);
        if (tenantPredicate == null)
            return;

        Expression body = tenantPredicate;
        if (typeof(ISoftDeletable).IsAssignableFrom(entityType.ClrType))
        {
            var isDeletedProp = Expression.Property(param, nameof(ISoftDeletable.IsDeleted));
            var notDeleted = Expression.Not(isDeletedProp);
            body = Expression.AndAlso(notDeleted, tenantPredicate);
        }

        entityType.SetQueryFilter(Expression.Lambda(body, param));
    }

    private static Expression? BuildTenantPredicate(
        IMutableEntityType entityType,
        IMutableProperty companyIdProp,
        ParameterExpression param,
        MemberExpression currentCompanyIdExpr)
    {
        // System scope (CurrentCompanyId == 0) is strictly reserved for DataSeederService, background jobs,
        // and unit tests without an HTTP tenant context. API requests enforce CurrentCompanyId > 0 via
        // PermissionEnforcementMiddleware and TenantContext (which defaults to 0 rather than tenant 1).
        var zeroInt = Expression.Constant(0);
        var allowSystemScope = Expression.Equal(currentCompanyIdExpr, zeroInt);
        var propAccess = Expression.Property(param, companyIdProp.Name);
        var clrType = companyIdProp.ClrType;

        if (clrType == typeof(int))
        {
            var matchTenant = Expression.Equal(propAccess, currentCompanyIdExpr);
            if (entityType.ClrType == typeof(StatusCatalogEntry) ||
                entityType.ClrType == typeof(TenantFeatureFlag) ||
                entityType.ClrType == typeof(ScreenBusinessRuleBinding) ||
                entityType.ClrType == typeof(ScreenVisualGuide) ||
                entityType.ClrType == typeof(KnowledgeChunk) ||
                entityType.ClrType == typeof(ScreenViewConfiguration) ||
                entityType.ClrType == typeof(LegacyCurrencyCatalogItem) ||
                entityType.ClrType == typeof(AccountingAccountCatalogTypeItem) ||
                entityType.ClrType == typeof(EmployerObligationCatalog) ||
                entityType.ClrType == typeof(PhysicalInspectionFormatActivity))
            {
                var isGlobalCatalog = Expression.Equal(propAccess, zeroInt);
                return Expression.OrElse(allowSystemScope, Expression.OrElse(isGlobalCatalog, matchTenant));
            }
            return Expression.OrElse(allowSystemScope, matchTenant);
        }

        if (clrType == typeof(int?))
        {
            var nullableTenant = Expression.Convert(currentCompanyIdExpr, typeof(int?));
            var isNull = Expression.Equal(propAccess, Expression.Constant(null, typeof(int?)));
            var matchTenant = Expression.Equal(propAccess, nullableTenant);
            return Expression.OrElse(allowSystemScope, Expression.OrElse(isNull, matchTenant));
        }

        if (clrType == typeof(long))
        {
            var longTenant = Expression.Convert(currentCompanyIdExpr, typeof(long));
            return Expression.OrElse(allowSystemScope, Expression.Equal(propAccess, longTenant));
        }

        if (clrType == typeof(long?))
        {
            var nullableLongTenant = Expression.Convert(Expression.Convert(currentCompanyIdExpr, typeof(long)), typeof(long?));
            var isNull = Expression.Equal(propAccess, Expression.Constant(null, typeof(long?)));
            return Expression.OrElse(allowSystemScope, Expression.OrElse(isNull, Expression.Equal(propAccess, nullableLongTenant)));
        }

        return null;
    }

    private static void EnsureCompanyIdIndex(
        IMutableEntityType entityType,
        IMutableProperty companyIdProp,
        HashSet<string> usedIndexNames)
    {
        if (entityType.FindPrimaryKey() == null)
            return;

        bool alreadyIndexed = entityType.GetIndexes()
            .Any(ix => ix.Properties.Count > 0 && ix.Properties[0].Name == "CompanyId");
        if (alreadyIndexed)
            return;

        var tableName = entityType.GetTableName() ?? entityType.ClrType.Name;
        var schema = entityType.GetSchema();
        string baseName = string.IsNullOrWhiteSpace(schema)
            ? $"IX_{tableName}_CompanyId"
            : $"IX_{schema}_{tableName}_CompanyId";

        if (baseName.Length > 60)
            baseName = baseName[..60];

        string uniqueName = baseName;
        int suffix = 1;
        while (!usedIndexNames.Add(uniqueName))
        {
            string tag = $"_{suffix++}";
            uniqueName = baseName[..Math.Min(baseName.Length, 60 - tag.Length)] + tag;
        }

        var index = entityType.AddIndex(companyIdProp);
        index.SetDatabaseName(uniqueName);
    }
}
