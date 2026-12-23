import React from 'react';
import {
  type PurchaseRequisitionDto,
  RequisitionStatus,
} from './types';
import { VortexButton, useVortexI18n } from '../../components/vortex';
import { getReqStatusBadge } from './procurementColumns';

interface FulfillmentTabProps {
  requisitions: PurchaseRequisitionDto[];
  onOpenFulfillModal: (req: PurchaseRequisitionDto) => void;
}

export const FulfillmentTab: React.FC<FulfillmentTabProps> = ({
  requisitions,
  onOpenFulfillModal,
}) => {
  const { t } = useVortexI18n();
  const pendingRequisitions = requisitions.filter(
    (r) => r.status !== RequisitionStatus.Cancelada && r.status !== RequisitionStatus.SurtidaTotal
  );

  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <h2 className="text-lg font-semibold text-[color:var(--vtx-textPrimary)] text-[var(--vtx-textPrimary)]">
          Surtido y Entrega de Requisiciones en Almacén
        </h2>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        {pendingRequisitions.length === 0 ? (
          <div className="col-span-2 p-8 text-center text-[color:var(--vtx-textMuted)] border rounded-xl">
            No hay requisiciones pendientes de surtir.
          </div>
        ) : (
          pendingRequisitions.map((r) => (
            <div
              key={r.id}
              className="p-4 rounded-xl border border-[color:var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] bg-[color:var(--vtx-bgElevated)] shadow-sm space-y-3"
            >
              <div className="flex justify-between items-start">
                <div>
                  <span className="font-mono text-xs text-[color:var(--vtx-textMuted)]">{r.folio}</span>
                  <h4 className="font-semibold text-[color:var(--vtx-textPrimary)] text-[var(--vtx-textPrimary)]">
                    {r.requestedByEmployeeName}
                  </h4>
                  <p className="text-xs text-[color:var(--vtx-textMuted)]">{r.justification}</p>
                </div>
                {getReqStatusBadge(r.status)}
              </div>

              <div className="space-y-2 pt-2 border-t border-[color:var(--vtx-borderDefault)] text-xs">
                {r.items.map((it) => (
                  <div
                    key={it.id}
                    className="flex justify-between items-center p-2 rounded-lg bg-[color:var(--vtx-bgSubtle)]"
                  >
                    <div>
                      <span className="font-medium text-[color:var(--vtx-textPrimary)] text-[var(--vtx-textPrimary)]">
                        {it.description}
                      </span>
                      <span className="text-[color:var(--vtx-textMuted)] block">{t('Código:')} {it.itemCode}</span>
                    </div>
                    <div className="text-right">
                      <span className="font-semibold text-[color:var(--vtx-semanticCryoText)]">
                        {it.quantityFilled} / {it.quantityRequested} {it.unitOfMeasure}
                      </span>
                    </div>
                  </div>
                ))}
              </div>

              <div className="flex justify-end pt-2">
                <VortexButton
                  variant="primary"
                  size="sm"
                  onClick={() => onOpenFulfillModal(r)}
                >
                  Registrar Surtido
                </VortexButton>
              </div>
            </div>
          ))
        )}
      </div>
    </div>
  );
};
