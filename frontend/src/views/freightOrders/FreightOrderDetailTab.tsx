import React from 'react';
import {
  ShieldCheck as ShieldCheckIcon,
  Boxes as BoxesIcon,
  DollarSign as DollarSignIcon,
  Paperclip as PaperclipIcon,
  FileText as FileTextIcon,
  Plus as PlusIcon,
} from 'lucide-react';
import {
  VortexButton,
  VortexDataTable,
  type VortexDataTableColumn, useVortexI18n,
} from '../../components/vortex';
import type {
  CustomerFreightOrderDto,
  FreightOrderItemProductDto,
  FreightOrderCommercialChargeDto,
} from '../../types/modular-engine';
import { getStatusBadge, getCargoTypeBadge } from './freightOrderConstants';

interface FreightOrderDetailTabProps {
  selectedOrder: CustomerFreightOrderDto | null;
  onOpenConfirmModal: () => void;
  onOpenAssignModal: () => void;
  onOpenDeliverModal: () => void;
  onOpenInvoiceModal: () => void;
  onOpenAddProductModal: () => void;
  onOpenAddChargeModal: () => void;
  onOpenAddAttachmentModal: () => void;
  productsColumns: VortexDataTableColumn<FreightOrderItemProductDto>[];
  chargesColumns: VortexDataTableColumn<FreightOrderCommercialChargeDto>[];
}

export const FreightOrderDetailTab: React.FC<FreightOrderDetailTabProps> = ({
  selectedOrder,
  onOpenConfirmModal,
  onOpenAssignModal,
  onOpenDeliverModal,
  onOpenInvoiceModal,
  onOpenAddProductModal,
  onOpenAddChargeModal,
  onOpenAddAttachmentModal,
  productsColumns,
  chargesColumns,
}) => {
  const { t } = useVortexI18n();
  if (!selectedOrder) {
    return (
      <div className="text-center py-12 text-[color:var(--vtx-textMuted)]">
        Seleccione un pedido para ver su detalle integral.
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <div className="flex flex-col md:flex-row md:items-center justify-between gap-4 p-4 bg-[color:var(--vtx-bgSubtle)] border border-[color:var(--vtx-borderDefault)] rounded-xl">
        <div>
          <div className="flex items-center gap-2">
            <h2 className="text-xl font-extrabold text-[color:var(--vtx-textPrimary)]">{selectedOrder.folio}</h2>
            {getStatusBadge(selectedOrder.status)}
            {getCargoTypeBadge(selectedOrder.cargoType)}
          </div>
          <p className="text-xs text-[color:var(--vtx-textMuted)] mt-1">
            
            {t('Cliente:')} <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{selectedOrder.customerName}</span> • Convenio:{' '}
            <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{selectedOrder.commercialAgreementCode || 'General'}</span>
          </p>
        </div>

        <div className="flex items-center gap-2 flex-wrap">
          {(selectedOrder.status === 'Borrador' || selectedOrder.status === 1) && (
            <VortexButton
              variant="success"
              size="sm"
              onClick={onOpenConfirmModal}
            >
              Confirmar Pedido con Folio de Control
            </VortexButton>
          )}

          {(selectedOrder.status === 'ConfirmadoPendienteAsignar' || selectedOrder.status === 2) && (
            <VortexButton
              variant="primary"
              size="sm"
              onClick={onOpenAssignModal}
            >
              Asignar Tractor & Chofer
            </VortexButton>
          )}

          {(selectedOrder.status === 'EnTransito' || selectedOrder.status === 4) && (
            <VortexButton
              variant="cryo"
              size="sm"
              onClick={onOpenDeliverModal}
            >
              Marcar Entrega de Carga
            </VortexButton>
          )}

          {(selectedOrder.status === 'EntregadoPendienteFacturar' || selectedOrder.status === 5) && (
            <VortexButton
              variant="success"
              size="sm"
              onClick={onOpenInvoiceModal}
            >
              Generar Factura CFDI 4.0
            </VortexButton>
          )}
        </div>
      </div>

      {selectedOrder.confirmationDigitalSealSha256 && (
        <div className="p-3 bg-[color:var(--vtx-semanticOkBg)] border border-[color:var(--vtx-semanticOkBorder)] rounded-lg text-xs flex items-center justify-between">
          <div className="flex items-center gap-2">
            <ShieldCheckIcon className="w-4 h-4 text-[color:var(--vtx-semanticOkText)] flex-shrink-0" />
            <span className="font-semibold text-[color:var(--vtx-semanticOkText)]">Sello Digital Criptográfico Control:</span>
            <span className="font-mono text-[color:var(--vtx-semanticOkText)] truncate max-w-xl">
              {selectedOrder.confirmationDigitalSealSha256}
            </span>
          </div>
          <span className="text-[color:var(--vtx-semanticOkText)] font-bold uppercase text-[10px]">Certificado</span>
        </div>
      )}

      <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
        <div className="p-4 border border-[color:var(--vtx-borderDefault)] rounded-xl space-y-2 text-xs">
          <span className="font-bold text-[color:var(--vtx-textSecondary)] uppercase tracking-wider block">Ruta & Logística</span>
          <div className="flex justify-between">
            <span className="text-[color:var(--vtx-textMuted)]">{t('Origen:')}</span>
            <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{selectedOrder.originLocationName}</span>
          </div>
          <div className="flex justify-between">
            <span className="text-[color:var(--vtx-textMuted)]">Dirección Origen:</span>
            <span className="font-medium text-[color:var(--vtx-textSecondary)] truncate max-w-[180px]">{selectedOrder.originAddress}</span>
          </div>
          <div className="flex justify-between">
            <span className="text-[color:var(--vtx-textMuted)]">{t('Destino:')}</span>
            <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{selectedOrder.destinationLocationName}</span>
          </div>
          <div className="flex justify-between">
            <span className="text-[color:var(--vtx-textMuted)]">Distancia Estimada:</span>
            <span className="font-semibold text-[color:var(--vtx-semanticCryoText)]">{selectedOrder.estimatedKm} km</span>
          </div>
          <div className="flex justify-between">
            <span className="text-[color:var(--vtx-textMuted)]">Modalidad:</span>
            <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{selectedOrder.isFullTrip ? 'Viaje Completo (FTL)' : 'Consolidado (LTL)'}</span>
          </div>
        </div>

        <div className="p-4 border border-[color:var(--vtx-borderDefault)] rounded-xl space-y-2 text-xs">
          <span className="font-bold text-[color:var(--vtx-textSecondary)] uppercase tracking-wider block">Despacho & Unidad</span>
          <div className="flex justify-between">
            <span className="text-[color:var(--vtx-textMuted)]">Orden de Asignación:</span>
            <span className="font-semibold text-[color:var(--vtx-semanticCryoText)]">{selectedOrder.assignmentOrderFolio || 'Pendiente'}</span>
          </div>
          <div className="flex justify-between">
            <span className="text-[color:var(--vtx-textMuted)]">Tractor:</span>
            <span className="font-bold text-[color:var(--vtx-textPrimary)]">{selectedOrder.assignedTractorCode || 'N/A'}</span>
          </div>
          <div className="flex justify-between">
            <span className="text-[color:var(--vtx-textMuted)]">{t('Remolque:')}</span>
            <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{selectedOrder.assignedTrailerCode || 'N/A'}</span>
          </div>
          <div className="flex justify-between">
            <span className="text-[color:var(--vtx-textMuted)]">{t('Operador:')}</span>
            <span className="font-semibold text-[color:var(--vtx-textPrimary)] truncate max-w-[170px]">{selectedOrder.assignedDriverFullName || 'N/A'}</span>
          </div>
          <div className="flex justify-between">
            <span className="text-[color:var(--vtx-textMuted)]">Factura CFDI / UUID:</span>
            <span className="font-mono text-[color:var(--vtx-semanticOkText)] truncate max-w-[170px]">{selectedOrder.invoiceUuid || 'Sin timbrar'}</span>
          </div>
        </div>

        <div className="p-4 border border-[color:var(--vtx-borderDefault)] rounded-xl space-y-2 text-xs bg-[color:var(--vtx-bgSubtle)]">
          <span className="font-bold text-[color:var(--vtx-textSecondary)] uppercase tracking-wider block">Liquidación LIVA 1-A</span>
          <div className="flex justify-between">
            <span className="text-[color:var(--vtx-textMuted)]">Tarifa Flete (Subtotal):</span>
            <span className="font-semibold text-[color:var(--vtx-textPrimary)]">
              ${selectedOrder.freightRateAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
            </span>
          </div>
          <div className="flex justify-between">
            <span className="text-[color:var(--vtx-textMuted)]">IVA Trasladado ({selectedOrder.vatPercentage}%):</span>
            <span className="font-semibold text-[color:var(--vtx-textPrimary)]">
              +${selectedOrder.vatAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
            </span>
          </div>
          <div className="flex justify-between text-[color:var(--vtx-semanticCritText)]">
            <span>Retención Fiscal SAT ({selectedOrder.vatRetentionPercentage}%):</span>
            <span className="font-semibold">
              -${selectedOrder.vatRetentionAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
            </span>
          </div>
          <div className="pt-2 border-t border-[color:var(--vtx-borderDefault)] flex justify-between font-bold text-sm text-[color:var(--vtx-textPrimary)]">
            <span>Total Neto Flete:</span>
            <span className="text-[color:var(--vtx-semanticCryoText)]">
              ${selectedOrder.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {selectedOrder.currency}
            </span>
          </div>
        </div>
      </div>

      <div className="space-y-3">
        <div className="flex items-center justify-between">
          <div className="flex items-center gap-2">
            <BoxesIcon className="w-5 h-5 text-[color:var(--vtx-semanticCryoText)]" />
            <h3 className="text-sm font-bold text-[color:var(--vtx-textPrimary)]">
              Desglose de Mercancías Transportadas ({selectedOrder.products.length})
            </h3>
          </div>
          <VortexButton
            variant="secondary"
            size="xs"
            icon={PlusIcon}
            onClick={onOpenAddProductModal}
          >
            Agregar Mercancía SAT
          </VortexButton>
        </div>

        <VortexDataTable
          columns={productsColumns}
          data={selectedOrder.products}
          emptyMessage="No se han desglosado mercancías para este pedido."
        />
      </div>

      <div className="space-y-3">
        <div className="flex items-center justify-between">
          <div className="flex items-center gap-2">
            <DollarSignIcon className="w-5 h-5 text-[color:var(--vtx-semanticOkText)]" />
            <h3 className="text-sm font-bold text-[color:var(--vtx-textPrimary)]">
              Cargos Comerciales e Importes Adicionales ({selectedOrder.charges.length})
            </h3>
          </div>
          <VortexButton
            variant="secondary"
            size="xs"
            icon={PlusIcon}
            onClick={onOpenAddChargeModal}
          >
            Agregar Cargo Comercial
          </VortexButton>
        </div>

        <VortexDataTable
          columns={chargesColumns}
          data={selectedOrder.charges}
          emptyMessage="No hay cargos comerciales adicionales registrados."
        />
      </div>

      <div className="space-y-3">
        <div className="flex items-center justify-between">
          <div className="flex items-center gap-2">
            <PaperclipIcon className="w-5 h-5 text-[color:var(--vtx-textSecondary)]" />
            <h3 className="text-sm font-bold text-[color:var(--vtx-textPrimary)]">
              Repositorio Digital de Documentos Adjuntos ({selectedOrder.attachments.length})
            </h3>
          </div>
          <VortexButton
            variant="secondary"
            size="xs"
            icon={PlusIcon}
            onClick={onOpenAddAttachmentModal}
          >
            Subir Evidencia / Archivo
          </VortexButton>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-3">
          {selectedOrder.attachments.length === 0 ? (
            <div className="col-span-3 text-center py-6 text-[color:var(--vtx-textMuted)] text-xs">
              No se han cargado documentos adjuntos para este pedido.
            </div>
          ) : (
            selectedOrder.attachments.map((att) => (
              <div
                key={att.id}
                className="p-3 border border-[color:var(--vtx-borderDefault)] rounded-lg bg-[color:var(--vtx-bgSubtle)] flex items-center justify-between text-xs"
              >
                <div className="flex items-center gap-2 truncate">
                  <FileTextIcon className="w-4 h-4 text-[color:var(--vtx-semanticCryoText)] flex-shrink-0" />
                  <div className="truncate">
                    <div className="font-semibold text-[color:var(--vtx-textPrimary)] truncate">{att.fileName}</div>
                    <div className="text-[10px] text-[color:var(--vtx-textMuted)]">
                      {att.documentTypeName} • {(att.fileSizeBytes / 1024).toFixed(1)} KB
                    </div>
                  </div>
                </div>
                <span className="font-mono text-[9px] text-[color:var(--vtx-textMuted)] bg-[var(--vtx-bgSurface)] px-1.5 py-0.5 border rounded">
                  {att.hashSha256.substring(0, 8)}...
                </span>
              </div>
            ))
          )}
        </div>
      </div>
    </div>
  );
};
