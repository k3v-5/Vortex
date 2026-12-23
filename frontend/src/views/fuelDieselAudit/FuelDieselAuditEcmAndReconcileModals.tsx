import React from 'react';
import { Gauge, ShieldAlert, FileCheck, CreditCard } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import type { FuelDieselAuditState } from './useFuelDieselAuditState';
import type { FuelDieselAuditOperations } from './useFuelDieselAuditOperations';

interface FuelDieselAuditEcmAndReconcileModalsProps {
  state: FuelDieselAuditState;
  ops: FuelDieselAuditOperations;
}

export const FuelDieselAuditEcmAndReconcileModals: React.FC<FuelDieselAuditEcmAndReconcileModalsProps> = ({
  state,
  ops,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {state.showEcmAuditModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowEcmAuditModal(false)}
          title={
            <div className="flex items-center gap-2">
              <Gauge className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              <span>Auditoría Telemática ECM / CAN-Bus</span>
            </div>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={ops.handleAuditEcm} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Meta Ruta (km/L)</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(state.ecmForm.targetKmPerLiter)}
                  onChange={(val) =>
                    state.setEcmForm({ ...state.ecmForm, targetKmPerLiter: Number(val) })
                  }
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Medido ECM (km/L)</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(state.ecmForm.ecmMeasuredKmPerLiter)}
                  onChange={(val) =>
                    state.setEcmForm({ ...state.ecmForm, ecmMeasuredKmPerLiter: Number(val) })
                  }
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Distancia Total (km)')}</label>
                <VortexInput
                  type="number"
                  value={String(state.ecmForm.totalDistanceKm)}
                  onChange={(val) =>
                    state.setEcmForm({ ...state.ecmForm, totalDistanceKm: Number(val) })
                  }
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Litros Despachados (L)</label>
                <VortexInput
                  type="number"
                  value={String(state.ecmForm.dispensedLiters)}
                  onChange={(val) =>
                    state.setEcmForm({ ...state.ecmForm, dispensedLiters: Number(val) })
                  }
                  required
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => state.setShowEcmAuditModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={state.loading} disabled={state.loading}
              >
                {state.loading ? 'Calculando...' : 'Evaluar Varianza'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showInvestigateModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowInvestigateModal(false)}
          title={
            <div className="flex items-center gap-2">
              <ShieldAlert className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
              <span>
                Dictamen Técnico {state.selectedAuditRecord ? `(${state.selectedAuditRecord.tractorEconomicNumber})` : 'de Combustible'}
              </span>
            </div>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={ops.handleInvestigateAnomaly} className="space-y-4">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Nueva Clasificación</label>
              <VortexSelect
                value={state.investigateForm.newClassification}
                onChange={(val) =>
                  state.setInvestigateForm({ ...state.investigateForm, newClassification: val })
                }
                options={[
                  { value: 'NORMAL', label: 'NORMAL (Dentro de parámetros explicables)' },
                  { value: 'SOBRECONSUMO_MECANICO', label: 'SOBRECONSUMO MECÁNICO (Inyectores/Turbo/Fuga comprobada)' },
                  { value: 'ALERTA_CRITICA_ORDENA', label: 'ALERTA CRÍTICA ORDEÑA (Pase a Comisión de Seguridad)' },
                ]}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Dictamen e Investigación Técnica</label>
              <VortexTextarea
                value={state.investigateForm.investigationNotes}
                onChange={(val) =>
                  state.setInvestigateForm({ ...state.investigateForm, investigationNotes: val })
                }
                rows={4}
                placeholder={t('Detalle la revisión de telemetría, diagnóstico de taller mecánico o peritaje de seguridad...')}
                required
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => state.setShowInvestigateModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={state.loading} disabled={state.loading}
              >
                {state.loading ? 'Guardando...' : 'Concluir Investigación'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showReconcileModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowReconcileModal(false)}
          title={
            <div className="flex items-center gap-2">
              <FileCheck className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
              <span>Conciliación Cruzada con CXP</span>
            </div>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={ops.handleReconcileInvoice} className="space-y-4">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Folio Factura Fiscal Proveedor</label>
              <VortexInput
                value={state.reconcileForm.vendorInvoiceFolio}
                onChange={(val) =>
                  state.setReconcileForm({ ...state.reconcileForm, vendorInvoiceFolio: val })
                }
                required
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Importe Total Facturado ($ MXN)</label>
              <VortexInput
                type="number"
                step="0.01"
                value={String(state.reconcileForm.invoiceTotalAmount)}
                onChange={(val) =>
                  state.setReconcileForm({ ...state.reconcileForm, invoiceTotalAmount: Number(val) })
                }
                required
              />
            </div>

            <div className="text-xs text-[var(--vtx-textMuted)] bg-[var(--vtx-bgElevated)] p-3 rounded-xl border">
              Despachos seleccionados para asociar:{' '}
              <span className="font-bold text-[var(--vtx-semanticCritText)]">{state.selectedDispensationsForRecon.length} partidas</span>
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => state.setShowReconcileModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={state.loading} disabled={state.loading || state.selectedDispensationsForRecon.length === 0}
              >
                {state.loading ? 'Conciliando...' : 'Aplicar Conciliación'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showPricingModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowPricingModal(false)}
          title={
            <div className="flex items-center gap-2">
              <CreditCard className="w-5 h-5 text-[var(--vtx-semanticWarnText)]" />
              <span>Actualizar Precio por Terminal TAR</span>
            </div>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={ops.handleUpsertPricing} className="space-y-4">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Zona Terminal TAR</label>
              <VortexSelect
                value={state.pricingForm.terminalZoneCode}
                onChange={(val) => {
                  const code = val;
                  const name =
                    code === 'TAR-CADEREYTA'
                      ? 'Terminal Cadereyta N.L.'
                      : code === 'TAR-SALAMANCA'
                      ? 'Terminal Salamanca Gto.'
                      : 'Terminal Tula Hgo.';
                  state.setPricingForm({ ...state.pricingForm, terminalZoneCode: code, terminalZoneName: name });
                }}
                options={[
                  { value: 'TAR-CADEREYTA', label: 'TAR Cadereyta N.L.' },
                  { value: 'TAR-SALAMANCA', label: 'TAR Salamanca Gto.' },
                  { value: 'TAR-TULA', label: 'TAR Tula Hgo.' },
                ]}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Precio Base sin Impuestos ($/L)</label>
              <VortexInput
                type="number"
                step="0.01"
                value={String(state.pricingForm.basePricePerLiterExTax)}
                onChange={(val) =>
                  state.setPricingForm({ ...state.pricingForm, basePricePerLiterExTax: Number(val) })
                }
                required
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => state.setShowPricingModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={state.loading} disabled={state.loading}
              >
                {state.loading ? 'Guardando...' : 'Actualizar Tarifa'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
