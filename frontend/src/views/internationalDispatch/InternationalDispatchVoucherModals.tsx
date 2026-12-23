import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  FileText as FileTextIcon,
  DollarSign as DollarSignIcon,
  Layers as LayersIcon,
  RefreshCw as RefreshCwIcon,
} from 'lucide-react';
import type { useInternationalDispatchState } from './useInternationalDispatchState';
import type { useInternationalDispatchOperations } from './useInternationalDispatchOperations';
import type { ManeuverServiceType } from '../../types/modular-engine';

export interface InternationalDispatchVoucherModalsProps {
  state: ReturnType<typeof useInternationalDispatchState>;
  ops: ReturnType<typeof useInternationalDispatchOperations>;
}

export const InternationalDispatchVoucherModals: React.FC<InternationalDispatchVoucherModalsProps> = ({ state, ops }) => {
  const { t } = useVortexI18n();
  const {
    loading,
    showCreateVoucherModal,
    setShowCreateVoucherModal,
    showCreateTariffModal,
    setShowCreateTariffModal,
    showReconcileModal,
    setShowReconcileModal,
    voucherForm,
    setVoucherForm,
    tariffForm,
    setTariffForm,
    reconcileForm,
    setReconcileForm,
  } = state;

  const {
    handleCreateVoucher,
    handleCreateTariff,
    handleReconcile,
  } = ops;

  return (
    <>
      {showCreateVoucherModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateVoucherModal(false)}
          title={<span className="flex items-center gap-2"><FileTextIcon className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />Emisión de Vale de Maniobra Aduanal</span>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateVoucher} className="p-5 space-y-4 text-xs">
            <VortexInput
              label="Proveedor de Maniobras"
              required
              value={voucherForm.providerName || ''}
              onChange={(val) => setVoucherForm({ ...voucherForm, providerName: val })}
            />

            <VortexSelect
              label="Tipo de Maniobra"
              value={voucherForm.serviceType}
              onChange={(val) => setVoucherForm({ ...voucherForm, serviceType: val as ManeuverServiceType })}
              options={[
                { value: 'ManiobraRampaAduanal', label: 'Maniobra Rampa Aduanal' },
                { value: 'DesengancheEngancheDropHook', label: 'Desenganche y Enganche (Drop & Hook)' },
                { value: 'CrossDockTransbordoPatio', label: 'Cross-Dock Transbordo en Patio' },
                { value: 'BasculeoPuente', label: 'Pesaje en Báscula de Garita' },
                { value: 'MovimientoEnFalsoDryRun', label: 'Movimiento en Falso (Dry Run)' },
              ]}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Unidad / Tracto"
                value={voucherForm.tractorUnitCode || ''}
                onChange={(val) => setVoucherForm({ ...voucherForm, tractorUnitCode: val })}
              />

              <VortexInput
                type="number"
                min="1"
                step="0.01"
                label="Subtotal (Importe)"
                value={String(voucherForm.subtotal)}
                onChange={(val) => setVoucherForm({ ...voucherForm, subtotal: Number(val) })}
              />
            </div>

            <VortexTextarea
              label={t('Notas / Justificación')}
              rows={2}
              value={voucherForm.notes || ''}
              onChange={(val) => setVoucherForm({ ...voucherForm, notes: val })}
            />

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="ghost"
                onClick={() => setShowCreateVoucherModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
                icon={loading ? RefreshCwIcon : undefined}
              >
                Generar Vale con QR
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCreateTariffModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateTariffModal(false)}
          title={<span className="flex items-center gap-2"><DollarSignIcon className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />Registrar Tarifa de Cruce o Maniobra</span>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateTariff} className="p-5 space-y-4 text-xs">
            <VortexInput
              label={t('Puente Internacional')}
              required
              value={tariffForm.customsBridgeName}
              onChange={(val) => setTariffForm({ ...tariffForm, customsBridgeName: val })}
            />

            <VortexSelect
              label="Tipo de Servicio"
              value={tariffForm.serviceType}
              onChange={(val) => setTariffForm({ ...tariffForm, serviceType: val as ManeuverServiceType })}
              options={[
                { value: 'CruceTransferOrdinario', label: 'Cruce Transfer Ordinario' },
                { value: 'CruceTransferReefer', label: 'Cruce Transfer Refrigerado (Reefer Seguridad)' },
                { value: 'CruceTransferPeligrosoHazMat', label: 'Cruce Transfer HazMat / Material Peligroso' },
                { value: 'ManiobraRampaAduanal', label: 'Maniobra Rampa Fiscal' },
                { value: 'MovimientoEnFalsoDryRun', label: 'Movimiento en Falso (Dry Run)' },
                { value: 'EsperaPuenteDemoraHora', label: 'Demora en Puente (Hora Extra)' },
              ]}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                type="number"
                min="1"
                step="0.01"
                label="Tarifa Base"
                value={String(tariffForm.baseAmount)}
                onChange={(val) => setTariffForm({ ...tariffForm, baseAmount: Number(val) })}
              />

              <VortexSelect
                label={t('Moneda')}
                value={tariffForm.currency}
                onChange={(val) => setTariffForm({ ...tariffForm, currency: String(val) })}
                options={[
                  { value: 'USD', label: 'USD' },
                  { value: 'MXN', label: 'MXN' },
                ]}
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="ghost"
                onClick={() => setShowCreateTariffModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
                icon={loading ? RefreshCwIcon : undefined}
              >
                Guardar Tarifa
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showReconcileModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowReconcileModal(false)}
          title={<span className="flex items-center gap-2"><LayersIcon className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />Conciliación de Vale vs Factura CFDI CxP</span>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleReconcile} className="p-5 space-y-4 text-xs">
            <div className="p-3 rounded-lg bg-[var(--vtx-bgCanvas)] border border-[var(--vtx-borderDefault)] space-y-1">
              <span className="text-[11px] text-[var(--vtx-textMuted)]">Proveedor de Maniobras:</span>
              <p className="font-semibold text-[var(--vtx-textPrimary)]">{reconcileForm.providerName}</p>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Folio Factura CFDI"
                required
                value={reconcileForm.invoiceFolio || ''}
                onChange={(val) => setReconcileForm({ ...reconcileForm, invoiceFolio: val })}
              />

              <VortexInput
                type="number"
                min="1"
                step="0.01"
                label="Monto Total Factura"
                value={String(reconcileForm.invoiceTotalAmount)}
                onChange={(val) => setReconcileForm({ ...reconcileForm, invoiceTotalAmount: Number(val) })}
              />
            </div>

            <VortexInput
              label="UUID SAT (36 Caracteres)"
              required
              maxLength={36}
              value={reconcileForm.invoiceUuid}
              onChange={(val) => setReconcileForm({ ...reconcileForm, invoiceUuid: val })}
            />

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="ghost"
                onClick={() => setShowReconcileModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
                icon={loading ? RefreshCwIcon : undefined}
              >
                Validar y Conciliar
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
