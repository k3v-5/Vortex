import { Radio, Eye } from 'lucide-react';
import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import {
  CapitalizableAssetDto,
  AssetDepreciationPeriodDto,
} from '../../types/modular-engine';

export function createFixedAssetsColumns(
  onOpenDetail: (id: number) => void
): VortexDataTableColumn<CapitalizableAssetDto>[] {
  return [
    {
      id: 'economicNumber',
      header: 'Económico',
      render: (a) => (
        <span className="font-semibold text-[var(--vtx-semanticCryoText)] font-mono">
          {a.economicNumber}
        </span>
      ),
    },
    {
      id: 'codeVin',
      header: 'Código / VIN',
      render: (a) => (
        <div>
          <div className="text-[var(--vtx-textPrimary)] font-mono text-xs">
            {a.assetCode}
          </div>
          <div className="text-[var(--vtx-textSecondary)] font-mono text-[11px]">
            {a.serialVinNumber}
          </div>
        </div>
      ),
    },
    {
      id: 'brandModel',
      header: 'Marca & Modelo',
      render: (a) => (
        <div>
          <div className="text-[var(--vtx-textPrimary)] font-medium">
            {a.brand} {a.model}
          </div>
          <div className="text-[var(--vtx-textSecondary)] text-xs">
            Año {a.modelYear} | {a.licensePlates}
          </div>
        </div>
      ),
    },
    {
      id: 'categoryName',
      header: 'Categoría',
      render: (a) => (
        <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textPrimary)]">
          {a.categoryName}
        </span>
      ),
    },
    {
      id: 'acquisitionCost',
      header: 'Costo Histórico',
      render: (a) => (
        <span className="font-mono font-medium text-[var(--vtx-semanticOkText)]">
          ${a.acquisitionCost.toLocaleString('es-MX')} {a.currency}
        </span>
      ),
    },
    {
      id: 'currentLocationOrHub',
      header: 'Ubicación Actual',
      render: (a) => (
        <span className="text-xs text-[var(--vtx-textSecondary)]">
          {a.currentLocationOrHub || 'Sin reporte'}
        </span>
      ),
    },
    {
      id: 'hasTelematicsGps',
      header: 'GPS',
      render: (a) =>
        a.hasTelematicsGps ? (
          <span className="text-[var(--vtx-semanticOkText)] inline-flex items-center gap-1 text-xs">
            <Radio className="w-3.5 h-3.5" /> En línea
          </span>
        ) : (
          <span className="text-[var(--vtx-textMuted)] text-xs">Sin GPS</span>
        ),
    },
    {
      id: 'status',
      header: 'Estatus',
      render: (a) => (
        <VortexStatusBadge
          status={
            a.status === 'ACTIVO'
              ? 'active'
              : a.status === 'EN_REVISION'
              ? 'pending'
              : 'neutral'
          }
          labelOverride={a.status}
        />
      ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'right',
      render: (a) => (
        <VortexButton
          variant="secondary"
          size="sm"
          icon={Eye}
          onClick={() => onOpenDetail(a.id)}
        >
          Expediente
        </VortexButton>
      ),
    },
  ];
}

export function createDepreciationHistoryColumns(): VortexDataTableColumn<AssetDepreciationPeriodDto>[] {
  return [
    {
      id: 'period',
      header: 'Periodo Fiscal',
      render: (p) => (
        <span className="text-[var(--vtx-textPrimary)] font-mono">
          {p.fiscalYear}-{p.fiscalMonth.toString().padStart(2, '0')}
        </span>
      ),
    },
    {
      id: 'opening',
      header: 'Valor Inicial',
      render: (p) => (
        <span className="font-mono">${p.openingBookValue.toLocaleString()}</span>
      ),
    },
    {
      id: 'depreciation',
      header: 'Depreciación Mes',
      render: (p) => (
        <span className="text-[var(--vtx-semanticCritText)] font-mono">
          -${p.periodDepreciationAmount.toLocaleString()}
        </span>
      ),
    },
    {
      id: 'accumulated',
      header: 'Dep. Acumulada',
      render: (p) => (
        <span className="font-mono">
          ${p.accumulatedDepreciationAmount.toLocaleString()}
        </span>
      ),
    },
    {
      id: 'ending',
      header: 'Valor en Libros',
      render: (p) => (
        <span className="text-[var(--vtx-semanticOkText)] font-semibold font-mono">
          ${p.endingBookValue.toLocaleString()}
        </span>
      ),
    },
    {
      id: 'journal',
      header: 'Póliza',
      render: (p) => (
        <span className="text-[var(--vtx-semanticCryoText)] font-mono">{p.journalEntryFolio}</span>
      ),
    },
  ];
}
