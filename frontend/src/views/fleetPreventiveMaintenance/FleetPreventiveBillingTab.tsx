import React from 'react';
import { Plus } from 'lucide-react';
import { MaintenanceBillableOrderDto } from '../../types/modular-engine';
import {
  VortexButton,
  VortexEnterpriseDataGrid,
  VortexDataGridColumn, useVortexI18n,
} from '../../components/vortex';

interface FleetPreventiveBillingTabProps {
  billableOrders: MaintenanceBillableOrderDto[];
  selectedBillableOrder: MaintenanceBillableOrderDto | null;
  billableColumns: VortexDataGridColumn<MaintenanceBillableOrderDto>[];
  onOpenBillableOrderModal: () => void;
  onOpenAddPartModal: (orderId: number) => void;
}

export const FleetPreventiveBillingTab: React.FC<FleetPreventiveBillingTabProps> = ({
  billableOrders,
  selectedBillableOrder,
  billableColumns,
  onOpenBillableOrderModal,
  onOpenAddPartModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-6">
      <div className="flex justify-between items-center">
        <div>
          <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
            Órdenes de Mantenimiento Facturables a Terceros
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">Gestión de cobro a clientes externos, refacciones asociadas y timbrado CFDI.</p>
        </div>
        <VortexButton
          variant="primary"
          size="sm"
          onClick={onOpenBillableOrderModal}
        >
          <Plus className="w-4 h-4 mr-1.5" />
          Nueva Orden Facturable
        </VortexButton>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-2">
          <VortexEnterpriseDataGrid
            columns={billableColumns}
            data={billableOrders}
            rowKey="id"
          />
        </div>

        <div className="p-4 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] space-y-3">
          <div className="flex justify-between items-center border-b border-[var(--vtx-borderDefault)] pb-2">
            <div>
              <h4 className="font-bold text-sm text-[var(--vtx-textPrimary)]">
                Refacciones Asociadas
              </h4>
              <p className="text-xs text-[var(--vtx-textMuted)]">{selectedBillableOrder?.workOrderFolio} - {selectedBillableOrder?.clientName}</p>
            </div>
            {selectedBillableOrder && (
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => onOpenAddPartModal(selectedBillableOrder.id)}
              >
                <Plus className="w-3.5 h-3.5 mr-1" />
                Refacción
              </VortexButton>
            )}
          </div>

          <div className="space-y-3 max-h-[420px] overflow-y-auto">
            {selectedBillableOrder?.associatedParts.map((p) => (
              <div
                key={p.id}
                className="p-3 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] text-xs space-y-1"
              >
                <div className="flex justify-between font-semibold text-[var(--vtx-textPrimary)]">
                  <span>{p.partNumber} - {p.brand}</span>
                  <span className="text-[var(--vtx-semanticOkText)] font-bold">
                    ${p.lineSubtotal.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </span>
                </div>
                <div className="text-[var(--vtx-textMuted)]">{p.partDescription}</div>
                <div className="text-[var(--vtx-textMuted)] flex justify-between">
                  <span>Cant: {p.quantity} {p.unitOfMeasure}</span>
                  <span>{t('Ubicación:')} {p.warehouseLocationCode}</span>
                </div>
                {p.isOemCertified && (
                  <span className="inline-block px-1.5 py-0.5 rounded text-[10px] bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] font-medium">
                    Certificada OEM
                  </span>
                )}
              </div>
            ))}
            {(!selectedBillableOrder?.associatedParts || selectedBillableOrder.associatedParts.length === 0) && (
              <p className="text-xs text-[var(--vtx-textMuted)] py-6 text-center">
                No hay refacciones asociadas a esta orden.
              </p>
            )}
          </div>
        </div>
      </div>
    </div>
  );
};
