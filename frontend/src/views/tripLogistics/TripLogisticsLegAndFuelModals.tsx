import React from 'react';
import {
  CreateTripEmptyLegRequest,
  CreateTripFuelConciliationRequest,
  CreateTripCancellationRequest,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';

export interface TripLogisticsLegAndFuelModalsProps {
  isEmptyLegModalOpen: boolean;
  onCloseEmptyLeg: () => void;
  emptyLegForm: CreateTripEmptyLegRequest;
  setEmptyLegForm: React.Dispatch<React.SetStateAction<CreateTripEmptyLegRequest>>;
  onSubmitEmptyLeg: (e: React.FormEvent) => void;

  isFuelModalOpen: boolean;
  onCloseFuel: () => void;
  fuelForm: CreateTripFuelConciliationRequest;
  setFuelForm: React.Dispatch<React.SetStateAction<CreateTripFuelConciliationRequest>>;
  onSubmitFuel: (e: React.FormEvent) => void;

  isCancelModalOpen: boolean;
  onCloseCancel: () => void;
  cancelForm: CreateTripCancellationRequest;
  setCancelForm: React.Dispatch<React.SetStateAction<CreateTripCancellationRequest>>;
  onSubmitCancel: (e: React.FormEvent) => void;
}

export const TripLogisticsLegAndFuelModals: React.FC<TripLogisticsLegAndFuelModalsProps> = ({
  isEmptyLegModalOpen,
  onCloseEmptyLeg,
  emptyLegForm,
  setEmptyLegForm,
  onSubmitEmptyLeg,
  isFuelModalOpen,
  onCloseFuel,
  fuelForm,
  setFuelForm,
  onSubmitFuel,
  isCancelModalOpen,
  onCloseCancel,
  cancelForm,
  setCancelForm,
  onSubmitCancel,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isEmptyLegModalOpen}
        onClose={onCloseEmptyLeg}
        title="Solicitar Autorización de Tramo en Vacío"
      >
        <form onSubmit={onSubmitEmptyLeg} className="space-y-4">
          <VortexSelect
            label="Motivo / Concepto de Vacío"
            value={emptyLegForm.reasonConcept}
            onChange={(val) => setEmptyLegForm({ ...emptyLegForm, reasonConcept: val })}
            options={[
              { value: 'REPOSICION_EQUIPO', label: 'REPOSICION_EQUIPO' },
              { value: 'RETORNO_BASE', label: 'RETORNO_BASE' },
              { value: 'TALLER_MTTO', label: 'TALLER_MTTO' },
              { value: 'CANCELACION_CLIENTE', label: 'CANCELACION_CLIENTE' },
            ]}
          />

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label={t('Ciudad Origen')}
              required
              value={emptyLegForm.originCity}
              onChange={(val) => setEmptyLegForm({ ...emptyLegForm, originCity: val })}
            />
            <VortexInput
              label={t('Ciudad Destino')}
              required
              value={emptyLegForm.destinationCity}
              onChange={(val) => setEmptyLegForm({ ...emptyLegForm, destinationCity: val })}
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="KM a Recorrer"
              type="number"
              min={1}
              value={emptyLegForm.authorizedKm}
              onChange={(val) =>
                setEmptyLegForm({ ...emptyLegForm, authorizedKm: parseFloat(val) || 0 })
              }
            />
            <VortexInput
              label="Diesel Autorizado (L)"
              type="number"
              min={0}
              value={emptyLegForm.authorizedFuelLiters}
              onChange={(val) =>
                setEmptyLegForm({ ...emptyLegForm, authorizedFuelLiters: parseFloat(val) || 0 })
              }
            />
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton type="button" variant="secondary" onClick={onCloseEmptyLeg}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Solicitar Vacío
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isFuelModalOpen}
        onClose={onCloseFuel}
        title={t('Conciliación de Carga de Diesel en Ruta')}
      >
        <form onSubmit={onSubmitFuel} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Folio Vale / Ticket"
              required
              value={fuelForm.fuelVoucherFolio}
              onChange={(val) => setFuelForm({ ...fuelForm, fuelVoucherFolio: val })}
              placeholder="VALE-9988"
            />
            <VortexInput
              label="Estación de Servicio"
              required
              value={fuelForm.gasStationName}
              onChange={(val) => setFuelForm({ ...fuelForm, gasStationName: val })}
              placeholder="Gasolinera La Piedad"
            />
          </div>

          <div className="grid grid-cols-3 gap-3">
            <VortexInput
              label={t('Litros')}
              type="number"
              min={1}
              value={fuelForm.liters}
              onChange={(val) => {
                const l = parseFloat(val) || 0;
                setFuelForm({ ...fuelForm, liters: l, totalAmount: l * fuelForm.pricePerLiter });
              }}
            />
            <VortexInput
              label="Precio / Litro"
              type="number"
              step="0.01"
              value={fuelForm.pricePerLiter}
              onChange={(val) => {
                const p = parseFloat(val) || 0;
                setFuelForm({ ...fuelForm, pricePerLiter: p, totalAmount: p * fuelForm.liters });
              }}
            />
            <VortexInput
              label={t('Importe Total')}
              type="number"
              step="0.01"
              value={fuelForm.totalAmount}
              readOnly
            />
          </div>

          <VortexInput
            label="Odómetro al Cargar (KM)"
            type="number"
            value={fuelForm.odometerAtRefuel}
            onChange={(val) =>
              setFuelForm({ ...fuelForm, odometerAtRefuel: parseFloat(val) || 0 })
            }
          />

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton type="button" variant="secondary" onClick={onCloseFuel}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Conciliar Carga
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isCancelModalOpen}
        onClose={onCloseCancel}
        title="Registrar Excepción o Cancelación de Bitácora"
      >
        <form onSubmit={onSubmitCancel} className="space-y-4">
          <VortexSelect
            label="Motivo de Cancelación"
            value={cancelForm.cancellationReason}
            onChange={(val) => setCancelForm({ ...cancelForm, cancellationReason: val })}
            options={[
              { value: 'FALLA_MECANICA', label: 'FALLA_MECANICA' },
              { value: 'SINIESTRO_CARRETERA', label: 'SINIESTRO_CARRETERA' },
              { value: 'CANCELACION_CLIENTE', label: 'CANCELACION_CLIENTE' },
              { value: 'CLIMA_ADVERSO', label: 'CLIMA_ADVERSO' },
              { value: 'BLOQUEO_CARRETERA', label: 'BLOQUEO_CARRETERA' },
            ]}
          />

          <VortexTextarea
            label="Detalle de la Excepción"
            rows={3}
            required
            value={cancelForm.detailedComments}
            onChange={(val) => setCancelForm({ ...cancelForm, detailedComments: val })}
            placeholder={t('Detalla lo acontecido en carretera o la causa de no carga...')}
          />

          <div className="grid grid-cols-2 gap-3 items-center">
            <VortexInput
              label="Monto Penalización ($)"
              type="number"
              min={0}
              value={cancelForm.penaltyAmount}
              onChange={(val) =>
                setCancelForm({ ...cancelForm, penaltyAmount: parseFloat(val) || 0 })
              }
            />
            <div className="pt-4">
              <VortexCheckbox
                id="custPenalizeCheck"
                checked={cancelForm.isCustomerPenalized}
                onChange={(checked) => setCancelForm({ ...cancelForm, isCustomerPenalized: checked })}
                label="Aplica cargo al cliente"
              />
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton type="button" variant="secondary" onClick={onCloseCancel}>
              
              {t('Cerrar')}
            </VortexButton>
            <VortexButton variant="danger" type="submit">
              Emitir Cancelación
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
