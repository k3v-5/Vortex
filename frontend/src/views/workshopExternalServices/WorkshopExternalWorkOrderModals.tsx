import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  ExternalRepairWorkOrderDto,
  CreateExternalRepairWorkOrderDto,
  AuthorizeExternalWorkOrderDto,
  CompleteExternalWorkOrderDto,
} from '../../types/modular-engine';
import { Truck, ShieldCheck, CheckCircle2 } from 'lucide-react';

interface WorkOrderModalsProps {
  showCreateOrderModal: boolean;
  setShowCreateOrderModal: (val: boolean) => void;
  createOrderForm: CreateExternalRepairWorkOrderDto;
  setCreateOrderForm: (val: CreateExternalRepairWorkOrderDto) => void;
  handleCreateOrder: (e: React.FormEvent) => void;
  serviceCategoryOptions: { value: string; label: string }[];

  showAuthOrderModal: boolean;
  setShowAuthOrderModal: (val: boolean) => void;
  selectedOrderForAction: ExternalRepairWorkOrderDto | null;
  authOrderForm: AuthorizeExternalWorkOrderDto;
  setAuthOrderForm: (val: AuthorizeExternalWorkOrderDto) => void;
  handleAuthorizeOrder: (e: React.FormEvent) => void;

  showCompleteOrderModal: boolean;
  setShowCompleteOrderModal: (val: boolean) => void;
  completeOrderForm: CompleteExternalWorkOrderDto;
  setCompleteOrderForm: (val: CompleteExternalWorkOrderDto) => void;
  handleCompleteOrder: (e: React.FormEvent) => void;
}

export const WorkshopExternalWorkOrderModals: React.FC<WorkOrderModalsProps> = ({
  showCreateOrderModal,
  setShowCreateOrderModal,
  createOrderForm,
  setCreateOrderForm,
  handleCreateOrder,
  serviceCategoryOptions,
  showAuthOrderModal,
  setShowAuthOrderModal,
  selectedOrderForAction,
  authOrderForm,
  setAuthOrderForm,
  handleAuthorizeOrder,
  showCompleteOrderModal,
  setShowCompleteOrderModal,
  completeOrderForm,
  setCompleteOrderForm,
  handleCompleteOrder,
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && authOrderForm.authorizedByUsername !== sessionAuthorizer) {
      setAuthOrderForm({ ...authOrderForm, authorizedByUsername: sessionAuthorizer });
    }
  }, [sessionAuthorizer, authOrderForm.authorizedByUsername]);

  return (
    <>
      {showCreateOrderModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateOrderModal(false)}
          title={
            <span className="flex items-center gap-2">
              <Truck className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              Nueva Orden de Reparación en Taller Externo
            </span>
          }
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={handleCreateOrder} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Económico Tracto</label>
                <VortexInput
                  required
                  value={createOrderForm.tractorEconomicNumber}
                  onChange={(val) => setCreateOrderForm({ ...createOrderForm, tractorEconomicNumber: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Placas')}</label>
                <VortexInput
                  required
                  value={createOrderForm.tractorPlate}
                  onChange={(val) => setCreateOrderForm({ ...createOrderForm, tractorPlate: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Taller Proveedor</label>
                <VortexInput
                  required
                  value={createOrderForm.vendorName}
                  onChange={(val) => setCreateOrderForm({ ...createOrderForm, vendorName: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('RFC Proveedor')}</label>
                <VortexInput
                  required
                  value={createOrderForm.vendorRfc}
                  onChange={(val) => setCreateOrderForm({ ...createOrderForm, vendorRfc: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Categoría Falla</label>
                <VortexSelect
                  value={createOrderForm.serviceCategory}
                  onChange={(val) => setCreateOrderForm({ ...createOrderForm, serviceCategory: val })}
                  options={serviceCategoryOptions}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Presupuesto Inicial (MXN)</label>
                <VortexInput
                  type="number"
                  required
                  value={String(createOrderForm.authorizedBudgetMxn)}
                  onChange={(val) => setCreateOrderForm({ ...createOrderForm, authorizedBudgetMxn: Number(val) })}
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Tramo Carretero / Ubicación Falla</label>
              <VortexInput
                required
                value={createOrderForm.failureLocationHighway}
                onChange={(val) => setCreateOrderForm({ ...createOrderForm, failureLocationHighway: val })}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Descripción de la Falla Mecánica</label>
              <VortexTextarea
                required
                rows={3}
                value={createOrderForm.failureDescription}
                onChange={(val) => setCreateOrderForm({ ...createOrderForm, failureDescription: val })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateOrderModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Emitir Orden Externa
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAuthOrderModal && selectedOrderForAction && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAuthOrderModal(false)}
          title={
            <span className="flex items-center gap-2">
              <ShieldCheck className="w-5 h-5 text-[var(--vtx-semanticWarnText)]" />
              Autorizar Orden Externa {selectedOrderForAction.workOrderFolio}
            </span>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleAuthorizeOrder} className="space-y-4">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Monto Presupuesto Aprobado (MXN)</label>
              <VortexInput
                type="number"
                required
                value={String(authOrderForm.approvedBudgetMxn)}
                onChange={(val) => setAuthOrderForm({ ...authOrderForm, approvedBudgetMxn: Number(val) })}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Usuario que Autoriza</label>
              <VortexInput
                required
                readOnly
                disabled
                value={sessionAuthorizer}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Comentarios de Autorización</label>
              <VortexTextarea
                required
                rows={3}
                value={authOrderForm.comments}
                onChange={(val) => setAuthOrderForm({ ...authOrderForm, comments: val })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowAuthOrderModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="cryo"
                type="submit"
              >
                Confirmar y Firmar Control
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCompleteOrderModal && selectedOrderForAction && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCompleteOrderModal(false)}
          title={
            <span className="flex items-center gap-2">
              <CheckCircle2 className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              Concluir y Vincular Factura CXP
            </span>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCompleteOrder} className="space-y-4">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Costo Final Real (MXN)</label>
              <VortexInput
                type="number"
                required
                value={String(completeOrderForm.actualCostMxn)}
                onChange={(val) => setCompleteOrderForm({ ...completeOrderForm, actualCostMxn: Number(val) })}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">UUID Fiscal Factura SAT (CXP)</label>
              <VortexInput
                required
                value={completeOrderForm.invoiceUuid}
                onChange={(val) => setCompleteOrderForm({ ...completeOrderForm, invoiceUuid: val })}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Recibido por (Jefe de Patio)</label>
              <VortexInput
                required
                value={completeOrderForm.receivedByUsername}
                onChange={(val) => setCompleteOrderForm({ ...completeOrderForm, receivedByUsername: val })}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Resumen de Trabajos Concluidos</label>
              <VortexTextarea
                required
                rows={2}
                value={completeOrderForm.completionSummary}
                onChange={(val) => setCompleteOrderForm({ ...completeOrderForm, completionSummary: val })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCompleteOrderModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="success"
                type="submit"
              >
                Concluir y Conciliar CXP
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
