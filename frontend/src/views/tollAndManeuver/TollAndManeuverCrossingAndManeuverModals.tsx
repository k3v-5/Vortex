import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  RecordTollCrossingRequest,
  CreateManeuverVoucherRequest,
} from '../../types/modular-engine';
import { computeVatAmount, computeFreightRetentionAmount } from '../../utils/fiscalTaxRates';

interface TollAndManeuverCrossingAndManeuverModalsProps {
  showCrossingModal: boolean;
  setShowCrossingModal: (show: boolean) => void;
  crossingForm: RecordTollCrossingRequest;
  setCrossingForm: React.Dispatch<React.SetStateAction<RecordTollCrossingRequest>>;
  handleRecordCrossing: (e: React.FormEvent) => Promise<void>;

  showManeuverModal: boolean;
  setShowManeuverModal: (show: boolean) => void;
  maneuverForm: CreateManeuverVoucherRequest;
  setManeuverForm: React.Dispatch<React.SetStateAction<CreateManeuverVoucherRequest>>;
  handleCreateManeuver: (e: React.FormEvent) => Promise<void>;
}

export const TollAndManeuverCrossingAndManeuverModals: React.FC<TollAndManeuverCrossingAndManeuverModalsProps> = ({
  showCrossingModal,
  setShowCrossingModal,
  crossingForm,
  setCrossingForm,
  handleRecordCrossing,
  showManeuverModal,
  setShowManeuverModal,
  maneuverForm,
  setManeuverForm,
  handleCreateManeuver,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showCrossingModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCrossingModal(false)}
          title="Registrar Cruce en Caseta / Ticket"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleRecordCrossing} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Tag / Serie"
                required
                value={crossingForm.tagCardNumber}
                onChange={(val) =>
                  setCrossingForm({ ...crossingForm, tagCardNumber: val })
                }
              />
              <VortexInput
                label={t('Unidad')}
                required
                value={crossingForm.economicNumber}
                onChange={(val) =>
                  setCrossingForm({ ...crossingForm, economicNumber: val })
                }
              />
            </div>

            <VortexInput
              label="Caseta de Cobro"
              required
              value={crossingForm.boothName}
              onChange={(val) =>
                setCrossingForm({ ...crossingForm, boothName: val })
              }
            />

            <div className="grid grid-cols-3 gap-4">
              <VortexInput
                label="Ejes Cobrados"
                type="number"
                value={crossingForm.billedAxlesCount.toString()}
                onChange={(val) =>
                  setCrossingForm({
                    ...crossingForm,
                    billedAxlesCount: parseInt(val) || 5,
                  })
                }
              />
              <VortexInput
                label="Importe Cobrado ($)"
                type="number"
                step="0.5"
                value={crossingForm.chargedAmount.toString()}
                onChange={(val) => {
                  const parsed = parseFloat(val) || 0;
                  setCrossingForm({
                    ...crossingForm,
                    chargedAmount: parsed,
                    expectedAmount: parsed,
                  });
                }}
              />
              <VortexInput
                label="Carril"
                value={crossingForm.laneNumber}
                onChange={(val) =>
                  setCrossingForm({ ...crossingForm, laneNumber: val })
                }
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCrossingModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Registrar Cruce
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showManeuverModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowManeuverModal(false)}
          title={t('Emitir Vale de Maniobra / Cruce Intermodal')}
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={handleCreateManeuver} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexSelect
                label="Tipo de Maniobra"
                value={maneuverForm.maneuverType}
                onChange={(val) =>
                  setManeuverForm({ ...maneuverForm, maneuverType: val })
                }
                options={[
                  { value: 'DESCARGA_EN_BODEGA', label: 'Descarga en Bodega Cliente' },
                  { value: 'CARGA_EN_PLANTA', label: 'Carga en Planta' },
                  {
                    value: 'CRUCE_INTERMODAL_FERROVIARIO',
                    label: 'Cruce Intermodal Ferroviario (Ferromex/CPKC)',
                  },
                  { value: 'TRASPALEO_MERCANCIA', label: 'Traspaleo de Mercancía' },
                  { value: 'ESTIBA_PATIO', label: 'Estiba en Patio' },
                ]}
              />
              <VortexInput
                label="Orden de Viaje (Folio)"
                value={maneuverForm.tripAssignmentFolio}
                onChange={(val) =>
                  setManeuverForm({ ...maneuverForm, tripAssignmentFolio: val })
                }
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label={t('Unidad')}
                required
                value={maneuverForm.economicNumber}
                onChange={(val) =>
                  setManeuverForm({ ...maneuverForm, economicNumber: val })
                }
              />
              <VortexInput
                label={t('Operador')}
                required
                value={maneuverForm.operatorName}
                onChange={(val) =>
                  setManeuverForm({ ...maneuverForm, operatorName: val })
                }
              />
            </div>

            <VortexInput
              label="Ubicación / Terminal / Rampa"
              required
              value={maneuverForm.locationFacilityName}
              onChange={(val) =>
                setManeuverForm({ ...maneuverForm, locationFacilityName: val })
              }
              placeholder="ej. Terminal Intermodal Ferromex Monterrey"
            />

            {maneuverForm.maneuverType.includes('INTERMODAL') && (
              <VortexInput
                label="Número de Contenedor 53ft"
                value={maneuverForm.intermodalContainerNumber || ''}
                onChange={(val) =>
                  setManeuverForm({ ...maneuverForm, intermodalContainerNumber: val })
                }
                placeholder="ej. FXE-530992-1"
              />
            )}

            <div className="grid grid-cols-3 gap-4">
              <VortexInput
                label={t('Subtotal ($)')}
                type="number"
                value={maneuverForm.subtotalAmount.toString()}
                onChange={(val) => {
                  const sub = parseFloat(val) || 0;
                  const vat = computeVatAmount(sub);
                  const ret = computeFreightRetentionAmount(sub);
                  const tot = sub + vat - ret;
                  setManeuverForm({
                    ...maneuverForm,
                    subtotalAmount: sub,
                    vatAmount: vat,
                    vatWithholdingAmount: ret,
                    totalAmount: tot,
                  });
                }}
              />
              <VortexInput
                label="Retención 4% ($)"
                type="number"
                disabled
                value={maneuverForm.vatWithholdingAmount.toString()}
                onChange={() => {}}
              />
              <VortexInput
                label="Total Neto ($)"
                type="number"
                disabled
                value={maneuverForm.totalAmount.toString()}
                onChange={() => {}}
              />
            </div>

            <VortexInput
              label="URL Foto Evidencia / Talón Sello"
              value={maneuverForm.evidencePhotoUrl || ''}
              onChange={(val) =>
                setManeuverForm({ ...maneuverForm, evidencePhotoUrl: val })
              }
            />

            <div className="flex justify-end gap-3 pt-4 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowManeuverModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                
                {t('Emitir Vale')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
