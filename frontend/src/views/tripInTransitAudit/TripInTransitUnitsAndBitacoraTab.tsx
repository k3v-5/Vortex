import React from 'react';
import {
  TripInTransitModificationDto,
  TripInTransitAuditLogDto,
} from '../../types/modular-engine';
import { VortexButton } from '../../components/vortex';
import { FileText } from 'lucide-react';

export interface TripInTransitUnitsAndBitacoraTabProps {
  activeTab: 'unidades' | 'bitacora';
  modifications: TripInTransitModificationDto[];
  auditLogs: TripInTransitAuditLogDto[];
  onOpenReleaseModal: () => void;
  onOpenBitacoraViewer: () => void;
}

export const TripInTransitUnitsAndBitacoraTab: React.FC<TripInTransitUnitsAndBitacoraTabProps> = ({
  activeTab,
  modifications,
  auditLogs,
  onOpenReleaseModal,
  onOpenBitacoraViewer,
}) => {
  if (activeTab === 'unidades') {
    return (
      <div className="space-y-4">
        <div className="flex justify-between items-center">
          <div>
            <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Monitor de Unidades y Operadores en Patio Sin Viajes Activos</h3>
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Disponibilidad operativa y trazabilidad de recursos listos para asignación.
            </p>
          </div>
          <VortexButton variant="primary" onClick={onOpenReleaseModal}>
            Liberar Recurso Sin Asignación
          </VortexButton>
        </div>

        <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] p-4 rounded-xl">
          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <div className="bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
              <span className="text-xs text-[var(--vtx-textMuted)] uppercase font-semibold">Tractores en Patio</span>
              <span className="text-2xl font-bold text-[var(--vtx-semanticOkText)] block mt-1">18 Unidades</span>
            </div>
            <div className="bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
              <span className="text-xs text-[var(--vtx-textMuted)] uppercase font-semibold">Remolques / Cajas Secas</span>
              <span className="text-2xl font-bold text-[var(--vtx-semanticCryoText)] block mt-1">29 Equipos</span>
            </div>
            <div className="bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
              <span className="text-xs text-[var(--vtx-textMuted)] uppercase font-semibold">Operadores Elegibles</span>
              <span className="text-2xl font-bold text-[var(--vtx-semanticCryoText)] block mt-1">14 Choferes</span>
            </div>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <div>
          <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Trazabilidad Criptográfica y Bitácora Oficial de Viaje</h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Historial cronológico de eventos, firmas de seguridad y liquidación operativa.
          </p>
        </div>
        <VortexButton
          variant="primary"
          icon={FileText}
          onClick={onOpenBitacoraViewer}
        >
          Ver e Imprimir Bitácora Oficial
        </VortexButton>
      </div>

      <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-4">
        <h4 className="text-sm font-bold text-[var(--vtx-textPrimary)] mb-3">
          Línea de Tiempo de Eventos y Firmas Digitales (Trip #{modifications[0]?.tripAssignmentId ?? '—'})
        </h4>
        <div className="space-y-3">
          {auditLogs.map((log) => (
            <div key={log.id} className="flex items-start gap-4 p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)]">
              <div className="w-8 h-8 rounded-full bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)] flex items-center justify-center font-bold text-xs shrink-0">
                ✓
              </div>
              <div className="flex-1 text-xs">
                <div className="flex justify-between items-center">
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">{log.actionType}</span>
                  <span className="text-[10px] text-[var(--vtx-textMuted)]">{new Date(log.eventTimestampUtc).toLocaleString()}</span>
                </div>
                <p className="text-[var(--vtx-textSecondary)] mt-1">{log.comments}</p>
                <div className="mt-2 flex gap-4 text-[10px] text-[var(--vtx-textMuted)]">
                  <span>Usuario: <strong className="text-[var(--vtx-textPrimary)]">{log.performedBy}</strong></span>
                  <span>Campo: <strong className="text-[var(--vtx-textPrimary)]">{log.fieldName}</strong></span>
                  <span className="font-mono text-[var(--vtx-semanticCryoText)]">Hash: {log.integrityHash ? `${log.integrityHash.substring(0, 20)}...` : 'N/A'}</span>
                </div>
              </div>
            </div>
          ))}
          {auditLogs.length === 0 && (
            <div className="text-center p-6 text-[var(--vtx-textMuted)] text-xs">
              No hay registros de bitácora previos para este viaje.
            </div>
          )}
        </div>
      </div>
    </div>
  );
};
