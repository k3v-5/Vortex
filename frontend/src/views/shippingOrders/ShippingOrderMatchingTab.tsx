import React from 'react';
import { VortexButton, useVortexI18n } from '../../components/vortex';
import { ShippingOrderListDto } from '../../types/modular-engine';

export interface ShippingOrderMatchingTabProps {
  pendingOrders: ShippingOrderListDto[];
  onSelectOrderToAssign: (orderId: number) => void;
}

export const ShippingOrderMatchingTab: React.FC<ShippingOrderMatchingTabProps> = ({
  pendingOrders,
  onSelectOrderToAssign,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="bg-[var(--vtx-bgElevated)] rounded-2xl border border-[var(--vtx-borderStrong)] p-5">
      <h2 className="text-base font-bold text-[var(--vtx-textPrimary)] mb-2 flex items-center gap-2">
        <span>🚛</span> Mesa de Despacho & Asignación Rápida de Equipo Vehicular
      </h2>
      <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
        Validación de compatibilidad de tractores, cajas secas/refrigeradas y operadores de flota.
      </p>

      <div className="space-y-4">
        {pendingOrders.map((p) => (
          <div
            key={p.id}
            className="p-4 rounded-xl bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] flex flex-col md:flex-row md:items-center justify-between gap-4"
          >
            <div>
              <div className="flex items-center gap-2">
                <span className="font-mono font-bold text-[var(--vtx-textPrimary)] text-sm">{p.folio}</span>
                <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] font-bold">
                  Pendiente de Asignación
                </span>
                {p.requiresUsaCommercialInvoice && (
                  <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] font-bold">
                    Factura USA Requerida
                  </span>
                )}
              </div>
              <div className="text-xs text-[var(--vtx-textSecondary)] font-semibold mt-1">{p.customerName}</div>
              <div className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
                
                {t('Ruta:')} {p.routeDescription} | Peso: {p.totalWeightKg.toLocaleString()} kg | Cita: {new Date(p.scheduledLoadingDate).toLocaleString()}
              </div>
            </div>

            <div className="flex items-center gap-2">
              <VortexButton
                variant="primary"
                onClick={() => onSelectOrderToAssign(p.id)}
              >
                Asignar Tracto & Remolque
              </VortexButton>
            </div>
          </div>
        ))}

        {pendingOrders.length === 0 && (
          <div className="text-center py-12 text-[var(--vtx-textMuted)] text-xs">
            No hay pedidos pendientes de asignación en este momento.
          </div>
        )}
      </div>
    </div>
  );
};
