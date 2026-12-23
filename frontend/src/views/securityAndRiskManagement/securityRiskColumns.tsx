import { Truck, UserCheck } from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  type VortexDataTableColumn,
  type VortexThemeTokens,
} from '../../components/vortex';
import {
  AccidentClaimRecordItem,
  RemoteEngineCutProtocolItem,
} from '../../types/modular-engine';

interface ClaimColumnsOptions {
  tokens: VortexThemeTokens;
  onManageClaim: (claim: AccidentClaimRecordItem) => void;
}

export const getClaimColumns = ({
  tokens,
  onManageClaim,
}: ClaimColumnsOptions): VortexDataTableColumn<AccidentClaimRecordItem>[] => [
  {
    header: 'Folio / Siniestro',
    id: 'folio',
    render: (claim: AccidentClaimRecordItem) => (
      <div>
        <div className="font-bold" style={{ color: tokens.textPrimary }}>{claim.folio}</div>
        <div className="text-[11px] font-mono" style={{ color: tokens.textSecondary }}>{claim.insuranceClaimNumber}</div>
        <div className="text-[10px] truncate max-w-[150px]" style={{ color: tokens.textSecondary }}>{claim.insuranceCompany}</div>
      </div>
    ),
  },
  {
    header: 'Unidad / Operador',
    id: 'unit',
    render: (claim: AccidentClaimRecordItem) => (
      <div>
        <div className="font-semibold flex items-center gap-1" style={{ color: tokens.textPrimary }}>
          <Truck className="w-3.5 h-3.5 text-[var(--vtx-textMuted)]" />
          {claim.tractorEconomicNumber}
          {claim.trailer1EconomicNumber && <span style={{ color: tokens.textSecondary }}>/ {claim.trailer1EconomicNumber}</span>}
        </div>
        <div className="text-[11px] flex items-center gap-1 mt-0.5" style={{ color: tokens.textSecondary }}>
          <UserCheck className="w-3 h-3 text-[var(--vtx-textMuted)]" />
          {claim.operatorName}
        </div>
      </div>
    ),
  },
  {
    header: 'Incidente / Severidad',
    id: 'incident',
    render: (claim: AccidentClaimRecordItem) => (
      <div>
        <div className="font-medium" style={{ color: tokens.textPrimary }}>{claim.incidentType.replace(/_/g, ' ')}</div>
        <div className="flex items-center gap-1.5 mt-1">
          <span className={`px-1.5 py-0.5 rounded text-[10px] font-bold ${
            claim.severity === 'FATAL' ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]' :
            claim.severity === 'ALTO' ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]' :
            'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
          }`}>
            {claim.severity}
          </span>
          {claim.isCompanyAtFault && (
            <span className="text-[10px] text-[var(--vtx-semanticCritText)] font-medium">Culpa Empresa</span>
          )}
        </div>
      </div>
    ),
  },
  {
    header: 'Ubicación',
    id: 'location',
    render: (claim: AccidentClaimRecordItem) => (
      <div className="max-w-[180px]">
        <div className="truncate" style={{ color: tokens.textPrimary }} title={claim.locationDescription}>
          {claim.locationDescription}
        </div>
        <div className="text-[10px] font-mono" style={{ color: tokens.textSecondary }}>
          {new Date(claim.incidentDateUtc).toLocaleDateString('es-MX')}
        </div>
      </div>
    ),
  },
  {
    header: 'Costos Totales',
    id: 'costs',
    render: (claim: AccidentClaimRecordItem) => (
      <div>
        <div className="font-semibold" style={{ color: tokens.textPrimary }}>
          ${claim.totalIncidentCostMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </div>
        <div className="text-[10px]" style={{ color: tokens.textSecondary }}>
          Ded: ${claim.insuranceDeductibleCostMxn.toLocaleString('es-MX')}
        </div>
      </div>
    ),
  },
  {
    header: 'Cargo Operador',
    id: 'operatorCharge',
    render: (claim: AccidentClaimRecordItem) => (
      claim.withOperatorCharge ? (
        <span className="text-[var(--vtx-semanticCritText)] font-bold">
          ${claim.operatorChargeAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ) : (
        <span style={{ color: tokens.textSecondary }} className="italic">Sin cargo</span>
      )
    ),
  },
  {
    header: 'Estado Equipo',
    id: 'equipmentStatus',
    render: (claim: AccidentClaimRecordItem) => (
      <span className={`inline-block px-2 py-0.5 rounded text-[10px] font-medium ${
        claim.statusTractorEquipment === 'PERDIDA_TOTAL' ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]' :
        claim.statusTractorEquipment === 'EN_REPARACION_TALLER' ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]' :
        'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
      }`}>
        {claim.statusTractorEquipment.replace(/_/g, ' ')}
      </span>
    ),
  },
  {
    header: 'Estatus',
    id: 'status',
    render: (claim: AccidentClaimRecordItem) => (
      <VortexStatusBadge
        status={
          claim.status === 'REPORTADO' ? 'PENDIENTE' :
          claim.status === 'EN_TRAMITE' ? 'EN_PROCESO' :
          claim.status === 'INDEMNIZADO' ? 'ACTIVO' : 'COMPLETADO'
        }
      />
    ),
  },
  {
    header: 'Acción',
    id: 'actions',
    align: 'right',
    render: (claim: AccidentClaimRecordItem) => (
      <VortexButton
        size="xs"
        variant="secondary"
        onClick={() => onManageClaim(claim)}
      >
        Gestionar
      </VortexButton>
    ),
  },
];

interface EngineCutColumnsOptions {
  tokens: VortexThemeTokens;
  onRestoreCut: (cut: RemoteEngineCutProtocolItem) => void;
}

export const getEngineCutColumns = ({
  tokens,
  onRestoreCut,
}: EngineCutColumnsOptions): VortexDataTableColumn<RemoteEngineCutProtocolItem>[] => [
  {
    header: 'Folio Protocolo',
    id: 'folio',
    render: (cut: RemoteEngineCutProtocolItem) => (
      <span className="font-bold" style={{ color: tokens.textPrimary }}>{cut.folio}</span>
    ),
  },
  {
    header: 'Unidad Tracto',
    id: 'tractor',
    render: (cut: RemoteEngineCutProtocolItem) => (
      <span className="font-semibold flex items-center gap-1" style={{ color: tokens.textPrimary }}>
        <Truck className="w-3.5 h-3.5 text-[var(--vtx-textMuted)]" />
        {cut.tractorEconomicNumber}
      </span>
    ),
  },
  {
    header: 'Causa Disparo',
    id: 'trigger',
    render: (cut: RemoteEngineCutProtocolItem) => (
      <div>
        <span className="font-semibold text-[var(--vtx-semanticCritText)]">
          {cut.triggerReason.replace(/_/g, ' ')}
        </span>
        <div className="text-[10px] font-mono" style={{ color: tokens.textSecondary }}>{cut.executionType}</div>
      </div>
    ),
  },
  {
    header: 'Velocidad al Corte',
    id: 'speed',
    render: (cut: RemoteEngineCutProtocolItem) => (
      <span className={`px-2 py-0.5 rounded text-[10px] font-bold ${
        cut.currentSpeedKmHAtExecution <= 30
          ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
          : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
      }`}>
        {cut.currentSpeedKmHAtExecution.toFixed(1)} km/h
      </span>
    ),
  },
  {
    header: 'Ubicación de Corte',
    id: 'location',
    render: (cut: RemoteEngineCutProtocolItem) => (
      <div className="max-w-[200px]">
        <div className="truncate" style={{ color: tokens.textPrimary }} title={cut.locationDescriptionAtExecution}>
          {cut.locationDescriptionAtExecution}
        </div>
        <div className="text-[10px] font-mono" style={{ color: tokens.textSecondary }}>
          {cut.latitudeAtExecution}, {cut.longitudeAtExecution}
        </div>
      </div>
    ),
  },
  {
    header: 'Solicitante / Autoriza',
    id: 'requester',
    render: (cut: RemoteEngineCutProtocolItem) => (
      <div className="text-[11px]">
        <div className="font-medium" style={{ color: tokens.textPrimary }}>{cut.requestedBy}</div>
        <div style={{ color: tokens.textSecondary }}>{cut.authorizedBy}</div>
      </div>
    ),
  },
  {
    header: 'Estatus Corte',
    id: 'status',
    render: (cut: RemoteEngineCutProtocolItem) => (
      <span className={`px-2 py-0.5 rounded-full text-[10px] font-bold ${
        cut.status === 'BLOQUEADO_ACTIVO' ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] animate-pulse' :
        cut.status === 'RESTABLECIDO' ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' :
        'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]'
      }`}>
        {cut.status}
      </span>
    ),
  },
  {
    header: 'Acción',
    id: 'actions',
    align: 'right',
    render: (cut: RemoteEngineCutProtocolItem) => (
      cut.status === 'BLOQUEADO_ACTIVO' ? (
        <VortexButton
          size="xs"
          variant="primary"
          onClick={() => onRestoreCut(cut)}
        >
          Restablecer
        </VortexButton>
      ) : (
        <span style={{ color: tokens.textSecondary }} className="text-xs italic">Restablecido</span>
      )
    ),
  },
];
