import React from 'react';
import {
  AlertTriangle,
  ShieldCheck,
  Calendar,
  DollarSign,
  CheckSquare,
} from 'lucide-react';
import {
  useVortexTheme,
  VortexButton,
  VortexModal, useVortexI18n,
} from '../../components/vortex';
import {
  PurchaseOrderDetails,
  AddPurchaseOrderItemPayload,
} from './types';
import { getStatusBadge } from './purchaseOrdersBadges';
import { PurchaseOrderLineItemsSection } from './PurchaseOrderLineItemsSection';

interface PurchaseOrderDetailModalProps {
  selectedOrder: PurchaseOrderDetails | null;
  onClose: () => void;
  isActionLoading: boolean;
  isAddItemOpen: boolean;
  setIsAddItemOpen: (open: boolean) => void;
  itemForm: AddPurchaseOrderItemPayload;
  setItemForm: (form: AddPurchaseOrderItemPayload) => void;
  onAuthorize: (id: number) => void;
  onReceive: (id: number) => void;
  onCancel: (id: number) => void;
  onAddItem: (e: React.FormEvent) => void;
}

export const PurchaseOrderDetailModal: React.FC<PurchaseOrderDetailModalProps> = ({
  selectedOrder,
  onClose,
  isActionLoading,
  isAddItemOpen,
  setIsAddItemOpen,
  itemForm,
  setItemForm,
  onAuthorize,
  onReceive,
  onCancel,
  onAddItem,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <VortexModal
      isOpen={!!selectedOrder}
      onClose={onClose}
      title={selectedOrder ? `Orden de Compra ${selectedOrder.folio}` : ''}
      subtitle={
        selectedOrder
          ? `Proveedor: ${selectedOrder.supplierName} • Almacén: ${selectedOrder.warehouseName}`
          : undefined
      }
      maxWidthClass="max-w-4xl"
    >
      {selectedOrder && (
        <div className="space-y-6">
          <div className="flex items-center gap-2">
            <span style={{ color: tokens.textSecondary }} className="text-xs">
              Estado:
            </span>
            {getStatusBadge(selectedOrder.status)}
          </div>

          {selectedOrder.requiresApproval && !selectedOrder.isApproved && (
            <div
              style={{
                backgroundColor: tokens.semanticWarnBg,
                borderColor: tokens.semanticWarnBorder,
              }}
              className="p-4 rounded-xl border flex items-center justify-between"
            >
              <div className="flex items-center gap-3">
                <AlertTriangle
                  style={{ color: tokens.semanticWarnText }}
                  className="w-5 h-5 shrink-0"
                />
                <div>
                  <div
                    style={{ color: tokens.semanticWarnText }}
                    className="text-xs font-bold"
                  >
                    La Orden de Compra Requiere Autorización Presupuestal
                  </div>
                  <div
                    style={{ color: tokens.textSecondary }}
                    className="text-[11px]"
                  >
                    El total neto excede el límite corporativo de compras establecido para autorización presupuestal.
                  </div>
                </div>
              </div>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => onAuthorize(selectedOrder.id)}
                disabled={isActionLoading}
                loading={isActionLoading}
                icon={ShieldCheck}
              >
                Autorizar Presupuesto
              </VortexButton>
            </div>
          )}

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
              }}
              className="p-4 rounded-xl border space-y-3"
            >
              <div
                style={{ color: tokens.textPrimary }}
                className="flex items-center gap-2 text-xs font-bold"
              >
                <DollarSign style={{ color: tokens.semanticOkText }} className="w-4 h-4" />
                <span>Desglose Financiero</span>
              </div>
              <div className="grid grid-cols-3 gap-2 text-xs">
                <div
                  style={{
                    backgroundColor: tokens.bgSurface,
                    borderColor: tokens.borderDefault,
                  }}
                  className="p-2.5 rounded-lg border"
                >
                  <span style={{ color: tokens.textMuted }} className="text-[10px] block">
                    
                    {t('Subtotal')}
                  </span>
                  <span
                    style={{ color: tokens.textPrimary }}
                    className="font-mono font-semibold"
                  >
                    ${selectedOrder.subtotal.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </span>
                </div>
                <div
                  style={{
                    backgroundColor: tokens.bgSurface,
                    borderColor: tokens.borderDefault,
                  }}
                  className="p-2.5 rounded-lg border"
                >
                  <span style={{ color: tokens.textMuted }} className="text-[10px] block">
                    
                    {t('IVA (16%)')}
                  </span>
                  <span
                    style={{ color: tokens.textPrimary }}
                    className="font-mono font-semibold"
                  >
                    ${selectedOrder.tax.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </span>
                </div>
                <div
                  style={{
                    backgroundColor: tokens.semanticOkBg,
                    borderColor: tokens.semanticOkBorder,
                  }}
                  className="p-2.5 rounded-lg border"
                >
                  <span style={{ color: tokens.semanticOkText }} className="text-[10px] block">
                    Total Neto
                  </span>
                  <span
                    style={{ color: tokens.semanticOkText }}
                    className="font-mono font-bold text-sm"
                  >
                    ${selectedOrder.total.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </span>
                </div>
              </div>
            </div>

            <div
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
              }}
              className="p-4 rounded-xl border space-y-3"
            >
              <div
                style={{ color: tokens.textPrimary }}
                className="flex items-center gap-2 text-xs font-bold"
              >
                <Calendar style={{ color: tokens.accentPrimary }} className="w-4 h-4" />
                <span>Logística y Entrega</span>
              </div>
              <div className="grid grid-cols-2 gap-2 text-xs">
                <div
                  style={{
                    backgroundColor: tokens.bgSurface,
                    borderColor: tokens.borderDefault,
                  }}
                  className="p-2.5 rounded-lg border"
                >
                  <span style={{ color: tokens.textMuted }} className="text-[10px] block">
                    
                    {t('Destino')}
                  </span>
                  <span style={{ color: tokens.textPrimary }} className="font-medium">
                    {selectedOrder.destination}
                  </span>
                </div>
                <div
                  style={{
                    backgroundColor: tokens.bgSurface,
                    borderColor: tokens.borderDefault,
                  }}
                  className="p-2.5 rounded-lg border"
                >
                  <span style={{ color: tokens.textMuted }} className="text-[10px] block">
                    Fecha Promesa
                  </span>
                  <span style={{ color: tokens.textPrimary }} className="font-mono">
                    {selectedOrder.promisedDeliveryDateUtc
                      ? new Date(selectedOrder.promisedDeliveryDateUtc).toLocaleDateString()
                      : 'N/A'}
                  </span>
                </div>
              </div>
            </div>
          </div>

          <PurchaseOrderLineItemsSection
            selectedOrder={selectedOrder}
            isAddItemOpen={isAddItemOpen}
            setIsAddItemOpen={setIsAddItemOpen}
            itemForm={itemForm}
            setItemForm={setItemForm}
            onAddItem={onAddItem}
          />

          <div
            style={{ borderColor: tokens.borderDefault }}
            className="pt-4 border-t flex flex-wrap items-center justify-between gap-3"
          >
            <div style={{ color: tokens.textMuted }} className="text-[10px]">
              Registrado: {new Date(selectedOrder.createdAtUtc).toLocaleString()} por{' '}
              {selectedOrder.createdBy}
            </div>

            <div className="flex items-center gap-2">
              {selectedOrder.status === 'AUTORIZADA' && (
                <VortexButton
                  variant="cryo"
                  size="sm"
                  onClick={() => onReceive(selectedOrder.id)}
                  disabled={isActionLoading}
                  loading={isActionLoading}
                  icon={CheckSquare}
                >
                  Recepción de Almacén
                </VortexButton>
              )}

              {selectedOrder.status !== 'RECIBIDA' && selectedOrder.status !== 'CANCELADA' && (
                <VortexButton
                  variant="danger"
                  size="sm"
                  onClick={() => onCancel(selectedOrder.id)}
                  disabled={isActionLoading}
                  loading={isActionLoading}
                >
                  Cancelar Orden
                </VortexButton>
              )}

              <VortexButton
                variant="ghost"
                size="sm"
                onClick={onClose}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          </div>
        </div>
      )}
    </VortexModal>
  );
};
