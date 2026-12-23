import React, { useMemo } from 'react';
import { VortexButton, VortexDataTable } from '../../components/vortex';
import { ShippingOrderDto } from '../../types/modular-engine';
import { getDocumentColumns } from './shippingOrderColumns';

export interface ShippingOrderDocumentsTabProps {
  selectedOrder: ShippingOrderDto | null;
  onOpenDocumentModal: () => void;
}

export const ShippingOrderDocumentsTab: React.FC<ShippingOrderDocumentsTabProps> = ({
  selectedOrder,
  onOpenDocumentModal,
}) => {
  const documentColumns = useMemo(() => getDocumentColumns(), []);

  return (
    <div className="bg-[var(--vtx-bgElevated)] rounded-2xl border border-[var(--vtx-borderStrong)] p-5">
      <div className="flex items-center justify-between pb-4 border-b border-[var(--vtx-borderStrong)]">
        <div>
          <h2 className="text-base font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
            <span>📑</span> Expediente Documental de Embarque & Facturas USA
          </h2>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Resguardo digital con sello criptográfico Control para cruce fronterizo y comprobación fiscal.
          </p>
        </div>
        {selectedOrder && (
          <VortexButton
            variant="primary"
            onClick={onOpenDocumentModal}
          >
            + Adjuntar Documento
          </VortexButton>
        )}
      </div>

      <div className="mt-4">
        <VortexDataTable
          columns={documentColumns}
          data={selectedOrder?.documentAttachments || []}
          emptyMessage="No hay archivos adjuntos en el expediente de este pedido."
        />
      </div>
    </div>
  );
};
