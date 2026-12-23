import React, { useState, useEffect, useMemo } from 'react';
import { copyTextToClipboard } from './vortex-tokens';
import { useVortexTheme } from './VortexThemeContext';
import { useVortexI18n } from './VortexI18nContext';
import {
  VortexGridColumnConfig,
  VortexDataGridColumn,
  INITIAL_GRID_COLUMNS,
  VortexEnterpriseDataGridProps,
} from './grid/types';
import { GridToolbar } from './grid/GridToolbar';
import { GridVisualFilters } from './grid/GridVisualFilters';
import { GridColumnManager } from './grid/GridColumnManager';
import { GridBatchActionBar } from './grid/GridBatchActionBar';
import { GridTable } from './grid/GridTable';

export type {
  VortexGridColumnConfig,
  VortexDataGridColumn,
  VortexEnterpriseDataGridProps,
};
export { INITIAL_GRID_COLUMNS };

export const VortexEnterpriseDataGrid: React.FC<VortexEnterpriseDataGridProps<any>> = ({
  rows,
  data,
  fleet,
  initialColumns,
  columns: propColumns,
  rowKey = 'id',
  title,
  subtitle,
  selectedRowId,
  selectedUnitId,
  onSelectRow,
  onSelectUnit,
  onDrillDownRow,
  onDrillDownUnit,
  onBulkUpdateSetpoint,
  onBulkArchiveReversible,
  onOpenIrreversiblePurge,
  onCopy,
  showFleetQuickFilters,
  parentContext = null,
  onEmitToParent = null,
  userPermissions: propPermissions = null,
  tokens: propTokens,
}) => {
  const { tokens: ctxTokens, userPermissions: ctxPermissions } = useVortexTheme();
  const { t, isEnglish } = useVortexI18n();
  const tokens = propTokens || ctxTokens;
  const userPermissions = propPermissions || ctxPermissions;
  const resolvedSubtitle = subtitle ?? t('grid.liveRecords', 'Registros Operativos en Vivo');

  const resolvedInitialColumns = useMemo(
    () => propColumns || initialColumns || INITIAL_GRID_COLUMNS,
    [propColumns, initialColumns]
  );

  const sourceData = useMemo(() => rows || data || fleet || [], [rows, data, fleet]);
  const isFleetMode = showFleetQuickFilters ?? Boolean(fleet && !rows && !data);

  const [columns, setColumns] = useState<VortexGridColumnConfig[]>(
    resolvedInitialColumns.map((c) => ({
      ...c,
      label: c.label || c.header || c.key,
      width: c.width || 160,
      pinned: c.pinned ?? false,
      visible: c.visible ?? true,
    }))
  );
  const [density, setDensity] = useState<string>('standard');
  const [selectedIds, setSelectedIds] = useState<any[]>(isFleetMode ? ['VTX-904'] : []);
  const [sortConfig, setSortConfig] = useState<{ key: string; asc: boolean }>({
    key: resolvedInitialColumns[0]?.key || (typeof rowKey === 'string' ? rowKey : 'id'),
    asc: true,
  });
  const [showColManager, setShowColManager] = useState(false);
  const [resizingCol, setResizingCol] = useState<{ key: string; width: number } | null>(null);

  const [advCryoOnly, setAdvCryoOnly] = useState(false);
  const [advHighMargin, setAdvHighMargin] = useState(false);
  const [advOverweightOnly, setAdvOverweightOnly] = useState(false);

  useEffect(() => {
    setColumns(
      resolvedInitialColumns.map((c) => ({
        ...c,
        label: c.label || c.header || c.key,
        width: c.width || 160,
        pinned: c.pinned ?? false,
        visible: c.visible ?? true,
      }))
    );
  }, [resolvedInitialColumns]);

  useEffect(() => {
    if (parentContext?.forcedDensity) {
      setDensity(parentContext.forcedDensity);
    }
  }, [parentContext?.forcedDensity]);

  const visibleColumns = useMemo(() => {
    const vis = columns.filter((c) => c.visible !== false);
    return [...vis.filter((c) => c.pinned), ...vis.filter((c) => !c.pinned)];
  }, [columns]);

  const processedRows = useMemo(() => {
    return [...sourceData]
      .filter((u) => {
        if (isFleetMode) {
          if (advCryoOnly && Number(u.tempReturn) > 0) return false;
          if (advHighMargin && Number(u.ebitdaMargin) < 30) return false;
          if (advOverweightOnly && Number(u.grossKg) <= 40000) return false;
        }
        return true;
      })
      .sort((a, b) => {
        const valA = a[sortConfig.key];
        const valB = b[sortConfig.key];
        if (valA === undefined || valA === null) return 1;
        if (valB === undefined || valB === null) return -1;
        if (typeof valA === 'string' && typeof valB === 'string') {
          return sortConfig.asc ? valA.localeCompare(valB) : valB.localeCompare(valA);
        }
        return sortConfig.asc ? Number(valA) - Number(valB) : Number(valB) - Number(valA);
      });
  }, [sourceData, isFleetMode, advCryoOnly, advHighMargin, advOverweightOnly, sortConfig]);

  useEffect(() => {
    if (!onEmitToParent) return;
    onEmitToParent({
      tone: selectedIds.length > 0 ? 'cryo' : 'ok',
      summaryBadge: isEnglish
        ? `${processedRows.length} visible · ${selectedIds.length} selected`
        : `${processedRows.length} visibles · ${selectedIds.length} en lote`,
      tooltip: isEnglish
        ? 'Active row selection summary reported to the container toolbar.'
        : 'Conteo de selección activa reportado a la barra del contenedor.',
      quickActionLabel:
        selectedIds.length > 0
          ? isEnglish
            ? `Clear (${selectedIds.length})`
            : `Limpiar (${selectedIds.length})`
          : null,
      onQuickAction: selectedIds.length > 0 ? () => setSelectedIds([]) : null,
    });
  }, [processedRows.length, selectedIds.length]);

  const getRowId = (r: Record<string, any>, idx: number) =>
    typeof rowKey === 'function' ? rowKey(r) : (r[rowKey] ?? r.ID ?? r.Id ?? r.id ?? idx);

  const toggleSelectAll = () => {
    if (selectedIds.length === processedRows.length) {
      setSelectedIds([]);
    } else {
      setSelectedIds(processedRows.map((r, i) => getRowId(r, i)));
    }
  };

  const toggleRowSelection = (id: any) => {
    setSelectedIds((prev) =>
      prev.includes(id) ? prev.filter((item) => item !== id) : [...prev, id]
    );
  };

  const moveColumn = (index: number, direction: number) => {
    const targetIdx = index + direction;
    if (targetIdx < 0 || targetIdx >= columns.length) return;
    const updated = [...columns];
    const temp = updated[index];
    updated[index] = updated[targetIdx];
    updated[targetIdx] = temp;
    setColumns(updated);
  };

  const togglePinColumn = (key: string) => {
    setColumns((prev) => prev.map((c) => (c.key === key ? { ...c, pinned: !c.pinned } : c)));
  };

  const startColumnResize = (e: any, col: VortexGridColumnConfig) => {
    e.stopPropagation();
    e.preventDefault();
    const startX = e.clientX || (e.touches && e.touches[0]?.clientX) || 0;
    const startWidth = col.width || 160;

    setResizingCol({ key: col.key, width: startWidth });
    document.body.style.cursor = 'col-resize';
    document.body.style.userSelect = 'none';

    const handleMove = (moveEvent: any) => {
      const currentX =
        moveEvent.clientX ||
        (moveEvent.touches && moveEvent.touches[0]?.clientX) ||
        startX;
      const deltaX = currentX - startX;
      const nextWidth = Math.max(85, Math.min(480, Math.round(startWidth + deltaX)));

      setColumns((prev) =>
        prev.map((c) => (c.key === col.key ? { ...c, width: nextWidth } : c))
      );
      setResizingCol({ key: col.key, width: nextWidth });
    };

    const handleEnd = () => {
      setResizingCol(null);
      document.body.style.cursor = '';
      document.body.style.userSelect = '';
      window.removeEventListener('mousemove', handleMove);
      window.removeEventListener('mouseup', handleEnd);
      window.removeEventListener('touchmove', handleMove);
      window.removeEventListener('touchend', handleEnd);
    };

    window.addEventListener('mousemove', handleMove);
    window.addEventListener('mouseup', handleEnd);
    window.addEventListener('touchmove', handleMove);
    window.addEventListener('touchend', handleEnd);
  };

  const resetSingleColumnWidth = (key: string) => {
    const defaultCol = resolvedInitialColumns.find((c) => c.key === key);
    if (!defaultCol) return;
    setColumns((prev) =>
      prev.map((c) => (c.key === key ? { ...c, width: defaultCol.width || 160 } : c))
    );
  };

  const handleExport = (format: 'CSV' | 'JSON') => {
    const targetRows =
      selectedIds.length > 0
        ? processedRows.filter((r, i) => selectedIds.includes(getRowId(r, i)))
        : processedRows;
    if (format === 'JSON') {
      const payload = JSON.stringify(targetRows, null, 2);
      copyTextToClipboard(payload);
      if (onCopy) {
        onCopy(
          isEnglish
            ? `Copied ${targetRows.length} records in JSON format to clipboard`
            : `Exportados ${targetRows.length} registros en formato JSON al portapapeles`
        );
      }
    } else {
      const headers = visibleColumns.map((c) => c.label).join(',');
      const csvRows = targetRows
        .map((r) => visibleColumns.map((c) => `"${r[c.key] ?? ''}"`).join(','))
        .join('\n');
      copyTextToClipboard(`${headers}\n${csvRows}`);
      if (onCopy) {
        onCopy(
          isEnglish
            ? `Copied ${targetRows.length} records in Excel-compatible CSV`
            : `Exportados ${targetRows.length} registros en CSV compatible con Excel`
        );
      }
    }
  };

  const rowPadClass =
    density === 'compact'
      ? 'py-1.5 px-2.5 text-[11px]'
      : density === 'comfortable'
      ? 'py-3.5 px-3 text-xs'
      : 'py-2.5 px-2.5 text-xs';

  const activeFocusId = selectedRowId ?? selectedUnitId;

  return (
    <div
      id="sec-datagrid"
      className="p-3.5 sm:p-4 border rounded-[6px] space-y-3 vortex-smooth-card"
      style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}
    >
      <GridToolbar
        title={title}
        subtitle={resolvedSubtitle}
        processedCount={processedRows.length}
        selectedCount={selectedIds.length}
        density={density}
        onDensityChange={setDensity}
        showColManager={showColManager}
        onToggleColManager={() => setShowColManager((p) => !p)}
        onExport={handleExport}
        tokens={tokens}
      />

      {isFleetMode && (
        <GridVisualFilters
          advCryoOnly={advCryoOnly}
          advHighMargin={advHighMargin}
          advOverweightOnly={advOverweightOnly}
          onToggleCryo={() => setAdvCryoOnly((p) => !p)}
          onToggleHighMargin={() => setAdvHighMargin((p) => !p)}
          onToggleOverweight={() => setAdvOverweightOnly((p) => !p)}
          onClearFilters={() => {
            setAdvCryoOnly(false);
            setAdvHighMargin(false);
            setAdvOverweightOnly(false);
          }}
          tokens={tokens}
        />
      )}

      {showColManager && (
        <GridColumnManager
          columns={columns}
          onToggleVisible={(key) =>
            setColumns((prev) =>
              prev.map((c) => (c.key === key ? { ...c, visible: c.visible === false } : c))
            )
          }
          onMoveColumn={moveColumn}
          onTogglePin={togglePinColumn}
          onRestoreDefaults={() =>
            setColumns(
              resolvedInitialColumns.map((c) => ({
                ...c,
                label: c.label || c.header || c.key,
                width: c.width || 160,
                pinned: c.pinned ?? false,
                visible: c.visible ?? true,
              }))
            )
          }
          tokens={tokens}
        />
      )}

      {selectedIds.length > 0 && (
        <GridBatchActionBar
          selectedIds={selectedIds}
          userPermissions={userPermissions}
          onBulkUpdateSetpoint={onBulkUpdateSetpoint}
          onBulkArchiveReversible={onBulkArchiveReversible}
          onOpenIrreversiblePurge={onOpenIrreversiblePurge}
          onClearSelection={() => setSelectedIds([])}
          tokens={tokens}
        />
      )}

      <GridTable
        processedRows={processedRows}
        visibleColumns={visibleColumns}
        selectedIds={selectedIds}
        activeFocusId={activeFocusId}
        rowPadClass={rowPadClass}
        sortConfig={sortConfig}
        resizingCol={resizingCol}
        getRowId={getRowId}
        onToggleSelectAll={toggleSelectAll}
        onToggleRowSelection={toggleRowSelection}
        onSortChange={(key) =>
          setSortConfig((prev) => ({
            key,
            asc: prev.key === key ? !prev.asc : true,
          }))
        }
        onTogglePinColumn={togglePinColumn}
        onStartColumnResize={startColumnResize}
        onResetColumnWidth={resetSingleColumnWidth}
        onSelectRow={onSelectRow}
        onSelectUnit={onSelectUnit}
        onDrillDownRow={onDrillDownRow}
        onDrillDownUnit={onDrillDownUnit}
        tokens={tokens}
      />
    </div>
  );
};
