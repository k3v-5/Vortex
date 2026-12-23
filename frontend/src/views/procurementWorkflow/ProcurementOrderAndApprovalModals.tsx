import React from 'react';
import {
  useVortexTheme,
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexRadio,
 useVortexI18n, } from '../../components/vortex';
import { ProcurementPurchaseOrderDto } from '../../types/modular-engine';
import { NewOrderFormState } from './types';

interface OrderAndApprovalModalsProps {
  isOrderModalOpen: boolean;
  setIsOrderModalOpen: (val: boolean) => void;
  newOrder: NewOrderFormState;
  setNewOrder: React.Dispatch<React.SetStateAction<NewOrderFormState>>;
  handleCreateOrder: (e: React.FormEvent) => Promise<void>;

  isApprovalModalOpen: boolean;
  setIsApprovalModalOpen: (val: boolean) => void;
  selectedOrder: ProcurementPurchaseOrderDto | null;
  approvalDecision: 'APPROVED' | 'REJECTED';
  setApprovalDecision: (val: 'APPROVED' | 'REJECTED') => void;
  approvalComments: string;
  setApprovalComments: (val: string) => void;
  approverRole: string;
  setApproverRole: (val: string) => void;
  handleAuthorizeOrReject: (e: React.FormEvent) => Promise<void>;
}

export const ProcurementOrderAndApprovalModals: React.FC<OrderAndApprovalModalsProps> = ({
  isOrderModalOpen,
  setIsOrderModalOpen,
  newOrder,
  setNewOrder,
  handleCreateOrder,
  isApprovalModalOpen,
  setIsApprovalModalOpen,
  selectedOrder,
  approvalDecision,
  setApprovalDecision,
  approvalComments,
  setApprovalComments,
  approverRole,
  setApproverRole,
  handleAuthorizeOrReject,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <>
      <VortexModal
        isOpen={isOrderModalOpen}
        onClose={() => setIsOrderModalOpen(false)}
        title={t('Emisión de Orden de Compra Corporativa')}
        maxWidthClass="max-w-3xl"
      >
        <form onSubmit={handleCreateOrder} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Razón Social Proveedor')}</label>
              <VortexInput
                tokens={tokens}
                type="text"
                required
                value={newOrder.vendorName}
                onChange={(val) => setNewOrder({ ...newOrder, vendorName: val })}
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">RFC Fiscal</label>
              <VortexInput
                tokens={tokens}
                type="text"
                value={newOrder.vendorRfc}
                onChange={(val) => setNewOrder({ ...newOrder, vendorRfc: val })}
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Destino / Taller / Almacén</label>
              <VortexInput
                tokens={tokens}
                type="text"
                required
                value={newOrder.destinationName}
                onChange={(val) => setNewOrder({ ...newOrder, destinationName: val })}
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Condiciones de Pago</label>
              <VortexSelect
                tokens={tokens}
                value={newOrder.paymentTerms}
                onChange={(val) => setNewOrder({ ...newOrder, paymentTerms: val })}
              >
                <option value="CONTADO">Contado Comercial</option>
                <option value="CREDITO_15_DIAS">Crédito 15 días</option>
                <option value="CREDITO_30_DIAS">Crédito 30 días</option>
                <option value="CREDITO_60_DIAS">Crédito 60 días</option>
              </VortexSelect>
            </div>
          </div>

          <div className="border-t border-[var(--vtx-borderDefault)] pt-3">
            <h4 className="text-xs font-semibold text-[var(--vtx-textPrimary)] mb-2">Partida de Insumo</h4>
            <div className="grid grid-cols-1 sm:grid-cols-4 gap-2 bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderDefault)]">
              <div>
                <label className="block text-[10px] text-[var(--vtx-textMuted)]">No. Parte</label>
                <VortexInput
                  tokens={tokens}
                  size="xs"
                  type="text"
                  value={newOrder.items[0]?.partNumber || ''}
                  onChange={(val) => {
                    const items = [...newOrder.items];
                    items[0] = { ...items[0], partNumber: val };
                    setNewOrder({ ...newOrder, items });
                  }}
                />
              </div>
              <div className="sm:col-span-2">
                <label className="block text-[10px] text-[var(--vtx-textMuted)]">{t('Descripción')}</label>
                <VortexInput
                  tokens={tokens}
                  size="xs"
                  type="text"
                  value={newOrder.items[0]?.description || ''}
                  onChange={(val) => {
                    const items = [...newOrder.items];
                    items[0] = { ...items[0], description: val };
                    setNewOrder({ ...newOrder, items });
                  }}
                />
              </div>
              <div>
                <label className="block text-[10px] text-[var(--vtx-textMuted)]">{t('Cantidad')}</label>
                <VortexInput
                  tokens={tokens}
                  size="xs"
                  type="number"
                  min="1"
                  value={newOrder.items[0]?.quantity || 1}
                  onChange={(val) => {
                    const items = [...newOrder.items];
                    items[0] = { ...items[0], quantity: Number(val) || 1 };
                    setNewOrder({ ...newOrder, items });
                  }}
                />
              </div>
              <div>
                <label className="block text-[10px] text-[var(--vtx-textMuted)]">Precio Unitario ($)</label>
                <VortexInput
                  tokens={tokens}
                  size="xs"
                  type="number"
                  min="0"
                  step="0.01"
                  value={newOrder.items[0]?.unitPrice || 0}
                  onChange={(val) => {
                    const items = [...newOrder.items];
                    items[0] = { ...items[0], unitPrice: Number(val) || 0 };
                    setNewOrder({ ...newOrder, items });
                  }}
                />
              </div>
              <div>
                <label className="block text-[10px] text-[var(--vtx-textMuted)]">Tasa IVA</label>
                <VortexSelect
                  tokens={tokens}
                  size="xs"
                  value={String(newOrder.items[0]?.vatRate ?? 0.16)}
                  onChange={(val) => {
                    const items = [...newOrder.items];
                    items[0] = { ...items[0], vatRate: Number(val) };
                    setNewOrder({ ...newOrder, items });
                  }}
                >
                  <option value="0.16">16% IVA</option>
                  <option value="0.08">8% Fronterizo</option>
                  <option value="0">0% Exento</option>
                </VortexSelect>
              </div>
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" size="sm" onClick={() => setIsOrderModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Emitir Orden de Compra
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isApprovalModalOpen}
        onClose={() => setIsApprovalModalOpen(false)}
        title={`Autorización Escalonada: ${selectedOrder?.orderFolio || ''}`}
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={handleAuthorizeOrReject} className="space-y-4">
          <div className="bg-[var(--vtx-bgElevated)] p-3 rounded border border-[var(--vtx-borderDefault)] text-xs space-y-1">
            <div><span className="text-[var(--vtx-textMuted)]">{t('Proveedor:')}</span> {selectedOrder?.vendorName}</div>
            <div><span className="text-[var(--vtx-textMuted)]">Monto Total:</span> ${selectedOrder?.totalAmount?.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {selectedOrder?.currency}</div>
            <div><span className="text-[var(--vtx-textMuted)]">Nivel de Firma Requerido:</span>  {t('Nivel')} {selectedOrder?.currentApprovalLevel} de {selectedOrder?.requiredApprovalLevels}</div>
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Decisión de Autorización</label>
            <div className="flex gap-4">
              <VortexRadio
                tokens={tokens}
                name="approvalDecision"
                value="APPROVED"
                checked={approvalDecision === 'APPROVED'}
                onChange={() => setApprovalDecision('APPROVED')}
                label={<span className="text-[var(--vtx-semanticOkText)]">Autorizar Orden</span>}
              />
              <VortexRadio
                tokens={tokens}
                name="approvalDecision"
                value="REJECTED"
                checked={approvalDecision === 'REJECTED'}
                onChange={() => setApprovalDecision('REJECTED')}
                label={<span className="text-[var(--vtx-semanticCritText)]">Rechazar Orden</span>}
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Rol de Firma</label>
            <VortexSelect
              tokens={tokens}
              value={approverRole}
              onChange={(val) => setApproverRole(val)}
            >
              <option value="JEFE_COMPRAS">Jefe de Compras y Abastecimiento</option>
              <option value="GERENTE_OPERACIONES">Gerente de Operaciones y Mantenimiento</option>
              <option value="DIRECCION_GENERAL">Dirección General / Finanzas</option>
            </VortexSelect>
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Observaciones / Motivo de Rechazo</label>
            <VortexTextarea
              tokens={tokens}
              rows={3}
              value={approvalComments}
              onChange={(val) => setApprovalComments(val)}
              placeholder={t('Escriba los comentarios correspondientes...')}
            />
          </div>

          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" size="sm" onClick={() => setIsApprovalModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              variant={approvalDecision === 'APPROVED' ? 'primary' : 'danger'}
              size="sm"
              type="submit"
            >
              {approvalDecision === 'APPROVED' ? 'Firmar y Autorizar' : 'Rechazar Orden'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
