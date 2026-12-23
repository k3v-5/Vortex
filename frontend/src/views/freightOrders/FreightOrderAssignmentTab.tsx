import React from 'react';
import { VortexButton } from '../../components/vortex';
import type { CustomerFreightOrderDto } from '../../types/modular-engine';
import { getStatusBadge } from './freightOrderConstants';

interface FreightOrderAssignmentTabProps {
  pendingAssignmentOrders: CustomerFreightOrderDto[];
  onOpenAssignModal: (order: CustomerFreightOrderDto) => void;
}

export const FreightOrderAssignmentTab: React.FC<FreightOrderAssignmentTabProps> = ({
  pendingAssignmentOrders,
  onOpenAssignModal,
}) => {
  return (
    <div className="space-y-4">
      <div className="p-4 bg-[color:var(--vtx-semanticWarnBg)] border border-[color:var(--vtx-semanticWarnBorder)] rounded-lg flex items-center justify-between">
        <div>
          <h3 className="text-sm font-bold text-[color:var(--vtx-semanticWarnText)]">
            Mesa de Control: Pedidos Confirmados por Asignar Unidad
          </h3>
          <p className="text-xs text-[color:var(--vtx-semanticWarnText)] mt-0.5">
            Pedidos comerciales validados con sello digital que requieren asignación de Tractor, Remolque y Operador para habilitar la salida a patio.
          </p>
        </div>
        <span className="text-xl font-extrabold text-[color:var(--vtx-semanticWarnText)]">
          {pendingAssignmentOrders.length}
        </span>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
        {pendingAssignmentOrders.length === 0 ? (
          <div className="col-span-3 text-center py-12 text-[color:var(--vtx-textMuted)]">
            No hay pedidos pendientes de asignación en este momento.
          </div>
        ) : (
          pendingAssignmentOrders.map((po) => (
            <div
              key={po.id}
              className="border border-[color:var(--vtx-borderDefault)] rounded-xl p-4 hover:shadow-md transition-shadow bg-[var(--vtx-bgSurface)] flex flex-col justify-between"
            >
              <div>
                <div className="flex items-center justify-between">
                  <span className="font-extrabold text-[color:var(--vtx-semanticCryoText)] text-base">{po.folio}</span>
                  {getStatusBadge(po.status)}
                </div>
                <div className="text-sm font-semibold text-[color:var(--vtx-textPrimary)] mt-2">{po.customerName}</div>
                <div className="text-xs text-[color:var(--vtx-textMuted)]">
                  Booking: {po.bookingReference || 'N/A'} • OC: {po.customerPurchaseOrder || 'N/A'}
                </div>

                <div className="mt-3 p-2.5 bg-[color:var(--vtx-bgSubtle)] rounded-lg text-xs space-y-1">
                  <div className="flex justify-between">
                    <span className="text-[color:var(--vtx-textMuted)]">Carga:</span>
                    <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{po.cargoType}</span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[color:var(--vtx-textMuted)]">Peso Total:</span>
                    <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{po.totalWeightKg.toLocaleString()} kg</span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[color:var(--vtx-textMuted)]">Fecha Carga:</span>
                    <span className="font-semibold text-[color:var(--vtx-textPrimary)]">
                      {new Date(po.scheduledLoadingDateUtc).toLocaleDateString()}
                    </span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[color:var(--vtx-textMuted)]">Origen &rarr; Destino:</span>
                    <span className="font-semibold text-[color:var(--vtx-semanticCryoText)] truncate max-w-[180px]">
                      {po.originLocationName} &rarr; {po.destinationLocationName}
                    </span>
                  </div>
                </div>
              </div>

              <div className="mt-4 pt-3 border-t border-[color:var(--vtx-borderDefault)] flex items-center justify-between">
                <span className="text-sm font-bold text-[color:var(--vtx-textPrimary)]">
                  ${po.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
                </span>
                <VortexButton
                  variant="primary"
                  size="xs"
                  onClick={() => onOpenAssignModal(po)}
                >
                  Asignar Unidad
                </VortexButton>
              </div>
            </div>
          ))
        )}
      </div>
    </div>
  );
};
