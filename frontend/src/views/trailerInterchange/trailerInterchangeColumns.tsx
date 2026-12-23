import {
  FileText,
  AlertTriangle,
  CheckCircle2,
  Camera
} from 'lucide-react';
import {
  TrailerInterchangeRecordDto,
  TrailerDamageRecordDto
} from '../../types/modular-engine';
import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import { TrailerInterchangeState } from './useTrailerInterchangeState';

export function getInterchangeColumns(
  state: TrailerInterchangeState,
  formatCurrency: (amount: number) => string
) {
  return [
    {
      header: 'Folio EIR',
      render: (item: TrailerInterchangeRecordDto) => (
        <div>
          <div className="font-mono font-bold text-[var(--vtx-textPrimary)]">{item.interchangeFolio}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)] font-normal">
            {new Date(item.interchangeDateUtc).toLocaleDateString('es-MX')}
          </div>
        </div>
      ),
    },
    {
      header: 'Tipo Intercambio',
      render: (item: TrailerInterchangeRecordDto) => (
        <span className={`px-2 py-0.5 rounded text-[10px] font-semibold ${
          item.interchangeType === 'ENTRADA_PATIO'
            ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
            : item.interchangeType === 'SALIDA_CARRETERA'
            ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
            : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
        }`}>
          {item.interchangeType.replace('_', ' ')}
        </span>
      ),
    },
    {
      header: 'Remolque / Placas',
      render: (item: TrailerInterchangeRecordDto) => (
        <div>
          <div className="font-bold text-[var(--vtx-textPrimary)]">{item.trailerNumber}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)]">{item.plateNumber} ({item.plateState})</div>
        </div>
      ),
    },
    {
      header: 'Línea / SCAC',
      render: (item: TrailerInterchangeRecordDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{item.lineName}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono">{item.scacCode}</div>
        </div>
      ),
    },
    {
      header: 'Sello & Estatus',
      render: (item: TrailerInterchangeRecordDto) => (
        <div>
          <div className="font-mono text-[var(--vtx-textSecondary)]">{item.sealNumber1 || 'Sin Sello'}</div>
          <span className={`text-[10px] font-semibold ${
            item.sealStatus === 'INTACTO' ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-semanticCritText)]'
          }`}>
            {item.sealStatus}
          </span>
        </div>
      ),
    },
    {
      header: 'Daños TIR',
      align: 'center' as const,
      render: (item: TrailerInterchangeRecordDto) => (
        item.totalDamagesCount > 0 ? (
          <span className="px-2 py-0.5 rounded-full text-[10px] font-bold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">
            {item.totalDamagesCount} daño(s)
          </span>
        ) : (
          <span className="text-[var(--vtx-textMuted)] text-[10px] italic">Sin Daños</span>
        )
      ),
    },
    {
      header: 'Costo Daño Est.',
      align: 'right' as const,
      render: (item: TrailerInterchangeRecordDto) => (
        <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">
          {formatCurrency(item.totalEstimatedRepairCostUsd)}
        </span>
      ),
    },
    {
      header: 'Inspector & Firma',
      render: (item: TrailerInterchangeRecordDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{item.inspectorName}</div>
          <div className="text-[10px] text-[var(--vtx-semanticOkText)] flex items-center gap-1">
            <CheckCircle2 className="w-3 h-3" />
            <span>Firma Digital Control</span>
          </div>
        </div>
      ),
    },
    {
      header: 'Estatus',
      align: 'center' as const,
      render: (item: TrailerInterchangeRecordDto) => (
        <VortexStatusBadge status={item.status === 'ACTIVO' ? 'success' : 'neutral'}>
          {item.status}
        </VortexStatusBadge>
      ),
    },
    {
      header: 'Acciones',
      align: 'center' as const,
      render: (item: TrailerInterchangeRecordDto) => (
        <div className="flex items-center justify-center gap-1">
          <VortexButton
            variant="ghost"
            size="xs"
            icon={FileText}
            onClick={() => state.setSelectedInterchangeDetail(item)}
            title="Ver Acuse EIR Completo"
          />
          <VortexButton
            variant="ghost"
            size="xs"
            icon={AlertTriangle}
            onClick={() => {
              state.setDamageForm(prev => ({ ...prev, trailerInterchangeRecordId: item.id }));
              state.setShowDamageModal(true);
            }}
            title="Registrar Daño TIR"
          />
          {item.status === 'ACTIVO' && (
            <VortexButton
              variant="ghost"
              size="xs"
              icon={CheckCircle2}
              onClick={() => {
                state.setCloseForm(prev => ({ ...prev, interchangeId: item.id }));
                state.setShowCloseModal(true);
              }}
              title="Cerrar Intercambio"
            />
          )}
        </div>
      ),
    },
  ];
}

export function getDamageColumns(formatCurrency: (amount: number) => string) {
  return [
    {
      header: 'Intercambio ID',
      render: (d: TrailerDamageRecordDto) => (
        <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">#{d.trailerInterchangeRecordId}</span>
      ),
    },
    {
      header: 'Ubicación Anatómica',
      render: (d: TrailerDamageRecordDto) => (
        <span className="font-semibold text-[var(--vtx-textSecondary)]">{d.damageLocation.replace('_', ' ')}</span>
      ),
    },
    {
      header: 'Componente Específico',
      render: (d: TrailerDamageRecordDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">{d.specificComponent}</span>
      ),
    },
    {
      header: 'Severidad',
      render: (d: TrailerDamageRecordDto) => (
        <span className={`px-2 py-0.5 rounded text-[10px] font-bold ${
          d.damageSeverity === 'CRITICO' || d.damageSeverity === 'ESTRUCTURAL'
            ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
            : d.damageSeverity === 'MODERADO'
            ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
            : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]'
        }`}>
          {d.damageSeverity}
        </span>
      ),
    },
    {
      header: 'Responsable Deslindado',
      render: (d: TrailerDamageRecordDto) => (
        <span className="text-[var(--vtx-textSecondary)]">{d.responsibleParty.replace('_', ' ')}</span>
      ),
    },
    {
      header: 'Costo Estimado',
      align: 'right' as const,
      render: (d: TrailerDamageRecordDto) => (
        <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
          {formatCurrency(d.estimatedRepairCostUsd)}
        </span>
      ),
    },
    {
      header: 'Evidencia Foto',
      align: 'center' as const,
      render: (d: TrailerDamageRecordDto) => (
        d.hasPhotographicEvidence ? (
          <span className="text-[var(--vtx-semanticCryoText)] font-semibold flex items-center justify-center gap-1 text-[11px]">
            <Camera className="w-3.5 h-3.5" /> Adjunta
          </span>
        ) : (
          <span className="text-[var(--vtx-textMuted)] text-[11px] italic">Sin foto</span>
        )
      ),
    },
    {
      header: 'Comentarios Inspector',
      render: (d: TrailerDamageRecordDto) => (
        <span className="text-[var(--vtx-textMuted)] max-w-xs truncate block">{d.inspectorComments || 'Sin notas'}</span>
      ),
    },
  ];
}
