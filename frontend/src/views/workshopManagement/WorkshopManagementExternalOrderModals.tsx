import React from 'react';
import { ExternalLink, CheckCircle, Check, ShieldAlert } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import { useWorkshopManagementForms } from './useWorkshopManagementForms';

interface ExternalOrderModalsProps {
  forms: ReturnType<typeof useWorkshopManagementForms>;
  isDualAuthRequired?: boolean;
  onCreateExternalOrder: (e: React.FormEvent) => Promise<void>;
  onAuthorizeExternalOrder: (e: React.FormEvent) => Promise<void>;
  onReceiveExternalOrder: (e: React.FormEvent) => Promise<void>;
}

export const WorkshopManagementExternalOrderModals: React.FC<ExternalOrderModalsProps> = ({
  forms,
  isDualAuthRequired = false,
  onCreateExternalOrder,
  onAuthorizeExternalOrder,
  onReceiveExternalOrder,
}) => {
  const { t } = useVortexI18n();
  const requiresSecondAuth = isDualAuthRequired || forms.authAmount > 5000;

  return (
    <>
      {forms.showNewExternalOrderModal && (
        <VortexModal
          isOpen={true}
          onClose={() => forms.setShowNewExternalOrderModal(false)}
          title={
            <span className="flex items-center gap-2">
              <ExternalLink className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              Nueva Orden de Mantenimiento Externo (Agencia)
            </span>
          }
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={onCreateExternalOrder} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">{t('No. Económico')}</label>
                <VortexInput
                  required
                  value={forms.extEconomic}
                  onChange={forms.setExtEconomic}
                />
              </div>
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Odómetro Actual (Km)</label>
                <VortexInput
                  type="number"
                  required
                  value={String(forms.extOdometer)}
                  onChange={(val) => forms.setExtOdometer(Number(val))}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Agencia / Proveedor</label>
                <VortexInput
                  required
                  value={forms.extVendorName}
                  onChange={forms.setExtVendorName}
                />
              </div>
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">{t('RFC Proveedor')}</label>
                <VortexInput
                  required
                  value={forms.extVendorRfc}
                  onChange={forms.setExtVendorRfc}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Teléfono Contacto Agencia</label>
                <VortexInput
                  value={forms.extVendorPhone}
                  onChange={forms.setExtVendorPhone}
                />
              </div>
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Ubicación de Falla / Carretera</label>
                <VortexInput
                  value={forms.extBreakdownLoc}
                  onChange={forms.setExtBreakdownLoc}
                />
              </div>
            </div>

            <div>
              <label className="font-semibold text-[var(--vtx-textSecondary)]">Descripción de la Falla Reportada</label>
              <VortexTextarea
                rows={2}
                required
                value={forms.extFailureDesc}
                onChange={forms.setExtFailureDesc}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Monto Cotizado ($ MXN)</label>
                <VortexInput
                  type="number"
                  required
                  value={String(forms.extQuotedAmount)}
                  onChange={(val) => forms.setExtQuotedAmount(Number(val))}
                />
              </div>
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Fecha Prometida Entrega</label>
                <VortexInput
                  type="date"
                  value={forms.extPromisedDate}
                  onChange={forms.setExtPromisedDate}
                />
              </div>
            </div>

            <div>
              <label className="font-semibold text-[var(--vtx-textSecondary)]">Notas Adicionales</label>
              <VortexTextarea
                rows={2}
                value={forms.extNotes}
                onChange={forms.setExtNotes}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => forms.setShowNewExternalOrderModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Registrar Orden Externa
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {forms.showAuthorizeExternalModal && forms.selectedExternalOrder && (
        <VortexModal
          isOpen={true}
          onClose={() => forms.setShowAuthorizeExternalModal(false)}
          title={
            <span className="flex items-center gap-2">
              <CheckCircle className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              Autorización Presupuestal de Orden Externa
            </span>
          }
          maxWidthClass="max-w-lg"
        >
          <p className="text-xs text-[var(--vtx-textSecondary)] mb-3">
            
            {t('Folio:')} <span className="font-bold">{forms.selectedExternalOrder.externalOrderFolio}</span> | Unidad:{' '}
            <span className="font-bold">{forms.selectedExternalOrder.economicNumber}</span> | Agencia:{' '}
            <span className="font-bold">{forms.selectedExternalOrder.vendorSupplierName}</span>
          </p>

          <form onSubmit={onAuthorizeExternalOrder} className="space-y-3 text-xs">
            <div>
              <label className="font-semibold text-[var(--vtx-textSecondary)]">Monto Presupuestal Autorizado ($ MXN)</label>
              <VortexInput
                type="number"
                required
                value={String(forms.authAmount)}
                onChange={(val) => forms.setAuthAmount(Number(val))}
              />
            </div>

            <div>
              <label className="font-semibold text-[var(--vtx-textSecondary)]">Primer Autorizador (Operaciones / Taller)</label>
              <VortexInput
                required
                value={forms.authUser}
                onChange={forms.setAuthUser}
              />
            </div>

            {requiresSecondAuth && (
              <div className="bg-[var(--vtx-semanticWarnBg)] p-3 rounded-lg border border-[var(--vtx-semanticWarnBorder)]">
                <div className="flex items-center gap-1.5 text-[var(--vtx-semanticWarnText)] font-bold mb-1">
                  <ShieldAlert className="w-4 h-4" />
                  Control Presupuestal Reforzado
                </div>
                <p className="text-[11px] text-[var(--vtx-semanticWarnText)] mb-2">
                  Para presupuestos mayores a $5,000 MXN o requerimientos especiales se solicita una segunda firma financiera mancomunada.
                </p>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Segundo Autorizador (Finanzas / Dirección)</label>
                <VortexInput
                  required
                  value={forms.authSecondUser}
                  onChange={forms.setAuthSecondUser}
                />
              </div>
            )}

            <div className="flex justify-end gap-2 pt-4 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => forms.setShowAuthorizeExternalModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="success"
                type="submit"
                icon={Check}
              >
                Emitir Folio de Control
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {forms.showReceiveExternalModal && forms.selectedExternalOrder && (
        <VortexModal
          isOpen={true}
          onClose={() => forms.setShowReceiveExternalModal(false)}
          title={
            <span className="flex items-center gap-2">
              <CheckCircle className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              Recepción de Unidad y Validación de Factura CxP
            </span>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onReceiveExternalOrder} className="space-y-3 text-xs">
            <div>
              <label className="font-semibold text-[var(--vtx-textSecondary)]">Técnico Receptor en Patio</label>
              <VortexInput
                required
                value={forms.recTechnician}
                onChange={forms.setRecTechnician}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Monto Final Facturado ($)</label>
                <VortexInput
                  type="number"
                  required
                  value={String(forms.recInvoicedAmount)}
                  onChange={(val) => forms.setRecInvoicedAmount(Number(val))}
                />
              </div>
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">UUID Factura SAT (CFDI)</label>
                <VortexInput
                  value={forms.recInvoiceUuid}
                  onChange={forms.setRecInvoiceUuid}
                />
              </div>
            </div>

            <div>
              <label className="font-semibold text-[var(--vtx-textSecondary)]">Resultado del Checklist Post-Servicio</label>
              <VortexTextarea
                rows={2}
                required
                value={forms.recChecklist}
                onChange={forms.setRecChecklist}
              />
            </div>

            <div>
              <label className="font-semibold text-[var(--vtx-textSecondary)]">Observaciones Generales</label>
              <VortexTextarea
                rows={2}
                value={forms.recNotes}
                onChange={forms.setRecNotes}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => forms.setShowReceiveExternalModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                
                {t('Confirmar Recepción')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
