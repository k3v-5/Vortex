import React from 'react';
import { VortexThemeTokens, VortexChildReport } from '../vortex-tokens';

export interface VortexGridColumnConfig<T = any> {
  key: string;
  label?: string;
  header?: string;
  width?: number;
  align?: 'left' | 'center' | 'right';
  sortable?: boolean;
  pinned?: boolean;
  visible?: boolean;
  dataType?: 'text' | 'currency' | 'number' | 'date' | 'badge' | 'boolean' | 'temp' | 'weight' | 'percent';
  render?: (row: T) => React.ReactNode;
}

export type VortexDataGridColumn<T = any> = VortexGridColumnConfig<T>;

export const INITIAL_GRID_COLUMNS: VortexGridColumnConfig[] = [
  { key: 'id', label: 'Unidad', width: 120, pinned: true, visible: true },
  { key: 'operator', label: 'Operador', width: 155, pinned: false, visible: true },
  { key: 'corridor', label: 'Corredor Asignado', width: 195, pinned: false, visible: true },
  { key: 'tempReturn', label: 'Retorno °C', width: 125, pinned: false, visible: true, dataType: 'temp' },
  { key: 'grossKg', label: 'Masa WIM', width: 135, pinned: false, visible: true, dataType: 'weight' },
  { key: 'cpk', label: 'CPK (MXN)', width: 120, pinned: false, visible: true, dataType: 'currency' },
  { key: 'ebitdaMargin', label: 'EBITDA %', width: 120, pinned: false, visible: true, dataType: 'percent' },
  { key: 'status', label: 'Estado SLA', width: 165, pinned: false, visible: true, dataType: 'badge' },
];

export interface VortexEnterpriseDataGridProps<T = Record<string, any>> {
  rows?: T[];
  data?: T[];
  fleet?: T[];
  initialColumns?: VortexGridColumnConfig<T>[];
  columns?: VortexGridColumnConfig<T>[];
  rowKey?: string | ((row: T) => string | number);
  title?: string;
  subtitle?: string;
  selectedRowId?: string | number;
  selectedUnitId?: string | number;
  onSelectRow?: (id: any, row: T) => void;
  onSelectUnit?: (id: any) => void;
  onDrillDownRow?: (row: T) => void;
  onDrillDownUnit?: (row: T) => void;
  onBulkUpdateSetpoint?: (ids: any[], newSetpoint: number) => void;
  onBulkArchiveReversible?: (ids: any[]) => void;
  onOpenIrreversiblePurge?: (ids: any[]) => void;
  onCopy?: (msg: string) => void;
  exportFileName?: string;
  showFleetQuickFilters?: boolean;
  parentContext?: { forcedDensity?: string; [key: string]: any } | null;
  onEmitToParent?: ((report: VortexChildReport) => void) | null;
  userPermissions?: string[] | null;
  tokens?: VortexThemeTokens;
}
