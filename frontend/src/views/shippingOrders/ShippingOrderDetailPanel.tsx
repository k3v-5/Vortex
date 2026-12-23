import React from 'react';
import { VortexButton, useVortexI18n } from '../../components/vortex';
import { ShippingOrderDto } from '../../types/modular-engine';

export interface ShippingOrderDetailPanelProps {
  selectedOrder: ShippingOrderDto | null;
  onOpenAssignModal: () => void;
  onOpenDocumentModal: () => void;
  onOpenItemModal: () => void;
  onOpenSealModal: () => void;
  onReleaseAssignment: () => void;
  onRemoveCargoItem: (itemId: number) => void;
}

export const ShippingOrderDetailPanel: React.FC<ShippingOrderDetailPanelProps> = ({
  selectedOrder,
  onOpenAssignModal,
  onOpenDocumentModal,
  onOpenItemModal,
  onOpenSealModal,
  onReleaseAssignment,
  onRemoveCargoItem,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="bg-[var(--vtx-bgElevated)] rounded-2xl border border-[var(--vtx-borderStrong)] p-5 space-y-5">
      <div className="flex items-center justify-between pb-3 border-b border-[var(--vtx-borderStrong)]">
        <h3 className="font-bold text-[var(--vtx-textPrimary)] text-sm flex items-center gap-2">
          <span>📋</span> Expediente del Pedido
        </h3>
        {selectedOrder?.dispatchDigitalSealSha256 && (
          <VortexButton
            size="sm"
            variant="ghost"
            onClick={onOpenSealModal}
          >
            Ver Sello Digital
          </VortexButton>
        )}
      </div>

      {selectedOrder ? (
        <div className="space-y-4 text-xs">
          <div>
            <span className="text-[var(--vtx-textMuted)] uppercase tracking-wider block text-[10px]">Folio del Pedido</span>
            <span className="text-lg font-black font-mono text-[var(--vtx-textPrimary)]">{selectedOrder.folio}</span>
            <div className="text-[var(--vtx-textSecondary)] font-semibold mt-0.5">{selectedOrder.customerName}</div>
          </div>

          <div className="grid grid-cols-2 gap-3 p-3 rounded-xl bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)]">
            <div>
              <span className="text-[var(--vtx-textMuted)] text-[10px] block">Ruta & Tramo</span>
              <span className="text-[var(--vtx-textPrimary)] font-medium">{selectedOrder.routeDescription || 'N/A'}</span>
            </div>
            <div>
              <span className="text-[var(--vtx-textMuted)] text-[10px] block">Cita Carga</span>
              <span className="text-[var(--vtx-textPrimary)] font-medium">
                {new Date(selectedOrder.scheduledLoadingDate).toLocaleString()}
              </span>
            </div>
            <div>
              <span className="text-[var(--vtx-textMuted)] text-[10px] block">Peso & Volumen</span>
              <span className="text-[var(--vtx-textPrimary)] font-mono font-semibold">
                {selectedOrder.totalWeightKg.toLocaleString()} kg / {selectedOrder.totalVolumeM3} m³
              </span>
            </div>
            <div>
              <span className="text-[var(--vtx-textMuted)] text-[10px] block">Tarifa de Flete</span>
              <span className="text-[var(--vtx-semanticOkText)] font-mono font-bold">
                ${selectedOrder.freightRateAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}{' '}
                {selectedOrder.currency}
              </span>
            </div>
          </div>

          <div className="p-3 rounded-xl bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] space-y-2">
            <div className="flex items-center justify-between">
              <span className="text-[10px] font-bold text-[var(--vtx-textMuted)] uppercase tracking-wider">
                Asignación Vehicular Activa
              </span>
              {selectedOrder.status === 'Assigned' && (
                <VortexButton
                  size="sm"
                  variant="danger"
                  onClick={onReleaseAssignment}
                >
                  Liberar
                </VortexButton>
              )}
            </div>

            {selectedOrder.vehicleAssignments && selectedOrder.vehicleAssignments.length > 0 ? (
              <div className="space-y-1 font-mono text-xs">
                <div className="text-[var(--vtx-textPrimary)]">
                  Tractor: <strong className="text-[var(--vtx-semanticOkText)]">{selectedOrder.vehicleAssignments[0].tractorEconomicNumber}</strong> (Placas: {selectedOrder.vehicleAssignments[0].tractorPlateNumber})
                </div>
                <div className="text-[var(--vtx-textPrimary)]">
                  
                  {t('Remolque:')} <strong className="text-[var(--vtx-semanticOkText)]">{selectedOrder.vehicleAssignments[0].trailerEconomicNumber}</strong> ({selectedOrder.vehicleAssignments[0].trailerType})
                </div>
                <div className="text-[var(--vtx-textSecondary)] font-sans">
                  
                  {t('Operador:')} <strong>{selectedOrder.vehicleAssignments[0].driverFullName}</strong>
                </div>
                <div className="flex items-center gap-2 pt-1 text-[10px]">
                  {selectedOrder.vehicleAssignments[0].tractorHasActiveGps && (
                    <span className="text-[var(--vtx-semanticOkText)]">📡 GPS Activo</span>
                  )}
                  {selectedOrder.vehicleAssignments[0].tractorIsCtpatCertified && (
                    <span className="text-[var(--vtx-semanticCryoText)]">🛡️ Seguridad Certificado</span>
                  )}
                </div>
              </div>
            ) : (
              <div className="text-[var(--vtx-semanticWarnText)] font-medium py-1">
                ⚠️ Sin equipo vehicular asignado actualmente.
              </div>
            )}
          </div>

          <div className="space-y-2">
            <div className="flex items-center justify-between">
              <span className="text-[10px] font-bold text-[var(--vtx-textMuted)] uppercase tracking-wider">
                Partidas de Carga SAT ({selectedOrder.cargoItems?.length || 0})
              </span>
              <VortexButton
                size="sm"
                variant="ghost"
                onClick={onOpenItemModal}
              >
                
                {t('+ Agregar')}
              </VortexButton>
            </div>

            <div className="space-y-1.5 max-h-48 overflow-y-auto">
              {selectedOrder.cargoItems?.map((item) => (
                <div
                  key={item.id}
                  className="p-2 rounded bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] flex items-center justify-between text-[11px]"
                >
                  <div>
                    <div className="font-semibold text-[var(--vtx-textPrimary)]">{item.productName}</div>
                    <div className="text-[var(--vtx-textMuted)] font-mono text-[10px]">
                      Clave SAT: {item.satProductServiceCode} | {item.quantity} {item.unitOfMeasure} ({item.weightKg.toLocaleString()} kg)
                    </div>
                  </div>
                  <VortexButton
                    size="sm"
                    variant="ghost"
                    onClick={() => onRemoveCargoItem(item.id)}
                  >
                    ✕
                  </VortexButton>
                </div>
              ))}
            </div>
          </div>

          <div className="pt-3 border-t border-[var(--vtx-borderStrong)] flex items-center gap-2">
            <VortexButton
              variant="primary"
              className="flex-1"
              onClick={onOpenAssignModal}
            >
              Asignar Tráfico
            </VortexButton>
            <VortexButton
              variant="secondary"
              className="flex-1"
              onClick={onOpenDocumentModal}
            >
              Adjuntar Doc
            </VortexButton>
          </div>
        </div>
      ) : (
        <div className="text-center py-16 text-[var(--vtx-textMuted)] text-xs">
          Seleccione un pedido del listado para inspeccionar su expediente completo.
        </div>
      )}
    </div>
  );
};
