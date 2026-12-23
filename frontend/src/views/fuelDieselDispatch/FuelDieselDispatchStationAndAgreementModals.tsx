import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import type { FuelDieselDispatchState } from './useFuelDieselDispatchState';
import type { FuelDieselDispatchOperations } from './useFuelDieselDispatchOperations';

interface FuelDieselDispatchStationAndAgreementModalsProps {
  state: FuelDieselDispatchState;
  ops: FuelDieselDispatchOperations;
}

export const FuelDieselDispatchStationAndAgreementModals: React.FC<FuelDieselDispatchStationAndAgreementModalsProps> = ({
  state,
  ops,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={state.isNewStationModalOpen}
        onClose={() => state.setIsNewStationModalOpen(false)}
        title={t('Registrar Estación de Carga Dispensaria')}
      >
        <form onSubmit={ops.handleCreateStation} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Código Estación
              </label>
              <VortexInput
                required
                value={state.stationForm.stationCode}
                onChange={(val) =>
                  state.setStationForm({ ...state.stationForm, stationCode: val })
                }
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Permiso CRE
              </label>
              <VortexInput
                required
                value={state.stationForm.crePermitNumber}
                onChange={(val) =>
                  state.setStationForm({ ...state.stationForm, crePermitNumber: val })
                }
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Nombre de la Estación / Razón Comercial
            </label>
            <VortexInput
              required
              value={state.stationForm.stationName}
              onChange={(val) =>
                state.setStationForm({ ...state.stationForm, stationName: val })
              }
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                
                {t('RFC Proveedor')}
              </label>
              <VortexInput
                required
                value={state.stationForm.supplierRfc}
                onChange={(val) =>
                  state.setStationForm({ ...state.stationForm, supplierRfc: val })
                }
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Razón Social Fiscal
              </label>
              <VortexInput
                required
                value={state.stationForm.supplierCommercialName}
                onChange={(val) =>
                  state.setStationForm({
                    ...state.stationForm,
                    supplierCommercialName: val,
                  })
                }
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Ubicación / Carretera
              </label>
              <VortexInput
                required
                value={state.stationForm.highwayLocation}
                onChange={(val) =>
                  state.setStationForm({ ...state.stationForm, highwayLocation: val })
                }
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Estado / Entidad
              </label>
              <VortexInput
                required
                value={state.stationForm.state}
                onChange={(val) =>
                  state.setStationForm({ ...state.stationForm, state: val })
                }
              />
            </div>
          </div>

          <div className="flex gap-4 pt-2">
            <VortexCheckbox
              checked={state.stationForm.hasDirectCreditAgreement}
              onChange={(checked) =>
                state.setStationForm({
                  ...state.stationForm,
                  hasDirectCreditAgreement: checked,
                })
              }
              label="Convenio de Crédito Directo"
            />
            <VortexCheckbox
              checked={state.stationForm.acceptsElectronicCard}
              onChange={(checked) =>
                state.setStationForm({
                  ...state.stationForm,
                  acceptsElectronicCard: checked,
                })
              }
              label="Acepta Tarjeta Electrónica"
            />
          </div>

          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton
              variant="secondary"
              onClick={() => state.setIsNewStationModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Registrar Estación
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={state.isNewAgreementModalOpen}
        onClose={() => state.setIsNewAgreementModalOpen(false)}
        title={t('Registrar Convenio Mayorista de Diésel')}
      >
        <form onSubmit={ops.handleCreateAgreement} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Estación de Servicio
              </label>
              <VortexSelect
                value={String(state.agreementForm.gasStationId)}
                onChange={(val) =>
                  state.setAgreementForm({
                    ...state.agreementForm,
                    gasStationId: parseInt(val),
                  })
                }
                options={state.stations.map((st) => ({
                  value: String(st.id),
                  label: `${st.stationCode} - ${st.stationName}`,
                }))}
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Código Convenio
              </label>
              <VortexInput
                required
                value={state.agreementForm.agreementCode}
                onChange={(val) =>
                  state.setAgreementForm({
                    ...state.agreementForm,
                    agreementCode: val,
                  })
                }
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Precio Base Pactado ($/L)
              </label>
              <VortexInput
                type="number"
                required
                step="0.01"
                value={String(state.agreementForm.contractedPricePerLiter)}
                onChange={(val) =>
                  state.setAgreementForm({
                    ...state.agreementForm,
                    contractedPricePerLiter: parseFloat(val) || 0,
                  })
                }
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Descuento por Volumen ($/L)
              </label>
              <VortexInput
                type="number"
                required
                step="0.01"
                value={String(state.agreementForm.wholesaleDiscountPerLiter)}
                onChange={(val) =>
                  state.setAgreementForm({
                    ...state.agreementForm,
                    wholesaleDiscountPerLiter: parseFloat(val) || 0,
                  })
                }
              />
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton
              variant="secondary"
              onClick={() => state.setIsNewAgreementModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              
              {t('Guardar Convenio')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
