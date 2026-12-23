import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexStatusBadge,
  VortexCopyChip,
 useVortexI18n, } from '../../components/vortex';
import type { ProfitSharingMarbeteDto } from '../../types/modular-engine';

export interface MarbetesTabProps {
  marbetes: ProfitSharingMarbeteDto[];
  onOpenMarbeteModal: () => void;
}

export const MarbetesTab: React.FC<MarbetesTabProps> = ({
  marbetes,
  onOpenMarbeteModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell code="PTU-MAR" title={t('Mesa de Control de Marbetes, Firmas y Archivo de Expedientes')}>
      <div className="p-4 space-y-4">
        <div className="flex items-center justify-between">
          <p className="text-xs text-[color:var(--vtx-textMuted)]">
            Registro y resguardo físico y digital de recibos de utilidades firmados por trabajadores para auditoría laboral y Seguridad.
          </p>
          <VortexButton
            variant="primary"
            size="sm"
            onClick={onOpenMarbeteModal}
          >
            <Plus className="w-3.5 h-3.5 mr-1" /> Registrar Marbete
          </VortexButton>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-3">
          {marbetes.map((m) => (
            <div
              key={m.id}
              className="p-4 rounded-xl border border-[color:var(--vtx-borderDefault)] bg-[color:var(--vtx-bgElevated)] space-y-2 text-xs"
            >
              <div className="flex items-center justify-between">
                <span className="font-mono font-bold text-[color:var(--vtx-textPrimary)]">{m.marbeteFolio}</span>
                <VortexStatusBadge status={m.isSigned ? 'FIRMADO' : 'PENDIENTE'} />
              </div>

              <div className="text-sm font-bold text-[color:var(--vtx-textPrimary)]">{m.employeeFullName}</div>
              <div className="text-[11px] text-[color:var(--vtx-textMuted)] font-mono">{m.employeeNumber} &bull; {m.paymentMethod}</div>

              <div className="pt-2 border-t border-[color:var(--vtx-borderDefault)] flex items-center justify-between">
                <span className="text-[color:var(--vtx-textMuted)]">Monto Pagado:</span>
                <span className="font-bold text-[var(--vtx-semanticOkText)] font-mono">${m.amountPaid.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
              </div>

              <div className="text-[10px] text-[color:var(--vtx-textMuted)]">
                <div>Lote: {m.physicalReceiptBatchCode}</div>
                <div>{t('Ubicación:')} {m.boxArchiveLocation}</div>
                {m.signedByWitness && <div>Testigo: {m.signedByWitness}</div>}
              </div>

              {m.digitalFingerprintSha256 && (
                <div className="pt-1 flex items-center gap-1 text-[10px] text-[color:var(--vtx-textMuted)] font-mono truncate">
                  <span>Hash: {m.digitalFingerprintSha256.substring(0, 16)}...</span>
                  <VortexCopyChip value={m.digitalFingerprintSha256} />
                </div>
              )}
            </div>
          ))}
        </div>
      </div>
    </VortexBlockShell>
  );
};
