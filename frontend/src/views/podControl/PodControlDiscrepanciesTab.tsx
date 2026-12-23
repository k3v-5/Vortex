import React from 'react';
import {
  PodTripMasterDto,
  PodDeliveryDiscrepancyDto,
  DeliveryDiscrepancyType,
} from '../../types/modular-engine';
import { VortexButton } from '../../components/vortex';
import {
  AlertTriangle,
  CheckCircle2,
  FileSignature,
} from 'lucide-react';

interface PodControlDiscrepanciesTabProps {
  selectedDossier: PodTripMasterDto | null;
  onOpenNewDiscrepancy: (d: PodTripMasterDto) => void;
  onOpenResolveDiscrepancy: (disc: PodDeliveryDiscrepancyDto) => void;
}

export const PodControlDiscrepanciesTab: React.FC<PodControlDiscrepanciesTabProps> = ({
  selectedDossier,
  onOpenNewDiscrepancy,
  onOpenResolveDiscrepancy,
}) => {
  return (
    <div className="mt-4 space-y-4">
      <div className="flex items-center justify-between bg-[var(--vtx-bgElevated)] p-3 rounded-xl border border-[var(--vtx-borderDefault)] text-xs">
        <div>
          <span className="text-[var(--vtx-textMuted)]">Discrepancias del Expediente: </span>
          <strong className="text-[var(--vtx-textPrimary)] font-mono">{selectedDossier?.folio}</strong>
        </div>
        <VortexButton
          size="xs"
          variant="danger"
          icon={AlertTriangle}
          onClick={() => {
            if (selectedDossier) onOpenNewDiscrepancy(selectedDossier);
          }}
        >
          Registrar Nueva Merma
        </VortexButton>
      </div>

      <div className="space-y-3">
        {selectedDossier?.discrepancies && selectedDossier.discrepancies.length > 0 ? (
          selectedDossier.discrepancies.map((disc) => (
            <div
              key={disc.id}
              className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] rounded-xl p-4 flex flex-col md:flex-row md:items-center justify-between gap-4"
            >
              <div className="space-y-1">
                <div className="flex items-center gap-2">
                  <span className="px-2 py-0.5 rounded text-[10px] font-bold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">
                    {disc.discrepancyType === DeliveryDiscrepancyType.FaltanteMercancia
                      ? 'Faltante de Mercancía'
                      : disc.discrepancyType === DeliveryDiscrepancyType.DanoOMercanciaRota
                      ? 'Daño o Mercancía Rota'
                      : disc.discrepancyType === DeliveryDiscrepancyType.SelloSeguridadViolado
                      ? 'Sello Seguridad Violado'
                      : 'Rechazo de Carga'}
                  </span>
                  <span className="font-mono text-xs text-[var(--vtx-textPrimary)] font-semibold">{disc.productSku}</span>
                  <span className="text-xs text-[var(--vtx-textMuted)]">• {disc.productDescription}</span>
                </div>

                <div className="text-xs text-[var(--vtx-textMuted)] flex items-center gap-4 mt-1">
                  <span>
                    Esperado: <strong className="text-[var(--vtx-textPrimary)]">{disc.expectedQuantity} {disc.unitOfMeasure}</strong>
                  </span>
                  <span>
                    Entregado: <strong className="text-[var(--vtx-textPrimary)]">{disc.deliveredQuantity} {disc.unitOfMeasure}</strong>
                  </span>
                  <span>
                    Faltante / Daño: <strong className="text-[var(--vtx-semanticCritText)]">{disc.shortageQuantity} {disc.unitOfMeasure}</strong>
                  </span>
                  <span>
                    Pérdida Estimada:{' '}
                    <strong className="text-[var(--vtx-semanticWarnText)]">
                      ${disc.estimatedLossAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </strong>
                  </span>
                </div>

                <p className="text-xs text-[var(--vtx-textMuted)] italic">"{disc.discrepancyNotes}"</p>

                {disc.isResolved && (
                  <div className="text-[11px] text-[var(--vtx-semanticOkText)] bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] px-2 py-1 rounded mt-1">
                    Resuelto: {disc.resolutionNotes} (por {disc.resolvedByUsername})
                  </div>
                )}
              </div>

              <div className="flex items-center gap-2 flex-shrink-0">
                {disc.isResolved ? (
                  <span className="px-3 py-1 bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] rounded-lg text-xs font-semibold border border-[var(--vtx-semanticOkBorder)] flex items-center gap-1">
                    <CheckCircle2 className="w-3.5 h-3.5" /> RESUELTO
                  </span>
                ) : (
                  <VortexButton
                    size="xs"
                    variant="primary"
                    icon={FileSignature}
                    onClick={() => onOpenResolveDiscrepancy(disc)}
                  >
                    Resolver Aclaración
                  </VortexButton>
                )}
              </div>
            </div>
          ))
        ) : (
          <div className="text-center py-12 text-[var(--vtx-textMuted)] text-xs bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)]">
            Cero discrepancias registradas en este expediente. Entrega en orden.
          </div>
        )}
      </div>
    </div>
  );
};
