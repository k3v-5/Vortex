import React, { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import {
  BrowserMetadata,
  BrowserColumn,
  BrowserQueryParams,
} from '../../types/modular-engine';
import { useVortexTheme, useVortexI18n } from '../vortex';
import { useScopedPermissions } from '../../hooks/usePermissions';
import { useAuth } from '../../contexts/AuthContext';
import { VortexErrorState } from '../vortex/VortexCoreComponents';
import { DynamicBrowserHeader } from './browser/DynamicBrowserHeader';
import { DynamicBrowserFilterPanel } from './browser/DynamicBrowserFilterPanel';
import { DynamicBrowserTable } from './browser/DynamicBrowserTable';
import { DynamicBrowserPagination } from './browser/DynamicBrowserPagination';

export interface DynamicBrowserGridProps {
  browserKey: string;
  companyId?: number;
  onRowClick?: (row: Record<string, unknown>) => void;
  customTitle?: string;
  hideFilters?: boolean;
}

export const DynamicBrowserGrid: React.FC<DynamicBrowserGridProps> = ({
  browserKey,
  companyId: propCompanyId,
  onRowClick,
  customTitle,
  hideFilters = false,
}) => {
  const { tokens } = useVortexTheme();
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const permissions = useScopedPermissions(browserKey);
  const companyId = propCompanyId ?? user?.activeCompanyId ?? 0;

  const [metadata, setMetadata] = useState<BrowserMetadata | null>(null);
  const [data, setData] = useState<Record<string, unknown>[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [isExporting, setIsExporting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [density, setDensity] = useState<'compact' | 'standard' | 'comfortable'>('standard');
  const [pinnedFields, setPinnedFields] = useState<string[]>([]);

  const [pageIndex, setPageIndex] = useState(1);
  const [pageSize, setPageSize] = useState(15);
  const [totalCount, setTotalCount] = useState(0);
  const [sortColumn, setSortColumn] = useState<string | undefined>();
  const [sortDescending, setSortDescending] = useState(false);

  const [filterValues, setFilterValues] = useState<Record<string, unknown>>({});
  const [showFiltersPanel, setShowFiltersPanel] = useState(!hideFilters);

  useEffect(() => {
    let isMounted = true;
    Promise.all([
      api.getBrowserMetadata(browserKey),
      api.getViewConfiguration(browserKey, companyId).catch(() => null),
    ])
      .then(([baseMeta, customView]) => {
        if (!isMounted) return;

        let activeMeta = { ...baseMeta };
        if (customView && customView.layoutJson) {
          try {
            const layout = JSON.parse(customView.layoutJson);
            if (layout.columns && Array.isArray(layout.columns) && layout.columns.length > 0) {
              const colMap = new Map(activeMeta.columns.map((c) => [c.field, c]));
              const customizedCols: BrowserColumn[] = [];
              for (const colField of layout.columns) {
                const found = colMap.get(colField);
                if (found) {
                  customizedCols.push(found);
                }
              }
              if (customizedCols.length > 0) {
                activeMeta = { ...activeMeta, columns: customizedCols };
              }
            }
          } catch {}
        }

        setMetadata(activeMeta);
        if (activeMeta.columns?.length > 0) {
          setPinnedFields([activeMeta.columns[0].field]);
        }
        const defaults: Record<string, unknown> = {};
        activeMeta.filters.forEach((f) => {
          if (f.defaultValue !== undefined) defaults[f.field] = f.defaultValue;
        });
        setFilterValues(defaults);
      })
      .catch((err) => {
        if (isMounted)
          setError(
            t('grid.metadataError', "No se pudo cargar metadatos de la grilla '{key}': {message}", {
              key: browserKey,
              message: err.message,
            })
          );
      });

    return () => {
      isMounted = false;
    };
  }, [browserKey, companyId]);

  const fetchData = useCallback(async () => {
    setIsLoading(true);
    setError(null);

    const params: BrowserQueryParams = {
      browserKey,
      pageIndex,
      pageSize,
      sortColumn,
      sortDescending,
      companyId,
      filters: filterValues,
    };

    try {
      const result = await api.queryBrowser(browserKey, params);
      setData(result.items);
      setTotalCount(result.totalCount);
    } catch (err: unknown) {
      const msg =
        err instanceof Error ? err.message : t('grid.unknownError', 'Error desconocido al consultar la grilla');
      setError(msg);
      setData([]);
    } finally {
      setIsLoading(false);
    }
  }, [browserKey, pageIndex, pageSize, sortColumn, sortDescending, companyId, filterValues]);

  useEffect(() => {
    if (metadata) {
      fetchData();
    }
  }, [fetchData, metadata]);

  const handleSort = (column: BrowserColumn) => {
    if (!column.sortable && column.sortable !== undefined) return;

    if (sortColumn === column.field) {
      if (sortDescending) {
        setSortColumn(undefined);
        setSortDescending(false);
      } else {
        setSortDescending(true);
      }
    } else {
      setSortColumn(column.field);
      setSortDescending(false);
    }
    setPageIndex(1);
  };

  const togglePin = (field: string, e: React.MouseEvent) => {
    e.stopPropagation();
    setPinnedFields((prev) =>
      prev.includes(field) ? prev.filter((f) => f !== field) : [...prev, field]
    );
  };

  const handleExportCsv = async () => {
    if (!metadata || data.length === 0) return;
    setIsExporting(true);

    try {
      let exportRows = data;
      let csvTextFromServer: string | undefined;

      try {
        const exportResult = await api.exportBrowser(browserKey, {
          browserKey,
          pageIndex: 1,
          pageSize: 5000,
          sortColumn,
          sortDescending,
          companyId,
          filters: filterValues,
        });
        if (exportResult.csvText) {
          csvTextFromServer = exportResult.csvText;
        } else if (Array.isArray(exportResult.items)) {
          exportRows = exportResult.items;
        }
      } catch (err: unknown) {
        const status = (err as { status?: number })?.status;
        if (status !== 404 && status !== 405) {
          throw err;
        }
      }

      let csvContent = csvTextFromServer;
      if (!csvContent) {
        const headers = metadata.columns
          .map((c) => `"${c.header.replace(/"/g, '""')}"`)
          .join(',');
        const rows = exportRows.map((row) =>
          metadata.columns
            .map((c) => {
              const rawVal = row[c.field];
              const cleanVal =
                rawVal !== null && rawVal !== undefined
                  ? String(rawVal).replace(/"/g, '""')
                  : '';
              return `"${cleanVal}"`;
            })
            .join(',')
        );
        csvContent = '\uFEFF' + [headers, ...rows].join('\r\n');
      } else if (!csvContent.startsWith('\uFEFF')) {
        csvContent = '\uFEFF' + csvContent;
      }

      const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
      const url = URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.setAttribute('href', url);
      link.setAttribute(
        'download',
        `${metadata.key}_${new Date().toISOString().slice(0, 10)}.csv`
      );
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
      window.setTimeout(() => URL.revokeObjectURL(url), 1000);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : t('grid.exportError', 'Error al exportar registros'));
    } finally {
      setIsExporting(false);
    }
  };

  const totalPages = Math.max(1, Math.ceil(totalCount / pageSize));
  const rowPadClass =
    density === 'compact'
      ? 'py-1.5 px-3 text-[11px]'
      : density === 'comfortable'
      ? 'py-3.5 px-4 text-xs'
      : 'py-2.5 px-3.5 text-xs';

  return (
    <div
      className="border rounded-[6px] overflow-hidden flex flex-col vortex-smooth-card"
      style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}
    >
      <DynamicBrowserHeader
        browserKey={browserKey}
        metadata={metadata}
        customTitle={customTitle}
        totalCount={totalCount}
        density={density}
        onDensityChange={setDensity}
        hideFilters={hideFilters}
        showFiltersPanel={showFiltersPanel}
        onToggleFiltersPanel={() => setShowFiltersPanel(!showFiltersPanel)}
        isLoading={isLoading}
        isExporting={isExporting}
        canExport={permissions.canExport}
        dataLength={data.length}
        onRefresh={fetchData}
        onExportCsv={handleExportCsv}
        tokens={tokens}
      />

      {showFiltersPanel && metadata?.filters && metadata.filters.length > 0 && (
        <DynamicBrowserFilterPanel
          filters={metadata.filters}
          filterValues={filterValues}
          isLoading={isLoading}
          onFilterChange={(field, val) =>
            setFilterValues((prev) => ({ ...prev, [field]: val }))
          }
          onClearFilters={() => {
            setFilterValues({});
            setPageIndex(1);
          }}
          onApplyFilters={() => {
            setPageIndex(1);
            fetchData();
          }}
          tokens={tokens}
        />
      )}

      {error && (
        <div className="p-3">
          <VortexErrorState
            code="BRW-ERR"
            title={t('grid.errorTitle', 'Error querying browser records')}
            message={error}
            onRetry={fetchData}
            tokens={tokens}
          />
        </div>
      )}

      <DynamicBrowserTable
        columns={metadata?.columns}
        data={data}
        isLoading={isLoading}
        sortColumn={sortColumn}
        sortDescending={sortDescending}
        pinnedFields={pinnedFields}
        rowPadClass={rowPadClass}
        onSort={handleSort}
        onTogglePin={togglePin}
        onRowClick={onRowClick}
        onRefresh={fetchData}
        tokens={tokens}
      />

      <DynamicBrowserPagination
        pageSize={pageSize}
        pageIndex={pageIndex}
        totalPages={totalPages}
        isLoading={isLoading}
        onPageSizeChange={(newSize) => {
          setPageSize(newSize);
          setPageIndex(1);
        }}
        onPageIndexChange={setPageIndex}
        tokens={tokens}
      />
    </div>
  );
};
