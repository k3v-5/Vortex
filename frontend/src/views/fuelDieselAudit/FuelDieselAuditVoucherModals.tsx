import React from 'react';
import { QrCode, Fuel } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import type { FuelDieselAuditState } from './useFuelDieselAuditState';
import type { FuelDieselAuditOperations } from './useFuelDieselAuditOperations';

interface FuelDieselAuditVoucherModalsProps {
  state: FuelDieselAuditState;
  ops: FuelDieselAuditOperations;
}

export const FuelDieselAuditVoucherModals: React.FC<FuelDieselAuditVoucherModalsProps> = ({
  state,
  ops,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {state.showVoucherModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowVoucherModal(false)}
          title={
            <div className="flex items-center gap-2">
              <QrCode className="w-5 h-5 text-[var(--vtx-semanticWarnText)]" />
              <span>Emisión de Vale de Diésel Electrónico</span>
            </div>
          }
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={ops.handleCreateVoucher} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Tractocamión')}</label>
                <VortexInput
                  value={state.voucherForm.tractorEconomicNumber}
                  onChange={(val) =>
                    state.setVoucherForm({ ...state.voucherForm, tractorEconomicNumber: val })
                  }
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Placas')}</label>
                <VortexInput
                  value={state.voucherForm.tractorPlate}
                  onChange={(val) => state.setVoucherForm({ ...state.voucherForm, tractorPlate: val })}
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Operador')}</label>
                <VortexInput
                  value={state.voucherForm.driverFullName}
                  onChange={(val) => state.setVoucherForm({ ...state.voucherForm, driverFullName: val })}
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Licencia Operador</label>
                <VortexInput
                  value={state.voucherForm.driverLicenseNumber}
                  onChange={(val) =>
                    state.setVoucherForm({ ...state.voucherForm, driverLicenseNumber: val })
                  }
                  required
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Ruta / Destino</label>
              <VortexInput
                value={state.voucherForm.routeName}
                onChange={(val) => state.setVoucherForm({ ...state.voucherForm, routeName: val })}
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Litros Solicitados</label>
                <VortexInput
                  type="number"
                  value={String(state.voucherForm.authorizedLiters)}
                  onChange={(val) =>
                    state.setVoucherForm({ ...state.voucherForm, authorizedLiters: Number(val) })
                  }
                  required
                  min={1}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Precio Est./Litro ($)</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(state.voucherForm.estimatedPricePerLiter)}
                  onChange={(val) =>
                    state.setVoucherForm({ ...state.voucherForm, estimatedPricePerLiter: Number(val) })
                  }
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Odómetro Previo (km)</label>
                <VortexInput
                  type="number"
                  value={String(state.voucherForm.previousOdometerKm)}
                  onChange={(val) =>
                    state.setVoucherForm({ ...state.voucherForm, previousOdometerKm: Number(val) })
                  }
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Odómetro Estimado Meta (km)</label>
                <VortexInput
                  type="number"
                  value={String(state.voucherForm.estimatedTargetOdometerKm)}
                  onChange={(val) =>
                    state.setVoucherForm({ ...state.voucherForm, estimatedTargetOdometerKm: Number(val) })
                  }
                  required
                />
              </div>
            </div>

            <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] flex items-center justify-between">
              <div>
                <span className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Doble Firma de Tráfico / Auditoría</span>
                <p className="text-[11px] text-[var(--vtx-textMuted)]">
                  Requerida según política y umbral operativo autorizado
                </p>
              </div>
              <VortexCheckbox
                checked={state.voucherForm.dualApprovalGranted}
                onChange={(checked) =>
                  state.setVoucherForm({ ...state.voucherForm, dualApprovalGranted: checked })
                }
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => state.setShowVoucherModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={state.loading} disabled={state.loading}
              >
                {state.loading ? 'Emitiendo...' : 'Confirmar Emisión'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showDispensationModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowDispensationModal(false)}
          title={
            <div className="flex items-center gap-2">
              <Fuel className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              <span>Registro de Despacho en Bomba</span>
            </div>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={ops.handleRegisterDispensation} className="space-y-4">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Folio Ticket / Dispensador</label>
              <VortexInput
                value={state.dispensationForm.dispensationTicketFolio}
                onChange={(val) =>
                  state.setDispensationForm({ ...state.dispensationForm, dispensationTicketFolio: val })
                }
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Litros Surtidos</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(state.dispensationForm.dispensedLiters)}
                  onChange={(val) =>
                    state.setDispensationForm({ ...state.dispensationForm, dispensedLiters: Number(val) })
                  }
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Precio por Litro ($)</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(state.dispensationForm.pricePerLiter)}
                  onChange={(val) =>
                    state.setDispensationForm({ ...state.dispensationForm, pricePerLiter: Number(val) })
                  }
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Odómetro Actual (km)')}</label>
                <VortexInput
                  type="number"
                  value={String(state.dispensationForm.currentOdometerKm)}
                  onChange={(val) =>
                    state.setDispensationForm({ ...state.dispensationForm, currentOdometerKm: Number(val) })
                  }
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">No. Bomba / Posición</label>
                <VortexInput
                  type="number"
                  value={String(state.dispensationForm.pumpDispenserNumber)}
                  onChange={(val) =>
                    state.setDispensationForm({ ...state.dispensationForm, pumpDispenserNumber: Number(val) })
                  }
                  required
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => state.setShowDispensationModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={state.loading} disabled={state.loading}
              >
                {state.loading ? 'Registrando...' : 'Certificar Despacho'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
