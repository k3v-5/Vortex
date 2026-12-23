import React from 'react';
import { VortexButton, useVortexI18n } from '../../components/vortex';
import { ShippingOrderDto } from '../../types/modular-engine';

export interface ShippingOrderMachineryTabProps {
  selectedOrder: ShippingOrderDto | null;
  onOpenMachineryModal: () => void;
}

export const ShippingOrderMachineryTab: React.FC<ShippingOrderMachineryTabProps> = ({
  selectedOrder,
  onOpenMachineryModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="bg-[var(--vtx-bgElevated)] rounded-2xl border border-[var(--vtx-borderStrong)] p-5">
      <div className="flex items-center justify-between pb-4 border-b border-[var(--vtx-borderStrong)]">
        <div>
          <h2 className="text-base font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
            <span>🚜</span> Carga Pesada & Maquinaria Especializada
          </h2>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Control de equipo extradimensionado, permisos SICT de sobredimensión y vehículos piloto escolta.
          </p>
        </div>
        {selectedOrder && (
          <VortexButton
            variant="primary"
            onClick={onOpenMachineryModal}
          >
            + Registrar Ficha de Maquinaria
          </VortexButton>
        )}
      </div>

      {selectedOrder?.machinerySpec ? (
        <div className="mt-4 p-4 rounded-xl bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] space-y-3">
          <div className="grid grid-cols-2 md:grid-cols-4 gap-4 text-xs">
            <div>
              <span className="text-[var(--vtx-textMuted)] block">Tipo Maquinaria</span>
              <strong className="text-[var(--vtx-textPrimary)] text-sm">{selectedOrder.machinerySpec.machineryType}</strong>
            </div>
            <div>
              <span className="text-[var(--vtx-textMuted)] block">Marca / Modelo</span>
              <strong className="text-[var(--vtx-textPrimary)] text-sm">{selectedOrder.machinerySpec.brand} {selectedOrder.machinerySpec.model}</strong>
            </div>
            <div>
              <span className="text-[var(--vtx-textMuted)] block">Peso Operativo</span>
              <strong className="text-[var(--vtx-semanticWarnText)] text-sm">{selectedOrder.machinerySpec.operatingWeightTons} Toneladas</strong>
            </div>
            <div>
              <span className="text-[var(--vtx-textMuted)] block">{t('Número de Serie')}</span>
              <strong className="text-[var(--vtx-textSecondary)] font-mono">{selectedOrder.machinerySpec.serialNumber || 'N/A'}</strong>
            </div>
          </div>

          <div className="grid grid-cols-3 gap-4 text-xs pt-2 border-t border-[var(--vtx-borderDefault)]">
            <div>
              <span className="text-[var(--vtx-textMuted)] block">Dimensiones (L x A x H)</span>
              <span className="text-[var(--vtx-textSecondary)] font-mono">
                {selectedOrder.machinerySpec.lengthMeters}m x {selectedOrder.machinerySpec.widthMeters}m x {selectedOrder.machinerySpec.heightMeters}m
              </span>
            </div>
            <div>
              <span className="text-[var(--vtx-textMuted)] block">Permiso Sobredimensión SICT</span>
              <span className="text-[var(--vtx-semanticOkText)] font-mono font-bold">
                {selectedOrder.machinerySpec.overweightPermitFolio || 'EXENTO'}
              </span>
            </div>
            <div>
              <span className="text-[var(--vtx-textMuted)] block">Vehículo Piloto / Escolta</span>
              <span className="text-[var(--vtx-semanticCritText)] font-mono font-bold">
                {selectedOrder.machinerySpec.escortFolio || 'NO REQUERIDO'}
              </span>
            </div>
          </div>

          <div className="pt-2 border-t border-[var(--vtx-borderDefault)] text-xs">
            <span className="text-[var(--vtx-textMuted)] block">Requerimientos de Amarre & Sujeción</span>
            <p className="text-[var(--vtx-textSecondary)] mt-1">{selectedOrder.machinerySpec.specialTiedownRequirements}</p>
          </div>
        </div>
      ) : (
        <div className="text-center py-10 text-[var(--vtx-textMuted)] text-xs">
          {selectedOrder
            ? 'Este pedido no cuenta con ficha técnica de maquinaria asignada.'
            : 'Seleccione un pedido para ver o registrar la ficha de maquinaria.'}
        </div>
      )}
    </div>
  );
};
